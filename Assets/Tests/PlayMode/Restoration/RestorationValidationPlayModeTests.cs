#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Community;
using ReTropica.Diagnosis;
using ReTropica.Player;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ReTropica.Tests
{
    public sealed class RestorationValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Restoration_Validation.unity";
        private readonly List<RestorationCompletion> completions = new();
        private readonly List<RestorationJobState> stages = new();
        private RestorationCoordinator coordinator;
        private CommunityTeam team;
        private ScreenFixture ui;
        private PlayerMovement player;
        private ScanController scanController;
        private ScanTarget[] targets;
        private Keyboard keyboard;
        private float oldTimeScale;
        private float oldStep;
        private int oldRate;
        private int oldVSync;
        private bool oldBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldTimeScale = Time.timeScale;
            oldStep = Time.captureDeltaTime;
            oldRate = Application.targetFrameRate;
            oldVSync = QualitySettings.vSyncCount;
            oldBackground = Application.runInBackground;
            Time.timeScale = 4f;
            Time.captureDeltaTime = 1f / 60f;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            coordinator = Object.FindFirstObjectByType<RestorationCoordinator>();
            team = Object.FindFirstObjectByType<CommunityTeam>();
            player = Object.FindFirstObjectByType<PlayerMovement>();
            scanController = player.GetComponent<ScanController>();
            targets = Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None);
            ui = new ScreenFixture();
            completions.Clear();
            stages.Clear();
            coordinator.JobChanged += RecordStage;
            coordinator.WorkCompleted += RecordCompletion;
            keyboard = InputSystem.AddDevice<Keyboard>("RestorationTestKeyboard");
            yield return Settle();
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (coordinator != null)
            {
                coordinator.JobChanged -= RecordStage;
                coordinator.WorkCompleted -= RecordCompletion;
            }
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            Time.timeScale = oldTimeScale;
            Time.captureDeltaTime = oldStep;
            Application.targetFrameRate = oldRate;
            QualitySettings.vSyncCount = oldVSync;
            Application.runInBackground = oldBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator OneTeamCompletesLightMediumAndSevereInOneSessionWithoutChangingTheSites()
        {
            var workers = team.Members.ToArray();
            var environment = targets.SelectMany(target => target.RelatedObjects)
                .Where(root => root != null)
                .SelectMany(root => root.GetComponentsInChildren<Collider>(true)).Distinct()
                .Select(collider => (collider, collider.enabled, collider.bounds))
                .ToArray();
            var expected = new[]
            {
                (id: "culvert-04", severity: DamageSeverity.Light, seconds: 10),
                (id: "bridge-03", severity: DamageSeverity.Medium, seconds: 20),
                (id: "mangrove-05", severity: DamageSeverity.Severe, seconds: 30)
            };

            for (var index = 0; index < expected.Length; index++)
            {
                var sample = expected[index];
                stages.Clear();
                yield return Accept(sample.id);
                var job = coordinator.CurrentJob;
                Assert.That(job.Timer, Is.Null, "Repair must not start the countdown.");
                Assert.That(ui.WorkSection.activeInHierarchy, Is.False);
                Assert.That(team.AssignmentCount, Is.EqualTo(index + 1));
                yield return WaitForWork(job);
                var timer = job.Timer;
                Assert.That(timer.DurationSeconds, Is.EqualTo(sample.seconds));
                Assert.That(timer.StartedAt, Is.GreaterThan(job.RequestedAt));
                Assert.That(team.State, Is.EqualTo(CommunityTeamState.ReadyToRestore));
                Assert.That(workers.All(villager => villager.GetComponent<RestorationWorkMotion>().IsWorking), Is.True);
                Assert.That(ui.Workers.text, Is.EqualTo("2 warga bekerja"));
                Assert.That(ui.Activity.text, Is.EqualTo(job.Worksite.Activity.ActivityName));
                Assert.That(stages, Does.Contain(RestorationJobState.Traveling));
                Assert.That(stages, Does.Contain(RestorationJobState.Gathering));

                var seen = timer.Elapsed;
                while (!job.CompletedAt.HasValue && Time.timeAsDouble - timer.StartedAt < sample.seconds + 2d)
                {
                    Assert.That(job.State, Is.EqualTo(RestorationJobState.Working));
                    Assert.That(timer.Elapsed, Is.GreaterThanOrEqualTo(seen));
                    Assert.That(timer.Progress, Is.InRange(0f, 1f));
                    Assert.That(timer.Remaining, Is.GreaterThanOrEqualTo(0d));
                    Assert.That(ui.Fill.fillAmount, Is.EqualTo(timer.Progress).Within(0.0001f));
                    Assert.That(ui.Remaining.text, Is.EqualTo($"{Mathf.CeilToInt((float)timer.Remaining)} dtk"));
                    seen = timer.Elapsed;
                    yield return null;
                }

                Assert.That(job.CompletedAt, Is.Not.Null);
                var actual = job.CompletedAt.Value - timer.StartedAt;
                Assert.That(actual, Is.InRange(sample.seconds, sample.seconds + (double)Time.deltaTime + .002d));
                Assert.That(timer.Progress, Is.EqualTo(1f));
                Assert.That(timer.Remaining, Is.EqualTo(0d));
                Assert.That(ui.Heading.text, Is.EqualTo("Pekerjaan selesai"));
                Assert.That(ui.Remaining.text, Is.EqualTo("0 dtk"));
                Assert.That(completions.Count, Is.EqualTo(index + 1));
                Assert.That(completions[^1].TargetId, Is.EqualTo(sample.id));
                Assert.That(coordinator.TryGetCompletion(sample.id, out var recorded), Is.True);
                Assert.That(recorded.WorkSeconds, Is.EqualTo(sample.seconds));
                Assert.That(job.State, Is.EqualTo(RestorationJobState.Returning));
                Assert.That(workers.All(villager => !villager.GetComponent<RestorationWorkMotion>().IsWorking), Is.True);
                Assert.That(Target(sample.id).GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(sample.severity));

                yield return WaitUntil(() => coordinator.CurrentJob == null && team.State == CommunityTeamState.Available, 55d);
                Assert.That(job.ReturnedAt.Value, Is.GreaterThan(job.CompletedAt.Value));
                Assert.That(workers, Is.EqualTo(team.Members.ToArray()));
                Assert.That(completions.Count, Is.EqualTo(index + 1));
                var locale = System.Globalization.CultureInfo.InvariantCulture;
                TestContext.WriteLine(string.Format(locale,
                    "SEQUENCE | {0} | travel={1:F3}s | work={2:F3}s | return={3:F3}s | frames at endpoint={4:F4}s",
                    sample.id, timer.StartedAt - job.RequestedAt, actual, job.ReturnedAt.Value - job.CompletedAt.Value, Time.deltaTime));
                yield return Scan(sample.id);
                Assert.That(ui.Presenter.State, Is.EqualTo(ScanUIState.Notice));
                Assert.That(ui.ScanNotice, Is.EqualTo("Pekerjaan selesai"));
                Assert.That(ui.ScanView.RepairButton.gameObject.activeInHierarchy, Is.False);
                Assert.That(coordinator.TryAccept(job.Request), Is.EqualTo(RestorationAcceptance.AlreadyAccepted));
            }

            Assert.That(coordinator.CompletedCount, Is.EqualTo(3));
            Assert.That(team.AssignmentCount, Is.EqualTo(3));
            Assert.That(Object.FindObjectsByType<VillagerController>(FindObjectsSortMode.None), Has.Length.EqualTo(2));
            foreach (var before in environment)
            {
                Assert.That(before.collider.enabled, Is.EqualTo(before.enabled));
                Assert.That(before.collider.bounds, Is.EqualTo(before.bounds));
            }
        }

        [UnityTest]
        public IEnumerator DuplicateReadyAndScanCannotStartAnotherTimerWhileExplorationContinues()
        {
            yield return Accept("culvert-04");
            var job = coordinator.CurrentJob;
            yield return WaitForWork(job);
            var timer = job.Timer;
            typeof(RestorationCoordinator).GetMethod("OnTeamReady", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(coordinator, new object[] { job.Request, job.Worksite.NavigationSite });
            Assert.That(job.Timer, Is.SameAs(timer));
            Assert.That(coordinator.TryAccept(job.Request), Is.EqualTo(RestorationAcceptance.AlreadyAccepted));

            var worker = team.Members[0];
            var armPose = worker.ToolAnchor.localRotation;
            yield return new WaitForSeconds(0.33f);
            Assert.That(Quaternion.Angle(armPose, worker.ToolAnchor.localRotation), Is.GreaterThan(2f));
            yield return Scan("culvert-04");
            Assert.That(ui.ScanNotice, Is.EqualTo("Gotong royong berlangsung"));
            Assert.That(ui.ScanView.RepairButton.gameObject.activeInHierarchy, Is.False);
            yield return Press(Key.Escape);

            var elapsedBefore = timer.Elapsed;
            yield return Scan("bridge-03");
            Assert.That(ui.Presenter.State, Is.EqualTo(ScanUIState.Damage));
            yield return Press(Key.Enter);
            Assert.That(ui.ScanNotice, Is.EqualTo("Tim sedang tidak tersedia"));
            Assert.That(coordinator.CurrentJob, Is.SameAs(job));
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            Assert.That(ui.Heading.text, Is.EqualTo("Gotong royong berlangsung"));
            var position = player.transform.position;
            player.enabled = true;
            player.GetComponent<PlayerVisualOrientation>().enabled = true;
            SetKeys(Key.LeftArrow);
            yield return new WaitForSeconds(0.73f);
            SetKeys();
            yield return Settle();
            Assert.That(Vector3.Distance(position, player.transform.position), Is.GreaterThan(0.5f));
            Assert.That(timer.Elapsed, Is.GreaterThan(elapsedBefore + 0.5d));
            Assert.That(Vector3.Distance(player.transform.position, job.Request.Target.transform.Find("Approach").position),
                Is.GreaterThan(scanController.Radius));
            yield return WaitUntil(() => completions.Count == 1, 15d);
            Assert.That(completions[0].TargetId, Is.EqualTo("culvert-04"));
        }

        [UnityTest]
        public IEnumerator TimerPausesAndRemainsStableAcrossCaptureTimesteps()
        {
            yield return Accept("culvert-04");
            var job = coordinator.CurrentJob;
            yield return WaitForWork(job);
            var timer = job.Timer;
            yield return new WaitForSeconds(1.2f);
            Time.timeScale = 0f;
            yield return Settle();
            var pausedAt = timer.Elapsed;
            var pausedProgress = ui.Fill.fillAmount;
            var pausedPose = team.Members[0].ToolAnchor.localRotation;
            yield return new WaitForSecondsRealtime(0.35f);
            Assert.That(timer.Elapsed, Is.EqualTo(pausedAt));
            Assert.That(ui.Fill.fillAmount, Is.EqualTo(pausedProgress));
            Assert.That(team.Members[0].ToolAnchor.localRotation, Is.EqualTo(pausedPose));
            Time.timeScale = 4f;

            var sample = timer.Elapsed;
            var frame = 0;
            while (!job.CompletedAt.HasValue)
            {
                Time.captureDeltaTime = frame++ % 2 == 0 ? 1f / 30f : 1f / 90f;
                yield return null;
                Assert.That(timer.Elapsed, Is.GreaterThanOrEqualTo(sample));
                sample = timer.Elapsed;
                Assert.That(frame, Is.LessThan(450));
            }

            var finish = job.CompletedAt.Value - timer.StartedAt;
            Assert.That(finish, Is.InRange(10d, 10d + 4d / 30d + .002d));
            Assert.That(completions, Has.Count.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DisabledTargetCancelsWorkAndCanBeRetriedAfterRecovery()
        {
            yield return Accept("bridge-03");
            var job = coordinator.CurrentJob;
            yield return WaitForWork(job);
            var target = job.Request.Target;
            target.enabled = false;
            yield return CheckFailedAndReturned(job);
            target.enabled = true;
            yield return Accept("bridge-03");
            Assert.That(coordinator.CurrentJob, Is.Not.SameAs(job));
            Assert.That(team.AssignmentCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator InactiveWorkerCancelsWorkAndRejoinsTheTeamAfterBeingEnabled()
        {
            yield return Accept("bridge-03");
            var job = coordinator.CurrentJob;
            yield return WaitForWork(job);
            var worker = team.Members[0];
            worker.Navigation.Agent.enabled = false;
            yield return Settle();
            Assert.That(job.State, Is.EqualTo(RestorationJobState.Failed));
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Unavailable));
            Assert.That(ui.Heading.text, Is.EqualTo("Restorasi gagal"));
            Assert.That(coordinator.CompletedCount, Is.Zero);
            worker.Navigation.Agent.enabled = true;
            yield return CheckFailedAndReturned(job);
        }

        [UnityTest]
        public IEnumerator InvalidWorkerPositionAndUnavailableWorksiteCancelTheirJobs()
        {
            yield return Accept("bridge-03");
            var displaced = coordinator.CurrentJob;
            yield return WaitForWork(displaced);
            var site = displaced.Worksite.NavigationSite;
            Assert.That(team.Members[0].Navigation.Agent.Warp(site.Approach.position), Is.True,
                "Fixture displaces a worker to a dry point to exercise the position guard.");
            yield return CheckFailedAndReturned(displaced);

            yield return Accept("bridge-03");
            var unavailable = coordinator.CurrentJob;
            yield return WaitForWork(unavailable);
            site.SetAvailable(false);
            yield return CheckFailedAndReturned(unavailable);
            Assert.That(team.AssignmentCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator NoHomePathUsesTheVillageFallbackWithoutUndoingCompletion()
        {
            yield return Accept("bridge-03");
            var job = coordinator.CurrentJob;
            yield return WaitForWork(job);
            var villager = team.Members[0];
            var binding = new SerializedObject(villager);
            var home = (Transform)binding.FindProperty("home").objectReferenceValue;
            var fallback = (Transform)binding.FindProperty("dailyActivity").objectReferenceValue;
            home.position = new Vector3(1000f, -4f, 1000f);
            yield return WaitUntil(() => coordinator.CurrentJob == null && team.State == CommunityTeamState.Available, 60d);
            Assert.That(Vector3.Distance(villager.transform.position, fallback.position), Is.LessThan(0.38f));
            Assert.That(coordinator.TryGetCompletion("bridge-03", out _), Is.True);
            Assert.That(completions, Has.Count.EqualTo(1));
            Assert.That(job.ReturnedAt, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator DestroyedTargetAndSceneReloadDoNotCarryAWorkingReservationIntoTheNewScene()
        {
            yield return Accept("bridge-03");
            var replaced = coordinator.CurrentJob;
            yield return WaitForWork(replaced);
            Object.Destroy(replaced.Request.Target.gameObject);
            yield return CheckFailedAndReturned(replaced);

            yield return Accept("culvert-04");
            yield return WaitForWork(coordinator.CurrentJob);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return Settle();
            var loaded = Object.FindFirstObjectByType<RestorationCoordinator>();
            var loadedTeam = Object.FindFirstObjectByType<CommunityTeam>();
            Assert.That(loaded, Is.Not.SameAs(coordinator));
            Assert.That(loaded.CurrentJob, Is.Null);
            Assert.That(loaded.CompletedCount, Is.Zero);
            Assert.That(loadedTeam.AssignmentCount, Is.Zero);
            Assert.That(loadedTeam.State, Is.EqualTo(CommunityTeamState.Available));
        }

        private void RecordStage(RestorationJob job)
        {
            if (job != null)
            {
                stages.Add(job.State);
            }
        }

        private void RecordCompletion(RestorationCompletion summary)
        {
            Assert.That(coordinator.TryGetCompletion(summary.TargetId, out var recorded), Is.True);
            Assert.That(recorded.CompletedAt, Is.EqualTo(summary.CompletedAt));
            Assert.That(coordinator.CurrentJob.State, Is.EqualTo(RestorationJobState.Completed));
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.ReadyToRestore));
            completions.Add(summary);
        }

        private IEnumerator CheckFailedAndReturned(RestorationJob job)
        {
            yield return Settle();
            Assert.That(job.State, Is.EqualTo(RestorationJobState.Failed));
            Assert.That(job.CompletedAt, Is.Null);
            Assert.That(coordinator.TryGetCompletion(job.Request.TargetId, out _), Is.False);
            Assert.That(team.Members.All(worker => !worker.GetComponent<RestorationWorkMotion>().IsWorking), Is.True);
            var elapsed = job.Timer.Elapsed;
            yield return WaitUntil(() => coordinator.CurrentJob == null && team.State == CommunityTeamState.Available, 55d);
            Assert.That(job.Timer.Elapsed, Is.EqualTo(elapsed));
            Assert.That(completions, Is.Empty);
        }

        private IEnumerator WaitForWork(RestorationJob job)
        {
            var seenTravel = false;
            var end = Time.timeAsDouble + 45d;
            while (job.State != RestorationJobState.Working && Time.timeAsDouble < end)
            {
                Assert.That(job.State, Is.Not.EqualTo(RestorationJobState.Failed), job.FailureReason);
                Assert.That(job.Timer, Is.Null);
                seenTravel |= job.State == RestorationJobState.Traveling;
                yield return null;
            }
            Assert.That(job.State, Is.EqualTo(RestorationJobState.Working));
            Assert.That(seenTravel, Is.True);
            Assert.That(team.Members.All(worker => worker.State == VillagerState.ReadyToRestore), Is.True);
        }

        private IEnumerator Accept(string id)
        {
            yield return Scan(id);
            Assert.That(ui.Presenter.DisplayedDiagnosis.Value.TargetId, Is.EqualTo(id));
            yield return Press(Key.Enter);
            Assert.That(ui.Presenter.State, Is.EqualTo(ScanUIState.Confirmed), ui.ScanNotice);
            Assert.That(coordinator.CurrentJob?.Request.TargetId, Is.EqualTo(id));
        }

        private IEnumerator Scan(string id)
        {
            var target = Target(id);
            var capsule = player.GetComponent<CharacterController>();
            player.enabled = false;
            player.GetComponent<PlayerVisualOrientation>().enabled = false;
            capsule.enabled = false;
            player.transform.position = target.transform.Find("Approach").position - Vector3.up * 0.915f;
            player.transform.Find("Visual Pivot").rotation = Quaternion.LookRotation(
                Vector3.ProjectOnPlane(target.Anchor.position - player.transform.position, Vector3.up));
            capsule.enabled = true;
            Physics.SyncTransforms();
            Camera.main.GetComponent<FixedAngleCameraFollow>().SnapToTarget();
            yield return Settle();
            Assert.That(scanController.Focus, Is.EqualTo(target));
            yield return Press(Key.E);
        }

        private ScanTarget Target(string id) => targets.Single(target => target.Identifier == id);

        private IEnumerator Press(Key key)
        {
            SetKeys(key);
            yield return Settle();
            SetKeys();
            yield return Settle();
        }

        private static IEnumerator WaitUntil(Func<bool> condition, double seconds)
        {
            var end = Time.timeAsDouble + seconds;
            while (!condition() && Time.timeAsDouble < end)
            {
                yield return null;
            }
            Assert.That(condition(), Is.True, "Timed out waiting for the restoration stage or team availability.");
        }

        private static IEnumerator Settle()
        {
            yield return null;
            yield return null;
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private sealed class ScreenFixture
        {
            internal ScreenFixture()
            {
                Presenter = Object.FindFirstObjectByType<ScanResultPresenter>();
                ScanView = Object.FindFirstObjectByType<ScanResultView>();
                var panel = ScanView.transform.Find("Community Status/Team Status");
                Heading = panel.Find("Team Heading").GetComponent<Text>();
                WorkSection = panel.Find("Work Progress").gameObject;
                Workers = WorkSection.transform.Find("Workers").GetComponent<Text>();
                Activity = WorkSection.transform.Find("Activity").GetComponent<Text>();
                Remaining = WorkSection.transform.Find("Remaining").GetComponent<Text>();
                Fill = WorkSection.transform.Find("Track/Fill").GetComponent<Image>();
            }

            internal ScanResultPresenter Presenter { get; }
            internal ScanResultView ScanView { get; }
            internal Text Heading { get; }
            internal GameObject WorkSection { get; }
            internal Text Workers { get; }
            internal Text Activity { get; }
            internal Text Remaining { get; }
            internal Image Fill { get; }
            internal string ScanNotice => ScanView.Panel.Find("Viewport/Reading/Target Name").GetComponent<Text>().text;
        }
    }
}
#endif
