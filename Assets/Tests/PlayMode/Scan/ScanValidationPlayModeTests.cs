#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Player;
using ReTropica.Scanning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ReTropica.Tests
{
    public sealed class ScanValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Scan_Validation.unity";

        private Keyboard keyboard;
        private Transform course;
        private Transform pivot;
        private PlayerMovement motor;
        private PlayerVisualOrientation orientation;
        private CharacterController capsule;
        private ScanController scanner;
        private ScanPulse pulse;
        private FixedAngleCameraFollow cameraFollow;
        private Transform hud;
        private ScanTarget[] sites;
        private readonly List<ScanResult> results = new();

        private float oldTimestep;
        private int oldCap;
        private int oldVSync;
        private bool oldBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldTimestep = Time.captureDeltaTime;
            oldCap = Application.targetFrameRate;
            oldVSync = QualitySettings.vSyncCount;
            oldBackground = Application.runInBackground;
            Time.captureDeltaTime = 1f / 60f;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
            Application.runInBackground = true;

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            course = GameObject.Find("Exploration Course").transform;
            motor = Object.FindFirstObjectByType<PlayerMovement>();
            orientation = motor.GetComponent<PlayerVisualOrientation>();
            capsule = motor.GetComponent<CharacterController>();
            pivot = motor.transform.Find("Visual Pivot");
            scanner = motor.GetComponent<ScanController>();
            pulse = Object.FindFirstObjectByType<ScanPulse>();
            cameraFollow = Camera.main.GetComponent<FixedAngleCameraFollow>();
            hud = GameObject.Find("Scan HUD").transform;
            sites = course.Find("Future Scan Sites").GetComponentsInChildren<ScanTarget>();
            keyboard = InputSystem.AddDevice<Keyboard>("ReTropicaScanTestKeyboard");
            results.Clear();
            scanner.Completed += RememberResult;
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (scanner != null)
            {
                scanner.Completed -= RememberResult;
            }
            if (keyboard != null && keyboard.added)
            {
                SetKeys();
                InputSystem.RemoveDevice(keyboard);
            }

            Time.captureDeltaTime = oldTimestep;
            Application.targetFrameRate = oldCap;
            QualitySettings.vSyncCount = oldVSync;
            Application.runInBackground = oldBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator NoTargetShowsFeedbackAndIgnoresObjectsWithoutAScanTarget()
        {
            Assert.That(scanner.Focus, Is.Null);
            var rock = MakeCollider("No target test obstruction", scanner.Origin + course.forward * 2f, null, false, true);
            yield return PressScan();
            AssertResult(ScanStatus.NoTarget, null);
            Assert.That(hud.Find("Target Brackets").gameObject.activeSelf, Is.False);
            Assert.That(ResultTitle(), Is.EqualTo("Tidak ada target"));
            Assert.That(pulse.IsPlaying, Is.True);
            TestContext.WriteLine("NoTarget feedback and fallback pulse, despite a collider in front.");
            Object.Destroy(rock.gameObject);
        }

        [UnityTest]
        public IEnumerator AuthoredApproachesScanAllFiveSitesAndPreserveTheApprovedRig()
        {
            var keys = new[] { "seedbed-01", "riverbank-02", "bridge-03", "culvert-04", "mangrove-05" };
            Assert.That(sites.Select(target => target.Identifier), Is.EquivalentTo(keys));
            var assets = AssetDatabase.GetDependencies(ScenePath, false);
            Assert.That(assets, Has.Member("Assets/Prefabs/Player/ReTropicaPlayer.prefab"));
            Assert.That(assets, Has.Member("Assets/Prefabs/Camera/FixedAngleCameraRig.prefab"));
            Assert.That(new SerializedObject(scanner).FindProperty("scannerAnchor").objectReferenceValue,
                Is.EqualTo(pivot.Find("Scanner Anchor")));
            Assert.That(Camera.main.fieldOfView, Is.EqualTo(34f).Within(0.01f));

            foreach (var key in keys)
            {
                var target = Site(key);
                Assert.That(target.Anchor, Is.Not.Null);
                Assert.That(target.RelatedObjects, Is.Not.Empty);
                yield return PlaceAt(target.transform.Find("Approach"), target.Anchor.position);
                Assert.That(scanner.Focus, Is.EqualTo(target), key);
                yield return PressScan();
                AssertResult(ScanStatus.Scanned, target);
                TestContext.WriteLine($"{key}: {results[^1].Distance:F3} m, Scanned.");
            }
        }

        [UnityTest]
        public IEnumerator MeasuresExactRadiusAndShowsAnOutOfRangeFocusWithoutScanningBeyondIt()
        {
            var seed = KeepOnly("seedbed-01");
            yield return PlaceAt(course.Find("Route Checkpoints/Spawn"), motor.transform.position + course.forward * 7f, 0f);

            foreach (var sample in new[]
            {
                (distance: 5.95f, status: ScanStatus.Scanned),
                (distance: 6.00f, status: ScanStatus.Scanned),
                (distance: 6.01f, status: ScanStatus.OutOfRange),
                (distance: 7.50f, status: ScanStatus.OutOfRange),
                (distance: 8.10f, status: ScanStatus.NoTarget)
            })
            {
                seed.Anchor.position = scanner.Origin + pivot.forward * sample.distance;
                yield return FramePair();
                Assert.That(scanner.Focus, Is.EqualTo(sample.status == ScanStatus.NoTarget ? null : seed));
                yield return PressScan();
                AssertResult(sample.status, sample.status == ScanStatus.NoTarget ? null : seed);
                if (sample.status != ScanStatus.NoTarget)
                {
                    Assert.That(results[^1].Distance, Is.EqualTo(sample.distance).Within(0.0003f));
                }
                if (sample.status == ScanStatus.OutOfRange)
                {
                    Assert.That(ResultTitle(), Is.EqualTo("Target terlalu jauh"));
                }

                TestContext.WriteLine($"Distance setup {sample.distance:F2} m: {results[^1].Status}.");
            }
        }

        [UnityTest]
        public IEnumerator CulvertIsBlockedThenScansSuccessfullyAfterWalkingAroundTheBoulder()
        {
            var target = Site("culvert-04");
            yield return PlaceAt(target.transform.Find("Obstructed Approach"), target.Anchor.position);
            yield return PressScan();
            AssertResult(ScanStatus.Blocked, target);
            var blocked = results[^1];
            Assert.That(blocked.Distance, Is.InRange(4.9f, 5.6f));
            Assert.That(blocked.Blocker.name, Is.EqualTo("Signal Obstruction Boulder"));
            Assert.That(ResultTitle(), Is.EqualTo("Sinyal terhalang"));

            var start = motor.transform.position;
            motor.enabled = true;
            orientation.enabled = true;
            yield return Hold(1.02f, Key.S);
            yield return Hold(0.18f);
            yield return Hold(1.60f, Key.A);
            yield return Hold(0.20f);
            yield return Hold(0.10f, Key.W);
            yield return Hold(0.38f);
            Assert.That(Vector3.Distance(start, motor.transform.position), Is.GreaterThan(5.5f));
            Assert.That(scanner.Focus, Is.EqualTo(target));
            yield return PressScan();
            AssertResult(ScanStatus.Scanned, target);
            TestContext.WriteLine($"Culvert blocked {blocked.Distance:F3} m ({blocked.Blocker.name}); walked {Vector3.Distance(start, motor.transform.position):F3} m to scan at {results[^1].Distance:F3} m.");
        }

        [UnityTest]
        public IEnumerator FocusPrioritizesFacingResistsSmallChangesAndBreaksTiesByIdentifier()
        {
            var seed = Site("seedbed-01");
            var river = Site("riverbank-02");
            foreach (var target in sites)
            {
                target.enabled = target == seed || target == river;
            }

            yield return PlaceAt(course.Find("Route Checkpoints/Spawn"), motor.transform.position + course.forward * 7f, 0f);
            var origin = scanner.Origin;
            var forward = pivot.forward;
            seed.Anchor.position = origin + forward * 3.6f;
            river.Anchor.position = origin + Quaternion.Euler(0f, 35f, 0f) * forward * 2f;
            yield return FramePair();
            Assert.That(scanner.Focus, Is.EqualTo(seed), "Aligned target should win over a closer off-axis target.");

            river.Anchor.position = origin + forward * 3.2f;
            yield return FramePair();
            Assert.That(scanner.Focus, Is.EqualTo(seed), "A small change must not flicker the incumbent marker.");

            seed.Anchor.position = origin + Quaternion.Euler(0f, 42f, 0f) * forward * 3.6f;
            yield return FramePair();
            Assert.That(scanner.Focus, Is.EqualTo(river));
            yield return PressScan();
            Assert.That(results[^1].Target, Is.EqualTo(river));
            Assert.That(results.Count, Is.EqualTo(1));

            seed.enabled = false;
            river.enabled = false;
            yield return FramePair();
            seed.Anchor.position = river.Anchor.position;
            seed.enabled = true;
            river.enabled = true;
            yield return FramePair();
            Assert.That(scanner.Focus, Is.EqualTo(river), "Identifier resolves an exact score tie from a cold selection.");
            TestContext.WriteLine("Facing priority, distance contribution, switch margin, and ordinal identifier tie-break verified.");
        }

        [UnityTest]
        public IEnumerator ObstructionFiltersOwnershipTriggersAndDefaultLayerThenFindsNearestBlocker()
        {
            var target = KeepOnly("seedbed-01");
            yield return PlaceAt(course.Find("Route Checkpoints/Spawn"), motor.transform.position + course.forward * 7f, 0f);
            var settings = new SerializedObject(scanner);
            settings.FindProperty("obstructionMask").intValue = 1 << LayerMask.NameToLayer("ScanObstruction");
            settings.ApplyModifiedPropertiesWithoutUndo();

            var origin = scanner.Origin;
            var forward = pivot.forward;
            target.Anchor.position = origin + forward * 5.4f;
            MakeCollider("Trigger", origin + forward * 0.55f, null, true, true);
            MakeCollider("Unmarked decoration", origin + forward * 1f, null, false, false);
            MakeCollider("Owned by player", origin + forward * 1.3f, motor.transform, false, true);
            for (var index = 0; index < 18; index++)
            {
                MakeCollider("Owned by target", origin + forward * (1.55f + index * 0.14f), target.RelatedObjects[0], false, true);
            }

            Physics.SyncTransforms();
            yield return PressScan();
            AssertResult(ScanStatus.Scanned, target);

            var farther = MakeCollider("Far wall", origin + forward * 4.95f, null, false, true);
            var nearer = MakeCollider("Near wall", origin + forward * 4.43f, null, false, true);
            Physics.SyncTransforms();
            yield return PressScan();
            AssertResult(ScanStatus.Blocked, target);
            Assert.That(results[^1].Blocker, Is.EqualTo(nearer));
            Assert.That(results[^1].Blocker, Is.Not.EqualTo(farther));

            var touching = MakeCollider("Scanner overlaps obstacle", origin, null, false, true);
            Physics.SyncTransforms();
            yield return PressScan();
            AssertResult(ScanStatus.Blocked, target);
            Assert.That(results[^1].Blocker, Is.EqualTo(touching));
            TestContext.WriteLine("Ignored trigger, decoration, player, and 18 owned colliders; preserved nearest obstruction and scanner contact.");
        }

        [UnityTest]
        public IEnumerator HoldingEOnlyScansOnceAndMovementContinuesThroughThePulse()
        {
            var start = motor.transform.position;
            var rotation = Camera.main.transform.rotation;
            yield return Hold(0.29f, Key.E, Key.W);
            yield return Hold(0.36f, Key.E, Key.W);
            Assert.That(results.Count, Is.EqualTo(1));
            var travelled = Vector3.Dot(motor.transform.position - start, course.forward);
            Assert.That(travelled, Is.GreaterThan(1.85f));
            Assert.That(Quaternion.Angle(Camera.main.transform.rotation, rotation), Is.LessThan(0.05f));

            yield return Hold(0.10f);
            yield return PressScan();
            yield return PressScan();
            Assert.That(results.Count, Is.EqualTo(3));
            TestContext.WriteLine($"0.65 s E hold: one result and {travelled:F3} m of movement; two re-presses made two additional results.");
        }

        [UnityTest]
        public IEnumerator DrawsFocusBracketsShowsResultAndEndsTheMintPulse()
        {
            var target = Site("seedbed-01");
            yield return PlaceAt(target.transform.Find("Approach"), target.Anchor.position);
            Assert.That(hud.Find("Target Brackets").gameObject.activeSelf, Is.True);
            Assert.That(hud.Find("Scanner Prompt/Current Target").GetComponent<Text>().text, Is.EqualTo("Petak bibit"));

            yield return PressScan();
            Assert.That(ResultTitle(), Is.EqualTo("Sinyal diterima"));
            Assert.That(pulse.IsPlaying, Is.True);
            var mesh = pulse.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh.vertexCount, Is.EqualTo(130));
            Assert.That(mesh.triangles.Length / 3, Is.EqualTo(128));
            Assert.That(mesh.bounds.extents.x, Is.EqualTo(scanner.Radius).Within(0.01f));
            var start = mesh.vertices[1].magnitude;
            yield return Hold(0.14f);
            Assert.That(pulse.IsPlaying, Is.True);
            Assert.That(mesh.vertices[1].magnitude, Is.GreaterThan(start + 1.8f));
            var duration = new SerializedObject(pulse).FindProperty("duration").floatValue;
            yield return Hold(0.27f);
            Assert.That(pulse.IsPlaying, Is.False);
            Assert.That(hud.Find("Scan Result").gameObject.activeSelf, Is.True);
            TestContext.WriteLine($"Brackets, result card and expanding 130-vertex/128-triangle pulse; duration {duration:F2} s.");
        }

        private ScanTarget Site(string key) => sites.Single(target => target.Identifier == key);

        private ScanTarget KeepOnly(string key)
        {
            var wanted = Site(key);
            foreach (var target in sites)
            {
                target.enabled = target == wanted;
            }
            return wanted;
        }

        private IEnumerator PlaceAt(Transform marker, Vector3 target, float heightOffset = 0.95f)
        {
            SetKeys();
            orientation.enabled = false;
            motor.enabled = false;
            capsule.enabled = false;
            motor.transform.position = marker.position + Vector3.up * (0.035f - heightOffset);
            var direction = Vector3.ProjectOnPlane(target - motor.transform.position, Vector3.up);
            pivot.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            capsule.enabled = true;
            Physics.SyncTransforms();
            cameraFollow.SnapToTarget();
            yield return FramePair();
        }

        private IEnumerator PressScan()
        {
            SetKeys(Key.E);
            yield return FramePair();
            SetKeys();
            yield return FramePair();
        }

        private IEnumerator Hold(float seconds, params Key[] keys)
        {
            SetKeys(keys);
            var elapsed = 0f;
            while (elapsed + 0.0001f < seconds)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }
        }

        private static IEnumerator FramePair()
        {
            yield return null;
            yield return null;
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private static Collider MakeCollider(string title, Vector3 position, Transform parent, bool trigger, bool obstruction)
        {
            var fixture = new GameObject(title);
            fixture.layer = obstruction ? LayerMask.NameToLayer("ScanObstruction") : 0;
            fixture.transform.SetParent(parent, false);
            fixture.transform.position = position;
            var collider = fixture.AddComponent<BoxCollider>();
            collider.size = Vector3.one * 0.10f;
            collider.isTrigger = trigger;
            return collider;
        }

        private string ResultTitle() => hud.Find("Scan Result/Result Title").GetComponent<Text>().text;

        private void RememberResult(ScanResult result) => results.Add(result);

        private void AssertResult(ScanStatus status, ScanTarget target)
        {
            Assert.That(results, Is.Not.Empty, "No result was recorded for the E press.");
            Assert.That(results[^1].Status, Is.EqualTo(status));
            Assert.That(results[^1].Target, Is.EqualTo(target));
        }
    }
}
#endif
