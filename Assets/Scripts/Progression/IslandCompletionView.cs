using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ReTropica.Progression
{
    [DisallowMultipleComponent]
    public sealed class IslandCompletionView : MonoBehaviour
    {
        [SerializeField] private IslandProgression progression;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text result;
        [SerializeField] private Button keepExploring;
        [SerializeField] private Button restart;
        [SerializeField] private Behaviour[] gameplayControls = Array.Empty<Behaviour>();

        private bool shown;
        private bool restarting;
        private bool[] previousControls;

        public bool IsOpen => panel != null && panel.activeSelf;

        private void Awake() => previousControls = new bool[gameplayControls.Length];

        private void OnEnable()
        {
            progression.Changed += ShowIfComplete;
            keepExploring.onClick.AddListener(ContinueExploring);
            restart.onClick.AddListener(Restart);
            ShowIfComplete();
        }

        private void OnDisable()
        {
            progression.Changed -= ShowIfComplete;
            keepExploring.onClick.RemoveListener(ContinueExploring);
            restart.onClick.RemoveListener(Restart);
            if (IsOpen && !restarting)
            {
                ContinueExploring();
            }
        }

        private void ShowIfComplete()
        {
            if (shown || !progression.IsComplete)
            {
                return;
            }
            shown = true;
            result.text = $"{progression.RestoredCount}/{progression.RequiredCount} lokasi berhasil dipulihkan.";
            for (var index = 0; index < gameplayControls.Length; index++)
            {
                var control = gameplayControls[index];
                previousControls[index] = control.enabled;
                control.enabled = false;
            }
            panel.SetActive(true);
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(keepExploring.gameObject);
            }
        }

        private void ContinueExploring()
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null &&
                EventSystem.current.currentSelectedGameObject.transform.IsChildOf(panel.transform))
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
            panel.SetActive(false);
            for (var index = 0; index < gameplayControls.Length; index++)
            {
                if (gameplayControls[index] != null)
                {
                    gameplayControls[index].enabled = previousControls[index];
                }
            }
        }

        private void Restart()
        {
            restarting = true;
            restart.interactable = false;
            keepExploring.interactable = false;
            var scene = gameObject.scene;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadSceneAsync(scene.buildIndex, LoadSceneMode.Single);
#endif
        }
    }
}
