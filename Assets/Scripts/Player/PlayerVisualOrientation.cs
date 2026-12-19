using UnityEngine;

namespace ReTropica.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMovement))]
    public sealed class PlayerVisualOrientation : MonoBehaviour
    {
        [SerializeField] private Transform visualPivot;
        [SerializeField, Min(0.01f)] private float turnSpeed = 720f;

        private PlayerMovement movement;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
        }

        private void LateUpdate()
        {
            if (visualPivot == null)
            {
                return;
            }

            var target = Quaternion.LookRotation(movement.FacingDirection, Vector3.up);
            visualPivot.rotation = Quaternion.RotateTowards(
                visualPivot.rotation, target, turnSpeed * Time.deltaTime);
        }
    }
}
