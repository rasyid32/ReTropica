using System;
using UnityEngine;

namespace ReTropica.Scanning
{
    internal static class ScanTargetSelector
    {
        internal static ScanTarget Select(
            Vector3 origin, Vector3 forward, float focusDistance, float minimumAlignment,
            float switchMargin, ScanTarget current)
        {
            var bestScore = float.PositiveInfinity;
            var currentScore = float.PositiveInfinity;
            ScanTarget best = null;
            var targets = ScanTarget.LiveTargets;
            for (var index = 0; index < targets.Count; index++)
            {
                var target = targets[index];
                if (target == null || !target.isActiveAndEnabled || target.Anchor == null ||
                    string.IsNullOrEmpty(target.Identifier))
                {
                    continue;
                }

                var offset = target.Anchor.position - origin;
                var distance = offset.magnitude;
                if (distance > focusDistance + ScanController.DistanceTolerance)
                {
                    continue;
                }

                offset.y = 0f;
                var alignment = offset.sqrMagnitude > 0.0001f
                    ? Vector3.Dot(forward, offset.normalized)
                    : 1f;
                if (alignment < minimumAlignment)
                {
                    continue;
                }

                var score = (1f - alignment) + 0.12f * distance / focusDistance;
                if (target == current)
                {
                    currentScore = score;
                }

                const float tieTolerance = 0.00001f;
                if (best == null || score < bestScore - tieTolerance ||
                    Mathf.Abs(score - bestScore) <= tieTolerance &&
                    string.CompareOrdinal(target.Identifier, best.Identifier) < 0)
                {
                    bestScore = score;
                    best = target;
                }
            }

            return best != null && currentScore <= bestScore + switchMargin ? current : best;
        }
    }
}
