using ReTropica.Diagnosis;
using ReTropica.Scanning;

namespace ReTropica.ScanUI
{
    public enum RestorationAcceptance
    {
        Unavailable,
        Accepted,
        AlreadyAccepted
    }

    public interface IRestorationRequestReceiver
    {
        RestorationAcceptance TryAccept(RestorationRequest request);
    }

    /// <summary>The diagnosis and geometry validated immediately before confirmation.</summary>
    public readonly struct RestorationRequest
    {
        internal RestorationRequest(ScanResult validatedScan, EnvironmentalDiagnosis validatedDiagnosis)
        {
            ValidatedScan = validatedScan;
            Diagnosis = validatedDiagnosis;
        }

        public ScanTarget Target => ValidatedScan.Target;
        public string TargetId => Diagnosis.TargetId;
        public EnvironmentalState Condition => Diagnosis.Condition;
        public DamageSeverity Severity => Diagnosis.Severity;
        public int EstimatedWorkSeconds => Diagnosis.EstimatedWorkSeconds;
        public ScanResult ValidatedScan { get; }
        public EnvironmentalDiagnosis Diagnosis { get; }
    }
}
