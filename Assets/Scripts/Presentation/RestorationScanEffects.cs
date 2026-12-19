using ReTropica.Diagnosis;
using ReTropica.Restoration;
using ReTropica.Scanning;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReTropica.Presentation
{
    [DisallowMultipleComponent]
    public sealed class RestorationScanEffects : MonoBehaviour
    {
        private static readonly Color Mint = new Color32(135, 203, 180, 255);
        [SerializeField] private ScanController scanner;
        [SerializeField] private RestorationCoordinator restoration;
        [SerializeField] private Material lineMaterial;

        private const int Segments = 56;
        private LineRenderer wave, target, recovery;
        private readonly Vector3[] points = new Vector3[Segments + 1];
        private Vector3 origin, destination, recovered;
        private Color targetColor;
        private float waveAt = -10, targetAt = -10, recoveryAt = -10;
        public bool PulseVisible => wave != null && wave.enabled;

        private void Awake()
        {
            wave = CreateLine("Scanner mint light");
            target = CreateLine("Diagnosed target pulse");
            recovery = CreateLine("Restoration feedback");
        }

        private void OnEnable()
        {
            scanner.Completed += Scan;
            restoration.WorkCompleted += Complete;
        }

        private void OnDisable()
        {
            scanner.Completed -= Scan;
            restoration.WorkCompleted -= Complete;
        }

        private LineRenderer CreateLine(string name)
        {
            var node = new GameObject(name);
            node.transform.SetParent(transform, false);
            var line = node.AddComponent<LineRenderer>();
            line.sharedMaterial = lineMaterial;
            line.positionCount = points.Length;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.alignment = LineAlignment.View;
            line.enabled = false;
            return line;
        }

        private void Scan(ScanResult reading)
        {
            origin = scanner.Origin;
            waveAt = Time.time;
            target.enabled = false;
            targetAt = -10;
            if (EnvironmentalDiagnosis.Evaluate(reading) is not { } diagnosis || reading.Target == null) return;
            destination = reading.Target.Anchor.position;
            targetColor = diagnosis.Severity switch
            {
                DamageSeverity.Light => new Color32(242, 200, 104, 255),
                DamageSeverity.Medium => new Color32(242, 150, 87, 255),
                DamageSeverity.Severe => new Color32(230, 104, 98, 255),
                _ => new Color32(138, 225, 147, 255)
            };
            targetAt = Time.time;
        }

        private void Complete(RestorationCompletion completion)
        {
            recovered = completion.Worksite.Approach.position + Vector3.up * .19f;
            recoveryAt = Time.time;
        }

        private void LateUpdate()
        {
            float t = (Time.time - waveAt) / .40f;
            SetRing(wave, origin, Mathf.Lerp(.11f, .26f, t), .025f, Mint, t, true);
            t = (Time.time - targetAt) / .73f;
            SetRing(target, destination, Mathf.Lerp(.74f, .39f, t), .043f, targetColor, t, true);
            t = (Time.time - recoveryAt) / .85f;
            SetRing(recovery, recovered, Mathf.Lerp(.25f, 1.27f, t), .034f, new Color32(167, 192, 139, 255), t, false);
        }

        private void SetRing(LineRenderer line, Vector3 position, float radius, float width, Color color, float age, bool upright)
        {
            line.enabled = age is >= 0 and < 1;
            if (!line.enabled) return;
            var right = upright && Camera.main != null ? Camera.main.transform.right : Vector3.right;
            var up = upright && Camera.main != null ? Camera.main.transform.up : Vector3.forward;
            color.a = Mathf.Min(1 - age, .8f) * (upright ? .9f : .75f);
            line.startColor = line.endColor = color;
            line.startWidth = line.endWidth = width;
            for (int i = 0; i <= Segments; i++)
            {
                var angle = i * (2 * Mathf.PI / Segments);
                points[i] = position + (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
            }
            line.SetPositions(points);
        }
    }
}
