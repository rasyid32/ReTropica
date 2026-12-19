using UnityEngine;

namespace ReTropica.Scanning
{
    public enum ScanStatus
    {
        NoTarget,
        Scanned,
        Blocked,
        OutOfRange
    }

    public readonly struct ScanResult
    {
        public ScanResult(ScanStatus status, ScanTarget target, float distance, Collider blocker = null)
        {
            Status = status;
            Target = target;
            Distance = distance;
            Blocker = blocker;
        }

        public ScanStatus Status { get; }
        public ScanTarget Target { get; }
        public float Distance { get; }
        public Collider Blocker { get; }
    }
}
