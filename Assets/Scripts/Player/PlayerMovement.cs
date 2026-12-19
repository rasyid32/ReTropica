using UnityEngine;

namespace ReTropica.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(PlayerMoveInput))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [Header("Camera Reference")]
        [Tooltip("Falls back to the camera tagged MainCamera when no reference is assigned.")]
        [SerializeField] private Transform movementCamera;

        [Header("Horizontal Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 3.5f;
        [SerializeField, Min(0.01f)] private float acceleration = 24f;
        [SerializeField, Min(0.01f)] private float deceleration = 32f;

        [Header("Grounding")]
        [SerializeField, Min(0.01f)] private float gravity = 24f;
        [SerializeField, Min(0.01f)] private float terminalFallSpeed = 18f;
        [SerializeField, Min(0.01f)] private float groundedDownSpeed = 3.2f;

        private CharacterController controller;
        private PlayerMoveInput moveInput;
        private Vector3 horizontalVelocity;
        private float fallingVelocity;

        public Vector3 FacingDirection { get; private set; }
        public bool IsGrounded => controller != null && controller.isGrounded;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            moveInput = GetComponent<PlayerMoveInput>();
            FacingDirection = transform.forward;
        }

        private void OnDisable()
        {
            horizontalVelocity = Vector3.zero;
            fallingVelocity = 0f;
        }

        private void Update()
        {
            if (!controller.enabled)
            {
                return;
            }

            var direction = GetMovementDirection(Vector2.ClampMagnitude(moveInput.Direction, 1f));
            var hasDirection = direction.sqrMagnitude > 0.0001f;
            if (hasDirection)
            {
                FacingDirection = direction.normalized;
            }

            var deltaTime = Time.deltaTime;
            var changeRate = hasDirection ? acceleration : deceleration;
            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity, direction * moveSpeed, changeRate * deltaTime);

            fallingVelocity = IsGrounded
                ? -groundedDownSpeed
                : Mathf.Max(fallingVelocity - gravity * deltaTime, -terminalFallSpeed);

            var motion = (horizontalVelocity + Vector3.up * fallingVelocity) * deltaTime;
            var contact = controller.Move(motion);
            if ((contact & CollisionFlags.Below) != 0)
            {
                fallingVelocity = -groundedDownSpeed;
            }
        }

        private Vector3 GetMovementDirection(Vector2 input)
        {
            if (input == Vector2.zero)
            {
                return Vector3.zero;
            }

            var fallbackCamera = movementCamera == null ? Camera.main : null;
            var view = movementCamera != null ? movementCamera : fallbackCamera?.transform;
            var forward = view != null ? Vector3.ProjectOnPlane(view.forward, Vector3.up) : Vector3.forward;

            // A directly overhead camera has no usable projected forward vector.
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.Cross(view.right, Vector3.up);
            }

            forward.Normalize();
            var right = Vector3.Cross(Vector3.up, forward);
            return forward * input.y + right * input.x;
        }
    }
}
