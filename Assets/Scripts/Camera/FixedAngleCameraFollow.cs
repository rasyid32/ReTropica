using UnityEngine;

namespace ReTropica.Cameras
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class FixedAngleCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [Header("Framing")]
        [SerializeField, Range(0f, 89f)] private float pitch = 47f;
        [SerializeField] private float yaw = 32f;
        [SerializeField] private float roll;
        [SerializeField, Min(0.1f)] private float distance = 18.5f;
        [SerializeField] private float forwardOffset = 0.9f;

        [Header("Projection")]
        [SerializeField] private bool orthographic;
        [SerializeField, Range(1f, 179f)] private float verticalFieldOfView = 34f;
        [SerializeField, Min(0.1f)] private float orthographicSize = 5.7f;

        [Header("Damping (Seconds)")]
        [SerializeField, Min(0f)] private float horizontalSmoothTime = 0.25f;
        [SerializeField, Min(0f)] private float verticalSmoothTime = 0.35f;

        private Camera view;
        private Transform followedTarget;
        private Vector3 smoothedAnchor;
        private Vector3 velocity;

        private void OnEnable()
        {
            view = GetComponent<Camera>();
            SnapToTarget();
        }

        public void SetTarget(Transform followAnchor)
        {
            if (target == followAnchor)
            {
                return;
            }

            target = followAnchor;
            if (isActiveAndEnabled)
            {
                SnapToTarget();
            }
        }

        // Use this after a spawn or an intentional teleport.
        public void SnapToTarget()
        {
            followedTarget = target;
            velocity = Vector3.zero;
            if (followedTarget != null)
            {
                smoothedAnchor = followedTarget.position;
            }

            if (view != null)
            {
                ApplyPose();
            }
        }

        private void LateUpdate()
        {
            if (target != followedTarget)
            {
                SnapToTarget();
                return;
            }

            if (followedTarget != null)
            {
                var position = followedTarget.position;
                var deltaTime = Time.deltaTime;
                smoothedAnchor.x = Damp(smoothedAnchor.x, position.x, ref velocity.x, horizontalSmoothTime, deltaTime);
                smoothedAnchor.y = Damp(smoothedAnchor.y, position.y, ref velocity.y, verticalSmoothTime, deltaTime);
                smoothedAnchor.z = Damp(smoothedAnchor.z, position.z, ref velocity.z, horizontalSmoothTime, deltaTime);
            }

            ApplyPose();
        }

        private void ApplyPose()
        {
            if (view.orthographic != orthographic)
            {
                view.orthographic = orthographic;
            }

            if (view.fieldOfView != verticalFieldOfView)
            {
                view.fieldOfView = verticalFieldOfView;
            }

            if (view.orthographicSize != orthographicSize)
            {
                view.orthographicSize = orthographicSize;
            }

            var rotation = Quaternion.Euler(pitch, yaw, roll);
            if (followedTarget == null)
            {
                transform.rotation = rotation;
                return;
            }

            var groundForward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var lookPoint = smoothedAnchor + groundForward * forwardOffset;
            transform.SetPositionAndRotation(lookPoint - rotation * Vector3.forward * distance, rotation);
        }

        // Exact critically damped step while the sampled target is held constant.
        private static float Damp(float current, float goal, ref float speed, float smoothTime, float deltaTime)
        {
            if (smoothTime <= 0f)
            {
                speed = 0f;
                return goal;
            }

            var frequency = 2f / Mathf.Max(0.0001f, smoothTime);
            var offset = current - goal;
            var transition = (speed + frequency * offset) * deltaTime;
            var decay = Mathf.Exp(-frequency * deltaTime);
            speed = (speed - frequency * transition) * decay;
            return goal + (offset + transition) * decay;
        }
    }
}
