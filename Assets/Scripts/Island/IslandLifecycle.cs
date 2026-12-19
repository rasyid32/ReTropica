using System;
using System.Collections.Generic;
using ReTropica.Diagnosis;
using ReTropica.Progression;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;

namespace ReTropica.Island
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public sealed class IslandLifecycle : MonoBehaviour, IScanResultContext
    {
        [SerializeField] private IslandProgression progression;
        [SerializeField] private RestorationCoordinator coordinator;
        [SerializeField] private ScanController scanner;
        [SerializeField] private IslandDamageSite[] sites;
        [SerializeField, Min(1)] private int maximumIncidents = 2;
        [SerializeField, Min(0)] private float initialGrace = 150;
        [SerializeField, Min(0.1f)] private float lightSeconds = 45;
        [SerializeField, Min(0.1f)] private float mediumSeconds = 60;
        [SerializeField, Min(0.1f)] private float severeSeconds = 60;
        [SerializeField] private Vector2 recurrenceInterval = new(22, 38);
        [SerializeField] private Vector2 restorationCooldown = new(90, 150);
        [SerializeField] private DifficultyTier[] difficulty = {
            new(0, 2, new Vector2(90, 150)),
            new(6, 3, new Vector2(75, 120)),
            new(16, 4, new Vector2(60, 100)),
            new(31, 5, new Vector2(45, 90))
        };

        [Serializable]
        private struct DifficultyTier
        {
            [Min(0)] public int startAt;
            [Min(1)] public int cap;
            public Vector2 cooldown;

            public DifficultyTier(int startAt, int cap, Vector2 cooldown)
            {
                this.startAt = startAt;
                this.cap = cap;
                this.cooldown = cooldown;
            }
        }

        private readonly Dictionary<ScanTarget, IslandDamageSite> byTarget = new();
        private readonly HashSet<ScanTarget> known = new();
        private readonly List<IslandDamageSite> candidates = new();
        private double lastTick;
        private double nextIncident;
        private double initialEnd;
        private bool opened;
        private bool wasHealthy;
        private IslandSession session;
        private string previousIncidentArea;
        private IslandDamageSite previousAlert;
        private int previousUrgency;

        public event Action Changed;
        public event Action CriticalWarningRaised;
        public int Health { get; private set; }
        public int DisasterCount { get; private set; }
        public int KnownDamageCount => known.Count;
        public int CompletedCount => coordinator.CompletedCount;
        public string TeamStatus { get; private set; } = "Tim siap di desa";
        public string Notice { get; private set; } = "Jelajahi pulau. Gunakan E untuk memindai dari dekat.";
        public IReadOnlyList<IslandDamageSite> Sites => sites;
        public RestorationCoordinator Coordinator => coordinator;
        public bool InitialChainComplete => opened;
        public int DifficultyLevel { get; private set; } = 1;
        public IslandDamageSite CriticalSite { get; private set; }
        public int CriticalSeconds { get; private set; }
        public int CriticalCount { get; private set; }
        public bool IsKnown(IslandDamageSite site) => known.Contains(site.Target);
        public bool IsAssigned(IslandDamageSite site) => coordinator.IsTargetAssigned(site.Target);
        public bool IsAccessible(IslandDamageSite site) =>
            site.Target != null && site.Target.isActiveAndEnabled &&
            !progression.TryDescribeLock(site.Target, out _);

        public double SecondsToFailure(IslandDamageSite site) =>
            site.Condition.CurrentSeverity == DamageSeverity.Severe && !site.Condition.IsDisaster &&
            !IsAssigned(site) && IsAccessible(site)
                ? Math.Max(0, severeSeconds - site.DamageAge) : double.PositiveInfinity;

        string IScanResultContext.Describe(string scannedTargetId)
        {
            foreach (var site in sites)
            {
                if (site.Target.Identifier != scannedTargetId) continue;
                var available = coordinator.Available || coordinator.SecondCrew?.Available == true;
                var remaining = SecondsToFailure(site);
                if (remaining <= 30) return $"Kritis {Math.Max(1, (int)Math.Ceiling(remaining))} dtk · {(available ? "tim siap" : "tim bertugas")}";
                if (site.Condition.CurrentSeverity == DamageSeverity.Severe)
                    return available ? "Risiko meningkat · tim siap" : "Risiko meningkat · tim bertugas";
                return available ? "Tim siap · durasi kerja" : "Tim bertugas";
            }
            return null;
        }

        private void Start()
        {
            session = GetComponent<IslandSession>();
            lastTick = Time.timeAsDouble;
            initialEnd = lastTick + initialGrace;
            foreach (var site in sites)
            {
                site.Initialize();
                byTarget.Add(site.Target, site);
            }
            coordinator.WorkCompleted += OnRestored;
            coordinator.AnyJobChanged += OnJob;
            scanner.Completed += OnScan;
            Refresh();
        }

        private void OnDestroy()
        {
            coordinator.WorkCompleted -= OnRestored;
            coordinator.AnyJobChanged -= OnJob;
            scanner.Completed -= OnScan;
        }

        private void Update()
        {
            if (Time.timeScale <= 0 || (session != null && !session.IsPlaying)) return;
            var now = Time.timeAsDouble;
            var elapsed = now - lastTick;
            if (elapsed < .25) return;
            var graceStart = Math.Max(lastTick, initialEnd);
            lastTick = now;
            if (!opened && progression.IsComplete)
            {
                opened = true;
                nextIncident = now + Sample(recurrenceInterval);
            }

            var activeIncidents = 0;
            var changed = false;
            IslandDamageSite failure = null;
            foreach (var site in sites)
            {
                if (site.IsHealthy) continue;
                activeIncidents++;
                if (IsAssigned(site) || !IsAccessible(site)) continue;

                site.DamageAge += opened ? elapsed : Math.Max(0, now - graceStart);
                if (site.Escalate(lightSeconds, mediumSeconds, severeSeconds))
                {
                    Notice = site.Notice;
                    changed = true;
                    if (site.Condition.IsDisaster && session != null)
                    {
                        failure = site;
                        break;
                    }
                }
            }

            if (failure != null)
            {
                CriticalSite = null;
                CriticalCount = 0;
                CriticalSeconds = 0;
                Refresh();
                session.End(failure);
                return;
            }

            UpdateCriticalWarning();
            if (opened && now >= nextIncident)
            {
                nextIncident = now + Sample(recurrenceInterval);
                var tierCap = session == null || difficulty.Length == 0
                    ? maximumIncidents : difficulty[DifficultyLevel - 1].cap;
                if (session != null && coordinator.SecondCrew == null) tierCap = Mathf.Min(2, tierCap);
                bool teamsOccupied = !coordinator.Available &&
                    (coordinator.SecondCrew == null || !coordinator.SecondCrew.Available);
                if (activeIncidents < tierCap && !(activeIncidents > 0 && teamsOccupied && CriticalSite != null))
                {
                    candidates.Clear();
                    foreach (var site in sites)
                    {
                        if (site.IsHealthy && now >= site.SafeUntil && IsAccessible(site))
                            candidates.Add(site);
                    }
                    if (candidates.Count > 0)
                    {
                        int start = UnityEngine.Random.Range(0, candidates.Count);
                        var incident = candidates[start];
                        for (int i = 0; i < candidates.Count; i++)
                        {
                            var candidate = candidates[(start + i) % candidates.Count];
                            if (candidate.Area == previousIncidentArea) continue;
                            incident = candidate;
                            break;
                        }
                        incident.AddDamage();
                        previousIncidentArea = incident.Area;
                        if (session == null) Notice = incident.Notice;
                        changed = true;
                    }
                }
            }

            if (changed) Refresh();
        }

        private void OnRestored(RestorationCompletion completion)
        {
            if (session != null && progression.IsComplete && difficulty.Length > 0)
            {
                for (int i = difficulty.Length - 1; i >= 0; i--)
                {
                    if (CompletedCount < difficulty[i].startAt) continue;
                    DifficultyLevel = i + 1;
                    break;
                }
            }
            if (byTarget.TryGetValue(completion.Request.Target, out var site))
            {
                var cooldown = session == null || difficulty.Length == 0
                    ? restorationCooldown : difficulty[DifficultyLevel - 1].cooldown;
                site.RecordRestoration(Time.timeAsDouble + Sample(cooldown));
                known.Remove(site.Target);
            }
            Notice = "Warga berhasil memulihkan lingkungan.";
            Refresh();
        }

        private void OnJob(RestorationJob job)
        {
            if (session != null) UpdateCriticalWarning();
            TeamStatus = job?.State switch
            {
                RestorationJobState.Requested or RestorationJobState.Traveling => "Warga menuju lokasi",
                RestorationJobState.Gathering => "Warga bersiap di lokasi",
                RestorationJobState.Working => "Warga bergotong royong",
                RestorationJobState.Returning or RestorationJobState.Completed => "Warga kembali ke desa",
                RestorationJobState.Failed => "Perlu pindai ulang · warga kembali",
                _ => "Tim siap di desa"
            };
            Changed?.Invoke();
        }

        private void UpdateCriticalWarning()
        {
            if (session == null) return;
            CriticalSite = null;
            CriticalCount = 0;
            double best = 30.0001;
            foreach (var site in sites)
            {
                var remaining = SecondsToFailure(site);
                if (remaining <= 30) CriticalCount++;
                if (remaining >= best) continue;
                best = remaining;
                CriticalSite = site;
            }
            CriticalSeconds = CriticalSite == null ? 0 : Math.Max(1, (int)Math.Ceiling(best));
            int urgency = CriticalSite == null ? 0 : CriticalSeconds <= 10 ? 2 : 1;
            if (urgency > 0 && (CriticalSite != previousAlert || urgency > previousUrgency))
                CriticalWarningRaised?.Invoke();
            previousAlert = CriticalSite;
            previousUrgency = urgency;
        }

        private void OnScan(ScanResult scan)
        {
            if (scan.Status == ScanStatus.Scanned && scan.Target != null &&
                byTarget.TryGetValue(scan.Target, out var site) && !site.IsHealthy && known.Add(site.Target))
                Changed?.Invoke();
        }

        private void Refresh()
        {
            var sum = 0;
            var disasters = 0;
            foreach (var site in sites)
            {
                sum += site.Health;
                if (site.Condition.IsDisaster) disasters++;
            }
            Health = sites.Length == 0 ? 100 : Mathf.RoundToInt((float)sum / sites.Length);
            DisasterCount = disasters;
            if (Health == 100 && !wasHealthy)
                Notice = "Seluruh lokasi saat ini sehat. Tetap jaga keberlanjutan pulau.";
            wasHealthy = Health == 100;
            Changed?.Invoke();
        }

        private static float Sample(Vector2 values)
        {
            var minimum = Mathf.Max(.1f, values.x);
            return UnityEngine.Random.Range(minimum, Mathf.Max(minimum, values.y));
        }
    }
}
