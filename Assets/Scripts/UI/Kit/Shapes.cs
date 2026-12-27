using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Plain shapes drawn by code: rounded boxes, soft shadows, glows, gradients, dashed outlines.</summary>
    public static class Shapes
    {
        const int Px = 4;   // texture pixels per unit of the small 9-sliced shapes
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        /// <summary>White rounded box, 9-sliced; corners keep this radius (units) at any size.</summary>
        public static Sprite Rounded(float radius)
        {
            return Sliced("round" + radius, radius, 0, (x, y, s) => Art.RoundedAlpha(x, y, s, s, radius * Px));
        }

        /// <summary>White rounded ring, 9-sliced.</summary>
        public static Sprite Ring(float radius, float width)
        {
            return Sliced("ring" + radius + "/" + width, Mathf.Max(radius, width), 0, (x, y, s) =>
                Art.RoundedAlpha(x, y, s, s, radius * Px) - Art.RoundedAlpha(x - width * Px, y - width * Px, s - 2 * width * Px, s - 2 * width * Px, Mathf.Max(0, radius - width) * Px));
        }

        /// <summary>Soft white shape for shadows and glows (CSS box-shadow with this blur); it reaches blur units outside the box.</summary>
        public static Sprite Soft(float radius, float blur)
        {
            float pad = blur * Px, half = blur * Px;   // from full to nothing over twice the blur, centred on the edge
            return Sliced("soft" + radius + "/" + blur, radius + blur, blur, (x, y, s) =>
            {
                float r = radius * Px, size = s - 2 * pad, px = x - pad, py = y - pad;
                float qx = Mathf.Abs(px - size / 2) - (size / 2 - r), qy = Mathf.Abs(py - size / 2) - (size / 2 - r);
                float d = new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0) - r;
                return Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(-half, half, d));
            });
        }

        delegate float Alpha(float x, float y, float size);

        static Sprite Sliced(string key, float corner, float pad, Alpha alpha)
        {
            Sprite s;
            if (Cache.TryGetValue(key, out s) && s != null) return s;
            int border = Mathf.CeilToInt((corner + pad) * Px) + 1, size = border * 2 + 2;
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++) px[y * size + x] = White(alpha(x + 0.5f, y + 0.5f, size));
            s = Sprite.Create(Texture(px, size, size), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f * Px, 0, SpriteMeshType.FullRect, Vector4.one * border);
            Cache[key] = s;
            return s;
        }

        /// <summary>Round spot, strong in the middle and gone at the edge (CSS radial-gradient closest-side).</summary>
        public static Sprite Spot
        {
            get
            {
                Sprite s;
                if (Cache.TryGetValue("spot", out s) && s != null) return s;
                const int size = 128;
                var px = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                        px[y * size + x] = White(1f - new Vector2(x + 0.5f - size / 2f, y + 0.5f - size / 2f).magnitude / (size / 2f));
                return Cache["spot"] = Sprite.Create(Texture(px, size, size), new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            }
        }

        /// <summary>One stop of a vertical gradient; at = share from the top.</summary>
        public struct Stop { public float At; public Color Color; public Stop(float at, Color color) { At = at; Color = color; } }

        /// <summary>Vertical gradient, first stop at the top.</summary>
        public static Sprite Gradient(params Stop[] stops)
        {
            string key = "grad";
            foreach (var st in stops) key += "|" + st.At + ColorUtility.ToHtmlStringRGBA(st.Color);
            Sprite s;
            if (Cache.TryGetValue(key, out s) && s != null) return s;
            const int h = 256;
            var px = new Color32[2 * h];
            for (int y = 0; y < h; y++) px[2 * y] = px[2 * y + 1] = At(stops, 1f - (y + 0.5f) / h);
            return Cache[key] = Sprite.Create(Texture(px, 2, h), new Rect(0, 0, 2, h), new Vector2(0.5f, 0.5f));
        }

        static Color At(Stop[] stops, float at)
        {
            if (at <= stops[0].At) return stops[0].Color;
            for (int i = 1; i < stops.Length; i++)
                if (at <= stops[i].At) return Color.Lerp(stops[i - 1].Color, stops[i].Color, Mathf.InverseLerp(stops[i - 1].At, stops[i].At, at));
            return stops[stops.Length - 1].Color;
        }

        /// <summary>Bar of this height with round ends and a vertical gradient; it can have any width.</summary>
        public static Sprite Pill(float height, params Stop[] stops)
        {
            string key = "pill" + height;
            foreach (var st in stops) key += "|" + st.At + ColorUtility.ToHtmlStringRGBA(st.Color);
            Sprite s;
            if (Cache.TryGetValue(key, out s) && s != null) return s;
            int h = Mathf.RoundToInt(height * Px), end = h / 2 + 1, w = 2 * end + 2;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                Color c = At(stops, 1f - (y + 0.5f) / h);
                for (int x = 0; x < w; x++) { c.a = Art.RoundedAlpha(x + 0.5f, y + 0.5f, w, h, h / 2f); px[y * w + x] = c; }
            }
            s = Sprite.Create(Texture(px, w, h), new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f * h / height, 0, SpriteMeshType.FullRect, new Vector4(end, 0, end, 0));
            return Cache[key] = s;
        }

        /// <summary>Dashed rounded outline of exactly this size (an empty stock).</summary>
        public static Sprite Dashed(float width, float height, float radius, float line, float dash, float gap)
        {
            string key = "dash" + width + "x" + height;
            Sprite s;
            if (Cache.TryGetValue(key, out s) && s != null) return s;
            int w = Mathf.RoundToInt(width * Px), h = Mathf.RoundToInt(height * Px);
            var px = new Color32[w * h];
            float r = radius * Px, l = line * Px, straightX = w - 2 * r, straightY = h - 2 * r, arc = r * Mathf.PI / 2;
            float length = 2 * (straightX + straightY) + 4 * arc;
            float period = length / Mathf.Round(length / ((dash + gap) * Px)), on = period * dash / (dash + gap);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float cx = x + 0.5f, cy = y + 0.5f;
                    float a = Art.RoundedAlpha(cx, cy, w, h, r) - Art.RoundedAlpha(cx - l, cy - l, w - 2 * l, h - 2 * l, r - l);
                    if (a > 0 && Mathf.Repeat(Along(cx, cy, w, h, r, straightX, straightY, arc), period) > on) a = 0;
                    px[y * w + x] = White(a);
                }
            return Cache[key] = Sprite.Create(Texture(px, w, h), new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f * Px);
        }

        /// <summary>Distance along the outline of a rounded rectangle, anticlockwise from its lower left straight part.</summary>
        static float Along(float x, float y, float w, float h, float r, float sx, float sy, float arc)
        {
            bool left = x < r, right = x > w - r, low = y < r, high = y > h - r;
            if (low && !left && !right) return x - r;
            if (low && right) return sx + Mathf.Atan2(x - (w - r), r - y) * r;
            if (right && !high) return sx + arc + y - r;
            if (right) return sx + arc + sy + Mathf.Atan2(y - (h - r), x - (w - r)) * r;
            if (high && !left) return sx + 2 * arc + sy + (w - r - x);
            if (high) return 2 * sx + 2 * arc + sy + Mathf.Atan2(r - x, y - (h - r)) * r;
            if (!low) return 2 * sx + 3 * arc + sy + (h - r - y);
            return 2 * (sx + sy) + 3 * arc + Mathf.Atan2(r - y, r - x) * r;
        }

        static Color32 White(float alpha) { return new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255 * Mathf.Clamp01(alpha))); }

        static Texture2D Texture(Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            t.SetPixels32(px);
            t.Apply(false, false);
            return t;
        }
    }
}
