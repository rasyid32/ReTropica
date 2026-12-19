#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ReTropica.Tests
{
    public sealed class ExplorationValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Exploration_Validation.unity";

        private Transform course;
        private Transform points;
        private Transform sites;
        private PlayerMovement player;
        private CharacterController capsule;
        private Transform anchor;
        private Camera view;
        private FixedAngleCameraFollow follow;
        private Gamepad gamepad;
        private float previousTimestep;
        private int previousCap;
        private int previousVSync;
        private bool previousBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            previousTimestep = Time.captureDeltaTime;
            previousCap = Application.targetFrameRate;
            previousVSync = QualitySettings.vSyncCount;
            previousBackground = Application.runInBackground;
            Time.captureDeltaTime = 1f / 60f;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            course = GameObject.Find("Exploration Course").transform;
            points = course.Find("Route Checkpoints");
            sites = course.Find("Future Scan Sites");
            player = Object.FindFirstObjectByType<PlayerMovement>();
            capsule = player.GetComponent<CharacterController>();
            anchor = player.transform.Find("Camera Follow Anchor");
            view = Camera.main;
            follow = view.GetComponent<FixedAngleCameraFollow>();
            gamepad = InputSystem.AddDevice<Gamepad>("ExplorationValidationGamepad");
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (gamepad != null && gamepad.added)
            {
                SetStick(Vector2.zero);
                InputSystem.RemoveDevice(gamepad);
            }

            Time.captureDeltaTime = previousTimestep;
            Application.targetFrameRate = previousCap;
            QualitySettings.vSyncCount = previousVSync;
            Application.runInBackground = previousBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator UsesTheApprovedPlayerAndFixedPerspectiveRig()
        {
            var sceneDependencies = AssetDatabase.GetDependencies(ScenePath, false);
            Assert.That(sceneDependencies, Has.Member("Assets/Prefabs/Player/ReTropicaPlayer.prefab"));
            Assert.That(sceneDependencies, Has.Member("Assets/Prefabs/Camera/FixedAngleCameraRig.prefab"));
            Assert.That(new SerializedObject(player).FindProperty("movementCamera").objectReferenceValue, Is.EqualTo(view.transform));
            var settings = new SerializedObject(follow);
            Assert.That(settings.FindProperty("target").objectReferenceValue, Is.EqualTo(anchor));
            Assert.That(settings.FindProperty("distance").floatValue, Is.EqualTo(18.5f));
            Assert.That(settings.FindProperty("horizontalSmoothTime").floatValue, Is.EqualTo(0.25f));
            Assert.That(settings.FindProperty("verticalSmoothTime").floatValue, Is.EqualTo(0.35f));
            Assert.That(view.fieldOfView, Is.EqualTo(34f).Within(0.01f));
            Assert.That(view.orthographic, Is.False);
            Assert.That(Quaternion.Angle(view.transform.rotation, Quaternion.Euler(47f, 32f, 0f)), Is.LessThan(0.05f));
            Assert.That(Vector3.Distance(player.transform.position, Point("Spawn").position), Is.LessThan(0.20f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator ExploresAllFiveApproachesAndReturnsThroughTheEastBoardwalk()
        {
            var route = new[]
            {
                "Village Square", "Nursery Junction", "Nursery View", "Nursery Junction", "Village Square",
                "Main Junction", "Main Bridge Turn", "Bridge South", "Bridge Deck", "Bridge North", "North Junction",
                "Culvert Branch", "Culvert Approach", "Culvert Outer Bend", "Culvert Outer Rise", "West Work Clearing",
                "Culvert Outer Rise", "Culvert Outer Bend", "Culvert Approach", "Culvert Branch", "North Junction",
                "Upland Bend", "Upland Ridge", "Lookout", "Coastal Turn", "Mangrove Work Clearing", "Coastal Path",
                "Tide Channel Approach", "Coastal Path", "Coast Outlook", "Coastal Path", "East Grove Link", "East Bend",
                "Boardwalk North", "Boardwalk Deck", "Boardwalk South", "East Return", "East Fork", "South Link",
                "Bank Turn", "Riverbank View", "Bank Turn", "South Link", "Main Junction", "Village Square", "Spawn"
            };
            var distance = 0f;
            var lowest = float.PositiveInfinity;
            var highest = float.NegativeInfinity;
            var maxCameraStep = 0f;
            var minViewport = Vector2.one;
            var maxViewport = Vector2.zero;
            var previousPlayer = player.transform.position;
            var previousCamera = view.transform.position;

            foreach (var name in route)
            {
                var destination = Point(name);
                var timeout = 0f;
                while (HorizontalDistance(player.transform.position, destination.position) > 0.37f && timeout < 9f)
                {
                    var local = course.InverseTransformDirection(destination.position - player.transform.position);
                    SetStick(Vector2.ClampMagnitude(new Vector2(local.x,local.z) / 0.70f, 1f));
                    yield return null;
                    timeout += Time.deltaTime;

                    var position = player.transform.position;
                    distance += Vector3.Distance(previousPlayer, position);
                    lowest = Mathf.Min(lowest, position.y);
                    highest = Mathf.Max(highest, position.y);
                    maxCameraStep = Mathf.Max(maxCameraStep, Vector3.Distance(previousCamera, view.transform.position));
                    var screen = (Vector2)view.WorldToViewportPoint(anchor.position);
                    minViewport = Vector2.Min(minViewport,screen);
                    maxViewport = Vector2.Max(maxViewport,screen);
                    previousPlayer = position;
                    previousCamera = view.transform.position;
                }

                Assert.That(HorizontalDistance(player.transform.position,destination.position), Is.LessThanOrEqualTo(0.37f),
                    $"Waypoint {name}, reached {course.InverseTransformPoint(player.transform.position):F3}");
            }

            SetStick(Vector2.zero);
            Assert.That(lowest, Is.GreaterThan(-0.60f));
            Assert.That(highest-lowest, Is.GreaterThan(1.50f));
            Assert.That(maxCameraStep, Is.LessThan(0.075f));
            Assert.That(minViewport.x, Is.GreaterThan(0.40f));
            Assert.That(maxViewport.x, Is.LessThan(0.60f));
            Assert.That(minViewport.y, Is.GreaterThan(0.33f));
            Assert.That(maxViewport.y, Is.LessThan(0.60f));
            TestContext.WriteLine($"{route.Length} visits, {distance:F1} m traversed, height {lowest:F2}–{highest:F2} m.");
            TestContext.WriteLine($"Anchor X {minViewport.x:P1}–{maxViewport.x:P1}, Y from top {1-maxViewport.y:P1}–{1-minViewport.y:P1}; max camera step {maxCameraStep:F4} m.");
        }

        [UnityTest]
        public IEnumerator RiverCoastBridgeEdgesTreesAndBuildingsBlockTraversal()
        {
            yield return PlaceAt("River Boundary Probe");
            yield return Hold(Vector2.up, 2.1f);
            yield return ConfirmStopped(Vector2.up, "river edge");
            Assert.That(LocalPosition().z, Is.InRange(0.40f, 1.05f));
            Assert.That(player.transform.position.y, Is.GreaterThan(-0.60f));

            yield return PlaceAt("Coast Boundary Probe");
            yield return Hold(Vector2.right, 2.0f);
            var coastStart = LocalPosition();
            yield return Hold(Vector2.right, 0.65f);
            var coastEnd = LocalPosition();
            var remainingCoast = ShorelineX(coastEnd.z)-coastEnd.x;
            Assert.That(remainingCoast, Is.InRange(0.9f,1.55f));
            Assert.That(remainingCoast, Is.EqualTo(ShorelineX(coastStart.z)-coastStart.x).Within(0.10f));
            Assert.That(player.transform.position.y, Is.GreaterThan(-0.60f));
            TestContext.WriteLine($"shoreline: shore offset {remainingCoast:F3} m, lateral motion {Mathf.Abs(coastEnd.z-coastStart.z):F3} m along bank.");

            yield return PlaceAt("Bridge Edge Probe");
            yield return Hold(Vector2.right, 1.6f);
            yield return ConfirmStopped(Vector2.right, "main bridge rail");
            Assert.That(LocalPosition().x, Is.InRange(-2.05f,-1.52f));
            Assert.That(player.transform.position.y, Is.GreaterThan(0.30f));

            yield return PlaceAt("House Collision Probe");
            var houseForward = Quaternion.Euler(0f,16f,0f)*Vector3.forward;
            var houseDirection = new Vector2(houseForward.x,houseForward.z);
            yield return Hold(houseDirection, 1.2f);
            yield return ConfirmStopped(houseDirection, "storehouse wall");
            Assert.That(LocalPosition().z, Is.InRange(-17.6f,-16.1f));

            yield return PlaceAt("Tree Collision Probe");
            yield return Hold(Vector2.up, 1.3f);
            yield return ConfirmStopped(Vector2.up, "Phase 1D tree trunk");
            Assert.That(LocalPosition().z, Is.InRange(-5.65f,-5.20f));

            yield return PlaceAt("South Boundary Probe");
            yield return Hold(Vector2.down, 1.8f);
            yield return ConfirmStopped(Vector2.down, "south limit");
            Assert.That(LocalPosition().z, Is.InRange(-25.75f,-25.05f));
        }

        [UnityTest]
        public IEnumerator FiveFutureTargetsHaveReachableSightLinesAndThreeClearWorkAreas()
        {
            Assert.That(sites.childCount, Is.EqualTo(5));
            Physics.SyncTransforms();
            foreach (Transform site in sites)
            {
                var approach = site.Find("Approach").position;
                var target = site.Find("Target").position;
                var range = Vector3.Distance(approach,target);
                Assert.That(range, Is.InRange(0.8f,6f), site.name);
                Assert.That(Physics.Linecast(approach,target,out var hit), Is.False, $"{site.name}: {hit.collider?.name}");
                TestContext.WriteLine($"{site.name}: {range:F2} m with clear line.");
            }

            var culvert = sites.Find("04 Blocked Culvert");
            var blocked = culvert.Find("Obstructed Approach").position;
            var culvertTarget = culvert.Find("Target").position;
            var blockedRange = Vector3.Distance(blocked,culvertTarget);
            Assert.That(blockedRange, Is.LessThan(6f));
            Assert.That(Physics.Linecast(blocked,culvertTarget,out var obstruction), Is.True);
            Assert.That(obstruction.collider.name, Is.EqualTo("Signal Obstruction Boulder"));
            TestContext.WriteLine($"Culvert blocked position: {blockedRange:F2} m, first hit {obstruction.collider.name}.");

            var count = 0;
            foreach (Transform site in sites)
            foreach (Transform candidate in site)
            {
                if (!candidate.name.StartsWith("Work footprint")) continue;
                count++;
                var half = new Vector3(candidate.localScale.x*.5f,.60f,candidate.localScale.z*.5f);
                foreach (var overlap in Physics.OverlapBox(candidate.position+Vector3.up*.89f,half,course.rotation))
                {
                    Assert.That(overlap.name, Is.EqualTo("Island Landform"), $"{site.name} overlaps {overlap.name}.");
                }
                TestContext.WriteLine($"{site.name}: {candidate.localScale.x:F1} × {candidate.localScale.z:F1} m obstacle clearance.");
            }

            Assert.That(count, Is.EqualTo(3));
            yield return null;
        }

        private Transform Point(string name) => points.Find(name);

        private IEnumerator PlaceAt(string name)
        {
            SetStick(Vector2.zero);
            player.enabled = false;
            capsule.enabled = false;
            player.transform.position = Point(name).position + Vector3.up * 0.065f;
            capsule.enabled = true;
            player.enabled = true;
            Physics.SyncTransforms();
            follow.SnapToTarget();
            yield return null;
            yield return null;
        }

        private IEnumerator Hold(Vector2 direction, float seconds)
        {
            SetStick(direction);
            var elapsed = 0f;
            while (elapsed + 0.0001f < seconds)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }
        }

        private IEnumerator ConfirmStopped(Vector2 direction, string obstacle)
        {
            var start = player.transform.position;
            yield return Hold(direction, 0.30f);
            var residual = HorizontalDistance(start,player.transform.position);
            Assert.That(residual, Is.LessThan(0.025f), obstacle);
            Assert.That(player.IsGrounded, Is.True, obstacle);
            TestContext.WriteLine($"{obstacle}: stop local {LocalPosition():F3}, residual {residual:F4} m.");
        }

        private void SetStick(Vector2 direction)
        {
            InputSystem.QueueStateEvent(gamepad,new GamepadState { leftStick = direction });
            InputSystem.Update();
        }

        private Vector3 LocalPosition() => course.InverseTransformPoint(player.transform.position);

        private static float ShorelineX(float z) => 24.3f+1.34f*Mathf.Sin(z*.155f)+.83f*Mathf.Cos(z*.29f);

        private static float HorizontalDistance(Vector3 a,Vector3 b) =>
            Vector3.ProjectOnPlane(a-b,Vector3.up).magnitude;
    }
}
#endif
