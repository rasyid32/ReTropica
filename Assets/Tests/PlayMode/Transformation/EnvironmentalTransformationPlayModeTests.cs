#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Community;
using ReTropica.Diagnosis;
using ReTropica.Player;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using ReTropica.Transformation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ReTropica.Tests
{
    public sealed class EnvironmentalTransformationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/EnvironmentalTransformation_Validation.unity";
        private static readonly (string Id, DamageSeverity Severity, int Seconds, string Status)[] Sites =
        {
            ("culvert-04", DamageSeverity.Light, 10, "Lingkungan sehat"),
            ("bridge-03", DamageSeverity.Medium, 20, "Infrastruktur telah dipulihkan"),
            ("mangrove-05", DamageSeverity.Severe, 30, "Lokasi telah direstorasi")
        };

        private readonly List<RestorationCompletion> completions = new();
        private RestorationCoordinator coordinator;
        private CommunityTeam team;
        private PlayerMovement player;
        private ScanController scanner;
        private ScanResultPresenter presenter;
        private ScanResultView view;
        private Keyboard keyboard;
        private float oldTimeScale;
        private float oldStep;
        private int oldRate;
        private int oldSync;
        private bool oldBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldTimeScale = Time.timeScale;
            oldStep = Time.captureDeltaTime;
            oldRate = Application.targetFrameRate;
            oldSync = QualitySettings.vSyncCount;
            oldBackground = Application.runInBackground;
            Time.timeScale = 4f;
            Time.captureDeltaTime = 1f / 60f;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;
            yield return LoadValidation();
            completions.Clear();
            keyboard = InputSystem.AddDevice<Keyboard>("TransformationTestKeyboard");
            coordinator.WorkCompleted += RecordCompletion;
            yield return Settle();
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (coordinator != null)
            {
                coordinator.WorkCompleted -= RecordCompletion;
            }
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            Time.timeScale = oldTimeScale;
            Time.captureDeltaTime = oldStep;
            Application.targetFrameRate = oldRate;
            QualitySettings.vSyncCount = oldSync;
            Application.runInBackground = oldBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator OneTeamRestoresThreeSitesAfterPhysicalMilestonesAndRescansThemInOneSession()
        {
            var villagers = team.Members.ToArray();
            for (var index = 0; index < Sites.Length; index++)
            {
                var sample = Sites[index];
                var site = Site(sample.Id);
                var config = new SerializedObject(site);
                var before = Branch(config, "beforeCompletion");
                var final = Branch(config, "restoredOnly");
                var target = site.Target;
                var anchor = target.Anchor;
                var condition = target.GetComponent<EnvironmentalCondition>();
                var originalProfile = condition.Profile;
                Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Damaged));
                Assert.That(before.activeSelf, Is.True);
                Assert.That(final.activeSelf, Is.False);
                CheckMilestones(config, 0);
                yield return Scan(target);
                var diagnosis = presenter.DisplayedDiagnosis.Value;
                Assert.That(diagnosis.Severity, Is.EqualTo(sample.Severity));
                Assert.That(diagnosis.EstimatedWorkSeconds, Is.EqualTo(sample.Seconds));
                yield return Confirm();
                var job = coordinator.CurrentJob;
                Assert.That(job.Timer, Is.Null);
                Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Damaged));
                CheckMilestones(config, 0);
                yield return Until(() => job.State == RestorationJobState.Working);
                Assert.That(team.Members.All(w => w.State == VillagerState.ReadyToRestore), Is.True);
                Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Restoring));
                CheckMilestones(config, 0);

                for (var step = 1; step <= 3; step++)
                {
                    var threshold = step * .25f;
                    yield return Until(() => job.Timer.Progress >= threshold);
                    Assert.That(job.Timer.Progress, Is.LessThan(threshold + .02f));
                    Assert.That(site.AppliedMilestones, Is.EqualTo(step));
                    CheckMilestones(config, step);
                    Assert.That(final.activeSelf, Is.False);
                    Assert.That(condition.CurrentSeverity, Is.EqualTo(sample.Severity));
                    Assert.That(coordinator.CompletedCount, Is.EqualTo(index));
                }

                yield return Until(() => job.CompletedAt.HasValue);
                Assert.That(job.CompletedAt.Value - job.Timer.StartedAt,
                    Is.InRange(sample.Seconds, sample.Seconds + (double)Time.deltaTime + .001));
                Assert.That(completions.Count, Is.EqualTo(index + 1));
                Assert.That(before.activeSelf, Is.False);
                Assert.That(final.activeSelf, Is.True);
                Assert.That(condition.Profile, Is.SameAs(originalProfile));
                Assert.That(target.Anchor, Is.SameAs(anchor));
                Assert.That(target.Identifier, Is.EqualTo(sample.Id));
                Assert.That(job.Timer.Remaining, Is.Zero);

                // Replaying the commit acknowledges the same payload without changing geometry or emitting another event.
                var effect = (IRestorationCompletionEffect)site;
                Assert.That(effect.TryApply(completions[index]), Is.True);
                foreach (var other in Sites.Where(other => other.Id != sample.Id))
                {
                    var otherSite = Site(other.Id);
                    Assert.That(((IRestorationCompletionEffect)otherSite).TryApply(completions[index]), Is.False);
                    var expected = Array.FindIndex(Sites, entry => entry.Id == other.Id) < index ? DamageSeverity.Healthy : other.Severity;
                    Assert.That(otherSite.Target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(expected));
                }

                yield return Scan(target);
                Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
                var restored = presenter.DisplayedDiagnosis.Value;
                Assert.That(restored.Severity, Is.EqualTo(DamageSeverity.Healthy));
                Assert.That(restored.EstimatedWorkSeconds, Is.Zero);
                Assert.That(restored.StatusLabel, Is.EqualTo(sample.Status));
                Assert.That(restored.ProblemDescription, Is.Not.EqualTo(diagnosis.ProblemDescription));
                Assert.That(restored.Recommendation, Is.EqualTo("Tidak diperlukan restorasi."));
                Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
                Assert.That(coordinator.TryAccept(job.Request), Is.EqualTo(RestorationAcceptance.AlreadyAccepted));
                yield return Press(Key.Enter);
                Assert.That(team.AssignmentCount, Is.EqualTo(index + 1));
                yield return Until(() => team.State == CommunityTeamState.Available);
                CollectionAssert.AreEqual(villagers, team.Members);
                Debug.Log(FormattableString.Invariant(
                    $"TRANSFORM | {sample.Id} | travel={job.Timer.StartedAt - job.RequestedAt:F3}s | work={job.CompletedAt.Value - job.Timer.StartedAt:F3}s | return={job.ReturnedAt.Value - job.CompletedAt.Value:F3}s"));
            }

            Assert.That(coordinator.CompletedCount, Is.EqualTo(3));
            yield return Scan(Target("seedbed-01"));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(presenter.DisplayedDiagnosis.Value.ProblemDescription, Is.EqualTo("Bibit tumbuh dengan baik."));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
        }

        [UnityTest]
        public IEnumerator DisabledWorkerRollsBackVisibleChangesAndTheSameTargetCanBeRepairedAgain()
        {
            var site = Site("culvert-04");
            var config = new SerializedObject(site);
            yield return Scan(site.Target);
            yield return Confirm();
            var job = coordinator.CurrentJob;
            yield return Until(() => site.AppliedMilestones == 2);
            team.Members[0].enabled = false;
            yield return Until(() => job.State == RestorationJobState.Failed);
            AssertDamaged(site, config, DamageSeverity.Light);
            team.Members[0].enabled = true;
            yield return Until(() => team.State == CommunityTeamState.Available);
            yield return Scan(site.Target);
            yield return Confirm();
            yield return Until(() => site.State == EnvironmentalVisualState.Restored);
            Assert.That(completions.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator UnavailableFinalGeometryRejectsCompletionWithoutLedgerEntryAndAllowsRetry()
        {
            var site = Site("culvert-04");
            var config = new SerializedObject(site);
            var restoredRoot = Branch(config, "restoredOnly");
            yield return Scan(site.Target);
            yield return Confirm();
            var job = coordinator.CurrentJob;
            yield return Until(() => site.AppliedMilestones == 2);
            config.FindProperty("restoredOnly").objectReferenceValue = null;
            config.ApplyModifiedPropertiesWithoutUndo();
            yield return Until(() => job.State == RestorationJobState.Failed);
            Assert.That(job.Timer.Remaining, Is.Zero);
            Assert.That(job.CompletedAt, Is.Null);
            Assert.That(restoredRoot.activeSelf, Is.False);
            config.FindProperty("restoredOnly").objectReferenceValue = restoredRoot;
            config.ApplyModifiedPropertiesWithoutUndo();
            AssertDamaged(site, config, DamageSeverity.Light);
            yield return Until(() => team.State == CommunityTeamState.Available);
            yield return Scan(site.Target);
            yield return Confirm();
            yield return Until(() => site.State == EnvironmentalVisualState.Restored);
            Assert.That(completions.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator BridgeFinishesOffCameraWhileThePlayerWalksAndScansAndKeepsCollisionAndReturnPath()
        {
            var site = Site("bridge-03");
            var config = new SerializedObject(site);
            var temporaryRail = Branch(config, "beforeCompletion").GetComponentInChildren<BoxCollider>(true);
            var repairedRail = Branch(config, "restoredOnly").GetComponentInChildren<BoxCollider>(true);
            var approach = site.Target.transform.Find("Approach").position;
            var exit = site.Target.transform.Find("Future access threshold - bridge deck").position + new Vector3(.7f,0,1.4f);
            var bounds = temporaryRail.bounds;
            var initialTriangles = NavMesh.CalculateTriangulation().indices.Length;
            var path = new NavMeshPath();
            NavMesh.SamplePosition(approach, out var start, 2f, NavMesh.AllAreas);
            NavMesh.SamplePosition(exit, out var end, 2f, NavMesh.AllAreas);
            Assert.That(NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path), Is.True);
            Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete));
            Assert.That(Physics.Raycast(site.Target.Anchor.position + Vector3.up * 2, Vector3.down, out var deck, 4f), Is.True);
            Assert.That(deck.collider.name, Is.EqualTo("Continuous Walk Surface"));

            yield return Scan(site.Target);
            yield return Confirm();
            var job = coordinator.CurrentJob;
            yield return Until(() => site.State == EnvironmentalVisualState.Restoring);
            yield return Scan(site.Target);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Notice));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
            var fill = view.transform.Find("Community Status/Team Status/Work Progress/Track/Fill").GetComponent<Image>();
            Assert.That(fill.fillAmount, Is.EqualTo(job.Timer.Progress).Within(.0001f));

            player.enabled = true;
            var original = player.transform.position;
            SetKeys(Key.S);
            yield return Until(() => Vector3.Distance(player.transform.position, original) > 4f, 8d);
            SetKeys();
            yield return Scan(Target("seedbed-01"));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            var projected = Camera.main.WorldToViewportPoint(site.Target.Anchor.position);
            Assert.That(projected.x < 0 || projected.x > 1 || projected.y < 0 || projected.y > 1 || projected.z <= 0, Is.True);
            Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Restoring));
            yield return Until(() => site.State == EnvironmentalVisualState.Restored);
            yield return null;
            Assert.That(temporaryRail.gameObject.activeInHierarchy, Is.False);
            Assert.That(repairedRail.gameObject.activeInHierarchy, Is.True);
            Assert.That(Vector3.Distance(repairedRail.bounds.center, bounds.center), Is.LessThan(.001f));
            Assert.That(Vector3.Distance(repairedRail.bounds.size, bounds.size), Is.LessThan(.001f));
            Assert.That(NavMesh.CalculateTriangulation().indices.Length, Is.EqualTo(initialTriangles));
            Assert.That(NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path), Is.True);
            Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete));
            Assert.That(Physics.Raycast(site.Target.Anchor.position + Vector3.up * 2, Vector3.down, out var after, 4f), Is.True);
            Assert.That(after.collider, Is.SameAs(deck.collider));
            yield return Until(() => team.State == CommunityTeamState.Available);

            var south = GameObject.Find("Bridge South").transform.position;
            var north = GameObject.Find("Bridge North").transform.position;
            var alongBridge = Vector3.ProjectOnPlane(north - south, Vector3.up).normalized;
            PlacePlayer(south + Vector3.up * .035f);
            SetKeys(Key.W);
            var minimumHeight = player.transform.position.y;
            var elapsed = Time.timeAsDouble + 5d;
            while (Vector3.Dot(north - player.transform.position, alongBridge) > .30f && Time.timeAsDouble < elapsed)
            {
                minimumHeight = Mathf.Min(minimumHeight, player.transform.position.y);
                yield return null;
            }
            SetKeys();
            Assert.That(Vector3.Distance(north, player.transform.position), Is.LessThan(.5f));
            Assert.That(minimumHeight, Is.GreaterThan(-.10f));

            var edgeProbe = GameObject.Find("Bridge Edge Probe").transform.position;
            var acrossBridge = Vector3.Cross(Vector3.up, alongBridge);
            PlacePlayer(edgeProbe + Vector3.up * .035f);
            SetKeys(Key.D);
            yield return Until(() => Vector3.Dot(player.transform.position - edgeProbe, acrossBridge) > 1f, 2d);
            var holdUntil = Time.timeAsDouble + .75d;
            yield return Until(() => Time.timeAsDouble >= holdUntil, 2d);
            SetKeys();
            var edgeDistance = Vector3.Dot(player.transform.position - edgeProbe, acrossBridge);
            Assert.That(edgeDistance, Is.InRange(1.00f, 1.41f));
            Assert.That(player.IsGrounded, Is.True);
            Debug.Log(FormattableString.Invariant($"BRIDGE | deck={deck.collider.name} | NavMesh={initialTriangles / 3} triangles | complete path before and after | player crossed and stopped at rail, lateral {edgeDistance:F3}m"));
        }

        [UnityTest]
        public IEnumerator ReloadClearsTheRestoredConditionAndCompletionLedgerForANewSession()
        {
            var site = Site("culvert-04");
            yield return Scan(site.Target);
            yield return Confirm();
            yield return Until(() => site.State == EnvironmentalVisualState.Restored);
            Assert.That(coordinator.CompletedCount, Is.EqualTo(1));
            yield return LoadValidation();
            var reloaded = Site("culvert-04");
            Assert.That(coordinator.CompletedCount, Is.Zero);
            Assert.That(reloaded.State, Is.EqualTo(EnvironmentalVisualState.Damaged));
            Assert.That(reloaded.Target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(DamageSeverity.Light));
            CheckMilestones(new SerializedObject(reloaded), 0);
            yield return Scan(reloaded.Target);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            Assert.That(view.RepairButton.IsInteractable(), Is.True);
        }

        private void RecordCompletion(RestorationCompletion completion)
        {
            var site = Site(completion.TargetId);
            Assert.That(coordinator.TryGetCompletion(completion.TargetId, out var recorded), Is.True);
            Assert.That(recorded.CompletedAt, Is.EqualTo(completion.CompletedAt));
            Assert.That(coordinator.CurrentJob.State, Is.EqualTo(RestorationJobState.Completed));
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.ReadyToRestore));
            Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Restored));
            Assert.That(site.Target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(DamageSeverity.Healthy));
            completions.Add(completion);
        }

        private void AssertDamaged(EnvironmentalTransformation site, SerializedObject config, DamageSeverity severity)
        {
            Assert.That(site.State, Is.EqualTo(EnvironmentalVisualState.Damaged));
            Assert.That(site.Target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(severity));
            Assert.That(Branch(config, "beforeCompletion").activeSelf, Is.True);
            Assert.That(Branch(config, "restoredOnly").activeSelf, Is.False);
            CheckMilestones(config, 0);
            Assert.That(coordinator.CompletedCount, Is.Zero);
            Assert.That(completions, Is.Empty);
        }

        private static void CheckMilestones(SerializedObject config, int reached)
        {
            var steps = config.FindProperty("milestones");
            Assert.That(steps.arraySize, Is.EqualTo(3));
            for (var index = 0; index < steps.arraySize; index++)
            {
                var step = steps.GetArrayElementAtIndex(index);
                var before = (GameObject)step.FindPropertyRelative("before").objectReferenceValue;
                var after = (GameObject)step.FindPropertyRelative("after").objectReferenceValue;
                Assert.That(before.GetComponentsInChildren<Renderer>(true).Length, Is.GreaterThan(0));
                Assert.That(after.GetComponentsInChildren<Renderer>(true).Length, Is.GreaterThan(0));
                Assert.That(before.activeSelf, Is.EqualTo(index >= reached));
                Assert.That(after.activeSelf, Is.EqualTo(index < reached));
            }
        }

        private IEnumerator LoadValidation()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            coordinator = Object.FindFirstObjectByType<RestorationCoordinator>();
            team = Object.FindFirstObjectByType<CommunityTeam>();
            player = Object.FindFirstObjectByType<PlayerMovement>();
            scanner = player.GetComponent<ScanController>();
            presenter = Object.FindFirstObjectByType<ScanResultPresenter>();
            view = Object.FindFirstObjectByType<ScanResultView>();
        }

        private static GameObject Branch(SerializedObject config, string field) =>
            (GameObject)config.FindProperty(field).objectReferenceValue;

        private static EnvironmentalTransformation Site(string id) =>
            Object.FindObjectsByType<EnvironmentalTransformation>(FindObjectsSortMode.None).Single(s => s.Target.Identifier == id);

        private static ScanTarget Target(string id) =>
            Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None).Single(t => t.Identifier == id);

        private IEnumerator Scan(ScanTarget target)
        {
            var capsule = player.GetComponent<CharacterController>();
            player.enabled = false;
            player.GetComponent<PlayerVisualOrientation>().enabled = false;
            capsule.enabled = false;
            player.transform.position = target.transform.Find("Approach").position - Vector3.up * .915f;
            player.transform.Find("Visual Pivot").rotation = Quaternion.LookRotation(
                Vector3.ProjectOnPlane(target.Anchor.position - player.transform.position, Vector3.up));
            capsule.enabled = true;
            Physics.SyncTransforms();
            Camera.main.GetComponent<FixedAngleCameraFollow>().SnapToTarget();
            yield return Settle();
            Assert.That(scanner.Focus, Is.EqualTo(target));
            yield return Press(Key.E);
        }

        private void PlacePlayer(Vector3 position)
        {
            var capsule = player.GetComponent<CharacterController>();
            player.enabled = false;
            capsule.enabled = false;
            player.transform.position = position;
            capsule.enabled = true;
            player.enabled = true;
            Physics.SyncTransforms();
        }

        private IEnumerator Confirm()
        {
            yield return Press(Key.Enter);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Confirmed));
            Assert.That(coordinator.CurrentJob, Is.Not.Null);
        }

        private IEnumerator Press(Key key)
        {
            SetKeys(key);
            yield return Settle();
            SetKeys();
            yield return Settle();
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private static IEnumerator Until(Func<bool> predicate, double timeout = 55d)
        {
            var limit = Time.timeAsDouble + timeout;
            while (!predicate() && Time.timeAsDouble < limit)
            {
                yield return null;
            }
            Assert.That(predicate(), Is.True, "Timed out waiting for the expected gameplay transition.");
        }

        private static IEnumerator Settle()
        {
            yield return null;
            yield return null;
        }
    }
}
#endif
