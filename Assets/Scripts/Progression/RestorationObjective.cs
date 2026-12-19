using System;
using System.Collections.Generic;
using ReTropica.Diagnosis;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.Transformation;
using UnityEngine;

namespace ReTropica.Progression
{
    [Serializable]
    public sealed class RestorationObjective
    {
        [SerializeField] private ScanTarget target;
        [SerializeField] private EnvironmentalTransformation transformation;
        [SerializeField] private bool required = true;
        [SerializeField] private string[] prerequisites = Array.Empty<string>();
        [SerializeField] private string searchHint;
        [SerializeField] private string scannedHint;
        [SerializeField] private string obstructedHint;
        [SerializeField] private string lockedHint;

        public ScanTarget Target => target;
        public string Id => target.Identifier;
        public bool Required => required;
        internal IReadOnlyList<string> Prerequisites => prerequisites;
        internal string SearchHint => searchHint;
        internal string ScannedHint => scannedHint;
        internal string ObstructedHint => obstructedHint;
        internal string LockedHint => lockedHint;

        internal bool HasCommittedResult(RestorationCoordinator coordinator)
        {
            if (target == null || !coordinator.TryGetCompletion(Id, out var completion) || completion.Request.Target != target)
                return false;

            return coordinator.RepeatableRestoration || target.isActiveAndEnabled && transformation != null &&
                transformation.Target == target && transformation.State == EnvironmentalVisualState.Restored &&
                target.TryGetComponent<EnvironmentalCondition>(out var condition) && condition.isActiveAndEnabled &&
                condition.CurrentSeverity == DamageSeverity.Healthy;
        }
    }
}
