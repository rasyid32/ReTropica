using ReTropica.Diagnosis;
using ReTropica.Scanning;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ReTropica.ScanUI
{
    public enum ScanUIState
    {
        Closed,
        Healthy,
        Damage,
        Notice,
        Confirmed
    }

    [DefaultExecutionOrder(75)]
    [DisallowMultipleComponent]
    public sealed class ScanResultPresenter : MonoBehaviour
    {
        [SerializeField] private DiagnosisController diagnosis;
        [SerializeField] private RepairConfirmation confirmation;
        [SerializeField] private ScanResultView view;
        [Tooltip("Optional session job feedback, such as an active or previously completed restoration.")]
        [SerializeField] private MonoBehaviour jobFeedback;
        [SerializeField] private MonoBehaviour scanContext;
        [SerializeField] private InputActionReference submitAction;
        [SerializeField] private InputActionReference closeAction;
        [SerializeField, Min(0.1f)] private float healthySeconds = 8f;
        [SerializeField, Min(0.1f)] private float noticeSeconds = 3.5f;
        [SerializeField, Min(0.1f)] private float confirmationSeconds = 4.5f;
        private const float ValidationInterval = 0.15f;

        private InputAction closeInput;
        private InputAction submitInput;
        private float dismissAt;
        private float nextValidationAt;
        private bool queuedRepair;
        private bool queuedClose;

        public ScanUIState State { get; private set; }
        public EnvironmentalDiagnosis? DisplayedDiagnosis { get; private set; }

        private void OnEnable()
        {
            diagnosis.Completed += Show;
            view.RepairPressed += QueueRepair;
            view.ClosePressed += Close;
            closeInput = closeAction.action.Clone();
            closeInput.performed += QueueClose;
            closeInput.Enable();
            submitInput = submitAction.action.Clone();
            submitInput.performed += QueueFocusedRepair;
            submitInput.Enable();
            Close();
        }

        private void OnDisable()
        {
            if (diagnosis != null)
            {
                diagnosis.Completed -= Show;
            }
            if (view != null)
            {
                view.RepairPressed -= QueueRepair;
                view.ClosePressed -= Close;
            }

            closeInput.performed -= QueueClose;
            closeInput.Disable();
            closeInput.Dispose();
            submitInput.performed -= QueueFocusedRepair;
            submitInput.Disable();
            submitInput.Dispose();
            Close();
        }

        private void LateUpdate()
        {
            if (queuedClose)
            {
                queuedClose = false;
                Close();
                return;
            }

            var now = Time.unscaledTime;
            if (State == ScanUIState.Damage)
            {
                if (queuedRepair)
                {
                    queuedRepair = false;
                    Confirm();
                }
                else if (now >= nextValidationAt)
                {
                    nextValidationAt = now + ValidationInterval;
                    if (DisplayedDiagnosis is { } visible && confirmation.TryGetLatestDiagnosis(out var latest) &&
                        (visible.Severity != latest.Severity || visible.IsDisaster != latest.IsDisaster))
                    {
                        DisplayedDiagnosis = latest;
                        view.ShowDiagnosis(latest);
                    }
                    UpdateAvailability();
                }
            }
            else if (State != ScanUIState.Closed && now >= dismissAt)
            {
                Close();
            }
        }

        private void Show(ScanResult scan, EnvironmentalDiagnosis? result)
        {
            queuedRepair = false;
            confirmation.Clear();
            DisplayedDiagnosis = result;
            if (scan.Status == ScanStatus.Scanned && jobFeedback != null &&
                jobFeedback is IScanJobFeedback feedback && feedback.TryDescribe(scan, out var notice))
            {
                DisplayedDiagnosis = null;
                ShowNotice(ScanUIState.Notice, notice.Title, notice.Detail, Mathf.Max(noticeSeconds, 4.5f));
                return;
            }
            if (result is not { } reading)
            {
                var targetName = scan.Target != null ? scan.Target.DisplayName : string.Empty;
                var (heading, detail) = scan.Status switch
                {
                    ScanStatus.Blocked => ("Sinyal terhalang", "Coba pindai dari sudut lain."),
                    ScanStatus.OutOfRange => ("Target terlalu jauh", "Dekati sasaran lalu pindai kembali."),
                    ScanStatus.Scanned => ("Data belum tersedia", "Kondisi lokasi ini belum dapat dinilai."),
                    _ => ("Tidak ada sasaran", "Arahkan pemindai ke objek di depan pemain.")
                };
                ShowNotice(ScanUIState.Notice, heading,
                    string.IsNullOrEmpty(targetName) ? detail : $"{targetName} · {detail}", noticeSeconds);
                return;
            }

            view.ShowDiagnosis(reading);
            if (!reading.IsRestorationEligible)
            {
                State = ScanUIState.Healthy;
                dismissAt = Time.unscaledTime + healthySeconds;
                return;
            }

            State = ScanUIState.Damage;
            confirmation.Open(scan.Target, reading);
            UpdateAvailability();
            nextValidationAt = Time.unscaledTime + ValidationInterval;
        }

        private void UpdateAvailability()
        {
            var context = scanContext as IScanResultContext;
            view.SetAvailability(confirmation.GetAvailability(), context?.Describe(DisplayedDiagnosis?.TargetId));
        }

        private void QueueRepair() => queuedRepair = State == ScanUIState.Damage;
        private void QueueClose(InputAction.CallbackContext _) => queuedClose = true;

        private void QueueFocusedRepair(InputAction.CallbackContext _)
        {
            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == view.RepairButton.gameObject &&
                view.RepairButton.IsInteractable())
            {
                QueueRepair();
            }
        }

        private void Confirm()
        {
            var receipt = confirmation.Confirm(out var availability);
            if (availability != RepairAvailability.Ready)
            {
                view.SetAvailability(availability);
                return;
            }

            var targetName = DisplayedDiagnosis.Value.TargetName;
            DisplayedDiagnosis = null;
            confirmation.Clear();
            switch (receipt)
            {
                case RestorationAcceptance.Accepted:
                    ShowNotice(ScanUIState.Confirmed, "Permintaan diterima",
                        $"Konfirmasi tercatat untuk {targetName}.", confirmationSeconds);
                    break;
                case RestorationAcceptance.AlreadyAccepted:
                    ShowNotice(ScanUIState.Notice, "Permintaan sudah tercatat",
                        $"Repair untuk {targetName} sudah dikonfirmasi.", noticeSeconds);
                    break;
                default:
                    var notice = jobFeedback != null && jobFeedback is IScanJobFeedback feedback
                        ? feedback.LastRejection : null;
                    ShowNotice(ScanUIState.Notice, notice?.Title ?? "Permintaan belum diterima",
                        notice?.Detail ?? "Pindai ulang dan coba lagi.", noticeSeconds);
                    break;
            }
        }

        private void ShowNotice(ScanUIState state, string title, string detail, float seconds)
        {
            State = state;
            dismissAt = Time.unscaledTime + seconds;
            view.ShowNotice(title, detail, state == ScanUIState.Confirmed);
        }

        private void Close()
        {
            queuedRepair = false;
            State = ScanUIState.Closed;
            DisplayedDiagnosis = null;
            if (confirmation != null)
            {
                confirmation.Clear();
            }
            if (view != null)
            {
                view.Hide();
            }
        }
    }
}
