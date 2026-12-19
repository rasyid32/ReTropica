using UnityEngine;
using UnityEngine.UI;

namespace ReTropica.Island
{
    internal sealed class IslandMapPin : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = GetPixelAdjustedRect();
            AddArrow(mesh, rect.width * .50f, rect.height * .50f, new Color32(23, 52, 42, 255));
            AddArrow(mesh, rect.width * .34f, rect.height * .35f, color);
        }

        private static void AddArrow(VertexHelper mesh, float x, float y, Color color)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(new Vector2(0, y), color, Vector2.zero);
            mesh.AddVert(new Vector2(-x, -y), color, Vector2.zero);
            mesh.AddVert(new Vector2(0, -y * .42f), color, Vector2.zero);
            mesh.AddVert(new Vector2(x, -y), color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index, index + 2, index + 3);
        }
    }
}
