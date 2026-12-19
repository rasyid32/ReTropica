using UnityEngine;
using UnityEngine.InputSystem;

namespace ReTropica.Scanning
{
    [DisallowMultipleComponent]
    public sealed class ScanInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputAction scan;
        private int pendingPresses;

        private void OnEnable()
        {
            var source = inputActions != null ? inputActions.FindAction("Scanner/Scan") : null;
            if (source == null)
            {
                Debug.LogError("ScanInput needs an asset with the Scanner/Scan action.", this);
                return;
            }

            scan = source.Clone();
            scan.performed += OnScanPressed;
            scan.Enable();
        }

        private void OnDisable()
        {
            if (scan != null)
            {
                scan.performed -= OnScanPressed;
                scan.Disable();
                scan.Dispose();
                scan = null;
            }

            pendingPresses = 0;
        }

        internal int ConsumePresses()
        {
            var presses = pendingPresses;
            pendingPresses = 0;
            return presses;
        }

        private void OnScanPressed(InputAction.CallbackContext _) => pendingPresses++;
    }
}
