using System;
using System.Collections;
using ReTropica.Cameras;
using ReTropica.Player;
using ReTropica.Presentation;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;

namespace ReTropica.Island
{
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(IslandLifecycle))]
    public sealed class IslandSession : MonoBehaviour
    {
        public enum SessionState { Playing, Paused, FailurePreview, GameOver, Loading }

        [SerializeField, Range(0, 5)] private float consequenceSeconds = 2.4f;
        [SerializeField] private PlayerMoveInput movement;
        [SerializeField] private ScanController scanner;
        [SerializeField] private ScanResultPresenter diagnosis;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private FixedAngleCameraFollow cameraFollow;

        private SessionState state;
        private IslandLifecycle lifecycle;
        private bool eligibleForRecords = true;
        public SessionState State => state == SessionState.Playing && Time.timeScale <= 0
            ? SessionState.Paused : state;
        public bool IsPlaying => State == SessionState.Playing;
        public double ActiveSeconds { get; private set; }
        public IslandDamageSite FailureSite { get; private set; }
        internal NewRecord NewRecords { get; private set; }
        public event Action FailureStarted;
        public event Action FailurePresented;

        private void Awake()
        {
            lifecycle = GetComponent<IslandLifecycle>();
#if UNITY_EDITOR || UNITY_INCLUDE_TESTS
            eligibleForRecords = false;
#endif
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        private void Update()
        {
            if (!IsPlaying) return;
            if (!Mathf.Approximately(Time.timeScale, 1f)) eligibleForRecords = false;
            ActiveSeconds += Time.deltaTime;
        }

        internal void End(IslandDamageSite site)
        {
            if (!IsPlaying || site == null || !site.Condition.IsDisaster) return;
            state = SessionState.FailurePreview;
            FailureSite = site;
            if (eligibleForRecords && Mathf.Approximately(Time.timeScale, 1f))
                NewRecords = PersonalBest.Record((float)ActiveSeconds, lifecycle.CompletedCount, lifecycle.DifficultyLevel);
            FreezeGameplay();
            if (cameraFollow != null) cameraFollow.SetTarget(site.Target.Anchor);
            FailureStarted?.Invoke();
            StartCoroutine(PresentFailure());
        }

        public void Retry()
        {
            if (State == SessionState.GameOver) Leave(GamePresentation.Island);
        }

        public void ReturnToMenu()
        {
            if (State == SessionState.GameOver) Leave(GamePresentation.Menu);
        }

        public void Leave(string scene)
        {
            if (state == SessionState.Loading) return;
            state = SessionState.Loading;
            FreezeGameplay();
            GamePresentation.Load(scene, resetClock: false);
        }

        private void FreezeGameplay()
        {
            if (pauseMenu != null) pauseMenu.LockForSessionEnd();
            if (movement != null) movement.enabled = false;
            if (scanner != null) scanner.enabled = false;
            if (diagnosis != null) diagnosis.enabled = false;
            lifecycle.Coordinator.LockRequests();
            Time.timeScale = 0f;
        }

        private IEnumerator PresentFailure()
        {
            yield return new WaitForSecondsRealtime(consequenceSeconds);
            if (state != SessionState.FailurePreview) yield break;
            state = SessionState.GameOver;
            FailurePresented?.Invoke();
        }
    }
}
