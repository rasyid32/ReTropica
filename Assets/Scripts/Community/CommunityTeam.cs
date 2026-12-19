using System;
using System.Collections.Generic;
using ReTropica.Diagnosis;
using ReTropica.ScanUI;
using Unity.Profiling;
using UnityEngine;

namespace ReTropica.Community
{
    public enum CommunityTeamState
    {
        Unavailable,
        Available,
        Assigned,
        Traveling,
        Gathering,
        ReadyToRestore
    }

    public enum CommunityDecline
    {
        None,
        TeamBusy,
        TargetUnavailable,
        DiagnosisChanged,
        SiteUnavailable,
        PathUnavailable
    }

    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    public sealed class CommunityTeam : MonoBehaviour
    {
        private static readonly ProfilerMarker TickMarker = new("ReTropica.Community.TeamTick");

        [SerializeField] private VillagerController[] villagers = Array.Empty<VillagerController>();

        private Vector3[] approaches;
        private Vector3[] workPositions;
        private bool alternateTried;

        public CommunityTeamState State { get; private set; }
        public RestorationRequest? ActiveRequest { get; private set; }
        public CommunityWorksite ActiveWorksite { get; private set; }
        public int AssignmentCount { get; private set; }
        public bool UsedAlternateApproach { get; private set; }
        public IReadOnlyList<VillagerController> Members => villagers;
        public event Action<CommunityTeamState> StateChanged;
        public event Action<RestorationRequest, CommunityWorksite> ReadyToRestore;
        public event Action<RestorationRequest, CommunityDecline> AssignmentFailed;

        private void Awake()
        {
            approaches = new Vector3[villagers.Length];
            workPositions = new Vector3[villagers.Length];
        }

        internal CommunityDecline TryAssign(RestorationRequest request, CommunityWorksite site)
        {
            if (!isActiveAndEnabled || ActiveRequest.HasValue || !AllAvailable())
            {
                return CommunityDecline.TeamBusy;
            }
            if (site == null || !site.IsAvailable || !site.HasSeparatePositions(villagers.Length))
            {
                return CommunityDecline.SiteUnavailable;
            }

            var primaryPlanned = Plan(site, site.Approach);
            if (!primaryPlanned && !Plan(site, site.AlternateApproach))
            {
                return CommunityDecline.PathUnavailable;
            }

            alternateTried = !primaryPlanned;
            UsedAlternateApproach = alternateTried;
            ActiveRequest = request;
            ActiveWorksite = site;
            AssignmentCount++;
            AssignPositions(site);
            return CommunityDecline.None;
        }

        /// <summary>Releases a ready team after Phase 4B has handled the accepted work.</summary>
        public bool ReleaseReadyTeam()
        {
            if (State != CommunityTeamState.ReadyToRestore)
            {
                return false;
            }
            BeginReturn();
            return true;
        }

        public bool CancelAssignment(string targetId)
        {
            if (ActiveRequest is not { } request || request.TargetId != targetId)
            {
                return false;
            }

            BeginReturn();
            return true;
        }

        private void Update()
        {
            if (Time.timeScale <= 0) return;
            using var scope = TickMarker.Auto();
            if (ActiveRequest is not { } request)
            {
                ChangeState(AllAvailable() ? CommunityTeamState.Available : CommunityTeamState.Unavailable);
                return;
            }

            if (request.Target == null || !request.Target.isActiveAndEnabled || request.Target.Identifier != request.TargetId)
            {
                Abort(request, CommunityDecline.TargetUnavailable);
                return;
            }
            if (ActiveWorksite == null || !ActiveWorksite.IsAvailable ||
                !ActiveWorksite.HasSeparatePositions(villagers.Length))
            {
                Abort(request, CommunityDecline.SiteUnavailable);
                return;
            }
            if (State != CommunityTeamState.ReadyToRestore &&
                (!request.Target.TryGetComponent<EnvironmentalCondition>(out var condition) ||
                 !condition.isActiveAndEnabled || condition.CurrentSeverity != request.Severity))
            {
                Abort(request, CommunityDecline.DiagnosisChanged);
                return;
            }

            var allReady = true;
            var somebodyGathering = false;
            foreach (var villager in villagers)
            {
                if (villager == null || !villager.isActiveAndEnabled || !villager.Navigation.IsUsable ||
                    villager.State == VillagerState.NavigationFailed)
                {
                    if (!alternateTried && Plan(ActiveWorksite, ActiveWorksite.AlternateApproach))
                    {
                        alternateTried = UsedAlternateApproach = true;
                        AssignPositions(ActiveWorksite);
                    }
                    else
                    {
                        Abort(request, CommunityDecline.PathUnavailable);
                    }
                    return;
                }
                allReady &= villager.State == VillagerState.ReadyToRestore;
                somebodyGathering |= villager.State is VillagerState.Gathering or VillagerState.ReadyToRestore;
            }

            if (State == CommunityTeamState.Assigned)
            {
                foreach (var villager in villagers)
                {
                    villager.Depart();
                }
                foreach (var villager in villagers)
                {
                    if (villager.State != VillagerState.Traveling)
                    {
                        return;
                    }
                }
                ChangeState(CommunityTeamState.Traveling);
            }
            else if (allReady && State != CommunityTeamState.ReadyToRestore)
            {
                var worksite = ActiveWorksite;
                ChangeState(CommunityTeamState.ReadyToRestore);
                ReadyToRestore?.Invoke(request, worksite);
            }
            else if (somebodyGathering && State == CommunityTeamState.Traveling)
            {
                ChangeState(CommunityTeamState.Gathering);
            }
        }

        private bool Plan(CommunityWorksite site, Transform approach)
        {
            if (approach == null || !approach.gameObject.activeInHierarchy || !site.HasSeparatePositions(villagers.Length))
            {
                return false;
            }
            for (var index = 0; index < villagers.Length; index++)
            {
                var villager = villagers[index];
                if (villager == null || !villager.isActiveAndEnabled ||
                    !villager.Navigation.TryPlan(approach.position, site.WorkerPosition(index).position,
                        out approaches[index], out workPositions[index]))
                {
                    return false;
                }
                for (var previous = 0; previous < index; previous++)
                {
                    if (Vector3.Distance(workPositions[previous], workPositions[index]) < 0.85f)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void AssignPositions(CommunityWorksite site)
        {
            for (var index = 0; index < villagers.Length; index++)
            {
                villagers[index].Assign(approaches[index], workPositions[index],
                    site.WorkerPosition(index).rotation, site.ArrivalTolerance);
            }
            ChangeState(CommunityTeamState.Assigned);
        }

        private bool AllAvailable()
        {
            if (villagers.Length < 2)
            {
                return false;
            }
            foreach (var villager in villagers)
            {
                if (villager == null || !villager.IsAvailable)
                {
                    return false;
                }
            }
            return true;
        }

        private void Abort(RestorationRequest request, CommunityDecline reason)
        {
            BeginReturn();
            AssignmentFailed?.Invoke(request, reason);
        }

        private void BeginReturn()
        {
            ActiveRequest = null;
            ActiveWorksite = null;
            foreach (var villager in villagers)
            {
                if (villager != null)
                {
                    villager.ReturnHome();
                }
            }
            ChangeState(CommunityTeamState.Unavailable);
        }

        private void ChangeState(CommunityTeamState next)
        {
            if (State != next)
            {
                State = next;
                StateChanged?.Invoke(next);
            }
        }
    }
}
