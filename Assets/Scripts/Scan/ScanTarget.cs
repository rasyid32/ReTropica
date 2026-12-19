using System.Collections.Generic;
using UnityEngine;

namespace ReTropica.Scanning
{
    [DisallowMultipleComponent]
    public sealed class ScanTarget : MonoBehaviour
    {
        private static readonly List<ScanTarget> liveTargets = new();

        [SerializeField] private string identifier;
        [SerializeField] private string displayName;
        [SerializeField] private Transform scanAnchor;
        [SerializeField] private Vector3 indicatorOffset = new(0f, .58f, 0f);
        [Tooltip("Roots whose colliders belong to this target, including siblings outside this marker.")]
        [SerializeField] private Transform[] relatedObjects = System.Array.Empty<Transform>();

        public string Identifier => identifier;
        public string DisplayName => displayName;
        public Transform Anchor => scanAnchor;
        internal Vector3 IndicatorPosition => scanAnchor.position + transform.TransformDirection(indicatorOffset);
        public IReadOnlyList<Transform> RelatedObjects => relatedObjects;

        internal static IReadOnlyList<ScanTarget> LiveTargets => liveTargets;

        private void OnEnable() => liveTargets.Add(this);
        private void OnDisable() => liveTargets.Remove(this);

        internal bool Owns(Transform hit)
        {
            if (hit.IsChildOf(transform))
            {
                return true;
            }

            foreach (var root in relatedObjects)
            {
                if (root != null && hit.IsChildOf(root))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
