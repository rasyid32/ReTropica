using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Scanning
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public sealed class ScanFeedback : MonoBehaviour
    {
        private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

        [SerializeField] private ScanController scanner;
        [SerializeField] private ScanPulse pulse;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private RectTransform marker;
        [SerializeField] private Text focusText;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Image resultAccent;
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultDetail;
        [SerializeField] private bool showResultCard = true;
        [SerializeField] private bool showSuccessfulResult = true;
        [SerializeField, Min(0.1f)] private float resultDuration = 2.80f;
        [SerializeField] private Color successAccent = new Color32(126, 212, 178, 255);
        [SerializeField] private Color cautionAccent = new Color32(229, 173, 111, 255);
        [SerializeField] private Color neutralAccent = new Color32(180, 197, 184, 255);
        [SerializeField] private CanvasGroup fieldPrompt;
        [SerializeField] private Image promptBacking;
        [SerializeField] private Text promptAction;
        [SerializeField] private GameObject promptKey;
        [SerializeField] private ScanReticle reticle;
        [SerializeField] private GameObject fieldReport;

        private ScanTarget displayedFocus;
        private float hideResultAt;
        private float nextSignal;
        private ScanStatus signal;
        private bool quiet;
        private NearbyScanIndicators nearby;

        public void QuietWhenIdle() => quiet = true;

        private void OnEnable()
        {
            if (scanner != null)
            {
                scanner.Completed += ShowResult;
            }
            if (fieldReport != null && reticle != null)
                nearby ??= new NearbyScanIndicators(scanner, gameplayCamera, canvas, reticle);

            displayedFocus = null;
            focusText.text = fieldPrompt == null ? "Arahkan ke sasaran" : "Cari lokasi";
            resultPanel.SetActive(false);
            marker.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            if (scanner != null)
            {
                scanner.Completed -= ShowResult;
            }
            nearby?.Hide();
        }

        private void LateUpdate()
        {
            if (scanner == null || gameplayCamera == null)
            {
                return;
            }

            var current = scanner.Focus;
            if (nearby != null)
            {
                bool suspended = !scanner.isActiveAndEnabled || Time.timeScale == 0f;
                bool open = fieldReport.activeInHierarchy;
                if (suspended || open)
                {
                    fieldPrompt.gameObject.SetActive(false);
                    displayedFocus = null;
                    nextSignal = 0;
                }
                else
                {
                    fieldPrompt.gameObject.SetActive(true);
                    DrawPrompt(current);
                }
                nearby.Draw(current, !suspended && !open, pulse != null && pulse.IsPlaying);
                HideExpiredResult();
                return;
            }
            if (fieldPrompt != null)
            {
                DrawPrompt(current);
            }
            else if (current != displayedFocus)
            {
                displayedFocus = current;
                focusText.text = current != null ? current.DisplayName : "Arahkan ke sasaran";
            }

            UpdateMarker(current);
            HideExpiredResult();
        }

        private void HideExpiredResult()
        {
            if (resultPanel.activeSelf && Time.unscaledTime >= hideResultAt)
            {
                resultPanel.SetActive(false);
            }
        }

        private void DrawPrompt(ScanTarget current)
        {
            bool changed = current != displayedFocus;
            if (changed || Time.unscaledTime >= nextSignal)
            {
                displayedFocus = current;
                nextSignal = Time.unscaledTime + .13f;
                signal = current == null ? ScanStatus.NoTarget : scanner.EvaluateTarget(current).Status;
                focusText.text = current == null ? "Cari lokasi" : current.DisplayName;
                promptAction.text = signal switch
                {
                    ScanStatus.OutOfRange => "DEKATI LOKASI",
                    ScanStatus.Blocked => "SINYAL TERHALANG",
                    ScanStatus.Scanned => "PINDAI",
                    _ => string.Empty
                };
                if (promptKey != null)
                    promptKey.SetActive(signal == ScanStatus.Scanned);
                if (nearby != null)
                {
                    var label = promptAction.rectTransform;
                    label.anchoredPosition = new Vector2(signal == ScanStatus.Scanned ? 18f : 0f, -8f);
                    var name = focusText.rectTransform;
                    name.anchoredPosition = new Vector2(0f, current == null ? -20f : -35f);
                }
            }
            float targetAlpha = current == null ? (quiet ? 0f : .8f) : 1f;
            fieldPrompt.alpha = Mathf.MoveTowards(fieldPrompt.alpha, targetAlpha, Time.unscaledDeltaTime * 7f);
            if (promptBacking != null)
                promptBacking.color = current == null ? new Color32(23, 41, 31, 115) : new Color32(23, 41, 31, 237);
        }

        private void UpdateMarker(ScanTarget target)
        {
            if (target == null)
            {
                marker.gameObject.SetActive(false);
                return;
            }

            var viewport = gameplayCamera.WorldToViewportPoint(target.Anchor.position + Vector3.up * 0.45f);
            var visible = viewport.z > 0f && viewport.x > 0.025f && viewport.x < 0.975f &&
                viewport.y > 0.04f && viewport.y < 0.96f;
            marker.gameObject.SetActive(visible);
            if (visible)
            {
                var pixelRect = gameplayCamera.pixelRect;
                var screen = new Vector2(pixelRect.x + viewport.x * pixelRect.width,
                    pixelRect.y + viewport.y * pixelRect.height);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out var local))
                {
                    marker.anchoredPosition = local;
                }
            }
        }

        private void ShowResult(ScanResult result)
        {
            if (pulse != null)
            {
                pulse.PlayFrom(scanner, result.Status);
            }

            if (!showResultCard)
            {
                return;
            }

            var targetName = result.Target != null ? result.Target.DisplayName : string.Empty;
            var meters = result.Distance.ToString("0.0", Indonesian);
            switch (result.Status)
            {
                case ScanStatus.Scanned:
                    resultTitle.text = "Sinyal diterima";
                    resultDetail.text = $"{targetName}  ·  {meters} m";
                    resultAccent.color = successAccent;
                    break;
                case ScanStatus.Blocked:
                    resultTitle.text = "Sinyal terhalang";
                    resultDetail.text = $"{targetName}  ·  Coba dari sudut lain.";
                    resultAccent.color = cautionAccent;
                    break;
                case ScanStatus.OutOfRange:
                    resultTitle.text = "Target terlalu jauh";
                    resultDetail.text = $"{targetName}  ·  {meters} m";
                    resultAccent.color = cautionAccent;
                    break;
                default:
                    resultTitle.text = fieldPrompt == null ? "Tidak ada target" : "Belum ada sasaran";
                    resultDetail.text = fieldPrompt == null
                        ? "Arahkan ke penanda di depan pemain."
                        : "Arahkan pemindai ke lokasi terdekat.";
                    resultAccent.color = neutralAccent;
                    break;
            }

            hideResultAt = Time.unscaledTime + resultDuration;
            resultPanel.SetActive(showSuccessfulResult || result.Status != ScanStatus.Scanned);
        }
    }
}
