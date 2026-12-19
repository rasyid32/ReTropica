using System;
using ReTropica.Diagnosis;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ReTropica.ScanUI
{
    [DisallowMultipleComponent]
    public sealed class ScanResultView : MonoBehaviour
    {
        private static readonly ProfilerMarker LayoutMarker = new("ReTropica.ScanUI.Layout");
        private static readonly Color Forest = new Color32(32, 56, 44, 255);
        private static readonly Color NaturalGreen = new Color32(76, 120, 90, 255);
        private static readonly Color Light = new Color32(126, 83, 28, 255);
        private static readonly Color Medium = new Color32(142, 68, 41, 255);
        private static readonly Color Severe = new Color32(146, 57, 57, 255);
        private static readonly Color EmptyLevel = new Color32(214, 203, 186, 255);
        private const float HeaderHeight = 76f;
        private const float FooterHeight = 98f;
        private const float Padding = 26f;
        private const float FadeSeconds = 0.14f;

        [SerializeField] private RectTransform panel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Text glyph;
        [SerializeField] private Text status;
        [SerializeField] private Image[] levels;
        [SerializeField] private Text title;
        [SerializeField] private Text category;
        [SerializeField] private Text assessment;
        [SerializeField] private GameObject impactSection;
        [SerializeField] private Text impact;
        [SerializeField] private GameObject recommendationSection;
        [SerializeField] private Text recommendation;
        [SerializeField] private GameObject footer;
        [SerializeField] private Text durationLabel;
        [SerializeField] private Text duration;
        [SerializeField] private Text repairLabel;
        [SerializeField] private Button repair;
        [SerializeField] private Button close;

        private RepairAvailability shownAvailability;
        private string shownContext;
        private bool layoutPending;
        private float openedAt;

        public event Action RepairPressed;
        public event Action ClosePressed;

        public bool IsOpen => panel.gameObject.activeSelf;
        public RectTransform Panel => panel;
        public Button RepairButton => repair;
        public Button CloseButton => close;

        private void OnEnable()
        {
            repair.onClick.AddListener(RaiseRepair);
            close.onClick.AddListener(RaiseClose);
        }

        private void OnDisable()
        {
            if (repair != null)
            {
                repair.onClick.RemoveListener(RaiseRepair);
            }
            if (close != null)
            {
                close.onClick.RemoveListener(RaiseClose);
            }
        }

        private void OnRectTransformDimensionsChange() => layoutPending = true;

        private void LateUpdate()
        {
            if (!IsOpen)
            {
                return;
            }

            if (layoutPending)
            {
                RefreshLayout();
            }
            if (group.alpha < 1f)
            {
                group.alpha = Mathf.Clamp01((Time.unscaledTime - openedAt) / FadeSeconds);
            }
        }

        public void ShowDiagnosis(EnvironmentalDiagnosis diagnosis)
        {
            var (symbol, label, color, level) = diagnosis.Severity switch
            {
                DamageSeverity.Light => ("!", "Kerusakan ringan", Light, 1),
                DamageSeverity.Medium => ("!", "Kerusakan sedang", Medium, 2),
                DamageSeverity.Severe => ("!", "Kerusakan parah", Severe, 3),
                _ => ("✓", "Lingkungan sehat", NaturalGreen, 0)
            };
            PaintStatus(symbol, string.IsNullOrWhiteSpace(diagnosis.StatusLabel) ? label : diagnosis.StatusLabel, color, level);
            title.text = diagnosis.TargetName;
            category.text = diagnosis.EnvironmentCategory;
            category.gameObject.SetActive(true);
            assessment.text = diagnosis.ProblemDescription;
            impact.text = diagnosis.Impact;
            impactSection.SetActive(true);
            recommendation.text = diagnosis.Recommendation;
            recommendationSection.SetActive(true);
            footer.SetActive(diagnosis.IsRestorationEligible);
            duration.text = diagnosis.IsRestorationEligible ? $"{diagnosis.EstimatedWorkSeconds} detik" : string.Empty;
            shownAvailability = RepairAvailability.Closed;
            shownContext = null;
            repair.interactable = false;
            Open();
            ClearPanelFocus();
        }

        public void ShowNotice(string heading, string detail, bool accepted)
        {
            PaintStatus(accepted ? "✓" : "!", accepted ? "Gotong royong" : "Pemindai", accepted ? NaturalGreen : Forest, 0);
            title.text = heading;
            category.gameObject.SetActive(false);
            assessment.text = detail;
            impactSection.SetActive(false);
            recommendationSection.SetActive(false);
            footer.SetActive(false);
            Open();
            ClearPanelFocus();
        }

        public void SetAvailability(RepairAvailability value, string context = null)
        {
            if (value == shownAvailability && shownContext == context)
            {
                return;
            }

            bool changed = value != shownAvailability;
            shownAvailability = value;
            shownContext = context;
            var usable = value == RepairAvailability.Ready;
            repair.interactable = usable;
            repairLabel.text = usable ? "Mulai restorasi   [Enter]" : "Mulai restorasi";
            durationLabel.text = value switch
            {
                RepairAvailability.Ready => string.IsNullOrEmpty(context) ? "Estimasi kerja warga" : context,
                RepairAvailability.OutOfRange => "Dekati sasaran untuk memanggil warga.",
                RepairAvailability.Blocked => "Cari garis pandang yang bebas.",
                RepairAvailability.TargetUnavailable => "Sasaran berubah. Pindai ulang.",
                RepairAvailability.DiagnosisChanged => "Kondisi berubah. Pindai ulang.",
                _ => "Konfirmasi belum tersedia."
            };
            if (!changed) return;
            if (usable && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(repair.gameObject);
            }
            else
            {
                ClearPanelFocus();
            }
        }

        public void Hide()
        {
            if (panel != null)
            {
                ClearPanelFocus();
                panel.gameObject.SetActive(false);
            }
        }

        private void Open()
        {
            panel.gameObject.SetActive(true);
            group.alpha = 0f;
            openedAt = Time.unscaledTime;
            scroll.StopMovement();
            content.anchoredPosition = Vector2.zero;
            layoutPending = true;
        }

        private void PaintStatus(string symbol, string label, Color color, int level)
        {
            glyph.text = symbol;
            glyph.color = color;
            status.text = label;
            status.color = level > 0 ? color : Forest;
            for (var index = 0; index < levels.Length; index++)
            {
                levels[index].gameObject.SetActive(level > 0);
                levels[index].color = index < level ? color : EmptyLevel;
            }
        }

        private void RefreshLayout()
        {
            using var scope = LayoutMarker.Auto();
            layoutPending = false;
            var host = (RectTransform)panel.parent;
            var width = Mathf.Min(host.rect.width - Padding * 2f, Mathf.Clamp(host.rect.width * 0.32f, 500f, 664f));
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            var naturalHeight = LayoutUtility.GetPreferredHeight(content);
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, naturalHeight);
            var baseHeight = HeaderHeight + (footer.activeSelf ? FooterHeight : Padding);
            var room = Mathf.Max(100f, host.rect.height * 0.61f - baseHeight);
            var bodyHeight = Mathf.Min(naturalHeight, room);
            viewport.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, baseHeight + bodyHeight);
            scroll.vertical = naturalHeight > room + 0.1f;
        }

        private void ClearPanelFocus()
        {
            var events = EventSystem.current;
            var selected = events != null ? events.currentSelectedGameObject : null;
            if (selected != null && selected.transform.IsChildOf(panel))
            {
                events.SetSelectedGameObject(null);
            }
        }

        private void RaiseRepair() => RepairPressed?.Invoke();
        private void RaiseClose() => ClosePressed?.Invoke();
    }
}
