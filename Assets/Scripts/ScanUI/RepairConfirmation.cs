using ReTropica.Diagnosis;
using ReTropica.Scanning;
using Unity.Profiling;
using UnityEngine;

namespace ReTropica.ScanUI
{
    public enum RepairAvailability
    {
        Closed,
        Ready,
        TargetUnavailable,
        DiagnosisChanged,
        OutOfRange,
        Blocked,
        ReceiverUnavailable
    }

    [DisallowMultipleComponent]
    public sealed class RepairConfirmation : MonoBehaviour
    {
        private static readonly ProfilerMarker ValidationMarker = new("ReTropica.ScanUI.ValidateRepair");

        [SerializeField] private ScanController scanner;
        [Tooltip("A component implementing IRestorationRequestReceiver.")]
        [SerializeField] private MonoBehaviour receiver;
        [SerializeField] private bool useLatestDiagnosis;

        private ScanTarget target;
        private EnvironmentalDiagnosis? snapshot;
        private bool confirming;

        public void Open(ScanTarget scannedTarget, EnvironmentalDiagnosis diagnosis)
        {
            target = scannedTarget;
            snapshot = diagnosis.IsRestorationEligible ? diagnosis : null;
        }

        public void Clear()
        {
            target = null;
            snapshot = null;
        }

        public RepairAvailability GetAvailability() => Validate(out _);

        public bool TryGetLatestDiagnosis(out EnvironmentalDiagnosis latest)
        {
            latest = default;
            if (!useLatestDiagnosis || Validate(out var request) != RepairAvailability.Ready) return false;
            latest = request.Diagnosis;
            return true;
        }

        public RestorationAcceptance Confirm(out RepairAvailability availability)
        {
            Physics.SyncTransforms();
            availability = Validate(out var request);
            if (availability != RepairAvailability.Ready)
            {
                return RestorationAcceptance.Unavailable;
            }

            confirming = true;
            try
            {
                var receipt = ((IRestorationRequestReceiver)receiver).TryAccept(request);
                if (receipt is RestorationAcceptance.Accepted or RestorationAcceptance.AlreadyAccepted)
                {
                    Clear();
                }
                return receipt;
            }
            finally
            {
                confirming = false;
            }
        }

        private void OnDisable() => Clear();

        private RepairAvailability Validate(out RestorationRequest request)
        {
            using var scope = ValidationMarker.Auto();
            request = default;
            if (confirming || !isActiveAndEnabled || snapshot is not { } displayed)
            {
                return RepairAvailability.Closed;
            }

            if (target == null || !target.isActiveAndEnabled || target.Identifier != displayed.TargetId)
            {
                return RepairAvailability.TargetUnavailable;
            }
            if (scanner == null || !scanner.isActiveAndEnabled || receiver == null ||
                !receiver.isActiveAndEnabled || receiver is not IRestorationRequestReceiver)
            {
                return RepairAvailability.ReceiverUnavailable;
            }

            var scan = scanner.EvaluateTarget(target);
            if (scan.Status != ScanStatus.Scanned)
            {
                return scan.Status switch
                {
                    ScanStatus.OutOfRange => RepairAvailability.OutOfRange,
                    ScanStatus.Blocked => RepairAvailability.Blocked,
                    _ => RepairAvailability.TargetUnavailable
                };
            }

            var refreshed = EnvironmentalDiagnosis.Evaluate(scan);
            if (refreshed is not { } current || !current.IsRestorationEligible || !useLatestDiagnosis && (
                current.Severity != displayed.Severity || current.TargetName != displayed.TargetName ||
                current.EnvironmentCategory != displayed.EnvironmentCategory ||
                current.ProblemDescription != displayed.ProblemDescription || current.Impact != displayed.Impact ||
                current.Recommendation != displayed.Recommendation ||
                current.EstimatedWorkSeconds != displayed.EstimatedWorkSeconds))
            {
                return RepairAvailability.DiagnosisChanged;
            }

            request = new RestorationRequest(scan, current);
            return RepairAvailability.Ready;
        }
    }
}
