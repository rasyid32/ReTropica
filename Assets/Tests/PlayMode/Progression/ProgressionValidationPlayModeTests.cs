#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Community;
using ReTropica.Diagnosis;
using ReTropica.Player;
using ReTropica.Progression;
using ReTropica.Restoration;
using ReTropica.Scanning;
using ReTropica.ScanUI;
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
    public sealed class ProgressionValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Progression_Validation.unity";
        private IslandProgression progression;
        private RestorationCoordinator coordinator;
        private CommunityTeam team;
        private PlayerMovement player;
        private ScanController scanner;
        private ScanResultPresenter presenter;
        private ScanResultView scanView;
        private IslandCompletionView completion;
        private AreaAccessGate bridge;
        private AreaAccessGate inspection;
        private AreaAccessGate boardwalk;
        private Transform course;
        private Keyboard keyboard;
        private float savedScale;
        private float savedDelta;
        private int savedTarget;
        private int savedSync;
        private bool savedBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            savedScale = Time.timeScale;
            savedDelta = Time.captureDeltaTime;
            savedTarget = Application.targetFrameRate;
            savedSync = QualitySettings.vSyncCount;
            savedBackground = Application.runInBackground;
            Time.timeScale = 5f;
            Time.captureDeltaTime = 1f / 60f;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;
            keyboard = InputSystem.AddDevice<Keyboard>("ProgressionTestKeyboard");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            BindScene();
            yield return Settle();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            Time.timeScale = savedScale;
            Time.captureDeltaTime = savedDelta;
            Application.targetFrameRate = savedTarget;
            QualitySettings.vSyncCount = savedSync;
            Application.runInBackground = savedBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator BlocksBothCrossingsAndTheStormCutAndRejectsAnEarlyDownstreamScanAndRequest()
        {
            AssertProgress(0);
            Assert.That(progression.CurrentHint, Does.Contain("jembatan"));
            Assert.That(progression.CanRestore("bridge-03"), Is.True);
            Assert.That(progression.CanRestore("culvert-04"), Is.False);
            Assert.That(progression.CanRestore("mangrove-05"), Is.False);
            Assert.That(bridge.IsOpen || inspection.IsOpen || boardwalk.IsOpen, Is.False);
            yield return WaitUntil(() => !PathComplete("Bridge South","Bridge North") &&
                !PathComplete("Boardwalk South","Boardwalk North") &&
                !PathComplete("Inspection West","Inspection East"), 4d);
            Assert.That(PathComplete("Village Square","Inspection East"), Is.False);

            yield return ProbeCrossing("Bridge South", Key.W, location => location.z < -1.48f);
            yield return ProbeCrossing("Boardwalk South", Key.W, location => location.z < -.17f);
            yield return ProbeCrossing("Inspection West", Key.D, location => location.x < 11.29f);
            yield return Scan("culvert-04");
            Assert.That(scanner.EvaluateTarget(Target("culvert-04")).Status, Is.EqualTo(ScanStatus.Scanned));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Notice));
            Assert.That(scanView.RepairButton.gameObject.activeInHierarchy, Is.False);
            var scanned = scanner.EvaluateTarget(Target("culvert-04"));
            var diagnosis = EnvironmentalDiagnosis.Evaluate(scanned).Value;
            var request = (RestorationRequest)Activator.CreateInstance(typeof(RestorationRequest),
                BindingFlags.Instance | BindingFlags.NonPublic, null, new object[]{scanned,diagnosis}, null);
            Assert.That(coordinator.TryAccept(request), Is.EqualTo(RestorationAcceptance.Unavailable));
            Assert.That(coordinator.LastRejection.Value.Title, Is.EqualTo("Jalur inspeksi belum terbuka"));
            Assert.That(team.AssignmentCount, Is.Zero);
            Assert.That(progression.IsDiscovered("culvert-04"), Is.False);
        }

        [UnityTest]
        public IEnumerator OneTeamOpensTheChainAndRestartsFromTheCompletionScreen()
        {
            var residents=team.Members.ToArray();
            yield return Scan("seedbed-01");
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            AssertProgress(0);
            yield return Scan("bridge-03");
            Assert.That(progression.IsDiscovered("bridge-03"), Is.True);
            yield return Press(Key.Enter);
            var job = coordinator.CurrentJob;
            Assert.That(job, Is.Not.Null);
            Assert.That(bridge.IsOpen, Is.False);
            yield return WaitUntil(() => job.State == RestorationJobState.Traveling);
            Assert.That(bridge.IsOpen, Is.False);
            yield return WaitUntil(() => job.State == RestorationJobState.Working);
            Assert.That(team.Members.All(worker => worker.State == VillagerState.ReadyToRestore), Is.True);
            yield return WaitUntil(() => job.Timer.Progress >= .75f);
            AssertProgress(0);
            Assert.That(bridge.IsOpen, Is.False);
            yield return WaitUntil(() => bridge.IsOpen);
            Assert.That(job.CompletedAt.Value - job.Timer.StartedAt, Is.InRange(20d,20.09d));
            AssertProgress(1);
            yield return WaitUntil(() => PathComplete("Bridge South","Bridge North"));
            Assert.That(boardwalk.IsOpen || inspection.IsOpen, Is.False);
            Assert.That(PathComplete("Inspection West","Inspection East"), Is.False);
            Assert.That(PathComplete("Boardwalk South","Boardwalk North"), Is.False);
            var target = Target("bridge-03");
            Assert.That(target.GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(DamageSeverity.Healthy));
            yield return Scan("bridge-03");
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(coordinator.TryGetCompletion("bridge-03",out var result), Is.True);
            typeof(IslandProgression).GetMethod("OnWorkCompleted", BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(progression,new object[]{result});
            AssertProgress(1);
            yield return Scan("culvert-04","Obstructed Approach");
            var failure=scanner.EvaluateTarget(Target("culvert-04"));
            Assert.That(failure.Status, Is.EqualTo(ScanStatus.Blocked));
            Assert.That(failure.Blocker.name, Is.EqualTo("Signal Obstruction Boulder"));
            Assert.That(progression.CurrentHint, Does.Contain("Batu"));
            Assert.That(progression.IsDiscovered("culvert-04"), Is.False);
            yield return WaitUntil(() => team.State == CommunityTeamState.Available);
            yield return ConfirmAt("culvert-04");
            var light=coordinator.CurrentJob;
            yield return WaitUntil(() => progression.IsRestored("culvert-04"));
            Assert.That(light.CompletedAt.Value-light.Timer.StartedAt, Is.InRange(10d,10.09d));
            AssertProgress(2);
            Assert.That(boardwalk.IsOpen && inspection.IsOpen, Is.True);
            yield return WaitUntil(() => PathComplete("Boardwalk South","Boardwalk North") &&
                PathComplete("Inspection West","Inspection East"));
            yield return WaitUntil(() => team.State == CommunityTeamState.Available);
            yield return ConfirmAt("mangrove-05");
            var severe=coordinator.CurrentJob;
            yield return WaitUntil(() => severe.State == RestorationJobState.Working);
            AssertProgress(2);
            Assert.That(completion.IsOpen, Is.False);
            yield return WaitUntil(() => completion.IsOpen);
            AssertProgress(3);
            Assert.That(severe.CompletedAt.Value-severe.Timer.StartedAt, Is.InRange(30d,30.09d));
            Assert.That(team.Members, Is.EqualTo(residents));
            Assert.That(completion.IsOpen && progression.IsComplete, Is.True);
            yield return WaitUntil(() => team.State == CommunityTeamState.Available);
            Assert.That(completion.IsOpen, Is.True);
            GameObject.Find("Main Ulang").GetComponent<Button>().onClick.Invoke();
            yield return WaitUntil(() => progression == null,8d);
            BindScene();
            AssertProgress(0);
            Assert.That(completion.IsOpen || bridge.IsOpen || boardwalk.IsOpen || inspection.IsOpen, Is.False);
            Assert.That(coordinator.CompletedCount, Is.Zero);
            Assert.That(Target("bridge-03").GetComponent<EnvironmentalCondition>().CurrentSeverity, Is.EqualTo(DamageSeverity.Medium));
            Assert.That(Vector3.Distance(player.transform.position, Point("Spawn")), Is.LessThan(.26f));
        }

        [UnityTest]
        public IEnumerator FailedBridgeLeavesRoutesClosedAndCanBeRetried()
        {
            yield return ConfirmAt("bridge-03");
            var job=coordinator.CurrentJob;
            yield return WaitUntil(() => job.Timer != null && job.Timer.Progress >= .50f);
            team.Members[0].enabled = false;
            yield return WaitUntil(() => job.State == RestorationJobState.Failed);
            Assert.That(coordinator.CompletedCount, Is.Zero);
            AssertProgress(0);
            Assert.That(bridge.IsOpen || inspection.IsOpen || boardwalk.IsOpen, Is.False);
            Assert.That(progression.CanRestore("culvert-04"), Is.False);
            team.Members[0].enabled = true;
            yield return WaitUntil(() => team.State == CommunityTeamState.Available);
            yield return ConfirmAt("bridge-03");
            yield return WaitUntil(() => bridge.IsOpen);
            AssertProgress(1);
        }

        private void AssertProgress(int count)
        {
            Assert.That(progression.RequiredCount, Is.EqualTo(3));
            Assert.That(progression.RestoredCount, Is.EqualTo(count));
            Assert.That(progression.IsComplete, Is.EqualTo(count==3));
            var counter=GameObject.Find("Island Count").GetComponent<Text>();
            Assert.That(counter.text, Does.Contain($"{count}/3"));
            var fill = GameObject.Find("Island Fill").GetComponent<RectTransform>();
            var track = (RectTransform)fill.parent;
            Assert.That(fill.rect.width / track.rect.width, Is.EqualTo(count / 3f).Within(.001f));
        }

        private IEnumerator ProbeCrossing(string point,Key key,Func<Vector3,bool> permitted)
        {
            Place(Point(point)+Vector3.up*.03f,true);
            SetKeys(key);
            var end=Time.timeAsDouble+2.9d;
            yield return WaitUntil(() => Time.timeAsDouble >= end,4d);
            SetKeys();
            Assert.That(permitted(course.InverseTransformPoint(player.transform.position)), Is.True, point);
            Assert.That(player.IsGrounded, Is.True, point);
        }

        private bool PathComplete(string from,string to)
        {
            var path = new NavMeshPath();
            Assert.That(NavMesh.SamplePosition(Point(from),out var start,1.3f,NavMesh.AllAreas), Is.True, from);
            Assert.That(NavMesh.SamplePosition(Point(to),out var end,1.3f,NavMesh.AllAreas), Is.True, to);
            return NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path) && path.status == NavMeshPathStatus.PathComplete;
        }

        private void BindScene()
        {
            progression=Object.FindFirstObjectByType<IslandProgression>();
            coordinator=Object.FindFirstObjectByType<RestorationCoordinator>();
            team=Object.FindFirstObjectByType<CommunityTeam>();
            player=Object.FindFirstObjectByType<PlayerMovement>();
            scanner=player.GetComponent<ScanController>();
            presenter=Object.FindFirstObjectByType<ScanResultPresenter>();
            scanView=Object.FindFirstObjectByType<ScanResultView>();
            completion=Object.FindFirstObjectByType<IslandCompletionView>();
            bridge=GameObject.Find("Main Bridge Closure").GetComponent<AreaAccessGate>();
            boardwalk=GameObject.Find("East Boardwalk Closure").GetComponent<AreaAccessGate>();
            inspection=GameObject.Find("Flooded Inspection Route").GetComponent<AreaAccessGate>();
            course=GameObject.Find("Route Checkpoints").transform;
        }

        private Vector3 Point(string name)=>course.Find(name).position;
        private static ScanTarget Target(string id)=>Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None).Single(target=>target.Identifier==id);

        private void Place(Vector3 position,bool move)
        {
            var capsule=player.GetComponent<CharacterController>();
            player.enabled=false;
            capsule.enabled=false;
            player.transform.position=position;
            capsule.enabled=true;
            player.enabled=move;
            Physics.SyncTransforms();
        }

        private IEnumerator ConfirmAt(string id)
        {
            yield return Scan(id);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            yield return Press(Key.Enter);
            Assert.That(coordinator.CurrentJob?.Request.TargetId, Is.EqualTo(id));
        }

        private IEnumerator Scan(string id,string approach="Approach")
        {
            var target=Target(id);
            player.GetComponent<PlayerVisualOrientation>().enabled=false;
            Place(target.transform.Find(approach).position-Vector3.up*.915f,false);
            player.transform.Find("Visual Pivot").rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(target.Anchor.position-player.transform.position,Vector3.up));
            Camera.main.GetComponent<FixedAngleCameraFollow>().SnapToTarget();
            yield return Settle();
            Assert.That(scanner.Focus, Is.EqualTo(target));
            yield return Press(Key.E);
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
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            InputSystem.Update();
        }

        private static IEnumerator WaitUntil(Func<bool> predicate,double maxSeconds=58d)
        {
            var end=Time.timeAsDouble+maxSeconds;
            while(!predicate() && Time.timeAsDouble<end)
            {
                yield return null;
            }
            Assert.That(predicate(), Is.True, "Timed out waiting for the expected progression state.");
        }

        private static IEnumerator Settle()
        {
            yield return null;
            yield return null;
        }
    }
}
#endif
