using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Restoration
{
    [DefaultExecutionOrder(65)]
    [DisallowMultipleComponent]
    public sealed class RestorationProgressFeedback : MonoBehaviour
    {
        private static readonly ProfilerMarker ProgressMarker = new("ReTropica.Restoration.ProgressUI");

        [SerializeField] private RestorationCoordinator coordinator;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Text heading;
        [SerializeField] private Text location;
        [SerializeField] private GameObject progress;
        [SerializeField] private Text activity;
        [SerializeField] private Text workers;
        [SerializeField] private Text remaining;
        [SerializeField] private Image fill;
        [SerializeField] private string crewLabel;
        [SerializeField, Min(0.1f)] private float completionHold = 2.4f;
        [SerializeField, Min(0.1f)] private float failureHold = 3.6f;
        [SerializeField] private CanvasGroup fieldNotes;

        private RestorationJob heldJob;
        private float holdUntil;
        private int shownSeconds;
        private float shownProgress;
        private bool shownReturnDelay;

        private void OnEnable()
        {
            coordinator.JobChanged += OnJobChanged;
            OnJobChanged(coordinator.CurrentJob);
        }

        private void OnDisable()
        {
            if (coordinator != null)
            {
                coordinator.JobChanged -= OnJobChanged;
            }
            heldJob = null;
        }

        private void OnJobChanged(RestorationJob job)
        {
            if (job != null && job.State is RestorationJobState.Completed or RestorationJobState.Failed)
            {
                heldJob = job;
                holdUntil = Time.unscaledTime +
                    (job.State == RestorationJobState.Completed ? completionHold : failureHold);
                Render(job);
            }
            else if (heldJob == null || job != null && job != heldJob)
            {
                heldJob = null;
                Render(job);
            }
        }

        private void Update()
        {
            if (fieldNotes != null && panel.gameObject.activeInHierarchy)
                fieldNotes.alpha = Mathf.MoveTowards(fieldNotes.alpha, 1f, Time.unscaledDeltaTime * 8f);
            if (heldJob != null)
            {
                if (Time.unscaledTime < holdUntil)
                {
                    return;
                }
                heldJob = null;
                Render(coordinator.CurrentJob);
            }

            var job = coordinator.CurrentJob;
            if (job?.State == RestorationJobState.Working)
            {
                SampleProgress(job.Timer);
            }
            else if (job != null && (job.State is RestorationJobState.Returning or RestorationJobState.Failed) &&
                     shownReturnDelay != coordinator.ReturnIsDelayed)
            {
                Render(job);
            }
        }

        private void Render(RestorationJob job)
        {
            bool opening = job != null && !panel.gameObject.activeSelf;
            panel.gameObject.SetActive(job != null);
            if (job == null)
            {
                return;
            }

            var stage = job.State;
            var showProgress = stage is RestorationJobState.Working or RestorationJobState.Completed;
            var showFailure = stage == RestorationJobState.Failed && heldJob == job;
            shownReturnDelay = (stage is RestorationJobState.Returning or RestorationJobState.Failed) &&
                coordinator.ReturnIsDelayed;
            heading.text = stage switch
            {
                RestorationJobState.Requested => "Permintaan diterima",
                RestorationJobState.Traveling => "Warga menuju lokasi",
                RestorationJobState.Gathering => "Warga berkumpul",
                RestorationJobState.Working => "Gotong royong berlangsung",
                RestorationJobState.Completed => "Pekerjaan selesai",
                RestorationJobState.Failed when showFailure => "Restorasi gagal",
                _ when shownReturnDelay => "Jalur pulang terhalang",
                _ => "Warga kembali ke desa"
            };
            if (!string.IsNullOrEmpty(crewLabel))
            {
                if (fieldNotes == null) heading.text = crewLabel + " · " + heading.text;
                else
                {
                    var label = stage switch
                    {
                        RestorationJobState.Requested or RestorationJobState.Traveling => "MENUJU LOKASI",
                        RestorationJobState.Gathering => "BERSIAP",
                        RestorationJobState.Working => "BEKERJA",
                        RestorationJobState.Completed => "PULIH",
                        RestorationJobState.Failed when showFailure => "TERHALANG",
                        _ => "KEMBALI"
                    };
                    heading.text = $"{crewLabel.ToUpperInvariant()}  /  {label}";
                }
            }
            location.text = showFailure ? job.FailureReason : job.Request.Diagnosis.TargetName;
            if (opening && fieldNotes != null) fieldNotes.alpha = 0f;
            float height = fieldNotes == null
                ? (showProgress ? 180f : showFailure ? 118f : 91f)
                : (showProgress ? 119f : showFailure ? 103f : 65f);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            progress.SetActive(showProgress);
            if (showProgress)
            {
                var complete = stage == RestorationJobState.Completed;
                activity.text = complete ? (fieldNotes == null ? "Tugas warga tercatat" : "Lokasi pulih") : job.Worksite.Activity.ActivityName;
                workers.text = complete ? "100%" : $"{coordinator.WorkerCount} warga bekerja";
                shownSeconds = -1;
                shownProgress = -1f;
                SampleProgress(job.Timer);
            }
        }

        private void SampleProgress(RestorationTimer timer)
        {
            using var scope = ProgressMarker.Auto();
            var seconds = Mathf.CeilToInt((float)timer.Remaining);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                remaining.text = $"{seconds} dtk";
            }

            if (shownProgress != timer.Progress)
            {
                shownProgress = timer.Progress;
                fill.fillAmount = shownProgress;
            }
        }
    }
}
