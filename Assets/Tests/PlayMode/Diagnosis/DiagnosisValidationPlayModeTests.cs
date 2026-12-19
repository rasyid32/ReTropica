#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ReTropica.Diagnosis;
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
    public sealed class DiagnosisValidationPlayModeTests
    {
        private const string ScenePath = "Assets/Scenes/Validation/Diagnosis_Validation.unity";

        private readonly List<(ScanResult Scan, EnvironmentalDiagnosis? Diagnosis)> results = new();
        private Keyboard keyboard;
        private DiagnosisController controller;
        private ScanController scanner;
        private PlayerMovement motor;
        private Transform pivot;
        private Transform hud;
        private ScanTarget[] sites;
        private bool previousBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            previousBackground = Application.runInBackground;
            Application.runInBackground = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));

            controller = Object.FindFirstObjectByType<DiagnosisController>();
            scanner = controller.GetComponent<ScanController>();
            motor = controller.GetComponent<PlayerMovement>();
            motor.enabled = false;
            controller.GetComponent<PlayerVisualOrientation>().enabled = false;
            pivot = controller.transform.Find("Visual Pivot");
            hud = GameObject.Find("Scan HUD").transform;
            sites = Object.FindObjectsByType<ScanTarget>(FindObjectsSortMode.None);
            keyboard = InputSystem.AddDevice<Keyboard>("ReTropicaDiagnosisTestKeyboard");
            results.Clear();
            controller.Completed += Record;
            yield return Settle();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (controller != null)
            {
                controller.Completed -= Record;
            }
            if (keyboard != null && keyboard.added)
            {
                SetKeys();
                InputSystem.RemoveDevice(keyboard);
            }

            Application.runInBackground = previousBackground;
            yield return null;
        }

        [UnityTest]
        public IEnumerator HealthySitesGiveStableIdentityAndNoRestoration()
        {
            Assert.That(sites.Select(site => site.Identifier), Is.EquivalentTo(new[]
                { "seedbed-01", "riverbank-02", "bridge-03", "culvert-04", "mangrove-05" }));
            Assert.That(controller.LatestDiagnosis, Is.Null);
            Assert.That(DiagnosisPanel.activeSelf, Is.False);

            yield return ScanSite("seedbed-01");
            AssertDiagnosis("seedbed-01", "Petak bibit", "Persemaian", DamageSeverity.Healthy, 0,
                "Bibit tumbuh dengan baik.", "menyediakan bibit", "Tidak diperlukan restorasi.");
            Assert.That(CardText("Severity"), Does.Contain("Lingkungan sehat"));
            Assert.That(CardText("Estimated Work"), Is.Empty);

            yield return ScanSite("riverbank-02");
            AssertDiagnosis("riverbank-02", "Tepian sungai", "Tepian sungai", DamageSeverity.Healthy, 0,
                "Tepian sungai stabil dan bebas gangguan.", "menjaga tanah", "Tidak diperlukan restorasi.");
        }

        [UnityTest]
        public IEnumerator CulvertGivesLightDiagnosisAndTenSecondsOfWork()
        {
            yield return ScanSite("culvert-04");
            AssertDiagnosis("culvert-04", "Saluran air", "Saluran sungai", DamageSeverity.Light, 10,
                "Ranting dan endapan menghambat aliran air.", "menggenang", "Warga membersihkan sumbatan saluran.");
            Assert.That(CardText("Severity"), Does.Contain("Kerusakan ringan"));
            Assert.That(CardText("Estimated Work"), Does.Contain("10 detik"));
        }

        [UnityTest]
        public IEnumerator BridgeGivesMediumDiagnosisAndTwentySecondsOfWork()
        {
            yield return ScanSite("bridge-03");
            AssertDiagnosis("bridge-03", "Jembatan desa", "Infrastruktur desa", DamageSeverity.Medium, 20,
                "Sebagian papan dan pagar jembatan rusak.", "menyeberang terganggu",
                "Warga bergotong royong memperbaiki bagian jembatan yang rusak.");
            Assert.That(CardText("Severity"), Does.Contain("Kerusakan sedang"));
            Assert.That(CardText("Estimated Work"), Does.Contain("20 detik"));
        }

        [UnityTest]
        public IEnumerator MangroveGivesSevereDiagnosisAndThirtySecondsOfCleanup()
        {
            yield return ScanSite("mangrove-05");
            AssertDiagnosis("mangrove-05", "Alur pasang mangrove", "Habitat mangrove", DamageSeverity.Severe, 30,
                "Sampah hanyut menyumbat alur pasang.", "Pertukaran air",
                "Warga bergotong royong membersihkan sampah dan membuka kembali alur pasang.");
            Assert.That(CardText("Severity"), Does.Contain("Kerusakan parah"));
            Assert.That(CardText("Estimated Work"), Does.Contain("30 detik"));
            Assert.That(CardText("Estimated Work"), Does.Contain("kerja warga"));
            Assert.That(DiagnosisPanel.GetComponentsInChildren<Button>(true), Is.Empty);
        }

        [UnityTest]
        public IEnumerator BlockedOutOfRangeAndNoTargetClearPreviousDiagnosis()
        {
            yield return ScanSite("culvert-04");
            var target = Site("culvert-04");
            yield return PlaceAt(target.transform.Find("Obstructed Approach"), target.Anchor.position);
            yield return Press();
            AssertFailure(ScanStatus.Blocked, "Sinyal terhalang");
            Assert.That(results[^1].Scan.Blocker.name, Is.EqualTo("Signal Obstruction Boulder"));
            Assert.That(results[^1].Scan.Distance, Is.LessThan(scanner.Radius));

            yield return ScanSite("seedbed-01");
            var seedbed = Site("seedbed-01");
            foreach (var other in sites.Where(other => other != seedbed))
            {
                other.enabled = false;
            }
            seedbed.Anchor.position = scanner.Origin + pivot.forward * 7f;
            yield return Settle();
            yield return Press();
            AssertFailure(ScanStatus.OutOfRange, "Target terlalu jauh");

            seedbed.Anchor.position = scanner.Origin + pivot.forward * 2f;
            seedbed.Anchor.position += Vector3.up * 1.1f;
            Physics.SyncTransforms();
            yield return Settle();
            yield return Press();
            Assert.That(controller.LatestDiagnosis.HasValue, Is.True);
            seedbed.enabled = false;
            yield return Settle();
            yield return Press();
            AssertFailure(ScanStatus.NoTarget, "Tidak ada target");
        }

        [UnityTest]
        public IEnumerator HoldingScanEmitsOnceAndRescanReadsRuntimeWithoutMutatingTheProfile()
        {
            var target = Site("bridge-03");
            yield return PlaceAt(target.transform.Find("Approach"), target.Anchor.position);
            var condition = target.GetComponent<EnvironmentalCondition>();
            var profileBefore = EditorJsonUtility.ToJson(condition.Profile);
            SetKeys(Key.E);
            for (var frame = 0; frame < 10; frame++)
            {
                yield return null;
            }
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Diagnosis.Value.Severity, Is.EqualTo(DamageSeverity.Medium));
            SetKeys();
            yield return Settle();

            condition.SetSeverity(DamageSeverity.Healthy);
            yield return Press();
            Assert.That(results.Count, Is.EqualTo(2));
            Assert.That(results[0].Diagnosis.Value.EstimatedWorkSeconds, Is.EqualTo(20));
            Assert.That(results[1].Diagnosis.Value.EstimatedWorkSeconds, Is.Zero);
            Assert.That(controller.LatestDiagnosis.Value.Severity, Is.EqualTo(DamageSeverity.Healthy));
            Assert.That(CardText("Target Name"), Is.EqualTo("Jembatan desa"));
            Assert.That(CardText("Estimated Work"), Is.Empty);
            Assert.That(EditorJsonUtility.ToJson(condition.Profile), Is.EqualTo(profileBefore));
            Assert.That(new SerializedObject(condition).FindProperty("initialSeverity").enumValueIndex,
                Is.EqualTo((int)DamageSeverity.Medium));
        }

        [UnityTest]
        public IEnumerator FocusChangeDoesNotReplaceLastScanIdentity()
        {
            yield return ScanSite("mangrove-05");
            var baseline = controller.LatestDiagnosis.Value;
            var riverbank = Site("riverbank-02");
            yield return PlaceAt(riverbank.transform.Find("Approach"), riverbank.Anchor.position);
            Assert.That(scanner.Focus, Is.EqualTo(riverbank));
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(controller.LatestDiagnosis.Value.TargetId, Is.EqualTo("mangrove-05"));
            Assert.That(CardText("Target Name"), Is.EqualTo("Alur pasang mangrove"));

            yield return Press();
            Assert.That(controller.LatestDiagnosis.Value.TargetId, Is.EqualTo("riverbank-02"));
            Assert.That(baseline.TargetName, Is.EqualTo("Alur pasang mangrove"));
            Assert.That(baseline.Severity, Is.EqualTo(DamageSeverity.Severe));
        }

        [UnityTest]
        public IEnumerator MissingDataAndInactiveOrDestroyedTargetsNeverGiveADiagnosis()
        {
            yield return ScanSite("bridge-03");
            var bridge = Site("bridge-03");
            var successfulScan = results[^1].Scan;
            var condition = bridge.GetComponent<EnvironmentalCondition>();
            condition.SetSeverity(DamageSeverity.Light);
            yield return Press();
            Assert.That(results[^1].Scan.Status, Is.EqualTo(ScanStatus.Scanned));
            Assert.That(controller.LatestDiagnosis, Is.Null, "No authored Light entry for this profile.");
            Assert.That(CardText("Severity"), Does.Contain("Data belum tersedia"));

            condition.SetSeverity(DamageSeverity.Medium);
            var fields = new SerializedObject(condition);
            var profile = fields.FindProperty("profile");
            profile.objectReferenceValue = null;
            fields.ApplyModifiedPropertiesWithoutUndo();
            yield return Press();
            Assert.That(results[^1].Scan.Target, Is.EqualTo(bridge));
            Assert.That(results[^1].Diagnosis, Is.Null);
            Assert.That(CardText("Recommendation"), Is.Empty);
            Assert.That(CardText("Estimated Work"), Is.Empty);

            Object.Destroy(condition);
            yield return null;
            yield return Press();
            Assert.That(results[^1].Scan.Status, Is.EqualTo(ScanStatus.Scanned));
            Assert.That(results[^1].Diagnosis, Is.Null);

            bridge.gameObject.SetActive(false);
            Assert.That(EnvironmentalDiagnosis.Evaluate(successfulScan), Is.Null);
            Object.Destroy(bridge.gameObject);
            yield return Settle();
            Assert.That(EnvironmentalDiagnosis.Evaluate(successfulScan), Is.Null);
            Assert.That(RestorationDuration.SecondsFor((DamageSeverity)999), Is.Null);
        }

        private GameObject DiagnosisPanel => hud.Find("Diagnosis Result").gameObject;
        private string CardText(string child) => DiagnosisPanel.transform.Find(child).GetComponent<Text>().text;
        private ScanTarget Site(string id) => sites.Single(site => site.Identifier == id);

        private void Record(ScanResult scan, EnvironmentalDiagnosis? diagnosis) => results.Add((scan, diagnosis));

        private IEnumerator ScanSite(string id)
        {
            var site = Site(id);
            yield return PlaceAt(site.transform.Find("Approach"), site.Anchor.position);
            Assert.That(scanner.Focus, Is.EqualTo(site));
            yield return Press();
        }

        private IEnumerator PlaceAt(Transform marker, Vector3 target)
        {
            var capsule = motor.GetComponent<CharacterController>();
            capsule.enabled = false;
            motor.transform.position = marker.position - Vector3.up * 0.915f;
            var facing = Vector3.ProjectOnPlane(target - motor.transform.position, Vector3.up);
            pivot.rotation = Quaternion.LookRotation(facing.normalized, Vector3.up);
            capsule.enabled = true;
            Physics.SyncTransforms();
            yield return Settle();
        }

        private IEnumerator Press()
        {
            var previousCount = results.Count;
            SetKeys(Key.E);
            yield return Settle();
            SetKeys();
            yield return Settle();
            Assert.That(results.Count, Is.EqualTo(previousCount + 1), "Expected one completed event per E press.");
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

        private void AssertDiagnosis(string id, string name, string category, DamageSeverity severity,
            int seconds, string description, string impactFragment, string recommendation)
        {
            Assert.That(results[^1].Scan.Status, Is.EqualTo(ScanStatus.Scanned));
            Assert.That(results[^1].Scan.Target.Identifier, Is.EqualTo(id));
            Assert.That(results[^1].Diagnosis.HasValue, Is.True);
            var diagnosis = results[^1].Diagnosis.Value;
            Assert.That(diagnosis.TargetId, Is.EqualTo(id));
            Assert.That(diagnosis.TargetName, Is.EqualTo(name));
            Assert.That(diagnosis.EnvironmentCategory, Is.EqualTo(category));
            Assert.That(diagnosis.Condition, Is.EqualTo(seconds == 0 ? EnvironmentalState.Healthy : EnvironmentalState.Damaged));
            Assert.That(diagnosis.Severity, Is.EqualTo(severity));
            Assert.That(diagnosis.EstimatedWorkSeconds, Is.EqualTo(seconds));
            Assert.That(diagnosis.IsRestorationEligible, Is.EqualTo(seconds > 0));
            Assert.That(diagnosis.ProblemDescription, Is.EqualTo(description));
            Assert.That(diagnosis.Impact, Does.Contain(impactFragment));
            Assert.That(diagnosis.Recommendation, Is.EqualTo(recommendation));
            Assert.That(DiagnosisPanel.activeSelf, Is.True);
            Assert.That(CardText("Target Name"), Is.EqualTo(name));
            Assert.That(CardText("Assessment"), Is.EqualTo(description));
            Assert.That(CardText("Recommendation"), Is.EqualTo(recommendation));
            Assert.That(hud.Find("Scan Result").gameObject.activeSelf, Is.False);
            TestContext.WriteLine($"{id} | {severity} | {seconds} s | eligible={diagnosis.IsRestorationEligible}");
        }

        private void AssertFailure(ScanStatus status, string label)
        {
            Assert.That(results[^1].Scan.Status, Is.EqualTo(status));
            Assert.That(results[^1].Diagnosis, Is.Null);
            Assert.That(controller.LatestDiagnosis, Is.Null);
            Assert.That(DiagnosisPanel.activeSelf, Is.False);
            Assert.That(hud.Find("Scan Result/Result Title").GetComponent<Text>().text, Is.EqualTo(label));
        }
    }
}
#endif
