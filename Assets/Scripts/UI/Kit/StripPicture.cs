using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>A horizontal strip of a picture that is invisible at its left side and gets solid towards the right.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StripPicture : MaskableGraphic
    {
        Texture _texture;
        float _top, _bottom, _from, _to;

        public override Texture mainTexture { get { return _texture != null ? _texture : s_WhiteTexture; } }

        /// <param name="top">Upper edge of the strip as a share of the picture's height, from its top.</param>
        /// <param name="bottom">Rows below this share are never shown.</param>
        /// <param name="from">Invisible left of this share of the width, solid right of "to".</param>
        public static StripPicture Create(RectTransform rt, Sprite sprite, float top, float bottom, float from, float to)
        {
            var p = rt.gameObject.AddComponent<StripPicture>();
            p._texture = sprite.texture;
            p._top = top; p._bottom = bottom; p._from = from; p._to = to;
            p.raycastTarget = false;
            p.SetAllDirty();
            return p;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = GetPixelAdjustedRect();
            // the middle rows of the wanted part, in the proportions of the box
            float share = r.height / r.width * mainTexture.width / mainTexture.height, middle = (_top + _bottom) / 2;
            float v1 = 1 - (middle - share / 2), v0 = 1 - (middle + share / 2);
            float[] at = { _from, _to, 1f };
            for (int i = 0; i < at.Length; i++)
            {
                Color c = color;
                if (i == 0) c.a = 0;
                float x = r.xMin + at[i] * r.width;
                vh.AddVert(new Vector3(x, r.yMin), c, new Vector2(at[i], v0));
                vh.AddVert(new Vector3(x, r.yMax), c, new Vector2(at[i], v1));
                if (i == 0) continue;
                int n = vh.currentVertCount - 4;
                vh.AddTriangle(n, n + 1, n + 3);
                vh.AddTriangle(n, n + 3, n + 2);
            }
        }
    }
}
