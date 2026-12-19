#if RETROPICA_STANDALONE_QA
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using ReTropica.Cameras;
using ReTropica.Community;
using ReTropica.Island;
using ReTropica.Player;
using ReTropica.Presentation;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ReTropica.Tests.Standalone
{
    internal sealed class PresentationSmoke : MonoBehaviour
    {
        private string output;
        private readonly List<string> receipt = new();
        private Keyboard keyboard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Register()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-qa-result");
            if (index < 0 || index + 1 >= args.Length) return;
            var runner = new GameObject("Standalone presentation QA").AddComponent<PresentationSmoke>();
            runner.output = args[index + 1];
            DontDestroyOnLoad(runner.gameObject);
            runner.StartCoroutine(runner.Guard());
        }

        private IEnumerator Guard()
        {
            var checks = Run();
            while (true)
            {
                object next;
                try
                {
                    if (!checks.MoveNext()) yield break;
                    next = checks.Current;
                }
                catch (Exception error)
                {
                    receipt.Add(error.ToString());
                    File.WriteAllLines(output, receipt);
                    Debug.LogException(error);
                    Application.Quit(2);
                    yield break;
                }
                yield return next;
            }
        }

        private IEnumerator Run()
        {
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            keyboard = InputSystem.AddDevice<Keyboard>("Standalone presentation keyboard");
            yield return new WaitForSecondsRealtime(1.4f);

            Check(!Application.isEditor && SceneManager.GetActiveScene().name == GamePresentation.Menu, "MainMenu opens first");
            Check(GameObject.Find("Menu Presentation").GetComponents<AudioSource>().Any(a => a.loop && a.isPlaying), "Menu music playing");
            Click("Pengaturan");
            var master = GameObject.Find("Volume utama").GetComponent<Slider>();
            float earlier = master.value;
            master.value = .46f;
            Check(Mathf.Approximately(AudioListener.volume, .46f), "Master volume changes output level");
            master.value = earlier;
            Click("Kembali");
            Click("Mulai Bermain");

            float deadline = Time.realtimeSinceStartup + 12f;
            while (SceneManager.GetActiveScene().name != GamePresentation.Island && Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return new WaitForSecondsRealtime(.36f);

            var startup = FindFirstObjectByType<IslandNavigationStartup>();
            var team = FindFirstObjectByType<CommunityTeam>();
            Check(startup != null && startup.BoundWorkers == 2 && team.Members.All(x => x.Navigation.Agent.isOnNavMesh),
                "Two workers bound to the runtime NavMesh");
            var health = FindFirstObjectByType<IslandLifecycle>();
            Check(health.Health == 88 && health.CompletedCount == 0, "Fresh island with normal starting state");
            var movement = FindFirstObjectByType<PlayerMovement>();
            var controller = movement.GetComponent<CharacterController>();
            var follow = Camera.main.GetComponent<FixedAngleCameraFollow>();
            var orig = movement.transform.position;

            for (int site = 0; site < 2; site++)
            {
                Vector3 desired = site == 0 ? orig : GameObject.Find("Route Checkpoints").transform.Find("Tide Channel Approach").position;
                Position(controller, follow, desired);
                for (int i = 0; i < 30; i++) yield return null;
                var frames = new float[80];
                for (int i = 0; i < frames.Length; i++)
                {
                    yield return null;
                    frames[i] = Time.unscaledDeltaTime;
                }
                Array.Sort(frames);
                receipt.Add(string.Format(CultureInfo.InvariantCulture,
                    "PROFILE | {0} | {1}x{2} | FPS {3:F2} | p95 {4:F2} ms",
                    site == 0 ? "Village" : "Mangrove", Screen.width, Screen.height, 1f / frames.Average(), frames[75] * 1000));
            }

            Position(controller, follow, orig);
            Press(Key.W);
            yield return new WaitForSecondsRealtime(.52f);
            Press();
            Check(Vector3.Distance(movement.transform.position, orig) > .6f, "Player moved through the Input System");

            var pause = FindFirstObjectByType<PauseMenu>();
            Press(Key.Escape);
            yield return new WaitForSecondsRealtime(.21f);
            Press();
            Check(pause.IsPaused && Time.timeScale == 0f, "Escape pauses the Windows player");
            Click("Lanjutkan");
            Check(!pause.IsPaused && Time.timeScale == 1f, "Resume restores normal game time");

            var scanner = movement.GetComponent<ScanController>();
            var bridge = FindObjectsByType<ScanTarget>(FindObjectsSortMode.None).Single(t => t.Identifier == "bridge-03");
            var approach = GameObject.Find("Route Checkpoints").transform.Find("Bridge South");
            Position(controller, follow, approach.position);
            var aim = (Transform)typeof(ScanController).GetField("scannerAnchor", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(scanner);
            Vector3 forward = bridge.Anchor.position - movement.transform.position;
            forward.y = 0;
            aim.rotation = Quaternion.LookRotation(forward);
            Physics.SyncTransforms();
            yield return new WaitForSecondsRealtime(.25f);
            Press(Key.E);
            yield return new WaitForSecondsRealtime(.21f);
            Press();
            var scan = FindFirstObjectByType<ScanResultPresenter>();
            var panel = FindFirstObjectByType<ScanResultView>();
            Check(scan.State == ScanUIState.Damage && scan.DisplayedDiagnosis?.TargetId == "bridge-03" &&
                  scan.DisplayedDiagnosis?.EstimatedWorkSeconds == 20 && panel.RepairButton.interactable,
                "E opens the damaged bridge result with a 20-second repair");
            panel.RepairButton.onClick.Invoke();
            yield return new WaitForSecondsRealtime(.27f);
            var coordinator = FindFirstObjectByType<RestorationCoordinator>();
            var job = coordinator.CurrentJob;
            Check(job != null && job.Request.TargetId == "bridge-03" && job.Timer == null,
                "Repair dispatched the two workers without starting the work timer");
            deadline = Time.realtimeSinceStartup + 46f;
            while (!job.CompletedAt.HasValue && job.State != RestorationJobState.Failed && Time.realtimeSinceStartup < deadline)
                yield return null;
            Check(job.CompletedAt.HasValue && Math.Abs(job.Timer.Elapsed - 20d) < .001 && health.CompletedCount == 1,
                "Workers complete the bridge at the normal 20-second duration");

            Press(Key.Escape);
            yield return new WaitForSecondsRealtime(.24f);
            Press();
            Check(pause.IsPaused, "Pause menu available after completing work");
            receipt.Add("RESULT | PASS | UI Exit invoked");
            File.WriteAllLines(output, receipt);
            InputSystem.RemoveDevice(keyboard);
            Click("Keluar");
        }

        private void Check(bool passed, string name)
        {
            if (!passed) throw new InvalidOperationException(name);
            receipt.Add("PASS | " + name);
        }

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        private static void Click(string label) => GameObject.Find(label).GetComponent<Button>().onClick.Invoke();

        private static void Position(CharacterController actor, FixedAngleCameraFollow follow, Vector3 destination)
        {
            actor.enabled = false;
            actor.transform.position = destination + Vector3.up * .05f;
            actor.enabled = true;
            Physics.SyncTransforms();
            follow.SnapToTarget();
        }
    }
}
#endif
