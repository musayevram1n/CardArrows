using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Makes a graphic opaque at its bottom edge and transparent at its top edge.</summary>
    public sealed class FadeUp : BaseMeshEffect
    {
        const int Steps = 8;   // eased, so that no line is seen at either end

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount != 4) return;
            UIVertex bottom = new UIVertex(), top = new UIVertex(), right = new UIVertex();
            vh.PopulateUIVertex(ref bottom, 0);   // Unity's order: bottom left, top left, top right, bottom right
            vh.PopulateUIVertex(ref top, 1);
            vh.PopulateUIVertex(ref right, 2);
            vh.Clear();
            for (int i = 0; i <= Steps; i++)
            {
                float k = (float)i / Steps;
                var v = bottom;
                v.position.y = Mathf.Lerp(bottom.position.y, top.position.y, k);
                v.uv0.y = Mathf.Lerp(bottom.uv0.y, top.uv0.y, k);
                v.color.a = (byte)(bottom.color.a * (1f - Mathf.SmoothStep(0f, 1f, k)));
                vh.AddVert(v);
                v.position.x = right.position.x;
                v.uv0.x = right.uv0.x;
                vh.AddVert(v);
                if (i == 0) continue;
                int n = i * 2;
                vh.AddTriangle(n - 2, n, n + 1);
                vh.AddTriangle(n - 2, n + 1, n - 1);
            }
        }
    }
}
