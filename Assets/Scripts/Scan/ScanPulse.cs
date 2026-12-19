using Unity.Profiling;
using UnityEngine;

namespace ReTropica.Scanning
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class ScanPulse : MonoBehaviour
    {
        private const int Segments = 64;
        private static readonly ProfilerMarker ActivationMarker = new("ReTropica.ScanPulse.Activate");
        private static readonly ProfilerMarker MeshMarker = new("ReTropica.ScanPulse.Mesh");

        [SerializeField, Min(0.01f)] private float duration = 0.40f;
        [SerializeField, Min(0.1f)] private float fallbackRadius = 1.40f;
        [SerializeField, Min(0.015f)] private float width = 0.075f;
        [SerializeField] private Color tint = new(0.61f, 0.88f, 0.77f, 0.86f);
        [SerializeField] private LayerMask surfaceMask = Physics.DefaultRaycastLayers;

        private readonly Vector3[] spokes = new Vector3[Segments + 1];
        private readonly float[] limits = new float[Segments + 1];
        private readonly Vector3[] vertices = new Vector3[(Segments + 1) * 2];
        private readonly Color32[] colors = new Color32[(Segments + 1) * 2];
        private readonly ScanObstruction geometry = new();

        private Mesh mesh;
        private MeshRenderer meshRenderer;
        private Color32 vertexTint;
        private float elapsed;
        private float radius;

        public bool IsPlaying => meshRenderer != null && meshRenderer.enabled;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.enabled = false;
            mesh = new Mesh { name = "Runtime Scan Pulse" };
            mesh.MarkDynamic();
            var triangles = new int[Segments * 6];
            for (var index = 0; index <= Segments; index++)
            {
                var angle = index * (2f * Mathf.PI / Segments);
                spokes[index] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                if (index == Segments)
                {
                    continue;
                }

                var vertex = index * 2;
                var corner = index * 6;
                triangles[corner] = vertex;
                triangles[corner + 1] = vertex + 2;
                triangles[corner + 2] = vertex + 1;
                triangles[corner + 3] = vertex + 1;
                triangles[corner + 4] = vertex + 2;
                triangles[corner + 5] = vertex + 3;
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        public void PlayFrom(ScanController scanner, ScanStatus status)
        {
            using var sample = ActivationMarker.Auto();
            var origin = scanner.Origin;
            radius = status == ScanStatus.Scanned ? scanner.Radius : Mathf.Min(scanner.Radius, fallbackRadius);
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(radius * 2f, 0.12f, radius * 2f));
            var supportRayStart = origin + Vector3.up * 0.18f;
            var contactHeight = origin.y - 0.68f;
            if (geometry.TryGetNearestHit(supportRayStart, Vector3.down, 3f,
                    surfaceMask, scanner.transform, null, out var ground))
            {
                contactHeight = ground.point.y;
            }

            transform.SetPositionAndRotation(new Vector3(origin.x, contactHeight + 0.065f, origin.z), Quaternion.identity);
            vertexTint = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
            for (var index = 0; index <= Segments; index++)
            {
                limits[index] = geometry.TryGetNearestHit(origin, spokes[index], radius,
                    scanner.ObstructionMask, scanner.transform, null, out var barrier)
                    ? barrier.distance
                    : radius + 0.35f;
            }

            elapsed = 0f;
            meshRenderer.enabled = true;
            Draw(0f);
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }

            elapsed += Time.deltaTime;
            if (elapsed >= duration)
            {
                meshRenderer.enabled = false;
                return;
            }

            Draw(elapsed / duration);
        }

        private void OnDisable()
        {
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }

        private void OnDestroy()
        {
            if (mesh != null)
            {
                Destroy(mesh);
            }
        }

        private void Draw(float progress)
        {
            using var sample = MeshMarker.Auto();
            var currentRadius = Mathf.Lerp(0.16f, radius, progress);
            var opacity = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 1f, progress));
            for (var index = 0; index <= Segments; index++)
            {
                var inner = index * 2;
                var outer = inner + 1;
                vertices[inner] = spokes[index] * Mathf.Max(0f, currentRadius - width);
                vertices[outer] = spokes[index] * currentRadius;

                var color = vertexTint;
                color.a = (byte)(vertexTint.a * opacity * Mathf.Clamp01((limits[index] - currentRadius) / 0.30f));
                colors[inner] = color;
                colors[outer] = color;
            }

            mesh.SetVertices(vertices, 0, vertices.Length, UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetColors(colors);
        }
    }
}
