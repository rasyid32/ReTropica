using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;

namespace ReTropica.Community
{
    internal enum NavigationProgress
    {
        Moving,
        Arrived,
        Failed
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class VillagerNavigation : MonoBehaviour
    {
        private static readonly ProfilerMarker PlanMarker = new("ReTropica.Community.PlanPath");
        private static readonly ProfilerMarker TrackMarker = new("ReTropica.Community.TrackNavigation");
        private const float MinimumProgress = 0.08f;

        [SerializeField, Min(0.1f)] private float speed = 2.35f;
        [SerializeField, Min(0.1f)] private float sampleRadius = 0.55f;
        [SerializeField, Min(0.5f)] private float progressTimeout = 2.8f;
        [SerializeField, Min(0.5f)] private float travelGrace = 6f;

        private NavMeshPath path;
        private NavMeshAgent agent;
        private Vector3 destination;
        private float tolerance;
        private float elapsed;
        private float deadline;
        private float progressAge;
        private float closest;
        private Vector3 lastProgressPosition;
        private bool moving;
        private bool replanned;

        public NavMeshAgent Agent => agent;
        public bool IsUsable => isActiveAndEnabled && agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;
        public Vector3 Velocity => IsUsable ? agent.velocity : Vector3.zero;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            path = new NavMeshPath();
            agent.speed = speed;
            agent.updateRotation = false;
            agent.autoBraking = true;
            agent.autoRepath = false;
        }

        internal bool TryPlan(Vector3 approach, Vector3 work, out Vector3 pathApproach, out Vector3 pathWork)
        {
            using var scope = PlanMarker.Auto();
            pathApproach = pathWork = default;
            if (!IsUsable || !TrySample(approach, out pathApproach) || !TrySample(work, out pathWork))
            {
                return false;
            }

            return CalculateCurrentPath(pathApproach) &&
                NavMesh.CalculatePath(pathApproach, pathWork, Filter(), path) && path.status == NavMeshPathStatus.PathComplete;
        }

        internal bool MoveTo(Vector3 point, float arrivalTolerance)
        {
            if (!IsUsable || !TrySample(point, out destination))
            {
                Stop();
                return false;
            }

            tolerance = Mathf.Max(arrivalTolerance, agent.stoppingDistance + 0.03f);
            replanned = false;
            return FollowPath();
        }

        internal NavigationProgress Tick(float deltaTime)
        {
            using var scope = TrackMarker.Auto();
            if (!IsUsable)
            {
                return NavigationProgress.Failed;
            }
            if (!moving)
            {
                return NavigationProgress.Arrived;
            }

            elapsed += deltaTime;
            if (elapsed >= deadline)
            {
                return RetryPath();
            }
            if (agent.pathPending)
            {
                return NavigationProgress.Moving;
            }

            var position = transform.position;
            var distance = Vector3.Distance(position, destination);
            var remaining = agent.remainingDistance;
            var knowsRemaining = float.IsFinite(remaining);
            if (distance <= tolerance && (!agent.hasPath || !knowsRemaining || remaining <= tolerance) &&
                (agent.velocity.sqrMagnitude <= 0.09f || distance <= agent.stoppingDistance + 0.04f))
            {
                Stop();
                return NavigationProgress.Arrived;
            }
            if (!agent.hasPath || agent.pathStatus != NavMeshPathStatus.PathComplete || agent.isPathStale)
            {
                return RetryPath();
            }

            // On longer complete paths Unity can move the agent before it knows the remaining distance.
            var advanced = knowsRemaining
                ? remaining + MinimumProgress < closest
                : (position - lastProgressPosition).sqrMagnitude >= MinimumProgress * MinimumProgress;
            if (advanced)
            {
                if (knowsRemaining) closest = remaining;
                lastProgressPosition = position;
                progressAge = 0f;
            }
            else
            {
                progressAge += deltaTime;
            }

            return progressAge >= progressTimeout ? RetryPath() : NavigationProgress.Moving;
        }

        internal void Stop()
        {
            moving = false;
            if (IsUsable)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
        }

        private bool FollowPath()
        {
            using var scope = PlanMarker.Auto();
            moving = false;
            if (Vector3.Distance(transform.position, destination) <= agent.stoppingDistance)
            {
                Stop();
                return true;
            }
            if (!CalculateCurrentPath(destination) || !agent.SetPath(path))
            {
                Stop();
                return false;
            }

            var corners = path.corners;
            var length = 0f;
            for (var index = 1; index < corners.Length; index++)
            {
                length += Vector3.Distance(corners[index - 1], corners[index]);
            }

            agent.isStopped = false;
            elapsed = progressAge = 0f;
            closest = float.PositiveInfinity;
            lastProgressPosition = transform.position;
            deadline = length / Mathf.Max(0.1f, agent.speed * 0.55f) + travelGrace;
            moving = true;
            return true;
        }

        private NavigationProgress RetryPath()
        {
            if (!replanned)
            {
                replanned = true;
                if (FollowPath())
                {
                    return NavigationProgress.Moving;
                }
            }

            Stop();
            return NavigationProgress.Failed;
        }

        private bool CalculateCurrentPath(Vector3 point) =>
            agent.CalculatePath(point, path) && path.status == NavMeshPathStatus.PathComplete;

        private bool TrySample(Vector3 point, out Vector3 projected)
        {
            var found = NavMesh.SamplePosition(point, out var hit, sampleRadius, Filter());
            projected = found ? hit.position : default;
            return found;
        }

        private NavMeshQueryFilter Filter() => new() { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
    }
}
