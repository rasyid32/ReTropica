#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using ReTropica.Cameras;
using ReTropica.Diagnosis;
using ReTropica.Player;
using ReTropica.Scanning;
using ReTropica.ScanUI;
using ReTropica.ScanUI.Validation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ReTropica.Tests
{
    public sealed class ScanUIValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/ScanUI_Validation.unity";
        private static readonly WaitForSecondsRealtime PollInterval = new(0.22f);

        private Keyboard keyboard;
        private Mouse mouse;
        private ScanController scanner;
        private ScanResultPresenter presenter;
        private ScanResultView view;
        private ValidationRestorationReceiver receiver;
        private PlayerMovement motor;
        private PlayerVisualOrientation orientation;
        private CharacterController capsule;
        private Transform pivot;
        private Transform course;
        private ScanTarget[] targets;
        private bool oldBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            oldBackground = Application.runInBackground;
            Application.runInBackground = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            scanner = Object.FindFirstObjectByType<ScanController>();
            presenter = Object.FindFirstObjectByType<ScanResultPresenter>();
            view = Object.FindFirstObjectByType<ScanResultView>();
            receiver = Object.FindFirstObjectByType<ValidationRestorationReceiver>();
            motor = scanner.GetComponent<PlayerMovement>();
            orientation = motor.GetComponent<PlayerVisualOrientation>();
            capsule = motor.GetComponent<CharacterController>();
            pivot = motor.transform.Find("Visual Pivot");
            course = GameObject.Find("Exploration Course").transform;
            targets = Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None);
            keyboard = InputSystem.AddDevice<Keyboard>("ScanUITestKeyboard");
            mouse = InputSystem.AddDevice<Mouse>("ScanUITestMouse");
            yield return Settle();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null && keyboard.added)
            {
                InputSystem.RemoveDevice(keyboard);
            }
            if (mouse != null && mouse.added)
            {
                InputSystem.RemoveDevice(mouse);
            }
            Application.runInBackground = oldBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator HealthyShowsConditionAndExpiresWithoutRepair()
        {
            var settings = new SerializedObject(presenter);
            settings.FindProperty("healthySeconds").floatValue = 0.7f;
            settings.ApplyModifiedPropertiesWithoutUndo();
            yield return ScanSite("seedbed-01");

            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(Title, Is.EqualTo("Petak bibit"));
            Assert.That(Status, Is.EqualTo("Lingkungan sehat"));
            Assert.That(Body("Recommendation Section/Recommendation"), Is.EqualTo("Tidak diperlukan restorasi."));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
            Assert.That(Footer("Work Duration"), Is.Empty);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return new WaitForSecondsRealtime(0.73f);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Closed));
            Assert.That(view.IsOpen, Is.False);
            Assert.That(receiver.DeliveryCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator DisplaysAllDamageProfilesAndTheirAuthoredWorkDuration()
        {
            foreach (var sample in new[]
            {
                (id: "culvert-04", severity: DamageSeverity.Light, seconds: 10, label: "Kerusakan ringan"),
                (id: "bridge-03", severity: DamageSeverity.Medium, seconds: 20, label: "Kerusakan sedang"),
                (id: "mangrove-05", severity: DamageSeverity.Severe, seconds: 30, label: "Kerusakan parah")
            })
            {
                yield return ScanSite(sample.id);
                var result = presenter.DisplayedDiagnosis.Value;
                Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
                Assert.That(result.Severity, Is.EqualTo(sample.severity));
                Assert.That(result.TargetId, Is.EqualTo(sample.id));
                Assert.That(Title, Is.EqualTo(result.TargetName));
                Assert.That(Status, Is.EqualTo(sample.label));
                Assert.That(Body("Environment Category"), Is.EqualTo(result.EnvironmentCategory));
                Assert.That(Body("Assessment"), Is.EqualTo(result.ProblemDescription));
                Assert.That(Body("Impact Section/Impact"), Is.EqualTo(result.Impact));
                Assert.That(Body("Recommendation Section/Recommendation"), Is.EqualTo(result.Recommendation));
                Assert.That(Footer("Work Duration"), Is.EqualTo($"{sample.seconds} detik"));
                Assert.That(view.RepairButton.IsInteractable(), Is.True);
                Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(view.RepairButton.gameObject));
                AssertPanelGeometry();
                TestContext.WriteLine($"{sample.id} | {sample.label} | {sample.seconds} s | Repair focused.");
            }
        }

        [UnityTest]
        public IEnumerator MouseDoubleClickDeliversOneRequestWithoutChangingTheEnvironment()
        {
            yield return ScanSite("bridge-03");
            var bridge = Site("bridge-03");
            var condition = bridge.GetComponent<EnvironmentalCondition>();
            var collider = bridge.RelatedObjects.SelectMany(root => root.GetComponentsInChildren<Collider>()).First();
            var previousBounds = collider.bounds;
            var previousPosition = bridge.Anchor.position;
            var previousEnabled = collider.enabled;
            var playerPosition = motor.transform.position;
            var coordinates = ButtonCenter(view.RepairButton);

            yield return Click(coordinates);
            yield return Click(coordinates);
            Assert.That(receiver.DeliveryCount, Is.EqualTo(1));
            Assert.That(receiver.AcceptedCount, Is.EqualTo(1));
            var request = receiver.LastRequest.Value;
            Assert.That(request.TargetId, Is.EqualTo("bridge-03"));
            Assert.That(request.Target, Is.EqualTo(bridge));
            Assert.That(request.Condition, Is.EqualTo(EnvironmentalState.Damaged));
            Assert.That(request.Severity, Is.EqualTo(DamageSeverity.Medium));
            Assert.That(request.EstimatedWorkSeconds, Is.EqualTo(20));
            Assert.That(request.Diagnosis.Recommendation, Does.Contain("jembatan"));
            Assert.That(request.ValidatedScan.Status, Is.EqualTo(ScanStatus.Scanned));
            Assert.That(request.ValidatedScan.Distance, Is.LessThan(scanner.Radius));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Confirmed));
            Assert.That(Title, Is.EqualTo("Permintaan diterima"));
            Assert.That(condition.CurrentSeverity, Is.EqualTo(DamageSeverity.Medium));
            Assert.That(collider.enabled, Is.EqualTo(previousEnabled));
            Assert.That(collider.bounds, Is.EqualTo(previousBounds));
            Assert.That(bridge.Anchor.position, Is.EqualTo(previousPosition));
            Assert.That(motor.transform.position, Is.EqualTo(playerPosition));
            TestContext.WriteLine($"Mouse double click | delivered={receiver.DeliveryCount} | {request.TargetId} | {request.ValidatedScan.Distance:F3} m.");
        }

        [UnityTest]
        public IEnumerator EnterHeldAndRepeatedDoesNotResendOrCloseReceipt()
        {
            yield return ScanSite("culvert-04");
            SetKeys(Key.Enter);
            yield return new WaitForSecondsRealtime(0.35f);
            SetKeys();
            yield return Settle();
            yield return Press(Key.Enter);
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.EqualTo(1));
            Assert.That(receiver.LastRequest.Value.TargetId, Is.EqualTo("culvert-04"));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Confirmed));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
        }

        [UnityTest]
        public IEnumerator RepeatedFreshScanCannotBeAcceptedTwiceByTheValidationReceiver()
        {
            yield return ScanSite("culvert-04");
            yield return Press(Key.Enter);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Confirmed));
            yield return Press(Key.E);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            yield return Press(Key.Enter);
            Assert.That(receiver.AcceptedCount, Is.EqualTo(1));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Notice));
            Assert.That(Title, Is.EqualTo("Permintaan sudah tercatat"));
        }

        [UnityTest]
        public IEnumerator FreshScanTakesPrecedenceOverConfirmationQueuedInTheSameFrame()
        {
            yield return ScanSite("bridge-03");
            SetKeys(Key.E, Key.Enter);
            yield return Settle();
            SetKeys();
            yield return Settle();
            Assert.That(receiver.DeliveryCount, Is.Zero);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            Assert.That(view.RepairButton.IsInteractable(), Is.True);
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DisabledTargetIsRejectedAtConfirmationBeforeTheNextPoll()
        {
            yield return ScanSite("bridge-03");
            Site("bridge-03").gameObject.SetActive(false);
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.Zero);
            Assert.That(view.RepairButton.interactable, Is.False);
            Assert.That(Footer("Estimate Label"), Does.Contain("Sasaran berubah"));
        }

        [UnityTest]
        public IEnumerator RuntimeSeverityChangeRequiresARescan()
        {
            yield return ScanSite("bridge-03");
            Site("bridge-03").GetComponent<EnvironmentalCondition>().SetSeverity(DamageSeverity.Healthy);
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.Zero);
            Assert.That(view.RepairButton.interactable, Is.False);
            Assert.That(Footer("Estimate Label"), Does.Contain("Kondisi berubah"));
            Assert.That(presenter.DisplayedDiagnosis.Value.Severity, Is.EqualTo(DamageSeverity.Medium));
            yield return Press(Key.E);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Healthy));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
        }

        [UnityTest]
        public IEnumerator MovingOutOfRangeDisablesRepairAndReturningRestoresAvailability()
        {
            yield return ScanSite("bridge-03");
            var target = Site("bridge-03");
            var away = Vector3.ProjectOnPlane(motor.transform.position - target.Anchor.position, Vector3.up).normalized;
            Pose(motor.transform.position + away * 5f, target.Anchor.position);
            yield return PollInterval;
            Assert.That(scanner.EvaluateTarget(target).Status, Is.EqualTo(ScanStatus.OutOfRange));
            Assert.That(view.RepairButton.interactable, Is.False);
            Assert.That(Footer("Estimate Label"), Does.Contain("Dekati sasaran"));
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.Zero);
            Pose(target.transform.Find("Approach").position - Vector3.up * 0.915f, target.Anchor.position);
            yield return PollInterval;
            Assert.That(view.RepairButton.interactable, Is.True);
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.EqualTo(view.RepairButton.gameObject));
        }

        [UnityTest]
        public IEnumerator LineOfSightChangeIsCheckedAgainOnEnter()
        {
            yield return ScanSite("culvert-04");
            var target = Site("culvert-04");
            var blocker = new GameObject("Scan UI test obstruction");
            blocker.layer = LayerMask.NameToLayer("ScanObstruction");
            blocker.transform.position = Vector3.Lerp(scanner.Origin, target.Anchor.position, 0.5f);
            blocker.AddComponent<BoxCollider>().size = Vector3.one * 0.6f;
            yield return Press(Key.Enter);
            Assert.That(receiver.DeliveryCount, Is.Zero);
            Assert.That(view.RepairButton.interactable, Is.False);
            Assert.That(Footer("Estimate Label"), Does.Contain("garis pandang"));
            Object.Destroy(blocker);
            yield return PollInterval;
            Assert.That(view.RepairButton.interactable, Is.True);
            yield return Press(Key.Enter);
            Assert.That(receiver.AcceptedCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator FailedScansReplaceAnOpenDiagnosis()
        {
            yield return ScanSite("bridge-03");
            var drain = Site("culvert-04");
            Pose(drain.transform.Find("Obstructed Approach").position - Vector3.up * 0.915f, drain.Anchor.position);
            yield return Press(Key.E);
            AssertNotice("Sinyal terhalang");
            Assert.That(Body("Assessment"), Does.Contain("Coba pindai dari sudut lain."));

            yield return ScanSite("bridge-03");
            var target = Site("bridge-03");
            var direction = Vector3.ProjectOnPlane(target.Anchor.position - scanner.Origin, Vector3.up).normalized;
            KeepOnly(target);
            target.Anchor.position = scanner.Origin + direction * 7f;
            yield return Press(Key.E);
            AssertNotice("Target terlalu jauh");
            target.enabled = false;
            yield return Press(Key.E);
            AssertNotice("Tidak ada sasaran");

            drain.enabled = true;
            var data = new SerializedObject(drain.GetComponent<EnvironmentalCondition>());
            data.FindProperty("profile").objectReferenceValue = null;
            data.ApplyModifiedPropertiesWithoutUndo();
            Pose(drain.transform.Find("Approach").position - Vector3.up * 0.915f, drain.Anchor.position);
            yield return Press(Key.E);
            AssertNotice("Data belum tersedia");
            Assert.That(receiver.DeliveryCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator CloseButtonAndEscapeDismissThePanelThroughInputSystem()
        {
            yield return ScanSite("bridge-03");
            yield return Click(ButtonCenter(view.CloseButton));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Closed));
            Assert.That(view.IsOpen, Is.False);
            yield return Press(Key.E);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            yield return Press(Key.Escape);
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Closed));
            Assert.That(receiver.DeliveryCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ArrowMovementContinuesWhileThePanelStaysOpen()
        {
            yield return ScanSite("bridge-03");
            var start = motor.transform.position;
            var before = Time.timeScale;
            motor.enabled = true;
            orientation.enabled = true;
            SetKeys(Key.LeftArrow);
            yield return new WaitForSecondsRealtime(0.6f);
            SetKeys();
            yield return Settle();
            Assert.That(Vector3.Distance(start, motor.transform.position), Is.GreaterThan(0.6f));
            Assert.That(Time.timeScale, Is.EqualTo(before));
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Damage));
            Assert.That(Title, Is.EqualTo("Jembatan desa"));
            Assert.That(receiver.DeliveryCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ChangedFocusStillConfirmsTheExactDisplayedTarget()
        {
            yield return ScanSite("bridge-03");
            var bridge = Site("bridge-03");
            var river = Site("riverbank-02");
            foreach (var target in targets)
            {
                target.enabled = target == bridge || target == river;
            }
            var right = Quaternion.Euler(0f, 100f, 0f) * pivot.forward;
            river.Anchor.position = scanner.Origin + right * 2f;
            pivot.rotation = Quaternion.LookRotation(right);
            yield return Settle();
            Assert.That(scanner.Focus, Is.EqualTo(river));
            Assert.That(presenter.DisplayedDiagnosis.Value.TargetId, Is.EqualTo("bridge-03"));
            yield return Press(Key.Enter);
            Assert.That(receiver.LastRequest.Value.Target, Is.EqualTo(bridge));
        }

        [UnityTest]
        public IEnumerator LongDiagnosisScrollsWithoutClippingTheShellOrActions()
        {
            var target = Site("mangrove-05");
            var condition = target.GetComponent<EnvironmentalCondition>();
            var copy = Object.Instantiate(condition.Profile);
            var entry = new SerializedObject(copy);
            entry.FindProperty("entries").GetArrayElementAtIndex(1).FindPropertyRelative("assessment").stringValue =
                string.Concat(Enumerable.Repeat("Sampah hanyut menghambat pertukaran air di antara akar mangrove. ", 32));
            entry.ApplyModifiedPropertiesWithoutUndo();
            var conditionFields = new SerializedObject(condition);
            conditionFields.FindProperty("profile").objectReferenceValue = copy;
            conditionFields.ApplyModifiedPropertiesWithoutUndo();
            yield return ScanSite("mangrove-05");

            AssertPanelGeometry();
            var scroll = view.Panel.GetComponent<ScrollRect>();
            Assert.That(scroll.vertical, Is.True);
            Assert.That(scroll.verticalScrollbar.gameObject.activeInHierarchy, Is.True);
            Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
            var contentPosition = scroll.content.anchoredPosition.y;
            var coordinates = RectTransformUtility.WorldToScreenPoint(null, scroll.viewport.TransformPoint(scroll.viewport.rect.center));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = coordinates });
            yield return Settle();
            Assert.That(EventSystem.current.IsPointerOverGameObject(mouse.deviceId), Is.True);
            // Let the normal input update process the wheel delta before EventSystem.Update.
            // A second input update in the same frame can reset this relative control.
            InputSystem.QueueStateEvent(mouse, new MouseState { position = coordinates, scroll = new Vector2(0f, -120f) });
            yield return Settle();
            Assert.That(scroll.content.anchoredPosition.y, Is.GreaterThan(contentPosition + 4f));
            Assert.That(Title, Is.EqualTo("Alur pasang mangrove"));
            Assert.That(view.RepairButton.IsInteractable(), Is.True);
            Object.Destroy(copy);
        }

        private string Title => Body("Target Name");
        private string Status => view.Panel.Find("Scan Status").GetComponent<Text>().text;

        private string Body(string path) => view.Panel.Find("Viewport/Reading/" + path).GetComponent<Text>().text;
        private string Footer(string path) => view.Panel.Find("Repair Footer/" + path).GetComponent<Text>().text;
        private ScanTarget Site(string id) => targets.Single(target => target.Identifier == id);

        private void KeepOnly(ScanTarget wanted)
        {
            foreach (var target in targets)
            {
                target.enabled = target == wanted;
            }
        }

        private IEnumerator ScanSite(string id)
        {
            var target = Site(id);
            Pose(target.transform.Find("Approach").position - Vector3.up * 0.915f, target.Anchor.position);
            yield return Settle();
            Assert.That(scanner.Focus, Is.EqualTo(target));
            yield return Press(Key.E);
        }

        private void Pose(Vector3 position, Vector3 aim)
        {
            motor.enabled = false;
            orientation.enabled = false;
            capsule.enabled = false;
            motor.transform.position = position;
            pivot.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(aim - position, Vector3.up));
            capsule.enabled = true;
            Physics.SyncTransforms();
            Camera.main.GetComponent<FixedAngleCameraFollow>().SnapToTarget();
        }

        private void AssertNotice(string heading)
        {
            Assert.That(presenter.State, Is.EqualTo(ScanUIState.Notice));
            Assert.That(presenter.DisplayedDiagnosis, Is.Null);
            Assert.That(Title, Is.EqualTo(heading));
            Assert.That(view.RepairButton.gameObject.activeInHierarchy, Is.False);
            Assert.That(view.Panel.Find("Viewport/Reading/Impact Section").gameObject.activeSelf, Is.False);
        }

        private void AssertPanelGeometry()
        {
            var panel = view.Panel;
            var first = RectTransformUtility.WorldToScreenPoint(null, panel.TransformPoint(panel.rect.min));
            var last = RectTransformUtility.WorldToScreenPoint(null, panel.TransformPoint(panel.rect.max));
            Assert.That(first.x, Is.GreaterThan(Screen.width * 0.57f));
            Assert.That(first.y, Is.GreaterThan(5f));
            Assert.That(last.x, Is.LessThan(Screen.width - 5f));
            Assert.That(last.y, Is.LessThan(Screen.height * 0.70f));
            Assert.That(ButtonCenter(view.RepairButton).y, Is.LessThan(ButtonCenter(view.CloseButton).y - 100f));
        }

        private static Vector2 ButtonCenter(Button button)
        {
            var rect = button.GetComponent<RectTransform>();
            return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
        }

        private IEnumerator Click(Vector2 position)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left));
            InputSystem.Update();
            yield return Settle();
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
            InputSystem.Update();
            yield return Settle();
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
