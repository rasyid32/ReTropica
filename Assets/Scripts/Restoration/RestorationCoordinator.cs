using System;
using System.Collections.Generic;
using ReTropica.Community;
using ReTropica.Diagnosis;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using Unity.Profiling;
using UnityEngine;

namespace ReTropica.Restoration
{
    [DefaultExecutionOrder(30)]
    [DisallowMultipleComponent]
    public sealed class RestorationCoordinator : MonoBehaviour, IRestorationRequestReceiver, IScanJobFeedback
    {
        private static readonly ProfilerMarker WorkTickMarker = new("ReTropica.Restoration.WorkTick");
        [SerializeField] private CommunityTeam team;
        [SerializeField] private CommunityRestorationReceiver receiver;
        [SerializeField] private RestorationWorksite[] worksites = Array.Empty<RestorationWorksite>();
        [SerializeField] private MonoBehaviour objectiveGate;
        [SerializeField] private bool repeatableRestoration;
        [SerializeField] private RestorationCoordinator secondCrew;

        private readonly Dictionary<string, RestorationCompletion> completed = new(StringComparer.Ordinal);
        private RestorationWorkMotion[] motions;

        public RestorationJob CurrentJob { get; private set; }
        public int CompletedCount { get; private set; }
        public bool RepeatableRestoration => repeatableRestoration;
        public CommunityTeamState TeamState => team.State;
        public int WorkerCount => team.Members.Count;
        public ScanJobNotice? LastRejection { get; private set; }
        public RestorationCoordinator SecondCrew => secondCrew;
        public bool Available => isActiveAndEnabled && !RequestsLocked && CurrentJob == null &&
            team.State == CommunityTeamState.Available;
        public bool RequestsLocked { get; private set; }
        public event Action<RestorationJob> JobChanged;
        public event Action<RestorationJob> AnyJobChanged;
        public event Action<RestorationCompletion> WorkCompleted;

        public bool TryGetCompletion(string targetId, out RestorationCompletion completion)
        {
            completion = default;
            return !string.IsNullOrEmpty(targetId) && completed.TryGetValue(targetId, out completion);
        }

