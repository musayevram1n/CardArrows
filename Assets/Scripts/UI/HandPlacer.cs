using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Finds a place for the pointing hand: the fingertip touches the card and the hand covers no rank, suit or arrow of any card
    /// (GDD 9). Tries the pose of mockup 03a first, then mirrored and turned hands and smaller sizes; if no free place exists it takes
    /// the one that covers least. Coordinates: x right, y down, in the space of bounds.
    /// </summary>
    public static class HandPlacer
    {
        // The picture tutorial_hand in shares of its width: the fingertip points down left.
        public const float Aspect = 495f / 621f;
        public static readonly Vector2 Tip = new Vector2(0.055f, 0.73f);
        static readonly Rect[] Hand =
        {
            Rect.MinMaxRect(0.03f, 0.56f, 0.22f, 0.77f),   // finger
            Rect.MinMaxRect(0.17f, 0.38f, 0.36f, 0.62f),
            Rect.MinMaxRect(0.14f, 0.26f, 0.36f, 0.41f),   // thumb
            Rect.MinMaxRect(0.33f, 0.20f, 0.80f, 0.74f),   // palm
            Rect.MinMaxRect(0.55f, 0.03f, 0.97f, 0.45f),   // cuff
        };
        static readonly float[] Sizes = { 86f, 74f, 62f, 52f, 44f, 36f };
        // Where on the card (shares of its size) the finger points: a hand below right of the tip needs other places than one above it.
        static readonly Vector2[] FromAbove = { new Vector2(0.9f, 0.617f), new Vector2(0.94f, 0.95f), new Vector2(0.94f, 0.4f), new Vector2(0.8f, 0.97f) };
        static readonly Vector2[] FromBelow = { new Vector2(0.9f, 0.93f), new Vector2(0.94f, 0.6f), new Vector2(0.6f, 0.97f), new Vector2(0.94f, 0.4f) };
        public const float Bob = 6f;

        public struct Placement
        {
            public Vector2 Position;   // fingertip
            /// <summary>The finger points to the right instead of the left.</summary>
            public bool Mirror;
            /// <summary>The finger points up instead of down.</summary>
            public bool Up;
            public float Size;
            public float Covered;      // area of card information under the hand (0 = none)
            /// <summary>Direction the hand moves away from the target while bobbing.</summary>
            public Vector2 Back { get { return new Vector2(Mirror ? -0.7f : 0.7f, Up ? 0.7f : -0.7f); } }
            /// <summary>Turn of the picture on screen, counterclockwise.</summary>
            public float Angle { get { return !Up ? 0 : Mirror ? 90 : -90; } }
        }

        public static Placement Find(Rect target, Rect bounds, List<Rect> avoid)
        {
            var best = new Placement { Covered = float.MaxValue };
            foreach (float size in Sizes)
                for (int pose = 0; pose < 4; pose++)
                    foreach (var at in pose < 2 ? FromAbove : FromBelow)
                    {
                        var p = new Placement { Size = size, Mirror = pose % 2 == 1, Up = pose >= 2 };
                        p.Position = new Vector2(target.x + target.width * (p.Mirror ? 1 - at.x : at.x), target.y + target.height * at.y);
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
            var list = new Rect[Hand.Length];
            for (int i = 0; i < Hand.Length; i++)
            {
                Vector2 a = Corner(Hand[i].min, p), b = Corner(Hand[i].max, p), shift = p.Back * back;
                list[i] = Rect.MinMaxRect(Mathf.Min(a.x, b.x) + shift.x, Mathf.Min(a.y, b.y) + shift.y, Mathf.Max(a.x, b.x) + shift.x, Mathf.Max(a.y, b.y) + shift.y);
            }
            return list;
        }

        static Vector2 Corner(Vector2 share, Placement p)
        {
            Vector2 v = (share - Tip) * p.Size;
            if (p.Mirror) v.x = -v.x;
            if (p.Up) v = p.Mirror ? new Vector2(v.y, -v.x) : new Vector2(-v.y, v.x);
            return p.Position + v;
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
