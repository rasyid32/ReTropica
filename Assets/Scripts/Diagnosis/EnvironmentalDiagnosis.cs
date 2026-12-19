using ReTropica.Scanning;
using Unity.Profiling;

namespace ReTropica.Diagnosis
{
    public enum EnvironmentalState
    {
        Healthy,
        Damaged
    }

    /// <summary>Value snapshot of the authored condition at the time of a successful scan.</summary>
    public readonly struct EnvironmentalDiagnosis
    {
        private static readonly ProfilerMarker EvaluationMarker = new("ReTropica.Diagnosis.Evaluate");

        private EnvironmentalDiagnosis(ScanTarget target, string category, DamageSeverity severity,
            DiagnosisProfile.Entry entry, int estimatedWorkSeconds, bool disaster)
        {
            TargetId = target.Identifier;
            TargetName = target.DisplayName;
            EnvironmentCategory = category;
            Severity = severity;
            IsDisaster = disaster;
            StatusLabel = disaster ? "Bencana lokal" : entry.StatusLabel;
            ProblemDescription = entry.Assessment;
            Impact = entry.Impact;
            Recommendation = entry.Recommendation;
            EstimatedWorkSeconds = estimatedWorkSeconds;
        }

        public string TargetId { get; }
        public string TargetName { get; }
        public string EnvironmentCategory { get; }
        public EnvironmentalState Condition => Severity == DamageSeverity.Healthy
            ? EnvironmentalState.Healthy : EnvironmentalState.Damaged;
        public DamageSeverity Severity { get; }
        public bool IsDisaster { get; }
        public string StatusLabel { get; }
        public string ProblemDescription { get; }
        public string Impact { get; }
        public string Recommendation { get; }
        public int EstimatedWorkSeconds { get; }
        public bool IsRestorationEligible => EstimatedWorkSeconds > 0;

        public static EnvironmentalDiagnosis? Evaluate(ScanResult scan)
        {
            using var scope = EvaluationMarker.Auto();
            var target = scan.Target;
            if (scan.Status != ScanStatus.Scanned || target == null || !target.isActiveAndEnabled ||
                string.IsNullOrWhiteSpace(target.Identifier) || string.IsNullOrWhiteSpace(target.DisplayName) ||
                !target.TryGetComponent<EnvironmentalCondition>(out var condition) || !condition.isActiveAndEnabled)
            {
                return null;
            }

            var profile = condition.Profile;
            var severity = condition.CurrentSeverity;
            var duration = RestorationDuration.SecondsFor(severity);
            if (profile == null || string.IsNullOrWhiteSpace(profile.EnvironmentCategory) ||
                !duration.HasValue || !profile.TryGetEntry(severity, out var entry))
            {
                return null;
            }

            return new EnvironmentalDiagnosis(target, profile.EnvironmentCategory, severity, entry, duration.Value, condition.IsDisaster);
        }
    }
}
