#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

namespace ReTropica.Presentation
{
    public sealed class WebSession : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            WebGLInput.captureAllKeyboardInput = false;
            Application.runInBackground = false;
            var session = new GameObject("ReTropica Web Session", typeof(WebSession));
            DontDestroyOnLoad(session);
        }

        [Preserve]
        public void Suspend()
        {
            if (Keyboard.current != null) InputSystem.ResetDevice(Keyboard.current);
            FindFirstObjectByType<PauseMenu>()?.Open();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) Suspend();
        }
    }
}
#endif
