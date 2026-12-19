using ReTropica.Community;
using ReTropica.Restoration;
using UnityEngine;

namespace ReTropica.CharacterAnimation
{
    [DisallowMultipleComponent]
    public sealed class WorkerAnimationBridge : MonoBehaviour
    {
        private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int MotionRate = Animator.StringToHash("MotionRate");
        private static readonly int Hammering = Animator.StringToHash("Base Layer.Hammering");
        private static readonly int Raking = Animator.StringToHash("Base Layer.Raking");
        private static readonly int Picking = Animator.StringToHash("Base Layer.Picking Debris");
        private static readonly int Carry = Animator.StringToHash("Base Layer.Carry Tools");
        private static readonly int Locomotion = Animator.StringToHash("Base Layer.Locomotion");

        [SerializeField] private VillagerController villager;
        [SerializeField] private RestorationCoordinator coordinator;
        [SerializeField] private Transform animatedVisual;
        [SerializeField] private Animator animator;
        [SerializeField] private EquipmentAttachment equipment;
        [SerializeField, Range(.85f, 1.15f)] private float playback = 1f;
        [SerializeField, Range(0, .45f)] private float workPhase;

        private int visualState;
        public VisibleTool ActiveTool => equipment.ActiveTool;
        public bool HasWorkingPose { get; private set; }

        private void LateUpdate()
        {
            var forward = Vector3.ProjectOnPlane(villager.VisualPivot.forward, Vector3.up);
            if (forward.sqrMagnitude > .01f)
                animatedVisual.rotation = Quaternion.LookRotation(-forward);
        }

        private void Update()
        {
            var navigation = villager.Navigation;
            var speed = navigation == null ? 0f : Vector3.ProjectOnPlane(navigation.Velocity, Vector3.up).magnitude;
            if (speed < .055f) speed = 0f;
            animator.SetFloat(MoveSpeed, speed, .10f, Time.deltaTime);
            animator.SetFloat(MotionRate, Mathf.Clamp(speed / 1.79f, .68f, 1.32f) * playback);
            var job = coordinator.CurrentJob;
            var assigned = villager.State is VillagerState.Assigned or VillagerState.Traveling or
                VillagerState.Gathering or VillagerState.ReadyToRestore;
            var tool = assigned && job != null ? job.Worksite.Activity.Gesture switch
            {
                WorkGesture.Hammer => VisibleTool.Hammer,
                WorkGesture.Rake => VisibleTool.Rake,
                WorkGesture.Collect => VisibleTool.Grabber,
                _ => VisibleTool.None
            } : VisibleTool.None;
            HasWorkingPose = tool != VisibleTool.None && job.State == RestorationJobState.Working &&
                villager.State == VillagerState.ReadyToRestore;
            equipment.Present(tool, villager.VisualPivot, HasWorkingPose);
            var state = HasWorkingPose ? WorkState(tool) : tool != VisibleTool.None && speed > .12f ? Carry : Locomotion;
            if (state == visualState)
                return;
            visualState = state;
            animator.CrossFadeInFixedTime(state, HasWorkingPose ? .14f : .17f, 0, HasWorkingPose ? workPhase : 0);
        }

        public static VisibleTool ResolveTool(string targetId) => targetId switch
        {
            "bridge-03" => VisibleTool.Hammer,
            "culvert-04" => VisibleTool.Rake,
            "mangrove-05" => VisibleTool.Grabber,
            _ => VisibleTool.None
        };

        private static int WorkState(VisibleTool tool) => tool switch
        {
            VisibleTool.Hammer => Hammering,
            VisibleTool.Rake => Raking,
            _ => Picking
        };
    }
}
