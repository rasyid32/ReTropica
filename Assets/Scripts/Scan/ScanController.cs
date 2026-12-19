using System;
using UnityEngine;

namespace ReTropica.Scanning
{
    [DefaultExecutionOrder(40)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScanInput))]
    public sealed class ScanController : MonoBehaviour
    {
        internal const float DistanceTolerance = 0.0001f;

        [SerializeField] private Transform scannerAnchor;
        [SerializeField, Min(0.1f)] private float radius = 6f;
        [SerializeField, Min(0.1f)] private float focusDistance = 8f;
        [SerializeField, Range(1f, 90f)] private float focusHalfAngle = 62f;
        [SerializeField, Min(0f)] private float switchMargin = 0.045f;
        [SerializeField] private LayerMask obstructionMask;

        private readonly ScanObstruction obstruction = new();
        private ScanInput input;

        public ScanTarget Focus { get; private set; }
        public float Radius => radius;
        public Vector3 Origin => scannerAnchor.position;
        public LayerMask ObstructionMask => obstructionMask;
        public event Action<ScanResult> Completed;

        private void Awake()
        {
            input = GetComponent<ScanInput>();
            if (scannerAnchor == null)
            {
                Debug.LogError("Assign the player Scanner Anchor to ScanController.", this);
                enabled = false;
            }
        }

        private void OnDisable() => Focus = null;

        private void LateUpdate()
        {
            var forward = Vector3.ProjectOnPlane(scannerAnchor.forward, Vector3.up).normalized;
            Focus = ScanTargetSelector.Select(Origin, forward, Mathf.Max(radius, focusDistance),
                Mathf.Cos(focusHalfAngle * Mathf.Deg2Rad), switchMargin, Focus);

            var presses = input.ConsumePresses();
            for (var index = 0; index < presses; index++)
            {
                Completed?.Invoke(EvaluateTarget(Focus));
            }
        }

        /// <summary>Checks a specific target from the current scanner origin without selecting focus or publishing a scan.</summary>
        public ScanResult EvaluateTarget(ScanTarget target)
        {
            if (scannerAnchor == null || target == null || !target.isActiveAndEnabled || target.Anchor == null)
            {
                return new ScanResult(ScanStatus.NoTarget, null, 0f);
            }

            var origin = Origin;
            var destination = target.Anchor.position;
            var distance = Vector3.Distance(origin, destination);
            if (distance > radius + DistanceTolerance)
            {
                return new ScanResult(ScanStatus.OutOfRange, target, distance);
            }

            if (obstruction.TryGetBlocker(origin, destination, obstructionMask, transform, target, out var blocker))
            {
                return new ScanResult(ScanStatus.Blocked, target, distance, blocker);
            }

            return new ScanResult(ScanStatus.Scanned, target, distance);
        }
    }
}
