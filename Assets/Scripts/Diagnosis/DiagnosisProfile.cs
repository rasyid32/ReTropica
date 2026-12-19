using System;
using UnityEngine;

namespace ReTropica.Diagnosis
{
    [CreateAssetMenu(menuName = "ReTropica/Diagnosis Profile")]
    public sealed class DiagnosisProfile : ScriptableObject
    {
        [Serializable]
        internal struct Entry
        {
            [SerializeField] private DamageSeverity severity;
            [SerializeField] private string statusLabel;
            [SerializeField, TextArea(2, 4)] private string assessment;
            [SerializeField, TextArea(2, 4)] private string impact;
            [SerializeField, TextArea(2, 4)] private string recommendation;

            internal DamageSeverity Severity => severity;
            internal string StatusLabel => statusLabel;
            internal string Assessment => assessment;
            internal string Impact => impact;
            internal string Recommendation => recommendation;
            internal bool IsComplete => !string.IsNullOrWhiteSpace(assessment) &&
                !string.IsNullOrWhiteSpace(impact) && !string.IsNullOrWhiteSpace(recommendation);
        }

        [SerializeField] private string environmentCategory;
        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        public string EnvironmentCategory => environmentCategory;
        public bool Supports(DamageSeverity severity) => !string.IsNullOrWhiteSpace(environmentCategory) &&
            TryGetEntry(severity, out _);

        internal bool TryGetEntry(DamageSeverity severity, out Entry entry)
        {
            entry = default;
            var found = false;
            foreach (var candidate in entries)
            {
                if (candidate.Severity != severity)
                {
                    continue;
                }

                if (found || !candidate.IsComplete)
                {
                    return false;
                }

                entry = candidate;
                found = true;
            }

            return found;
        }
    }
}
