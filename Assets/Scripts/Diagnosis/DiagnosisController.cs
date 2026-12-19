using System;
using ReTropica.Scanning;
using UnityEngine;

namespace ReTropica.Diagnosis
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScanController))]
    public sealed class DiagnosisController : MonoBehaviour
    {
        private ScanController scanner;

        public EnvironmentalDiagnosis? LatestDiagnosis { get; private set; }

        /// <summary>Emits once per attempt. A null diagnosis also invalidates the previous result.</summary>
        public event Action<ScanResult, EnvironmentalDiagnosis?> Completed;

        private void OnEnable()
        {
            scanner = GetComponent<ScanController>();
            scanner.Completed += OnScanCompleted;
        }

        private void OnDisable()
        {
            scanner.Completed -= OnScanCompleted;
            LatestDiagnosis = null;
        }

        private void OnScanCompleted(ScanResult scan)
        {
            LatestDiagnosis = EnvironmentalDiagnosis.Evaluate(scan);
            Completed?.Invoke(scan, LatestDiagnosis);
        }
    }
}
