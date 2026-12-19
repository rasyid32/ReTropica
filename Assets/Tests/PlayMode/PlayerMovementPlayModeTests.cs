#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using ReTropica.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ReTropica.Tests
{
    public sealed class PlayerMovementPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/PlayerMovement_Validation.unity";
        private static readonly Vector3 OpenGround = new(-1.65f, 0f, -5.80f);

        private Keyboard keyboard;
        private Transform course;
        private Transform player;
        private Transform visual;
        private PlayerMovement motor;
        private CharacterController capsule;

        private float previousCaptureDelta;
        private int previousTargetFrameRate;
        private int previousVSync;
        private bool previousRunInBackground;
        private float elapsed;

        [UnitySetUp]
        public IEnumerator LoadFixture()
        {
            previousCaptureDelta = Time.captureDeltaTime;
            previousTargetFrameRate = Application.targetFrameRate;
            previousVSync = QualitySettings.vSyncCount;
            previousRunInBackground = Application.runInBackground;

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
            Application.runInBackground = true;
            Time.captureDeltaTime = 1f / 60f;

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            keyboard = InputSystem.AddDevice<Keyboard>("ReTropicaTestKeyboard");

            var fixture = GameObject.Find("Fixture Frame");
            Assert.That(fixture, Is.Not.Null, "The movement validation scene did not load.");
            course = fixture.transform;
            motor = Object.FindFirstObjectByType<PlayerMovement>();
            Assert.That(motor, Is.Not.Null, "The movement validation scene is missing its player prefab instance.");
            player = motor.transform;
            capsule = player.GetComponent<CharacterController>();

            visual = player.Find("Visual Pivot");

            yield return ResetAt(OpenGround);
        }

        [UnityTearDown]
        public IEnumerator ReleaseFixture()
        {
            if (keyboard != null && keyboard.added)
            {
                SetKeys();
                InputSystem.RemoveDevice(keyboard);
            }

            Time.captureDeltaTime = previousCaptureDelta;
            Application.targetFrameRate = previousTargetFrameRate;
            QualitySettings.vSyncCount = previousVSync;
            Application.runInBackground = previousRunInBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator PrefabHasIndependentVisualAnchorsAndCollision()
        {
            Assert.That(capsule.height, Is.EqualTo(1.45f).Within(0.001f));
            Assert.That(capsule.radius, Is.EqualTo(0.28f).Within(0.001f));
            Assert.That(player.GetComponentsInChildren<Collider>().Length, Is.EqualTo(1));
            Assert.That(player.GetComponentsInChildren<Rigidbody>(), Is.Empty);
            Assert.That(player.Find("Camera Follow Anchor").localPosition.y, Is.EqualTo(0.65f).Within(0.001f));
            Assert.That(visual.Find("Scanner Anchor"), Is.Not.Null);
            Assert.That(motor.IsGrounded, Is.True);

            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var moveInput = player.GetComponent<PlayerMoveInput>();
            var projectMove = asset.FindAction("Player/Move", true);
            var wasEnabled = projectMove.enabled;
            var instanceSettings = new SerializedObject(moveInput);
            Assert.That(instanceSettings.FindProperty("inputActions").objectReferenceValue, Is.EqualTo(asset));
            moveInput.enabled = false;
            Assert.That(projectMove.enabled, Is.EqualTo(wasEnabled));
            moveInput.enabled = true;
            Assert.That(projectMove.enabled, Is.EqualTo(wasEnabled));
            yield return null;
        }

        [UnityTest]
        public IEnumerator WasdAndArrowsMoveInAllFourCameraDirections()
        {
            var keys = new[] { Key.W, Key.S, Key.A, Key.D, Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow };
            var forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
            var right = Vector3.Cross(Vector3.up, forward);
            var expected = new[] { forward, -forward, -right, right, forward, -forward, -right, right };
            var minimumAlignment = 1f;

            for (var i = 0; i < keys.Length; i++)
            {
                yield return ResetAt(OpenGround);
                var start = player.position;
                yield return Hold(0.45f, keys[i]);

                var delta = OnGround(player.position - start);
                var alignment = Vector3.Dot(delta.normalized, expected[i]);
                minimumAlignment = Mathf.Min(minimumAlignment, alignment);
                Assert.That(delta.magnitude, Is.GreaterThan(1.15f), keys[i].ToString());
                Assert.That(alignment, Is.GreaterThan(0.995f), keys[i].ToString());
            }

            TestContext.WriteLine($"8 key directions, minimum camera alignment dot = {minimumAlignment:F4}");
        }

        [UnityTest]
        public IEnumerator DiagonalAndCardinalShareTopSpeed()
        {
            yield return Hold(0.27f, Key.W);
            var start = player.position;
            yield return Hold(0.42f, Key.W);
            var cardinal = OnGround(player.position - start).magnitude / elapsed;

            yield return ResetAt(OpenGround);
            yield return Hold(0.27f, Key.UpArrow, Key.RightArrow);
            start = player.position;
            yield return Hold(0.42f, Key.UpArrow, Key.RightArrow);
            var delta = OnGround(player.position - start);
            var diagonal = delta.magnitude / elapsed;
            var local = course.InverseTransformDirection(delta);
            Assert.That(cardinal, Is.EqualTo(3.5f).Within(0.09f));
            Assert.That(diagonal, Is.EqualTo(cardinal).Within(0.06f));
            Assert.That(local.x, Is.EqualTo(local.z).Within(0.05f));
            TestContext.WriteLine($"Steady speed: cardinal {cardinal:F3} m/s, diagonal {diagonal:F3} m/s");
        }

        [UnityTest]
        public IEnumerator StartsImmediatelyReversesAndSettlesWithoutIdleDrift()
        {
            var right = course.right;
            var start = player.position;
            SetKeys(Key.D);
            yield return null;
            var firstFrame = Vector3.Dot(player.position - start, right);
            Assert.That(firstFrame, Is.GreaterThan(0.002f).And.LessThan(0.035f));

            yield return Hold(0.38f, Key.D);
            Assert.That(Vector3.Angle(visual.forward, right), Is.LessThan(2f));
            SetKeys(Key.A);
            yield return null;
            // Observe the visual after the LateUpdate that consumed the reversed direction.
            yield return null;
            var intermediateTurn = Vector3.Angle(visual.forward, right);
            Assert.That(intermediateTurn, Is.GreaterThan(3f).And.LessThan(35f));

            start = player.position;
            yield return Hold(0.48f, Key.A);
            Assert.That(Vector3.Dot(player.position - start, right), Is.LessThan(-0.65f));
            Assert.That(Vector3.Angle(visual.forward, -right), Is.LessThan(2f));

            start = player.position;
            yield return Hold(0.22f);
            var stoppingDistance = OnGround(player.position - start).magnitude;
            Assert.That(stoppingDistance, Is.InRange(0.08f, 0.28f));
            var settled = player.position;
            yield return Hold(0.33f);
            Assert.That(Vector3.Distance(settled, player.position), Is.LessThan(0.006f));
            TestContext.WriteLine($"First frame {firstFrame:F4} m, reversal turn {intermediateTurn:F1}°, release distance {stoppingDistance:F3} m");
        }

        [UnityTest]
        public IEnumerator AscendsRestsAndDescendsTheTwelveDegreeRamp()
        {
            yield return ResetAt(new Vector3(-4.5f, 0f, -1.6f));
            yield return Hold(1.17f, Key.W);
            var slopeHeight = player.position.y;
            Assert.That(slopeHeight, Is.InRange(0.22f, 0.60f));
            Assert.That(motor.IsGrounded, Is.True);

            yield return Hold(0.22f);
            var restedOnRamp = player.position;
            yield return Hold(0.45f);
            var idleDrift = Vector3.Distance(player.position, restedOnRamp);
            Assert.That(idleDrift, Is.LessThan(0.012f), "Ground hold must not drift on a mild slope.");

            yield return Hold(1.34f, Key.W);
            yield return Hold(0.20f);
            var landingHeight = player.position.y;
            Assert.That(landingHeight, Is.InRange(0.94f, 1.04f));
            Assert.That(motor.IsGrounded, Is.True);

            yield return Hold(2.55f, Key.S);
            yield return Hold(0.23f);
            Assert.That(player.position.y, Is.InRange(-0.025f, 0.06f));
            Assert.That(motor.IsGrounded, Is.True);
            TestContext.WriteLine($"Ramp height {slopeHeight:F3} m, landing {landingHeight:F3} m, idle drift {idleDrift:F4} m");
        }

        [UnityTest]
        public IEnumerator ContinuousMovementCannotCrossTheThinWallOrTreeTrunk()
        {
            yield return ResetAt(new Vector3(0.60f, 0f, -4.10f));
            yield return Hold(1.55f, Key.W);
            var blocked = LocalPosition();
            yield return Hold(0.38f, Key.W);
            var wall = LocalPosition();
            Assert.That(wall.z, Is.InRange(-1.42f, -1.20f));
            Assert.That(wall.z, Is.EqualTo(blocked.z).Within(0.012f));

            yield return ResetAt(new Vector3(7.55f, 0f, -0.05f));
            yield return Hold(1.60f, Key.UpArrow);
            blocked = LocalPosition();
            yield return Hold(0.33f, Key.UpArrow);
            var tree = LocalPosition();
            Assert.That(tree.z, Is.InRange(2.60f, 2.83f));
            Assert.That(tree.z, Is.EqualTo(blocked.z).Within(0.015f));
            TestContext.WriteLine($"Blocked at local Z = {wall.z:F3} m (wall), {tree.z:F3} m (tree)");
        }

        [UnityTest]
        public IEnumerator NarrowLaneRemainsTraversableAndGravityFindsGround()
        {
            yield return ResetAt(new Vector3(3.75f, 0f, -2.60f));
            yield return Hold(1.60f, Key.W);
            var lane = LocalPosition();
            Assert.That(lane.z, Is.GreaterThan(2.50f));
            Assert.That(lane.x, Is.EqualTo(3.75f).Within(0.020f));
            Assert.That(motor.IsGrounded, Is.True);

            yield return ResetAt(OpenGround + Vector3.up * 0.85f);
            Assert.That(motor.IsGrounded, Is.False);
            yield return Hold(0.48f);
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(player.position.y, Is.InRange(-0.025f, 0.06f));
            TestContext.WriteLine($"Narrow lane local X/Z = {lane.x:F3}/{lane.z:F3} m, landing height {player.position.y:F3} m");
        }

        [UnityTest]
        public IEnumerator MovementTimestepDoesNotChangeSteadyVelocity()
        {
            foreach (var hz in new[] { 30, 60, 120 })
            {
                Time.captureDeltaTime = 1f / hz;
                yield return ResetAt(OpenGround);
                yield return Hold(0.30f, Key.W, Key.D);
                var start = player.position;
                yield return Hold(0.43f, Key.W, Key.D);
                var speed = OnGround(player.position - start).magnitude / elapsed;
                Assert.That(speed, Is.EqualTo(3.5f).Within(0.085f), $"Simulated timestep 1/{hz} s");
                TestContext.WriteLine($"Simulated {hz} Hz movement timestep: {speed:F3} m/s");
            }
        }

        [UnityTest]
        public IEnumerator UncapturedFramePacingDoesNotChangeSteadyVelocity()
        {
            Time.captureDeltaTime = 0f;
            foreach (var requested in new[] { 30, 60, 120 })
            {
                Application.targetFrameRate = requested;
                yield return ResetAt(OpenGround);
                yield return Hold(0.33f, Key.UpArrow, Key.RightArrow);
                var start = player.position;
                var started = Time.realtimeSinceStartupAsDouble;
                var startFrame = Time.frameCount;
                yield return Hold(0.49f, Key.UpArrow, Key.RightArrow);
                var observed = (Time.frameCount - startFrame) / (Time.realtimeSinceStartupAsDouble - started);
                var speed = OnGround(player.position - start).magnitude / elapsed;

                Assert.That(speed, Is.EqualTo(3.5f).Within(0.11f), $"Requested Editor frame cap {requested} Hz");
                Assert.That(motor.IsGrounded, Is.True);
                TestContext.WriteLine($"Requested {requested} fps, observed {observed:F1} fps, speed {speed:F3} m/s");
            }
        }

        private IEnumerator ResetAt(Vector3 local)
        {
            SetKeys();
            motor.enabled = false;
            capsule.enabled = false;
            player.position = course.TransformPoint(local);
            capsule.enabled = true;
            motor.enabled = true;
            Physics.SyncTransforms();
            yield return null;
            yield return null;
        }

        private IEnumerator Hold(float requestedSeconds, params Key[] keys)
        {
            SetKeys(keys);
            elapsed = 0f;
            while (elapsed + 0.0001f < requestedSeconds)
            {
                yield return null;
                elapsed += Time.deltaTime;
            }
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private Vector3 LocalPosition() => course.InverseTransformPoint(player.position);
        private static Vector3 OnGround(Vector3 value) => Vector3.ProjectOnPlane(value, Vector3.up);
    }
}
#endif
