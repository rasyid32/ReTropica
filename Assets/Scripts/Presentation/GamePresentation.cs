using UnityEngine;
using UnityEngine.SceneManagement;

namespace ReTropica.Presentation
{
    public static class GamePresentation
    {
        public const string Island = "ReTropica_Island";
        public const string Menu = "MainMenu";

        public static float Master => PlayerPrefs.GetFloat("ReTropica.Master", .88f);
        public static float Music => PlayerPrefs.GetFloat("ReTropica.Music", .62f);
        public static float Effects => PlayerPrefs.GetFloat("ReTropica.Effects", .80f);

        public static void SetMaster(float value)
        {
            Save("Master", value);
            ApplyVolume();
        }

        public static void SetMusic(float value) => Save("Music", value);
        public static void SetEffects(float value) => Save("Effects", value);
        public static void ApplyVolume() => AudioListener.volume = Master;

        public static void SetFullscreen(bool fullscreen)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Screen.fullScreen = fullscreen;
#else
            if (fullscreen)
            {
                var display = Screen.currentResolution;
                Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                var display = Screen.currentResolution;
                Screen.SetResolution(Mathf.Min(1280, display.width), Mathf.Min(720, display.height),
                    FullScreenMode.Windowed);
            }
#endif

            PlayerPrefs.SetInt("ReTropica.Fullscreen", fullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static AsyncOperation Load(string scene, bool resetClock = true)
        {
            if (resetClock)
            {
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
            return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
        }

        public static void Quit()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static void Save(string setting, float value) =>
            PlayerPrefs.SetFloat("ReTropica." + setting, Mathf.Clamp01(value));
    }
}
