using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Finds a place for the pointing hand: the fingertip touches an edge of the target and the hand covers no
    /// rank, suit or arrow of any card (GDD 9). Tries four directions, mirrored hands and smaller sizes, in that order
    /// of preference; if no free place exists it takes the one that covers least. All maths is in the local space of bounds.
    /// </summary>
    public static class HandPlacer
    {
        // Parts of the Hand icon in unit space (see Icons): the finger and the fist. The fingertip is the pivot.
        static readonly Rect Finger = Rect.MinMaxRect(0.26f, 0.45f, 0.44f, 0.95f);
        static readonly Rect Fist = Rect.MinMaxRect(0.09f, 0.05f, 0.85f, 0.64f);
        public static readonly Vector2 Tip = new Vector2(0.35f, 0.94f);
        static readonly float[] Sizes = { 150f, 120f, 95f, 75f };
        static readonly float[] Along = { 0.85f, 0.5f, 0.15f };   // where on the edge the finger points
        const float Touch = 0.03f;   // the fingertip is this far inside the target
        public const float Bob = 14f;

        public struct Placement
        {
            public Vector2 Position;   // fingertip, local to bounds
            public float Angle;        // 0 = finger points up
            public bool Mirror;
            public float Size;
            public float Covered;      // area of card information under the hand (0 = none)
            /// <summary>Direction the hand moves away from the target while bobbing.</summary>
            public Vector2 Back { get { return Quaternion.Euler(0, 0, Angle) * Vector3.down; } }
        }

        public static Placement Find(Rect target, Rect bounds, List<Rect> avoid)
        {
            var best = new Placement { Covered = float.MaxValue };
            foreach (float size in Sizes)
                for (int dir = 0; dir < 4; dir++)
                    foreach (float a in Along)
                        for (int m = 0; m < 2; m++)
                        {
                            var p = new Placement { Size = size, Angle = dir * 90f, Mirror = m == 1, Position = TipOn(target, dir, a) };
                            float covered = 0;
                            foreach (var r in Parts(p, 0f)) covered += Cover(r, bounds, avoid);
                            foreach (var r in Parts(p, Bob)) covered += Cover(r, bounds, avoid);
                            if (covered < best.Covered - 0.01f) { p.Covered = covered; best = p; }
                            if (best.Covered <= 0f) return best;
                        }
            return best;
        }

        /// <summary>The rectangles the hand covers, moved back by the given distance.</summary>
        public static Rect[] Parts(Placement p, float back)
        {
            return new[] { Turn(Finger, p, back), Turn(Fist, p, back) };
        }

        static Vector2 TipOn(Rect t, int dir, float along)
        {
            float x = Mathf.Lerp(t.xMin, t.xMax, along), y = Mathf.Lerp(t.yMin, t.yMax, along);
            switch (dir)
            {
                case 0: return new Vector2(x, t.yMin + t.height * Touch);    // points up at the bottom edge
                case 1: return new Vector2(t.xMax - t.width * Touch, y);     // points left at the right edge
                case 2: return new Vector2(x, t.yMax - t.height * Touch);    // points down at the top edge
                default: return new Vector2(t.xMin + t.width * Touch, y);    // points right at the left edge
            }
        }

        static Rect Turn(Rect part, Placement p, float back)
        {
            Vector2 a = Corner(part.min, p), b = Corner(part.max, p), shift = p.Back * back;
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x) + shift.x, Mathf.Min(a.y, b.y) + shift.y, Mathf.Max(a.x, b.x) + shift.x, Mathf.Max(a.y, b.y) + shift.y);
        }

        static Vector2 Corner(Vector2 unit, Placement p)
        {
            Vector2 v = (unit - Tip) * p.Size;
            if (p.Mirror) v.x = -v.x;
            return p.Position + (Vector2)(Quaternion.Euler(0, 0, p.Angle) * v);
        }

        static float Cover(Rect r, Rect bounds, List<Rect> avoid)
        {
            float sum = 0;
            foreach (var a in avoid) sum += Overlap(r, a);
            // Leaving the screen counts more than covering something.
            return sum + (r.width * r.height - Overlap(r, bounds)) * 10f;
        }

        public static float Overlap(Rect a, Rect b)
        {
            float w = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin), h = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
            return w > 0 && h > 0 ? w * h : 0f;
        }
    }
}
