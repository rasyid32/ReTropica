using UnityEngine;
using UnityEngine.InputSystem;

namespace ReTropica.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerMoveInput : MonoBehaviour
    {
        private const string MoveActionPath = "Player/Move";

        [SerializeField] private InputActionAsset inputActions;

        private InputAction activeMove;

        public Vector2 Direction => activeMove?.ReadValue<Vector2>() ?? Vector2.zero;

        private void OnEnable()
        {
            var action = inputActions != null ? inputActions.FindAction(MoveActionPath) : null;
            if (action == null)
            {
                Debug.LogError($"{nameof(PlayerMoveInput)} requires an Input Actions asset with {MoveActionPath}.", this);
                return;
            }

            // Each prefab instance owns its action lifecycle.
            activeMove = action.Clone();
            activeMove.Enable();
        }

        private void OnDisable()
        {
            activeMove?.Disable();
            activeMove?.Dispose();
            activeMove = null;
        }
    }
}
