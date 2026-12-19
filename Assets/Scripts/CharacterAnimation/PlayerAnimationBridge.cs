using ReTropica.Player;
using ReTropica.Scanning;
using UnityEngine;

namespace ReTropica.CharacterAnimation
{
    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    public sealed class PlayerAnimationBridge : MonoBehaviour
    {
        private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int MotionRate = Animator.StringToHash("MotionRate");
        private static readonly int Scan = Animator.StringToHash("Scan");

        [SerializeField] private Animator animator;
        [SerializeField] private EquipmentAttachment equipment;
        [SerializeField] private CharacterController capsule;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private ScanController scanner;
        [SerializeField] private Transform visualHeading;

        private float motionRate = 1f;

        public int ScanFeedbackCount { get; private set; }

        private void OnEnable()
        {
            if (scanner != null)
                scanner.Completed += OnScan;
        }

        private void OnDisable()
        {
            if (scanner != null)
                scanner.Completed -= OnScan;
        }

        private void Start() => equipment.Present(VisibleTool.Scanner, visualHeading, false);

        private void Update()
        {
            var velocity = Vector3.ProjectOnPlane(capsule.velocity, Vector3.up).magnitude;
            if (!movement.isActiveAndEnabled || velocity < .055f)
                velocity = 0;
            animator.SetFloat(MoveSpeed, velocity, .085f, Time.deltaTime);
            float pace = Mathf.Clamp(velocity / 1.98f, .74f, 1.78f);
            motionRate = Mathf.Lerp(motionRate, pace, 1f - Mathf.Exp(-15f * Time.deltaTime));
            animator.SetFloat(MotionRate, motionRate);
        }

        private void OnScan(ScanResult _)
        {
            ScanFeedbackCount++;
            animator.ResetTrigger(Scan);
            animator.SetTrigger(Scan);
        }
    }
}
