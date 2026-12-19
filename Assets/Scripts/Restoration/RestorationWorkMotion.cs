using ReTropica.Community;
using UnityEngine;

namespace ReTropica.Restoration
{
    /// <summary>Validation-scene pose driver. An Animator can replace this presentation layer.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(VillagerController))]
    public sealed class RestorationWorkMotion : MonoBehaviour
    {
        [SerializeField] private Transform workingArm;
        [SerializeField, Range(0f, 1f)] private float phaseOffset;

        private VillagerController villager;
        private WorkActivityProfile activity;
        private GameObject tool;
        private Quaternion pivotRotation;
        private Vector3 armPosition;
        private Quaternion armRotation;
        private Vector3 toolPosition;
        private Quaternion toolRotation;

        public bool IsWorking => activity != null;
        internal bool CanWork => isActiveAndEnabled && workingArm != null &&
            villager != null && villager.VisualPivot != null && villager.ToolAnchor != null;

        private void Awake() => villager = GetComponent<VillagerController>();
        private void OnDisable() => End();

        internal void Begin(WorkActivityProfile profile)
        {
            pivotRotation = villager.VisualPivot.localRotation;
            armPosition = workingArm.localPosition;
            armRotation = workingArm.localRotation;
            toolPosition = villager.ToolAnchor.localPosition;
            toolRotation = villager.ToolAnchor.localRotation;
            tool = Instantiate(profile.ToolPrefab, villager.ToolAnchor, false);
            activity = profile;
            Sample(0f);
        }

        internal void Sample(float elapsed)
        {
            if (!IsWorking)
            {
                return;
            }

            var phase = Mathf.Repeat(elapsed / activity.CycleSeconds + phaseOffset, 1f);
            var sweep = Mathf.Sin(phase * Mathf.PI * 2f);
            var lift = (1f - Mathf.Cos(phase * Mathf.PI * 2f)) * 0.5f;
            var strike = phase < 0.68f ? Mathf.SmoothStep(0f, 1f, phase / 0.68f)
                : 1f - Mathf.SmoothStep(0f, 1f, (phase - 0.68f) / 0.32f);
            var (lean, turn, handY, handZ, armPitch, toolPitch) = activity.Gesture switch
            {
                WorkGesture.Hammer => (4f + 13f * (1f - strike), 3f * sweep,
                    0.03f + 0.29f * strike, 0.17f - 0.12f * strike, -20f - 66f * strike, 22f - 106f * strike),
                WorkGesture.Collect => (7f + 21f * lift, 10f * sweep,
                    0.14f - 0.23f * lift, 0.08f + 0.22f * lift, -15f - 37f * lift, 16f + 22f * lift),
                _ => (10f + 12f * lift, 6f * sweep,
                    0.06f - 0.12f * lift, 0.11f + 0.23f * lift, -24f - 28f * lift, 20f + 29f * sweep)
            };

            villager.VisualPivot.localRotation = pivotRotation * Quaternion.Euler(lean, turn, -3f * sweep);
            workingArm.localPosition = armPosition + new Vector3(-0.02f, handY, handZ * 0.4f);
            workingArm.localRotation = armRotation * Quaternion.Euler(armPitch, 0f, 9f * sweep);
            villager.ToolAnchor.localPosition = toolPosition + new Vector3(-0.04f, handY, handZ);
            villager.ToolAnchor.localRotation = toolRotation * Quaternion.Euler(toolPitch, turn, -8f * sweep);
        }

        internal void End()
        {
            if (!IsWorking)
            {
                return;
            }

            activity = null;
            if (villager != null && villager.VisualPivot != null && villager.ToolAnchor != null && workingArm != null)
            {
                villager.VisualPivot.localRotation = pivotRotation;
                workingArm.SetLocalPositionAndRotation(armPosition, armRotation);
                villager.ToolAnchor.SetLocalPositionAndRotation(toolPosition, toolRotation);
            }
            if (tool != null)
            {
                tool.SetActive(false);
                Destroy(tool);
                tool = null;
            }
        }
    }
}