        public bool ReturnIsDelayed
        {
            get
            {
                for (var index = 0; index < team.Members.Count; index++)
                {
                    var villager = team.Members[index];
                    if (villager == null || !villager.isActiveAndEnabled ||
                        villager.State == VillagerState.NavigationFailed)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        private void Awake()
        {
            motions = new RestorationWorkMotion[team.Members.Count];
            for (var index = 0; index < motions.Length; index++)
            {
                if (team.Members[index] != null)
                {
                    motions[index] = team.Members[index].GetComponent<RestorationWorkMotion>();
                }
            }
        }

        private void OnEnable()
        {
            team.StateChanged += OnTeamChanged;
            team.ReadyToRestore += OnTeamReady;
            team.AssignmentFailed += OnAssignmentFailed;
            receiver.RequestDeclined += OnDeclined;
            if (secondCrew != null)
            {
                secondCrew.JobChanged += ForwardJob;
                secondCrew.WorkCompleted += ForwardCompletion;
            }
        }

        private void OnDisable()
        {
            if (team != null)
            {
                team.StateChanged -= OnTeamChanged;
                team.ReadyToRestore -= OnTeamReady;
                team.AssignmentFailed -= OnAssignmentFailed;
            }
            if (receiver != null)
            {
                receiver.RequestDeclined -= OnDeclined;
            }
            if (secondCrew != null)
            {
                secondCrew.JobChanged -= ForwardJob;
                secondCrew.WorkCompleted -= ForwardCompletion;
            }
            var job = CurrentJob;
            CurrentJob = null;
            if (job != null && job.State != RestorationJobState.Returning && job.State != RestorationJobState.Completed)
            {
                EndMotion(job);
                if (team != null && team.isActiveAndEnabled)
                {
                    team.CancelAssignment(job.Request.TargetId);
                }
            }
        }

        public RestorationAcceptance TryAccept(RestorationRequest request)
        {
            if (RequestsLocked)
                return RestorationAcceptance.Unavailable;
            if (secondCrew == null)
                return TryAcceptForCrew(request);
            if (HasAssignment(request.Target) || secondCrew.HasAssignment(request.Target))
                return RestorationAcceptance.AlreadyAccepted;

            var outcome = TryAcceptForCrew(request);
            if (outcome != RestorationAcceptance.Unavailable || !secondCrew.Available)
                return outcome;
            outcome = secondCrew.TryAcceptForCrew(request);
            LastRejection = secondCrew.LastRejection;
            return outcome;
        }

        public bool HasAssignment(ScanTarget target) => target != null &&
            CurrentJob is { } job && job.Request.Target == target &&
            job.State is RestorationJobState.Requested or RestorationJobState.Traveling or
                RestorationJobState.Gathering or RestorationJobState.Working;

        public bool IsTargetAssigned(ScanTarget target) =>
            HasAssignment(target) || (secondCrew != null && secondCrew.HasAssignment(target));

        public void LockRequests()
        {
            RequestsLocked = true;
            if (secondCrew != null) secondCrew.LockRequests();
        }

        private void ForwardJob(RestorationJob job) => AnyJobChanged?.Invoke(job);

        private void ForwardCompletion(RestorationCompletion completion)
        {
            completed[completion.TargetId] = completion;
            CompletedCount++;
            WorkCompleted?.Invoke(completion);
        }

        private RestorationAcceptance TryAcceptForCrew(RestorationRequest request)
        {
            LastRejection = null;
            if (!isActiveAndEnabled || RequestsLocked)
            {
                return RestorationAcceptance.Unavailable;
            }
            if ((!repeatableRestoration && !string.IsNullOrEmpty(request.TargetId) && completed.ContainsKey(request.TargetId)) ||
                (CurrentJob != null && CurrentJob.State != RestorationJobState.Failed &&
                 CurrentJob.Request.TargetId == request.TargetId))
            {
                return RestorationAcceptance.AlreadyAccepted;
            }
            if (objectiveGate is IRestorationObjectiveGate gate && gate.TryDescribeLock(request.Target, out var lockNotice))
            {
                LastRejection = lockNotice;
                return RestorationAcceptance.Unavailable;
            }
            if (CurrentJob != null || team.State != CommunityTeamState.Available)
            {
                LastRejection = new ScanJobNotice("Tim sedang tidak tersedia", "Pindai lagi setelah warga kembali ke desa.");
                return RestorationAcceptance.Unavailable;
            }

            if (!MatchesCurrentCondition(request))
            {
                LastRejection = new ScanJobNotice("Kondisi perlu diperiksa", "Pindai ulang lokasi sebelum mengonfirmasi.");
                return RestorationAcceptance.Unavailable;
            }

            var site = FindWorksite(request.Target);
            if (site == null || !site.IsConfigured || !site.NavigationSite.IsAvailable)
            {
                LastRejection = new ScanJobNotice("Ruang kerja tidak tersedia", "Coba lagi saat ruang kerja dapat digunakan.");
                return RestorationAcceptance.Unavailable;
            }

            var accepted = receiver.TryAccept(request);
            if (accepted == RestorationAcceptance.Accepted)
            {
                CurrentJob = new RestorationJob(request, site, Time.timeAsDouble);
                SetStage(CurrentJob, RestorationJobState.Requested);
            }
            return accepted;
        }

        public bool TryDescribe(ScanResult scan, out ScanJobNotice notice)
        {
            notice = default;
            if (scan.Status != ScanStatus.Scanned || scan.Target == null)
            {
                return false;
            }
            if (secondCrew != null && secondCrew.HasAssignment(scan.Target))
                return secondCrew.TryDescribe(scan, out notice);

            if (!repeatableRestoration && TryGetCompletion(scan.Target.Identifier, out var result))
            {
                if (result.Request.Target != scan.Target ||
                    EnvironmentalDiagnosis.Evaluate(scan) is { Severity: DamageSeverity.Healthy })
                {
                    return false;
                }
                notice = new ScanJobNotice("Pekerjaan selesai", $"{result.Request.Diagnosis.TargetName} · Warga telah menyelesaikan tugas ini.");
                return true;
            }
            var job = CurrentJob;
            if (job == null || job.Request.Target != scan.Target ||
                job.State is RestorationJobState.Failed or RestorationJobState.Completed or RestorationJobState.Returning)
            {
                return objectiveGate is IRestorationObjectiveGate gate && gate.TryDescribeLock(scan.Target, out notice);
            }

            var (title, detail) = job.State switch
            {
                RestorationJobState.Working => ("Gotong royong berlangsung", job.Worksite.Activity.ActivityName),
                RestorationJobState.Gathering => ("Warga berkumpul", "Warga menuju posisi kerja masing-masing."),
                RestorationJobState.Traveling => ("Warga menuju lokasi", "Permintaan untuk lokasi ini sudah diterima."),
                _ => ("Permintaan diterima", "Warga akan menuju lokasi.")
            };
            notice = new ScanJobNotice(title, $"{job.Request.Diagnosis.TargetName} · {detail}");
            return true;
        }

        private void Update()
        {
            if (RequestsLocked || Time.timeScale <= 0 || CurrentJob is not { State: RestorationJobState.Working } job)
            {
                return;
            }
            using var scope = WorkTickMarker.Auto();
            if (!MatchesCurrentCondition(job.Request) || !job.Worksite.IsConfigured ||
                !job.Worksite.NavigationSite.IsAvailable || team.ActiveWorksite != job.Worksite.NavigationSite ||
                !CrewIsInPosition(job.Worksite.NavigationSite))
            {
                Fail(job, "Kondisi atau posisi kerja berubah. Pindai ulang setelah tim kembali.");
                return;
            }

            var previousElapsed = job.Timer.Elapsed;
            job.Timer.Sample(Time.timeAsDouble);
            if (job.Timer.IsElapsed)
            {
                Complete(job);
                return;
            }

            if (previousElapsed != job.Timer.Elapsed)
            {
                foreach (var motion in motions)
                {
                    motion.Sample((float)job.Timer.Elapsed);
                }
            }
        }

        private void OnTeamReady(RestorationRequest request, CommunityWorksite site)
        {
            var job = CurrentJob;
            if (job == null || job.Timer != null || job.State == RestorationJobState.Failed ||
                job.Request.Target != request.Target || job.Request.TargetId != request.TargetId ||
                job.Worksite.NavigationSite != site || team.State != CommunityTeamState.ReadyToRestore)
            {
                return;
            }

            if (!MatchesCurrentCondition(request) || !job.Worksite.IsConfigured ||
                site == null || !site.IsAvailable || team.ActiveWorksite != site || !CrewIsInPosition(site))
            {
                Fail(job, "Warga atau ruang kerja belum siap. Pindai ulang setelah tim kembali.");
                return;
            }

            foreach (var motion in motions)
            {
                motion.Begin(job.Worksite.Activity);
            }
            job.Worksite.ShowPortableKits(true);
            job.Timer = new RestorationTimer(Time.timeAsDouble, RestorationDuration.SecondsFor(request.Severity).Value);
            SetStage(job, RestorationJobState.Working);
        }

        private bool CrewIsInPosition(CommunityWorksite site)
        {
            if (motions.Length < 2)
            {
                return false;
            }
            for (var index = 0; index < motions.Length; index++)
            {
                var worker = team.Members[index];
                var slot = site.WorkerPosition(index);
                if (slot == null || worker == null || !worker.isActiveAndEnabled ||
                    worker.State != VillagerState.ReadyToRestore || !worker.Navigation.IsUsable ||
                    motions[index] == null || !motions[index].CanWork ||
                    Vector3.Distance(worker.transform.position, slot.position) > site.ArrivalTolerance + 0.12f)
                {
                    return false;
                }
            }
            return true;
        }

        private void OnTeamChanged(CommunityTeamState state)
        {
            var job = CurrentJob;
            if (job == null)
            {
                return;
            }

            if (state == CommunityTeamState.Available && job.State is RestorationJobState.Returning or RestorationJobState.Failed)
            {
                job.ReturnedAt = Time.timeAsDouble;
                CurrentJob = null;
                JobChanged?.Invoke(null);
                AnyJobChanged?.Invoke(null);
                return;
            }

            if (job.Timer == null && job.State != RestorationJobState.Failed)
            {
                switch (state)
                {
                    case CommunityTeamState.Traveling:
                        SetStage(job, RestorationJobState.Traveling);
                        break;
                    case CommunityTeamState.Gathering:
                        SetStage(job, RestorationJobState.Gathering);
                        break;
                }
            }
        }

        private void Complete(RestorationJob job)
        {
            var completion = new RestorationCompletion(job, Time.timeAsDouble);
            if (!job.Worksite.TryApplyCompletion(completion))
            {
                Fail(job, "Hasil pekerjaan belum dapat diterapkan. Pindai ulang setelah tim kembali.");
                return;
            }

            EndMotion(job);
            job.CompletedAt = completion.CompletedAt;
            completed[completion.TargetId] = completion;
            CompletedCount++;
            SetStage(job, RestorationJobState.Completed);
            try
            {
                WorkCompleted?.Invoke(completion);
            }
            finally
            {
                team.ReleaseReadyTeam();
                SetStage(job, RestorationJobState.Returning);
            }
        }

        private void OnAssignmentFailed(RestorationRequest request, CommunityDecline reason)
        {
            if (CurrentJob is { } job && job.Request.TargetId == request.TargetId)
            {
                Fail(job, DescribeDecline(reason).Detail);
            }
        }

        private void Fail(RestorationJob job, string reason)
        {
            if (job.State is RestorationJobState.Failed or RestorationJobState.Completed or RestorationJobState.Returning)
            {
                return;
            }
            EndMotion(job);
            job.FailureReason = reason;
            SetStage(job, RestorationJobState.Failed);
            team.CancelAssignment(job.Request.TargetId);
        }

        private void EndMotion(RestorationJob job)
        {
            if (job.Worksite != null)
            {
                job.Worksite.ShowPortableKits(false);
            }
            foreach (var motion in motions)
            {
                if (motion != null)
                {
                    motion.End();
                }
            }
        }

        private void SetStage(RestorationJob job, RestorationJobState state)
        {
            job.State = state;
            JobChanged?.Invoke(job);
            AnyJobChanged?.Invoke(job);
        }

        private RestorationWorksite FindWorksite(ScanTarget target)
        {
            foreach (var site in worksites)
            {
                if (site != null && site.NavigationSite != null && site.NavigationSite.Target == target)
                {
                    return site;
                }
            }
            return null;
        }

        private static bool MatchesCurrentCondition(RestorationRequest request)
        {
            var target = request.Target;
            var seconds = RestorationDuration.SecondsFor(request.Severity);
            return target != null && target.isActiveAndEnabled && request.ValidatedScan.Status == ScanStatus.Scanned &&
                target.Identifier == request.TargetId && seconds > 0 && seconds == request.EstimatedWorkSeconds &&
                target.TryGetComponent<EnvironmentalCondition>(out var condition) &&
                condition.isActiveAndEnabled && condition.CurrentSeverity == request.Severity;
        }

        private void OnDeclined(RestorationRequest _, CommunityDecline reason) => LastRejection = DescribeDecline(reason);

        private static ScanJobNotice DescribeDecline(CommunityDecline reason) => reason switch
        {
            CommunityDecline.TeamBusy => new ScanJobNotice("Tim sedang tidak tersedia", "Pindai lagi setelah warga kembali ke desa."),
            CommunityDecline.SiteUnavailable => new ScanJobNotice("Ruang kerja tidak tersedia", "Ruang kerja tidak dapat digunakan."),
            CommunityDecline.PathUnavailable => new ScanJobNotice("Warga tidak dapat mencapai lokasi", "Jalur warga terhalang. Pindai kembali saat jalur dapat dilalui."),
            CommunityDecline.DiagnosisChanged => new ScanJobNotice("Kondisi berubah", "Kondisi lokasi berubah. Pindai ulang sasaran."),
            _ => new ScanJobNotice("Sasaran tidak tersedia", "Sasaran dinonaktifkan atau sudah hilang.")
        };
    }
}
