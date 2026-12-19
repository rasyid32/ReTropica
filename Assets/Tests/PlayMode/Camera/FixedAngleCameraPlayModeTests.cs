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
    public sealed class FixedAngleCameraPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Camera_Validation.unity";
        private static readonly Quaternion BaselineRotation = Quaternion.Euler(47f, 32f, 0f);

        private Keyboard keyboard;
        private PlayerMovement motor;
        private CharacterController capsule;
        private Transform course;
        private Transform anchor;
        private Camera view;
        private FixedAngleCameraFollow follow;
        private GameObject stepTarget;
        private float previousCaptureDelta;
        private int previousFrameRate;
        private int previousVSync;
        private bool previousBackground;
        private float peakCameraStep;
        private float peakVerticalStep;

        [UnitySetUp]
        public IEnumerator LoadFixture()
        {
            previousCaptureDelta = Time.captureDeltaTime;
            previousFrameRate = Application.targetFrameRate;
            previousVSync = QualitySettings.vSyncCount;
            previousBackground = Application.runInBackground;
            Time.captureDeltaTime = 1f / 60f;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            Application.runInBackground = true;

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            course = GameObject.Find("Course Frame").transform;
            motor = Object.FindFirstObjectByType<PlayerMovement>();
            capsule = motor.GetComponent<CharacterController>();
            anchor = motor.transform.Find("Camera Follow Anchor");
            view = Camera.main;
            follow = view.GetComponent<FixedAngleCameraFollow>();
            keyboard = InputSystem.AddDevice<Keyboard>("ReTropicaCameraTestKeyboard");
            yield return ResetPlayer(Vector3.zero);
        }

        [UnityTearDown]
        public IEnumerator ReleaseFixture()
        {
            if (keyboard != null && keyboard.added)
            {
                SetKeys();
                InputSystem.RemoveDevice(keyboard);
            }

            if (stepTarget != null)
            {
                Object.Destroy(stepTarget);
            }

            Time.captureDeltaTime = previousCaptureDelta;
            Application.targetFrameRate = previousFrameRate;
            QualitySettings.vSyncCount = previousVSync;
            Application.runInBackground = previousBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator InitialPoseSnapsToPhase2AAnchorWithTheBaselineLens()
        {
            Assert.That(view.orthographic, Is.False);
            Assert.That(view.fieldOfView, Is.EqualTo(34f).Within(0.01f));
            Assert.That(anchor.localPosition.y, Is.EqualTo(0.65f).Within(0.001f));
            Assert.That(new SerializedObject(follow).FindProperty("target").objectReferenceValue, Is.EqualTo(anchor));

            follow.enabled = false;
            view.transform.SetPositionAndRotation(new Vector3(96f, 40f, -60f), Quaternion.identity);
            follow.enabled = true;
            Assert.That(Vector3.Distance(view.transform.position, DesiredPosition()), Is.LessThan(0.002f));
            var firstPose = view.transform.position;
            yield return null;
            yield return null;
            var nextPoseDelta = Vector3.Distance(view.transform.position, firstPose);
            Assert.That(nextPoseDelta, Is.LessThan(0.002f));
            AssertRotation();
            TestContext.WriteLine($"Enable snaps to the anchor; subsequent startup displacement {nextPoseDelta:F4} m.");
        }

        [UnityTest]
        public IEnumerator FollowsEightKeyboardDirectionsAndPreservesCameraRelativeControl()
        {
            var keys = new[]
            {
                new[] { Key.W }, new[] { Key.W, Key.D }, new[] { Key.D }, new[] { Key.S, Key.D },
                new[] { Key.S }, new[] { Key.S, Key.A }, new[] { Key.A }, new[] { Key.W, Key.A }
            };
            var directions = new[]
            {
                course.forward, course.forward + course.right, course.right, -course.forward + course.right,
                -course.forward, -course.forward - course.right, -course.right, course.forward - course.right
            };
            var minimumPlayerAlignment = 1f;
            var minimumCameraAlignment = 1f;
            var minViewport = Vector2.one;
            var maxViewport = Vector2.zero;

            for (var i = 0; i < keys.Length; i++)
            {
                yield return ResetPlayer(Vector3.zero);
                var origin = motor.transform.position;
                var cameraStart = view.transform.position;
                yield return Hold(0.47f, keys[i]);
                var playerDelta = Horizontal(motor.transform.position - origin);
                var cameraDelta = Horizontal(view.transform.position - cameraStart);
                var direction = directions[i].normalized;
                minimumPlayerAlignment = Mathf.Min(minimumPlayerAlignment, Vector3.Dot(playerDelta.normalized, direction));
                minimumCameraAlignment = Mathf.Min(minimumCameraAlignment, Vector3.Dot(cameraDelta.normalized, direction));
                Assert.That(playerDelta.magnitude, Is.GreaterThan(1.25f));
                Assert.That(cameraDelta.magnitude, Is.GreaterThan(0.60f));
                var point = view.WorldToViewportPoint(anchor.position);
                minViewport = Vector2.Min(minViewport, (Vector2)point);
                maxViewport = Vector2.Max(maxViewport, (Vector2)point);
                AssertRotation();
            }

            Assert.That(minimumPlayerAlignment, Is.GreaterThan(0.995f));
            Assert.That(minimumCameraAlignment, Is.GreaterThan(0.995f));
            Assert.That(minViewport.x, Is.GreaterThan(0.44f));
            Assert.That(maxViewport.x, Is.LessThan(0.56f));
            Assert.That(minViewport.y, Is.GreaterThan(0.37f));
            Assert.That(maxViewport.y, Is.LessThan(0.53f));
            TestContext.WriteLine($"8 directions; movement and camera dot {minimumPlayerAlignment:F4}/{minimumCameraAlignment:F4}.");
            TestContext.WriteLine($"Anchor viewport X {minViewport.x:F3}–{maxViewport.x:F3}, Y from top {1-maxViewport.y:F3}–{1-minViewport.y:F3}.");
        }

        [UnityTest]
        public IEnumerator ReversalAndStopKeepRotationFixedAndSettleWithoutDrift()
        {
            yield return Hold(0.55f, Key.W);
            yield return Hold(0.35f, Key.S);
            var turningPose = view.transform.position;
            yield return Hold(0.32f, Key.S);
            var reverseDistance = -Vector3.Dot(view.transform.position - turningPose, course.forward);
            Assert.That(reverseDistance, Is.GreaterThan(0.3f));
            yield return Hold(1.35f);
            var pose = view.transform.position;
            var residual = Vector3.Distance(pose, DesiredPosition());
            yield return Hold(0.42f);

            var drift = Vector3.Distance(pose, view.transform.position);
            Assert.That(residual, Is.LessThan(0.01f));
            Assert.That(drift, Is.LessThan(0.004f));
            Assert.That(peakCameraStep, Is.LessThan(0.07f));
            TestContext.WriteLine($"Reversal moved camera back {reverseDistance:F3} m; peak step {peakCameraStep:F4} m/frame, settle residual {residual:F4} m, idle drift {drift:F4} m.");
        }

        [UnityTest]
        public IEnumerator TracksAscentAndDescentWithVerticalDamping()
        {
            yield return ResetPlayer(new Vector3(-2.15f, 0f, 3.95f));
            var groundY = motor.transform.position.y;
            var initialCameraY = view.transform.position.y;
            yield return Hold(2.24f, Key.W);
            yield return Hold(1.40f);
            var upperY = motor.transform.position.y;
            var cameraRise = view.transform.position.y - initialCameraY;
            Assert.That(cameraRise, Is.EqualTo(upperY - groundY).Within(0.012f));
            Assert.That(upperY-groundY, Is.InRange(0.94f, 1.03f));
            Assert.That(motor.IsGrounded, Is.True);

            yield return Hold(2.33f, Key.S);
            yield return Hold(1.40f);
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(motor.transform.position.y, Is.InRange(-0.02f, 0.045f));
            Assert.That(view.transform.position.y, Is.EqualTo(DesiredPosition().y).Within(0.012f));
            Assert.That(peakVerticalStep, Is.LessThan(0.055f));
            TestContext.WriteLine($"Ramp 12°; player rise {upperY-groundY:F3} m, camera rise {cameraRise:F3} m, maximum vertical step {peakVerticalStep:F4} m/frame.");
        }

        [UnityTest]
        public IEnumerator DampingMatchesAtThirtySixtyAndOneTwentyHertz()
        {
            stepTarget = new GameObject("Step Target");
            var baseline = Vector3.zero;
            foreach (var hz in new[] { 30, 60, 120 })
            {
                Time.captureDeltaTime = 1f / hz;
                stepTarget.transform.position = Vector3.zero;
                follow.SetTarget(stepTarget.transform);
                follow.SnapToTarget();
                // Let Unity apply the new capture step before changing the target.
                yield return null;
                var start = view.transform.position;

                stepTarget.transform.position = new Vector3(2.8f, 1.35f, -1.7f);
                for (var frame = 0; frame < hz * 3 / 10; frame++) yield return null;
                var moved = view.transform.position - start;
                Assert.That(moved.x, Is.InRange(1.90f, 1.97f));
                Assert.That(moved.y, Is.InRange(0.66f, 0.73f));
                AssertRotation();
                if (hz == 30)
                {
                    baseline = moved;
                }
                else
                {
                    Assert.That(Vector3.Distance(moved, baseline), Is.LessThan(0.002f));
                }

                TestContext.WriteLine($"{hz} Hz at 0.30 s: camera Δx {moved.x:F4} m, Δy {moved.y:F4} m, Δz {moved.z:F4} m.");
            }

            follow.SetTarget(anchor);
        }

        [UnityTest]
        public IEnumerator ComparisonLensesKeepASimilarCharacterScaleInOpenFraming()
        {
            var perspective = SilhouetteViewport();
            var serialized = new SerializedObject(follow);
            serialized.FindProperty("orthographic").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            yield return null;
            yield return null;
            Assert.That(view.orthographic, Is.True);
            AssertRotation();

            var ortho = SilhouetteViewport();
            Assert.That(perspective.Height, Is.InRange(0.07f, 0.10f));
            Assert.That(ortho.Height, Is.InRange(0.07f, 0.10f));
            Assert.That(ortho.Height, Is.EqualTo(perspective.Height).Within(0.005f));
            Assert.That(perspective.center.x, Is.InRange(0.47f, 0.53f));
            Assert.That(perspective.center.y, Is.InRange(0.42f, 0.48f));
            TestContext.WriteLine($"Perspective silhouette {perspective.Height:P2}, center top {(1-perspective.center.y):P2}; orthographic silhouette {ortho.Height:P2}, center top {(1-ortho.center.y):P2}.");
        }

        private IEnumerator ResetPlayer(Vector3 local)
        {
            SetKeys();
            motor.enabled = false;
            capsule.enabled = false;
            motor.transform.position = course.TransformPoint(local);
            capsule.enabled = true;
            motor.enabled = true;
            Physics.SyncTransforms();
            yield return null;
            yield return null;
            follow.SnapToTarget();
            peakCameraStep = 0f;
            peakVerticalStep = 0f;
        }

        private IEnumerator Hold(float duration, params Key[] keys)
        {
            SetKeys(keys);
            var elapsed = 0f;
            var prior = view.transform.position;
            while (elapsed + 0.0001f < duration)
            {
                yield return null;
                elapsed += Time.deltaTime;
                var pose = view.transform.position;
                peakCameraStep = Mathf.Max(peakCameraStep, Vector3.Distance(pose, prior));
                peakVerticalStep = Mathf.Max(peakVerticalStep, Mathf.Abs(pose.y-prior.y));
                prior = pose;
                AssertRotation();
            }
        }

        private void SetKeys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            InputSystem.Update();
        }

        private Vector3 DesiredPosition() =>
            anchor.position + course.forward * 0.9f - BaselineRotation * Vector3.forward * 18.5f;

        private void AssertRotation() =>
            Assert.That(Quaternion.Angle(view.transform.rotation, BaselineRotation), Is.LessThan(0.05f));

        private static Vector3 Horizontal(Vector3 point) => Vector3.ProjectOnPlane(point, Vector3.up);

        private (float Height, Vector2 center) SilhouetteViewport()
        {
            var min = Vector2.one;
            var max = Vector2.zero;
            foreach (var filter in motor.GetComponentsInChildren<MeshFilter>())
            {
                foreach (var point in filter.sharedMesh.vertices)
                {
                    var viewport = view.WorldToViewportPoint(filter.transform.TransformPoint(point));
                    min = Vector2.Min(min, (Vector2)viewport);
                    max = Vector2.Max(max, (Vector2)viewport);
                }
            }

            return (max.y-min.y, (min+max)*0.5f);
        }
    }
}
#endif
