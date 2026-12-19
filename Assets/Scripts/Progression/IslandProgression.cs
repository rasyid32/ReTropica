using System;
using System.Collections.Generic;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;

namespace ReTropica.Progression
{
    [DisallowMultipleComponent]
    public sealed class IslandProgression : MonoBehaviour, IRestorationObjectiveGate
    {
        [SerializeField] private RestorationCoordinator coordinator;
        [SerializeField] private ScanController scanner;
        [SerializeField] private RestorationObjective[] objectives = Array.Empty<RestorationObjective>();
        [SerializeField] private AreaAccessGate[] gates = Array.Empty<AreaAccessGate>();

        private readonly Dictionary<string, RestorationObjective> byId = new(StringComparer.Ordinal);
        private readonly HashSet<string> discovered = new(StringComparer.Ordinal);
        private readonly HashSet<string> restored = new(StringComparer.Ordinal);
        private string blockedId;

        public int RestoredCount { get; private set; }
        public int RequiredCount { get; private set; }
        public bool IsComplete => RequiredCount > 0 && RestoredCount == RequiredCount;
        public event Action Changed;

        public string CurrentHint
        {
            get
            {
                if (IsComplete)
                {
                    return "Seluruh lokasi berhasil dipulihkan.";
                }
                foreach (var objective in objectives)
                {
                    if (!objective.Required || restored.Contains(objective.Id) || !Meets(objective.Prerequisites))
                    {
                        continue;
                    }
                    if (coordinator.IsTargetAssigned(objective.Target))
                    {
                        return "Jelajahi sekitar sambil menunggu warga.";
                    }
                    if (blockedId == objective.Id && !string.IsNullOrEmpty(objective.ObstructedHint))
                    {
                        return objective.ObstructedHint;
                    }
                    return discovered.Contains(objective.Id) ? objective.ScannedHint : objective.SearchHint;
                }
                return "Jelajahi pulau dan cari lokasi yang perlu diperiksa.";
            }
        }

        private void Awake()
        {
            foreach (var objective in objectives)
            {
                byId.Add(objective.Id, objective);
                if (objective.Required)
                {
                    RequiredCount++;
                }
            }
        }

        private void OnEnable()
        {
            coordinator.WorkCompleted += OnWorkCompleted;
            coordinator.AnyJobChanged += OnJobChanged;
            scanner.Completed += OnScan;
            Reconcile();
        }

        private void OnDisable()
        {
            coordinator.WorkCompleted -= OnWorkCompleted;
            coordinator.AnyJobChanged -= OnJobChanged;
            scanner.Completed -= OnScan;
        }

        public bool IsDiscovered(string targetId) => discovered.Contains(targetId);
        public bool IsRestored(string targetId) => restored.Contains(targetId);
        public bool CanRestore(string targetId) => targetId != null && byId.TryGetValue(targetId, out var objective) &&
            !IsRestored(targetId) && Meets(objective.Prerequisites);

        public bool TryDescribeLock(ScanTarget target, out ScanJobNotice notice)
        {
            notice = default;
            if (target == null || !byId.TryGetValue(target.Identifier, out var objective) ||
                target != objective.Target || Meets(objective.Prerequisites))
            {
                return false;
            }
            notice = new ScanJobNotice("Jalur inspeksi belum terbuka", objective.LockedHint);
            return true;
        }

        private bool Meets(IReadOnlyList<string> requirements)
        {
            foreach (var id in requirements)
            {
                if (!restored.Contains(id))
                {
                    return false;
                }
            }
            return true;
        }

        private void OnScan(ScanResult scan)
        {
            if (scan.Target == null || !byId.TryGetValue(scan.Target.Identifier, out var objective) ||
                scan.Target != objective.Target || !CanRestore(objective.Id))
            {
                return;
            }

            if (scan.Status == ScanStatus.Blocked)
            {
                blockedId = objective.Id;
                Changed?.Invoke();
            }
            else if (scan.Status == ScanStatus.Scanned)
            {
                discovered.Add(objective.Id);
                if (blockedId == objective.Id)
                {
                    blockedId = null;
                }
                Changed?.Invoke();
            }
        }

        private void OnJobChanged(RestorationJob _) => Changed?.Invoke();

        private void OnWorkCompleted(RestorationCompletion completion)
        {
            if (byId.TryGetValue(completion.TargetId, out var objective) &&
                objective.Target == completion.Request.Target && !IsRestored(objective.Id) &&
                objective.HasCommittedResult(coordinator))
            {
                Reconcile();
            }
        }

        private void Reconcile()
        {
            restored.Clear();
            RestoredCount = 0;
            foreach (var objective in objectives)
            {
                if (objective.HasCommittedResult(coordinator))
                {
                    restored.Add(objective.Id);
                    if (objective.Required)
                    {
                        RestoredCount++;
                    }
                }
            }
            foreach (var gate in gates)
            {
                gate.Apply(Meets(gate.Prerequisites));
            }
            Changed?.Invoke();
        }
    }
}
