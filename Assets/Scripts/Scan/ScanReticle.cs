using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Scanning
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ScanReticle : MaskableGraphic
    {
        [SerializeField] private bool bracketsOnly;

        internal void UseBracketsOnly() => bracketsOnly = true;

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            {
                var a = new Vector2(22 * x, 16 * y);
                var b = new Vector2(29 * x, 16 * y);
                var c = new Vector2(29 * x, 9 * y);
                var outline = new Color32(22, 44, 35, 220);
                if (bracketsOnly) outline.a = (byte)(220 * color.a);
                Line(vertices, a, b, bracketsOnly ? 3.5f : 4.3f, outline);
                Line(vertices, b, c, bracketsOnly ? 3.5f : 4.3f, outline);
                Line(vertices, a, b, 1.7f, color);
                Line(vertices, b, c, 1.7f, color);
            }
            if (bracketsOnly) return;
            Line(vertices, new Vector2(-4, 0), new Vector2(4, 0), 1.6f, color);
            Line(vertices, new Vector2(0, -4), new Vector2(0, 4), 1.6f, color);
        }

        private static void Line(VertexHelper mesh, Vector2 start, Vector2 end, float width, Color tint)
        {
            var direction = (end - start).normalized;
            var normal = new Vector2(-direction.y, direction.x) * (width * .5f);
            int index = mesh.currentVertCount;
            mesh.AddVert(start + normal, tint, Vector2.zero);
            mesh.AddVert(start - normal, tint, Vector2.zero);
            mesh.AddVert(end - normal, tint, Vector2.zero);
            mesh.AddVert(end + normal, tint, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
