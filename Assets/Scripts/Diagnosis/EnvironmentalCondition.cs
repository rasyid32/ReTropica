using ReTropica.Scanning;
using UnityEngine;

namespace ReTropica.Diagnosis
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScanTarget))]
    public sealed class EnvironmentalCondition : MonoBehaviour
    {
        [SerializeField] private DamageSeverity initialSeverity;
        [SerializeField] private DiagnosisProfile profile;

        public DamageSeverity CurrentSeverity { get; private set; }
        public bool IsDisaster { get; private set; }
        public DiagnosisProfile Profile => profile;

        private void Awake() => CurrentSeverity = initialSeverity;

        public void SetSeverity(DamageSeverity severity)
        {
            CurrentSeverity = severity;
            if (severity != DamageSeverity.Severe) IsDisaster = false;
        }

        public void MarkDisaster() => IsDisaster = CurrentSeverity == DamageSeverity.Severe;
    }
}
