using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// A picture that fills its whole rect and keeps its proportions: what does not fit is cut off on both sides (CSS object-fit:
    /// cover). It can appear softly from top to bottom: invisible above one height, solid below another.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CoverPicture : MaskableGraphic
    {
        const int FadeSteps = 16;
        Texture _texture;
        float _fadeFrom, _fadeTo;
        bool _fitWidth;

        public override Texture mainTexture { get { return _texture != null ? _texture : s_WhiteTexture; } }

        /// <param name="fadeFrom">Shares of the height from the top; both 0 = no fade.</param>
        /// <param name="fitWidth">Shows the whole width at the lower edge, for a picture that is not high enough but starts below the fade.</param>
        public static CoverPicture Create(RectTransform rt, Sprite sprite, float fadeFrom = 0f, float fadeTo = 0f, bool fitWidth = false)
        {
            var p = rt.gameObject.AddComponent<CoverPicture>();
            p._texture = sprite.texture;
            p._fadeFrom = fadeFrom; p._fadeTo = fadeTo; p._fitWidth = fitWidth;
            p.raycastTarget = false;
            p.SetAllDirty();
            return p;
        }

        /// <summary>The shown part of the picture (0..1).</summary>
        public Rect ShownPart()
        {
            var r = rectTransform.rect;
            float box = r.width / Mathf.Max(1f, r.height), pic = (float)mainTexture.width / mainTexture.height;
            if (_fitWidth && box < pic) return new Rect(0, 0, 1, pic / box);
            float w = box < pic ? box / pic : 1f, h = box < pic ? 1f : pic / box;
            return new Rect((1 - w) / 2, (1 - h) / 2, w, h);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = GetPixelAdjustedRect();
            var uv = ShownPart();
            int rows = 0;
            if (_fadeTo > 0)
                for (int i = 0; i <= FadeSteps; i++)
                    Row(vh, r, uv, Mathf.Lerp(_fadeFrom, _fadeTo, (float)i / FadeSteps), Mathf.SmoothStep(0, 1, (float)i / FadeSteps), ref rows);
            else Row(vh, r, uv, 0, 1, ref rows);
            Row(vh, r, uv, 1, 1, ref rows);
        }

        void Row(VertexHelper vh, Rect r, Rect uv, float fromTop, float alpha, ref int rows)
        {
            Color c = color;
            c.a *= alpha;
            float y = r.yMax - fromTop * r.height, v = uv.yMax - fromTop * uv.height;
            vh.AddVert(new Vector3(r.xMin, y), c, new Vector2(uv.xMin, v));
            vh.AddVert(new Vector3(r.xMax, y), c, new Vector2(uv.xMax, v));
            if (rows++ == 0) return;
            int i = vh.currentVertCount - 4;
            vh.AddTriangle(i, i + 1, i + 3);
            vh.AddTriangle(i, i + 3, i + 2);
        }
    }
}
