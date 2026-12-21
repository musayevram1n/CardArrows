using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    public enum Icon { Arrow, Heart, Diamond, Spade, Club, Star, Lock, Hand, Circle, RoundRect, Coin }

    /// <summary>
    /// Draws simple white icons into textures at runtime, so no font glyphs or art files are needed.
    /// Tint them with Image.color. Arrow points up; rotate the RectTransform for other directions.
    /// </summary>
    public static class Icons
    {
        const int Size = 96;
        const int Samples = 4;   // 4x4 supersampling for smooth edges
        static readonly Dictionary<Icon, Sprite> Cache = new Dictionary<Icon, Sprite>();

        public static Sprite Get(Icon icon)
        {
            Sprite s;
            if (Cache.TryGetValue(icon, out s) && s != null) return s;
            s = icon == Icon.RoundRect ? MakeRoundRect() : Make(ShapeOf(icon));
            Cache[icon] = s;
            return s;
        }

        /// <summary>Suit index 0..3 (spade, heart, diamond, club) to icon.</summary>
        public static Icon Suit(int suit)
        {
            switch (suit) { case 1: return Icon.Heart; case 2: return Icon.Diamond; case 3: return Icon.Club; default: return Icon.Spade; }
        }

        // ---------- shapes in unit space: x right, y up, 0..1 ----------

        static Func<float, float, bool> ShapeOf(Icon icon)
        {
            switch (icon)
            {
                case Icon.Arrow:
                    return (x, y) => (x >= 0.40f && x <= 0.60f && y >= 0.08f && y <= 0.56f)
                                     || Tri(x, y, 0.14f, 0.52f, 0.86f, 0.52f, 0.5f, 0.94f);
                case Icon.Heart:
                    return (x, y) => Circle(x, y, 0.29f, 0.64f, 0.22f) || Circle(x, y, 0.71f, 0.64f, 0.22f)
                                     || Tri(x, y, 0.085f, 0.58f, 0.915f, 0.58f, 0.5f, 0.08f);
                case Icon.Diamond:
                    return (x, y) => Mathf.Abs(x - 0.5f) / 0.36f + Mathf.Abs(y - 0.5f) / 0.46f <= 1f;
                case Icon.Spade:
                    return (x, y) => Circle(x, y, 0.29f, 0.42f, 0.21f) || Circle(x, y, 0.71f, 0.42f, 0.21f)
                                     || Tri(x, y, 0.09f, 0.47f, 0.91f, 0.47f, 0.5f, 0.94f)
                                     || Tri(x, y, 0.5f, 0.42f, 0.33f, 0.06f, 0.67f, 0.06f)
                                     || Circle(x, y, 0.5f, 0.45f, 0.08f);
                case Icon.Club:
                    return (x, y) => Circle(x, y, 0.5f, 0.70f, 0.19f) || Circle(x, y, 0.29f, 0.43f, 0.19f)
                                     || Circle(x, y, 0.71f, 0.43f, 0.19f) || Circle(x, y, 0.5f, 0.5f, 0.12f)
                                     || Tri(x, y, 0.5f, 0.5f, 0.33f, 0.06f, 0.67f, 0.06f);
                case Icon.Star:
                    return (x, y) => InPolygon(x, y, StarPoints);
                case Icon.Lock:
                    return (x, y) => (x >= 0.2f && x <= 0.8f && y >= 0.08f && y <= 0.55f)
                                     || (y >= 0.5f && Ring(x, y, 0.5f, 0.58f, 0.15f, 0.24f));
                case Icon.Hand:
                    // pointing hand: index finger up on the left, folded fingers and thumb
                    return (x, y) => (x >= 0.27f && x <= 0.43f && y >= 0.45f && y <= 0.86f)
                                     || Circle(x, y, 0.35f, 0.86f, 0.08f)
                                     || RoundBox(x, y, 0.27f, 0.06f, 0.84f, 0.54f, 0.12f)
                                     || Circle(x, y, 0.53f, 0.55f, 0.08f) || Circle(x, y, 0.71f, 0.53f, 0.08f)
                                     || RoundBox(x, y, 0.10f, 0.20f, 0.34f, 0.42f, 0.10f);
                case Icon.Coin:
                    return (x, y) => Circle(x, y, 0.5f, 0.5f, 0.44f) && !Ring(x, y, 0.5f, 0.5f, 0.30f, 0.35f);
                default:
                    return (x, y) => Circle(x, y, 0.5f, 0.5f, 0.48f);
            }
        }

        static readonly Vector2[] StarPoints = BuildStar();

        static Vector2[] BuildStar()
        {
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float a = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float r = i % 2 == 0 ? 0.48f : 0.2f;
                pts[i] = new Vector2(0.5f + Mathf.Cos(a) * r, 0.47f + Mathf.Sin(a) * r);
            }
            return pts;
        }

        static bool Circle(float x, float y, float cx, float cy, float r)
        {
            float dx = x - cx, dy = y - cy;
            return dx * dx + dy * dy <= r * r;
        }

        static bool Ring(float x, float y, float cx, float cy, float r0, float r1)
        {
            float dx = x - cx, dy = y - cy, d = dx * dx + dy * dy;
            return d >= r0 * r0 && d <= r1 * r1;
        }

        static bool RoundBox(float x, float y, float x0, float y0, float x1, float y1, float r)
        {
            float cx = Mathf.Clamp(x, x0 + r, x1 - r), cy = Mathf.Clamp(y, y0 + r, y1 - r);
            return x >= x0 && x <= x1 && y >= y0 && y <= y1 && Circle(x, y, cx, cy, r);
        }

        static bool Tri(float x, float y, float ax, float ay, float bx, float by, float cx, float cy)
        {
            float d1 = (x - bx) * (ay - by) - (ax - bx) * (y - by);
            float d2 = (x - cx) * (by - cy) - (bx - cx) * (y - cy);
            float d3 = (x - ax) * (cy - ay) - (cx - ax) * (y - ay);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        static bool InPolygon(float x, float y, Vector2[] p)
        {
            bool inside = false;
            for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
                if ((p[i].y > y) != (p[j].y > y) && x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x)
                    inside = !inside;
            return inside;
        }

        // ---------- rasterising ----------

        static Sprite Make(Func<float, float, bool> inside)
        {
            var tex = NewTexture(Size);
            var px = new Color32[Size * Size];
            for (int j = 0; j < Size; j++)
                for (int i = 0; i < Size; i++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < Samples; sy++)
                        for (int sx = 0; sx < Samples; sx++)
                        {
                            float x = (i + (sx + 0.5f) / Samples) / Size;
                            float y = (j + (sy + 0.5f) / Samples) / Size;
                            if (inside(x, y)) hits++;
                        }
                    px[j * Size + i] = new Color32(255, 255, 255, (byte)(255 * hits / (Samples * Samples)));
                }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>White rounded rectangle, 9-sliced so it stretches to any card or button size.</summary>
        static Sprite MakeRoundRect()
        {
            const int s = 64, r = 20;
            var tex = NewTexture(s);
            var px = new Color32[s * s];
            for (int j = 0; j < s; j++)
                for (int i = 0; i < s; i++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < Samples; sy++)
                        for (int sx = 0; sx < Samples; sx++)
                        {
                            float x = i + (sx + 0.5f) / Samples, y = j + (sy + 0.5f) / Samples;
                            float cx = Mathf.Clamp(x, r, s - r), cy = Mathf.Clamp(y, r, s - r);
                            float dx = x - cx, dy = y - cy;
                            if (dx * dx + dy * dy <= r * r) hits++;
                        }
                    px[j * s + i] = new Color32(255, 255, 255, (byte)(255 * hits / (Samples * Samples)));
                }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(r + 2, r + 2, r + 2, r + 2));
        }

        static Texture2D NewTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }
    }
}
