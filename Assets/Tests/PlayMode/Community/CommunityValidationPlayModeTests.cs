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
using ReTropica.Scanning;
using ReTropica.ScanUI;
using ReTropica.ScanUI.Validation;
using Unity.AI.Navigation;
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
    public sealed class CommunityValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Community_Validation.unity";
        private const float WaterLevel = -0.65f;

        private readonly List<CommunityTeamState> transitions = new();
        private readonly List<CommunityDecline> failures = new();
        private readonly List<CommunityDecline> declines = new();
        private Keyboard keyboard;
        private CommunityTeam team;
        private CommunityRestorationReceiver receiver;
        private VillagerController[] villagers;
        private CommunityWorksite[] worksites;
        private ScanResultPresenter scanUI;
        private ScanResultView scanView;
        private ScanController scanner;
        private ScanTarget[] targets;
        private PlayerMovement player;
        private Transform course;
        private Collider boulder;
        private Text feedback;
        private int readyCount;
        private bool oldBackground;
        private float oldTimeScale;
        private float oldCaptureStep;
        private int oldVSync;
        private int oldFrameRate;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldBackground = Application.runInBackground;
            oldTimeScale = Time.timeScale;
            oldCaptureStep = Time.captureDeltaTime;
            oldVSync = QualitySettings.vSyncCount;
            oldFrameRate = Application.targetFrameRate;
            Application.runInBackground = true;
            Time.timeScale = 4f;
            Time.captureDeltaTime = 1f / 60f;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));

            course = GameObject.Find("Exploration Course").transform;
            boulder = course.Find("Rocks and Channel Features/Signal Obstruction Boulder").GetComponent<Collider>();
            team = Object.FindFirstObjectByType<CommunityTeam>();
            receiver = Object.FindFirstObjectByType<CommunityRestorationReceiver>();
            villagers = Object.FindObjectsByType<VillagerController>(FindObjectsSortMode.None);
            worksites = Object.FindObjectsByType<CommunityWorksite>(FindObjectsSortMode.None);
            scanner = Object.FindFirstObjectByType<ScanController>();
            player = scanner.GetComponent<PlayerMovement>();
            scanUI = Object.FindFirstObjectByType<ScanResultPresenter>();
            scanView = Object.FindFirstObjectByType<ScanResultView>();
            targets = Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None);
            feedback = scanView.transform.Find("Community Status/Team Status/Team Heading").GetComponent<Text>();
            transitions.Clear();
            failures.Clear();
            declines.Clear();
            readyCount = 0;
            team.StateChanged += RememberState;
            team.ReadyToRestore += RememberReady;
            team.AssignmentFailed += RememberFailure;
            receiver.RequestDeclined += RememberDecline;
            keyboard = InputSystem.AddDevice<Keyboard>("CommunityTestKeyboard");
            yield return Settle();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (team != null)
            {
                team.StateChanged -= RememberState;
                team.ReadyToRestore -= RememberReady;
                team.AssignmentFailed -= RememberFailure;
            }
            if (receiver != null)
            {
                receiver.RequestDeclined -= RememberDecline;
            }
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            Time.timeScale = oldTimeScale;
            Time.captureDeltaTime = oldCaptureStep;
            QualitySettings.vSyncCount = oldVSync;
            Application.targetFrameRate = oldFrameRate;
            Application.runInBackground = oldBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator VillagersAlreadyLiveInTheVillageAndSurfaceExcludesWater()
        {
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
            Assert.That(villagers, Has.Length.EqualTo(2));
            Assert.That(worksites.Select(site => site.TargetId), Is.EquivalentTo(new[] { "bridge-03", "culvert-04", "mangrove-05" }));
            Assert.That(Object.FindFirstObjectByType<ValidationRestorationReceiver>(), Is.Null);
            Assert.That(AssetDatabase.GetDependencies(ScenePath), Has.Member("Assets/Prefabs/Community/Villager.prefab"));
            Assert.That(course.GetComponent<NavMeshSurface>().navMeshData, Is.Not.Null);
            var initial = villagers.Select(villager => villager.transform.position).ToArray();
            foreach (var villager in villagers)
            {
                Assert.That(villager.Navigation.Agent.isOnNavMesh, Is.True);
                Assert.That(villager.ToolAnchor.IsChildOf(villager.VisualPivot), Is.True);
                Assert.That(course.InverseTransformPoint(villager.transform.position).z, Is.InRange(-17f, -12f));
            }

            var surface = NavMesh.CalculateTriangulation();
            Assert.That(surface.indices.Length, Is.GreaterThan(500));
            Assert.That(surface.vertices.All(point => point.y > WaterLevel), Is.True);
            foreach (var water in new[] { new Vector2(-8f, 1.42f), new Vector2(3f, 3f), new Vector2(26f, 3f) })
            {
                Assert.That(NavMesh.SamplePosition(course.TransformPoint(new Vector3(water.x, WaterLevel, water.y)),
                    out _, 0.53f, NavMesh.AllAreas), Is.False, water.ToString());
            }
            foreach (var deck in new[] { new Vector2(-3f, 1.42f), new Vector2(13.65f, 2.87f) })
            {
                Assert.That(NavMesh.SamplePosition(course.TransformPoint(new Vector3(deck.x, 0.37f, deck.y)),
                    out _, 0.42f, NavMesh.AllAreas), Is.True, deck.ToString());
            }

            yield return WaitUntil(() => villagers.Any(villager => villager.State == VillagerState.DailyActivity), 8f);
            yield return WaitUntil(() => Vector3.Distance(initial[0], villagers[0].transform.position) > 0.45f ||
                Vector3.Distance(initial[1], villagers[1].transform.position) > 0.45f, 3f);
            Assert.That(team.AssignmentCount, Is.Zero);
            TestContext.WriteLine($"Dry NavMesh: {surface.indices.Length / 3} triangles, minimum Y {surface.vertices.Min(point => point.y):F3} m.");
        }

        [UnityTest]
        public IEnumerator TwoVillagersReachDifferentBridgeWorkPositions() =>
            CompleteRoute("bridge-03", DamageSeverity.Medium, 20, false, false);

        [UnityTest]
        public IEnumerator BothVillagersUseMainBridgeAndGoAroundTheCulvertBoulder() =>
            CompleteRoute("culvert-04", DamageSeverity.Light, 10, true, false);

        [UnityTest]
        public IEnumerator BothVillagersUseTheEastBoardwalkToReachMangrove() =>
            CompleteRoute("mangrove-05", DamageSeverity.Severe, 30, false, true);

        [UnityTest]
        public IEnumerator DuplicateAndBusyRequestsDoNotReplaceAnAssignment()
        {
            yield return ScanAndConfirm("culvert-04");
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            SetKeys(Key.Enter);
            yield return Settle();
            SetKeys();
            yield return Press(Key.E);
            yield return Press(Key.Enter);
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            Assert.That(scanUI.State, Is.EqualTo(ScanUIState.Notice));
            Assert.That(scanView.Panel.Find("Viewport/Reading/Target Name").GetComponent<Text>().text,
                Is.EqualTo("Permintaan sudah tercatat"));

            yield return ScanAndConfirm("bridge-03");
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            Assert.That(team.ActiveRequest.Value.TargetId, Is.EqualTo("culvert-04"));
            Assert.That(declines, Is.EqualTo(new[] { CommunityDecline.TeamBusy }));
            Assert.That(feedback.text, Is.EqualTo("Tim sedang tidak tersedia"));
            Assert.That(Object.FindObjectsByType<VillagerController>(FindObjectsSortMode.None), Has.Length.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator HealthyScanLeavesTheTeamInItsDailyRoutine()
        {
            yield return ScanAndConfirm("seedbed-01");
            Assert.That(scanUI.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(scanView.RepairButton.gameObject.activeInHierarchy, Is.False);
            Assert.That(team.AssignmentCount, Is.Zero);
            Assert.That(team.ActiveRequest, Is.Null);
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
        }

        [UnityTest]
        public IEnumerator AnUnreachableWorkPositionIsRejectedThenTheSameTargetCanBeRetried()
        {
            var site = Site("bridge-03");
            var slot = site.WorkerPosition(1);
            var original = slot.position;
            slot.position = course.TransformPoint(new Vector3(48f, -1.5f, 32f));
            yield return ScanAndConfirm("bridge-03");
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
            Assert.That(declines, Is.EqualTo(new[] { CommunityDecline.PathUnavailable }));
            Assert.That(feedback.text, Is.EqualTo("Warga tidak dapat mencapai lokasi"));
            Assert.That(team.AssignmentCount, Is.Zero);

            slot.position = original;
            yield return ScanAndConfirm("bridge-03");
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            Assert.That(team.ActiveRequest.Value.TargetId, Is.EqualTo("bridge-03"));
        }

        [UnityTest]
        public IEnumerator UnreachablePrimaryApproachUsesTheAuthoredAlternate()
        {
            var site = Site("bridge-03");
            site.Approach.position = course.TransformPoint(new Vector3(45f, -2f, 34f));
            yield return ScanAndConfirm("bridge-03");
            Assert.That(team.UsedAlternateApproach, Is.True);
            yield return WaitUntil(() => readyCount == 1, 18f);
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.ReadyToRestore));
            Assert.That(failures, Is.Empty);
        }

        [UnityTest]
        public IEnumerator PartialPathToAnIsolatedNavMeshIslandIsRejected()
        {
            var site = Site("bridge-03");
            var far = course.TransformPoint(new Vector3(-52f, 2f, 13f));
            var sources = new List<NavMeshBuildSource>
            {
                new()
                {
                    shape = NavMeshBuildSourceShape.Box,
                    transform = Matrix4x4.TRS(far - Vector3.up * 0.25f, Quaternion.identity, Vector3.one),
                    size = new Vector3(6f, 0.5f, 6f),
                    area = 0
                }
            };
            var settings = NavMesh.GetSettingsByID(villagers[0].Navigation.Agent.agentTypeID);
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, new Bounds(far, Vector3.one * 10f),
                Vector3.zero, Quaternion.identity);
            Assert.That(data, Is.Not.Null);
            var island = NavMesh.AddNavMeshData(data);
            try
            {
                Assert.That(NavMesh.SamplePosition(far, out var landing, 0.50f, NavMesh.AllAreas), Is.True);
                var route = new NavMeshPath();
                Assert.That(NavMesh.CalculatePath(villagers[0].transform.position, landing.position, NavMesh.AllAreas, route), Is.True);
                Assert.That(route.status, Is.EqualTo(NavMeshPathStatus.PathPartial));
                site.WorkerPosition(1).position = landing.position;
                yield return ScanAndConfirm("bridge-03");
                Assert.That(declines, Is.EqualTo(new[] { CommunityDecline.PathUnavailable }));
                Assert.That(team.AssignmentCount, Is.Zero);
                Assert.That(team.State, Is.EqualTo(CommunityTeamState.Available));
            }
            finally
            {
                island.Remove();
                Object.Destroy(data);
            }
        }

        [UnityTest]
        public IEnumerator DisabledTargetAbortsTheTripAndBothVillagersReturnBeforeRetry()
        {
            yield return ScanAndConfirm("bridge-03");
            yield return WaitUntil(() => team.State == CommunityTeamState.Traveling, 2f);
            yield return new WaitForSeconds(1.4f);
            var target = Target("bridge-03");
            target.enabled = false;
            yield return Settle();
            Assert.That(team.ActiveRequest, Is.Null);
            Assert.That(failures, Is.EqualTo(new[] { CommunityDecline.TargetUnavailable }));
            Assert.That(readyCount, Is.Zero);
            Assert.That(feedback.text, Is.EqualTo("Sasaran tidak tersedia"));
            yield return WaitUntil(() => team.State == CommunityTeamState.Available, 18f);
            target.enabled = true;
            yield return ScanAndConfirm("bridge-03");
            Assert.That(team.AssignmentCount, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator InactiveAgentFailsSafelyAndRecoversWhenReenabled()
        {
            yield return ScanAndConfirm("bridge-03");
            yield return WaitUntil(() => team.State == CommunityTeamState.Traveling, 2f);
            yield return new WaitForSeconds(0.7f);
            var villager = villagers[0];
            villager.Navigation.Agent.enabled = false;
            yield return Settle();
            Assert.That(team.ActiveRequest, Is.Null);
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.Unavailable));
            Assert.That(villager.State, Is.EqualTo(VillagerState.NavigationFailed));
            Assert.That(failures, Is.EqualTo(new[] { CommunityDecline.PathUnavailable }));
            Assert.That(readyCount, Is.Zero);
            villager.Navigation.Agent.enabled = true;
            yield return WaitUntil(() => team.State == CommunityTeamState.Available, 18f);
            Assert.That(villagers.All(person => person.Navigation.Agent.isOnNavMesh), Is.True);
        }

        [UnityTest]
        public IEnumerator AStalledAgentTimesOutAfterRepathAndAlternateInsteadOfSoftlocking()
        {
            yield return ScanAndConfirm("culvert-04");
            yield return WaitUntil(() => team.State == CommunityTeamState.Traveling, 2f);
            var blocked = villagers[0].Navigation.Agent;
            var stationary = blocked.transform.position;
            var until = Time.time + 22f;
            while (team.ActiveRequest.HasValue && Time.time < until)
            {
                blocked.isStopped = true;
                yield return null;
            }

            Assert.That(team.ActiveRequest, Is.Null, "The navigation progress watchdog must end a stalled job.");
            Assert.That(team.UsedAlternateApproach, Is.True);
            Assert.That(failures, Is.EqualTo(new[] { CommunityDecline.PathUnavailable }));
            Assert.That(Vector3.Distance(blocked.transform.position, stationary), Is.LessThan(0.60f));
            Assert.That(readyCount, Is.Zero);
            if (villagers[0].State == VillagerState.Returning)
            {
                blocked.isStopped = false;
            }
            yield return WaitUntil(() => team.State == CommunityTeamState.Available, 30f);
        }

        [UnityTest]
        public IEnumerator PlayerMovesAndScansWhileTheTeamIsTraveling()
        {
            yield return ScanAndConfirm("mangrove-05");
            yield return WaitUntil(() => team.State == CommunityTeamState.Traveling, 2f);
            yield return Press(Key.Escape);
            var start = player.transform.position;
            player.enabled = true;
            player.GetComponent<PlayerVisualOrientation>().enabled = true;
            SetKeys(Key.LeftArrow);
            yield return new WaitForSeconds(0.70f);
            SetKeys();
            yield return Settle();
            Assert.That(Vector3.Distance(start, player.transform.position), Is.GreaterThan(0.55f));
            yield return Scan("riverbank-02");
            Assert.That(scanUI.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(team.ActiveRequest.Value.TargetId, Is.EqualTo("mangrove-05"));
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
        }

        private IEnumerator CompleteRoute(string id, DamageSeverity severity, int estimatedSeconds, bool mainBridge, bool boardwalk)
        {
            var target = Target(id);
            var site = Site(id);
            var originalAnchors = villagers.Select(villager => villager.transform.position).ToArray();
            var start = Time.time;
            yield return ScanAndConfirm(id);
            Assert.That(scanUI.State, Is.EqualTo(ScanUIState.Confirmed));
            Assert.That(team.ActiveRequest.Value.Target, Is.SameAs(target));
            Assert.That(team.ActiveRequest.Value.EstimatedWorkSeconds, Is.EqualTo(estimatedSeconds));
            Assert.That(team.AssignmentCount, Is.EqualTo(1));
            var crossed = new bool[villagers.Length];
            var boulderDistance = float.PositiveInfinity;
            var stop = start + 47f;
            while (readyCount == 0 && Time.time < stop)
            {
                Assert.That(failures, Is.Empty);
                for (var index = 0; index < villagers.Length; index++)
                {
                    var person = villagers[index];
                    var position = person.transform.position;
                    Assert.That(person.Navigation.Agent.isOnNavMesh && position.y > WaterLevel, Is.True);
                    if (person.Navigation.Agent.hasPath && !person.Navigation.Agent.pathPending)
                    {
                        Assert.That(person.Navigation.Agent.pathStatus, Is.EqualTo(NavMeshPathStatus.PathComplete));
                    }
                    var here = course.InverseTransformPoint(position);
                    if (mainBridge && Mathf.Abs(here.z - 1.42f) < 0.75f && Mathf.Abs(here.x + 3f) < 1.32f)
                    {
                        crossed[index] = true;
                    }
                    if (boardwalk && Mathf.Abs(here.z - 2.87f) < 0.75f && Mathf.Abs(here.x - 13.65f) < 1.05f)
                    {
                        crossed[index] = true;
                    }
                    var body = position + Vector3.up * 0.55f;
                    boulderDistance = Mathf.Min(boulderDistance, Vector3.Distance(body, boulder.ClosestPoint(body)));
                }
                yield return null;
            }

            Assert.That(readyCount, Is.EqualTo(1), $"{id} timed out. Team {team.State}, workers {string.Join(", ", villagers.Select(v => v.State))}");
            Assert.That(transitions, Does.Contain(CommunityTeamState.Assigned));
            Assert.That(transitions, Does.Contain(CommunityTeamState.Traveling));
            Assert.That(transitions, Does.Contain(CommunityTeamState.Gathering));
            Assert.That(team.State, Is.EqualTo(CommunityTeamState.ReadyToRestore));
            Assert.That(feedback.text, Is.EqualTo("Warga siap memulai restorasi"));
            Assert.That(Vector3.Distance(villagers[0].transform.position, villagers[1].transform.position), Is.GreaterThan(0.90f));
            Assert.That(villagers.Select(villager => villager.transform.position)
                .Zip(originalAnchors, Vector3.Distance).All(distance => distance > 5f), Is.True);
            if (mainBridge || boardwalk)
            {
                Assert.That(crossed.All(value => value), Is.True, $"Both villagers must use the authored deck for {id}.");
            }
            if (mainBridge)
            {
                Assert.That(boulderDistance, Is.GreaterThan(0.45f));
            }

            yield return new WaitForSeconds(0.75f);
            Assert.That(readyCount, Is.EqualTo(1));
            Assert.That(target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(severity));
            Assert.That(team.ActiveWorksite, Is.SameAs(site));
            TestContext.WriteLine($"{id} | ready after {Time.time - start - 0.75f:F2} simulated seconds | main={mainBridge} boardwalk={boardwalk} | min boulder clearance={boulderDistance:F2} m.");
        }

        private void RememberReady(RestorationRequest request, CommunityWorksite site)
        {
            readyCount++;
            Assert.That(team.ActiveRequest.Value.TargetId, Is.EqualTo(request.TargetId));
            Assert.That(villagers.All(villager => villager.State == VillagerState.ReadyToRestore), Is.True);
            foreach (var point in new[] { site.WorkerPosition(0), site.WorkerPosition(1) })
            {
                var matching = villagers.Single(villager => Vector3.Distance(villager.transform.position, point.position) <= site.ArrivalTolerance + 0.06f);
                Assert.That(Quaternion.Angle(matching.VisualPivot.rotation, point.rotation), Is.LessThanOrEqualTo(8.1f));
            }
        }

        private void RememberState(CommunityTeamState state) => transitions.Add(state);
        private void RememberFailure(RestorationRequest _, CommunityDecline reason) => failures.Add(reason);
        private void RememberDecline(RestorationRequest _, CommunityDecline reason) => declines.Add(reason);
        private ScanTarget Target(string id) => targets.Single(target => target.Identifier == id);
        private CommunityWorksite Site(string id) => worksites.Single(site => site.TargetId == id);

        private IEnumerator ScanAndConfirm(string id)
        {
            yield return Scan(id);
            yield return Press(Key.Enter);
        }

        private IEnumerator Scan(string id)
        {
            var target = Target(id);
            var capsule = player.GetComponent<CharacterController>();
            var pivot = player.transform.Find("Visual Pivot");
            player.enabled = false;
            player.GetComponent<PlayerVisualOrientation>().enabled = false;
            capsule.enabled = false;
            player.transform.position = target.transform.Find("Approach").position - Vector3.up * 0.915f;
            pivot.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(target.Anchor.position - player.transform.position, Vector3.up));
            capsule.enabled = true;
            Physics.SyncTransforms();
            Camera.main.GetComponent<FixedAngleCameraFollow>().SnapToTarget();
            yield return Settle();
            Assert.That(scanner.Focus, Is.SameAs(target));
            yield return Press(Key.E);
            Assert.That(scanUI.DisplayedDiagnosis.Value.TargetId, Is.EqualTo(id));
        }

        private IEnumerator WaitUntil(Func<bool> condition, float seconds)
        {
            var end = Time.time + seconds;
            while (!condition() && Time.time < end)
            {
                yield return null;
            }
            Assert.That(condition(), Is.True, $"Timed out in {team.State}, workers {string.Join(", ", villagers.Select(v => v.State))}.");
        }

        private IEnumerator Press(Key key)
        {
            SetKeys(key);
            yield return Settle();
            SetKeys();
            yield return Settle();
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
    }
}
#endif
