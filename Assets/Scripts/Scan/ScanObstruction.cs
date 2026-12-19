using System;
using UnityEngine;

namespace ReTropica.Scanning
{
    internal sealed class ScanObstruction
    {
        private const float OriginContactRadius = 0.02f;
        private RaycastHit[] hits = new RaycastHit[16];
        private Collider[] contacts = new Collider[8];

        internal bool TryGetBlocker(
            Vector3 from, Vector3 to, int mask, Transform player, ScanTarget target, out Collider blocker)
        {
            // A ray starting inside a collider can miss that collider.
            int count;
            while ((count = Physics.OverlapSphereNonAlloc(
                        from, OriginContactRadius, contacts, mask, QueryTriggerInteraction.Ignore)) == contacts.Length)
            {
                Array.Resize(ref contacts, contacts.Length * 2);
            }

            for (var index = 0; index < count; index++)
            {
                if (IsBlocker(contacts[index], player, target))
                {
                    blocker = contacts[index];
                    return true;
                }
            }

            var segment = to - from;
            if (TryGetNearestHit(from, segment.normalized, segment.magnitude, mask, player, target, out var hit))
            {
                blocker = hit.collider;
                return true;
            }

            blocker = null;
            return false;
        }

        internal bool TryGetNearestHit(
            Vector3 from, Vector3 direction, float distance, int mask,
            Transform player, ScanTarget target, out RaycastHit hit)
        {
            hit = default;
            if (distance <= 0f || mask == 0)
            {
                return false;
            }

            int count;
            while ((count = Physics.RaycastNonAlloc(
                        from, direction, hits, distance, mask, QueryTriggerInteraction.Ignore)) == hits.Length)
            {
                // A full buffer can omit the nearest qualifying hit.
                Array.Resize(ref hits, hits.Length * 2);
            }

            var nearest = float.PositiveInfinity;
            for (var index = 0; index < count; index++)
            {
                var candidate = hits[index];
                if (candidate.distance < nearest && IsBlocker(candidate.collider, player, target))
                {
                    nearest = candidate.distance;
                    hit = candidate;
                }
            }

            return hit.collider != null;
        }

        private static bool IsBlocker(Collider collider, Transform player, ScanTarget target)
        {
            var owner = collider.transform;
            return !owner.IsChildOf(player) && (target == null || !target.Owns(owner));
        }
    }
}
