using ReTropica.Community;
using ReTropica.ScanUI;

namespace ReTropica.Restoration
{
    public enum RestorationJobState
    {
        Requested,
        Traveling,
        Gathering,
        Working,
        Completed,
        Returning,
        Failed
    }

    public sealed class RestorationJob
    {
        internal RestorationJob(RestorationRequest request, RestorationWorksite worksite, double requestedAt)
        {
            Request = request;
            Worksite = worksite;
            RequestedAt = requestedAt;
        }

        public RestorationRequest Request { get; }
        public RestorationWorksite Worksite { get; }
        public double RequestedAt { get; }
        public RestorationJobState State { get; internal set; }
        public RestorationTimer Timer { get; internal set; }
        public double? CompletedAt { get; internal set; }
        public double? ReturnedAt { get; internal set; }
        public string FailureReason { get; internal set; }
    }

    /// <summary>Immutable payload prepared at the end of work and published after completion commits.</summary>
    public readonly struct RestorationCompletion
    {
        internal RestorationCompletion(RestorationJob job, double completedAt)
        {
            Request = job.Request;
            Worksite = job.Worksite.NavigationSite;
            RequestedAt = job.RequestedAt;
            StartedAt = job.Timer.StartedAt;
            CompletedAt = completedAt;
            WorkSeconds = job.Timer.DurationSeconds;
        }

        public RestorationRequest Request { get; }
        public CommunityWorksite Worksite { get; }
        public string TargetId => Request.TargetId;
        public double RequestedAt { get; }
        public double StartedAt { get; }
        public double CompletedAt { get; }
        public int WorkSeconds { get; }
    }

    public interface IRestorationCompletionEffect
    {
        /// <summary>Validate and apply the site's final state. A rejection must leave the site retryable.</summary>
        bool TryApply(RestorationCompletion completion);
    }
}
