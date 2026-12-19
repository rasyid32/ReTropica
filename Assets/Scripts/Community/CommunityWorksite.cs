using ReTropica.Scanning;
using UnityEngine;

namespace ReTropica.Community
{
    [DisallowMultipleComponent]
    public sealed class CommunityWorksite : MonoBehaviour
    {
        [SerializeField] private ScanTarget target;
        [SerializeField] private Transform approach;
        [SerializeField] private Transform alternateApproach;
        [SerializeField] private Transform[] workerPositions = System.Array.Empty<Transform>();
        [SerializeField, Min(0.16f)] private float arrivalTolerance = 0.35f;
        [SerializeField] private bool available = true;

        public ScanTarget Target => target;
        public string TargetId => target != null ? target.Identifier : string.Empty;
        public Transform Approach => approach;
        public Transform AlternateApproach => alternateApproach;
        public float ArrivalTolerance => arrivalTolerance;
        public bool IsAvailable => isActiveAndEnabled && available && target != null && target.isActiveAndEnabled;
        public Transform WorkerPosition(int index) => workerPositions[index];

        public void SetAvailable(bool value) => available = value;

        internal bool HasSeparatePositions(int count)
        {
            if (workerPositions.Length != count)
            {
                return false;
            }
            for (var index = 0; index < count; index++)
            {
                var spot = workerPositions[index];
                if (spot == null || !spot.gameObject.activeInHierarchy)
                {
                    return false;
                }
                for (var previous = 0; previous < index; previous++)
                {
                    if (Vector3.Distance(workerPositions[previous].position, spot.position) < 0.85f)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.53f, 0.80f, 0.71f);
            foreach (var spot in workerPositions)
            {
                if (spot != null)
                {
                    Gizmos.DrawWireSphere(spot.position, arrivalTolerance);
                    Gizmos.DrawRay(spot.position, spot.forward * 0.65f);
                }
            }
            if (approach != null)
            {
                Gizmos.DrawWireSphere(approach.position, 0.35f);
            }
            if (alternateApproach != null)
            {
                Gizmos.DrawWireCube(alternateApproach.position, Vector3.one * 0.48f);
            }
        }
    }
}
