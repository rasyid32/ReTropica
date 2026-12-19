using UnityEngine;

namespace ReTropica.Community
{
    public enum VillagerState
    {
        Idle,
        DailyActivity,
        Assigned,
        Traveling,
        Gathering,
        ReadyToRestore,
        Returning,
        NavigationFailed
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(VillagerNavigation))]
    public sealed class VillagerController : MonoBehaviour
    {
        [SerializeField] private Transform visualPivot;
        [SerializeField] private Transform toolAnchor;
        [SerializeField] private Transform home;
        [SerializeField] private Transform dailyActivity;
        [SerializeField, Min(0.1f)] private float routinePause = 4.5f;
        [SerializeField, Min(1f)] private float turnDegreesPerSecond = 290f;
        [SerializeField, Min(0.1f)] private float returnRetryInterval = 1.5f;
        [SerializeField] private bool allowVillageReturnFallback;

        private VillagerNavigation navigation;
        private Vector3 approach;
        private Vector3 workPosition;
        private Quaternion workFacing;
        private float workTolerance;
        private float nextActionAt;
        private bool approachingDailySpot;
        private bool atDailySpot;
        private bool returningFromAssignment;
        private bool retryHome;
        private bool preferReturnFallback;
        private bool returningToFallback;
        private const float RoutineTolerance = 0.30f;
        private const float ApproachTolerance = 0.62f;

        public VillagerState State { get; private set; }
        public VillagerNavigation Navigation => navigation;
        public Transform ToolAnchor => toolAnchor;
        public Transform VisualPivot => visualPivot;
        public bool IsAvailable => isActiveAndEnabled && navigation != null && navigation.IsUsable &&
            (State is VillagerState.Idle or VillagerState.DailyActivity ||
             State == VillagerState.Returning && !returningFromAssignment);

        private void Awake()
        {
            navigation = GetComponent<VillagerNavigation>();
            nextActionAt = Time.time + routinePause;
        }

        internal void Assign(Vector3 destinationApproach, Vector3 destinationWork, Quaternion facing, float arrivalTolerance)
        {
            navigation.Stop();
            approach = destinationApproach;
            workPosition = destinationWork;
            workFacing = facing;
            workTolerance = arrivalTolerance;
            retryHome = false;
            preferReturnFallback = false;
            State = VillagerState.Assigned;
        }

        internal void Depart()
        {
            if (!navigation.MoveTo(approach, ApproachTolerance))
            {
                Fail(false);
                return;
            }
            State = VillagerState.Traveling;
        }

        internal void ReturnHome() => StartReturn(true);

        private void StartReturn(bool fromAssignment)
        {
            approachingDailySpot = false;
            atDailySpot = false;
            returningFromAssignment = fromAssignment;
            if (!isActiveAndEnabled || navigation == null || !SelectReturnRoute(fromAssignment))
            {
                Fail(true);
                return;
            }
            State = VillagerState.Returning;
        }

        private bool SelectReturnRoute(bool fromAssignment)
        {
            if (!fromAssignment || !allowVillageReturnFallback)
            {
                return TryReturnTo(home, false);
            }

            return preferReturnFallback
                ? TryReturnTo(dailyActivity, true) || TryReturnTo(home, false)
                : TryReturnTo(home, false) || TryReturnTo(dailyActivity, true);
        }

        private bool TryReturnTo(Transform marker, bool fallback)
        {
            if (marker == null || !marker.gameObject.activeInHierarchy ||
                !navigation.MoveTo(marker.position, RoutineTolerance))
            {
                return false;
            }
            returningToFallback = fallback;
            return true;
        }

        private void Update()
        {
            var now = Time.time;
            var deltaTime = Time.deltaTime;
            switch (State)
            {
                case VillagerState.Idle:
                case VillagerState.DailyActivity:
                    UpdateRoutine(deltaTime, now);
                    break;
                case VillagerState.Traveling:
                    UpdateTravel(deltaTime);
                    break;
                case VillagerState.Gathering:
                    UpdateGathering(deltaTime);
                    break;
                case VillagerState.Returning:
                    UpdateReturn(deltaTime, now);
                    break;
                case VillagerState.NavigationFailed when retryHome && now >= nextActionAt:
                    ReturnHome();
                    break;
            }
        }

        private void UpdateRoutine(float deltaTime, float now)
        {
            if (!navigation.IsUsable)
            {
                Fail(true);
                return;
            }
            if (approachingDailySpot)
            {
                var status = navigation.Tick(deltaTime);
                FaceVelocity(deltaTime);
                if (status == NavigationProgress.Failed)
                {
                    Fail(true);
                }
                else if (status == NavigationProgress.Arrived)
                {
                    approachingDailySpot = false;
                    atDailySpot = true;
                    nextActionAt = now + routinePause;
                }
                return;
            }
            if (now < nextActionAt || dailyActivity == null)
            {
                return;
            }

            if (atDailySpot)
            {
                StartReturn(false);
            }
            else if (navigation.MoveTo(dailyActivity.position, RoutineTolerance))
            {
                approachingDailySpot = true;
                State = VillagerState.DailyActivity;
            }
            else
            {
                nextActionAt = now + routinePause;
            }
        }

        private void UpdateTravel(float deltaTime)
        {
            var status = navigation.Tick(deltaTime);
            FaceVelocity(deltaTime);
            if (status == NavigationProgress.Failed ||
                (status == NavigationProgress.Arrived && !navigation.MoveTo(workPosition, workTolerance)))
            {
                Fail(false);
            }
            else if (status == NavigationProgress.Arrived)
            {
                State = VillagerState.Gathering;
            }
        }

        private void UpdateGathering(float deltaTime)
        {
            var status = navigation.Tick(deltaTime);
            if (status == NavigationProgress.Failed)
            {
                Fail(false);
                return;
            }
            if (status == NavigationProgress.Moving)
            {
                FaceVelocity(deltaTime);
                return;
            }

            TurnToward(workFacing, deltaTime);
            if (Quaternion.Angle(visualPivot.rotation, workFacing) <= 8f)
            {
                State = VillagerState.ReadyToRestore;
            }
        }

        private void UpdateReturn(float deltaTime, float now)
        {
            var status = navigation.Tick(deltaTime);
            FaceVelocity(deltaTime);
            if (status == NavigationProgress.Arrived)
            {
                State = VillagerState.Idle;
                atDailySpot = returningToFallback;
                preferReturnFallback = false;
                nextActionAt = now + routinePause;
            }
            else if (status == NavigationProgress.Failed)
            {
                preferReturnFallback = !returningToFallback;
                Fail(true);
            }
        }

        private void Fail(bool recoverAtHome)
        {
            if (navigation != null)
            {
                navigation.Stop();
            }
            retryHome = recoverAtHome;
            nextActionAt = Time.time + returnRetryInterval;
            State = VillagerState.NavigationFailed;
        }

        private void FaceVelocity(float deltaTime)
        {
            var direction = Vector3.ProjectOnPlane(navigation.Velocity, Vector3.up);
            if (direction.sqrMagnitude > 0.018f)
            {
                TurnToward(Quaternion.LookRotation(direction, Vector3.up), deltaTime);
            }
        }

        private void TurnToward(Quaternion facing, float deltaTime) =>
            visualPivot.rotation = Quaternion.RotateTowards(visualPivot.rotation, facing, turnDegreesPerSecond * deltaTime);
    }
}
