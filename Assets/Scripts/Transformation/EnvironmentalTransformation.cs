using System;
using ReTropica.Diagnosis;
using ReTropica.Restoration;
using ReTropica.Scanning;
using Unity.Profiling;
using UnityEngine;

namespace ReTropica.Transformation
{
    public enum EnvironmentalVisualState { Damaged, Restoring, Restored }

    [DefaultExecutionOrder(45)]
    [RequireComponent(typeof(RestorationWorksite))]
    [DisallowMultipleComponent]
    public sealed class EnvironmentalTransformation : MonoBehaviour, IRestorationCompletionEffect
    {
        [Serializable]
        private struct Milestone
        {
            [Range(0.01f, 0.99f)] public float threshold;
            public GameObject before;
            public GameObject after;
        }

        private static readonly ProfilerMarker ProgressMarker = new("ReTropica.Transformation.SampleVisuals");
        private static readonly ProfilerMarker CommitMarker = new("ReTropica.Transformation.ApplyRestored");
        private static readonly ProfilerMarker FeedbackMarker = new("ReTropica.Transformation.PlayFeedback");

        [SerializeField] private RestorationCoordinator coordinator;
        [SerializeField] private EnvironmentalCondition condition;
        [SerializeField] private Milestone[] milestones = Array.Empty<Milestone>();
        [SerializeField] private GameObject beforeCompletion;
        [SerializeField] private GameObject restoredOnly;
        [SerializeField] private ParticleSystem completionParticles;

        private RestorationWorksite site;
        private ScanTarget target;
        private RestorationJob workingJob;
        private double committedAt;
        private bool playedFeedback;

        public EnvironmentalVisualState State { get; private set; }
        public ScanTarget Target => target;
        public int AppliedMilestones { get; private set; }

        public void InitializeHealthy()
        {
            foreach (var step in milestones) SetMilestone(step, true);
            AppliedMilestones = milestones.Length;
            restoredOnly.SetActive(true);
            beforeCompletion.SetActive(false);
            State = EnvironmentalVisualState.Restored;
        }

        public void BeginDamageCycle()
        {
            if (State != EnvironmentalVisualState.Restored) return;
            beforeCompletion.SetActive(true);
            restoredOnly.SetActive(false);
            playedFeedback = false;
            ShowDamaged();
        }

        private void Awake()
        {
            site = GetComponent<RestorationWorksite>();
            if (condition != null)
            {
                target = condition.GetComponent<ScanTarget>();
            }
        }

        private void OnEnable()
        {
            if (coordinator == null)
            {
                return;
            }
            coordinator.AnyJobChanged += TrackJob;
            coordinator.WorkCompleted += PlayCompletionFeedback;
            TrackJob(coordinator.CurrentJob);
        }

        private void OnDisable()
        {
            if (coordinator != null)
            {
                coordinator.AnyJobChanged -= TrackJob;
                coordinator.WorkCompleted -= PlayCompletionFeedback;
            }
            if (State == EnvironmentalVisualState.Restoring)
            {
                ShowDamaged();
            }
        }

        private void TrackJob(RestorationJob job)
        {
            if (State == EnvironmentalVisualState.Restored)
            {
                return;
            }
            if (job?.State == RestorationJobState.Working && job.Worksite == site && job.Request.Target == target)
            {
                workingJob = job;
                State = EnvironmentalVisualState.Restoring;
            }
            else if (State == EnvironmentalVisualState.Restoring && job == workingJob)
            {
                ShowDamaged();
            }
        }

        private void Update()
        {
            if (workingJob == null)
            {
                return;
            }
            if (!coordinator.IsTargetAssigned(target) || workingJob.State != RestorationJobState.Working)
            {
                ShowDamaged();
                return;
            }

            using var scope = ProgressMarker.Auto();
            while (AppliedMilestones < milestones.Length && workingJob.Timer.Progress >= milestones[AppliedMilestones].threshold)
            {
                SetMilestone(milestones[AppliedMilestones], true);
                AppliedMilestones++;
            }
        }

        bool IRestorationCompletionEffect.TryApply(RestorationCompletion completion)
        {
            using var scope = CommitMarker.Auto();
            if (target == null || completion.Request.Target != target || completion.TargetId != target.Identifier ||
                completion.Worksite != site.NavigationSite)
            {
                return false;
            }
            if (State == EnvironmentalVisualState.Restored)
            {
                return committedAt == completion.CompletedAt;
            }
            if (workingJob == null || !coordinator.IsTargetAssigned(target) || !workingJob.Timer.IsElapsed ||
                completion.StartedAt != workingJob.Timer.StartedAt || !target.isActiveAndEnabled ||
                condition == null || !condition.isActiveAndEnabled || condition.CurrentSeverity != completion.Request.Severity ||
                condition.Profile == null || !condition.Profile.Supports(DamageSeverity.Healthy) || !HasVisuals())
            {
                return false;
            }

            for (; AppliedMilestones < milestones.Length; AppliedMilestones++)
            {
                SetMilestone(milestones[AppliedMilestones], true);
            }
            // Add finished geometry/collision before retiring any temporary guard.
            restoredOnly.SetActive(true);
            beforeCompletion.SetActive(false);
            condition.SetSeverity(DamageSeverity.Healthy);
            committedAt = completion.CompletedAt;
            workingJob = null;
            State = EnvironmentalVisualState.Restored;
            return true;
        }

        private bool HasVisuals()
        {
            if (!beforeCompletion || !beforeCompletion.activeInHierarchy || !CanActivate(restoredOnly) ||
                beforeCompletion == restoredOnly || milestones.Length == 0)
            {
                return false;
            }
            var last = 0f;
            foreach (var step in milestones)
            {
                if (!CanActivate(step.before) || !CanActivate(step.after) || step.before == step.after ||
                    step.threshold <= last || step.threshold >= 1f)
                {
                    return false;
                }
                last = step.threshold;
            }
            return true;
        }

        private static bool CanActivate(GameObject root) => root != null &&
            (root.transform.parent == null || root.transform.parent.gameObject.activeInHierarchy);

        private void ShowDamaged()
        {
            foreach (var step in milestones)
            {
                SetMilestone(step, false);
            }
            AppliedMilestones = 0;
            workingJob = null;
            State = EnvironmentalVisualState.Damaged;
        }

        private static void SetMilestone(Milestone step, bool reached)
        {
            if (step.before != null)
            {
                step.before.SetActive(!reached);
            }
            if (step.after != null)
            {
                step.after.SetActive(reached);
            }
        }

        private void PlayCompletionFeedback(RestorationCompletion completion)
        {
            if (State == EnvironmentalVisualState.Restored && completion.Request.Target == target &&
                committedAt == completion.CompletedAt && !playedFeedback && completionParticles != null)
            {
                using var scope = FeedbackMarker.Auto();
                playedFeedback = true;
                completionParticles.Play(false);
                completionParticles.Emit(8);
            }
        }
    }
}
