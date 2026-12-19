using ReTropica.Scanning;
using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Diagnosis
{
    [DisallowMultipleComponent]
    public sealed class DiagnosisFeedback : MonoBehaviour
    {
        private static readonly Color HealthyColor = new Color32(56, 117, 91, 255);
        private static readonly Color LightColor = new Color32(133, 91, 19, 255);
        private static readonly Color MediumColor = new Color32(156, 73, 35, 255);
        private static readonly Color SevereColor = new Color32(151, 57, 56, 255);
        private static readonly Color NeutralColor = new Color32(72, 89, 83, 255);

        [SerializeField] private DiagnosisController diagnosis;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Image accent;
        [SerializeField] private Text status;
        [SerializeField] private Text title;
        [SerializeField] private Text assessment;
        [SerializeField] private Text recommendation;
        [SerializeField] private Text estimate;
        [SerializeField, Min(0.1f)] private float visibleSeconds = 8f;

        private float hideAt;

        private void OnEnable()
        {
            panel.gameObject.SetActive(false);
            diagnosis.Completed += Show;
        }

        private void OnDisable()
        {
            diagnosis.Completed -= Show;
            panel.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (panel.gameObject.activeSelf && Time.unscaledTime >= hideAt)
            {
                panel.gameObject.SetActive(false);
            }
        }

        private void Show(ScanResult scan, EnvironmentalDiagnosis? result)
        {
            if (scan.Status != ScanStatus.Scanned)
            {
                panel.gameObject.SetActive(false);
                return;
            }

            if (result is { } reading)
            {
                var (label, color) = reading.Severity switch
                {
                    DamageSeverity.Light => ("◆   Kerusakan ringan", LightColor),
                    DamageSeverity.Medium => ("◆◆   Kerusakan sedang", MediumColor),
                    DamageSeverity.Severe => ("◆◆◆   Kerusakan parah", SevereColor),
                    _ => ("●   Lingkungan sehat", HealthyColor)
                };
                SetStatus(label, color);
                title.text = reading.TargetName;
                assessment.text = reading.ProblemDescription;
                recommendation.text = reading.Recommendation;
                estimate.text = reading.IsRestorationEligible
                    ? $"Estimasi kerja warga  ·  {reading.EstimatedWorkSeconds} detik" : string.Empty;
                panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, reading.IsRestorationEligible ? 286f : 215f);
            }
            else
            {
                SetStatus("○   Data belum tersedia", NeutralColor);
                title.text = scan.Target != null ? scan.Target.DisplayName : "Sasaran tidak tersedia";
                assessment.text = "Sinyal diterima. Kondisi lingkungan belum dapat dinilai.";
                recommendation.text = string.Empty;
                estimate.text = string.Empty;
                panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 166f);
            }

            hideAt = Time.unscaledTime + visibleSeconds;
            panel.gameObject.SetActive(true);
        }

        private void SetStatus(string label, Color color)
        {
            status.text = label;
            status.color = color;
            accent.color = color;
        }
    }
}
