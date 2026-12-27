using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Where the levels and the dots of the city map are (02b). Everything is counted from the current level: finished levels go
    /// down in a zigzag, locked ones go up. y grows downwards and the current level is at y = 0.
    /// </summary>
    public static class MapPath
    {
        /// <summary>Height of one level.</summary>
        public const float Step = 86f;
        const float DotStep = 13f;
        // free space around a level, from its middle to the nearest dot
        const float NearLevel = 45f, NearStars = 50f, NearCurrent = 57f, NearRibbon = 90f;

        /// <summary>Middle of a level; delta = its number minus the number of the current level.</summary>
        public static Vector2 Node(int delta)
        {
            switch (delta)
            {
                case 0: return new Vector2(232, 0);
                case 1: return new Vector2(334, -42);
                case -1: return new Vector2(126, 136);
                case -2: return new Vector2(258, 222);
                case -3: return new Vector2(130, 308);
                case -4: return new Vector2(258, 444);
            }
            if (delta < 0) return new Vector2(delta % 2 == 0 ? 258 : 130, 444 + (-4 - delta) * Step);
            return new Vector2(delta % 2 == 0 ? 232 : 334, -42 - (delta - 1) * Step);
        }

        /// <summary>Dots between a level and the next one: evenly spaced, never under a level, its stars or its ribbon.</summary>
        /// <param name="ribbonBelowNext">The next level has a ribbon at its lower edge.</param>
        public static List<Vector2> Dots(int delta, bool ribbonBelowNext)
        {
            Vector2 a = Node(delta), b = Node(delta + 1);
            // The way to the current level, and one more below, turns in a wide curve; the others are straight.
            bool curved = delta == -1 || delta == -4;
            Vector2 c1 = a + (b - a) / 3, c2 = a + (b - a) * 2 / 3;
            if (curved) { float side = Mathf.Sign(b.x - a.x); c1 = a + new Vector2(93 * side, 17.5f); c2 = b + new Vector2(13 * side, 118); }

            const int parts = 80;
            var at = new Vector2[parts + 1];
            var way = new float[parts + 1];
            for (int i = 0; i <= parts; i++)
            {
                float t = (float)i / parts, u = 1 - t;
                at[i] = u * u * u * a + 3 * u * u * t * c1 + 3 * u * t * t * c2 + t * t * t * b;
                if (i > 0) way[i] = way[i - 1] + (at[i] - at[i - 1]).magnitude;
            }
            float from = delta == 0 ? NearCurrent : NearStars;
            float to = way[parts] - (delta + 1 == 0 ? (ribbonBelowNext ? NearRibbon : NearCurrent) : NearLevel);
            var dots = new List<Vector2>();
            int count = Mathf.FloorToInt((to - from) / DotStep) + 1;
            float first = (from + to - (count - 1) * DotStep) / 2;
            for (int n = 0, i = 1; n < count; n++)
            {
                float s = first + n * DotStep;
                while (i < parts && way[i] < s) i++;
                dots.Add(Vector2.Lerp(at[i - 1], at[i], Mathf.InverseLerp(way[i - 1], way[i], s)));
            }
            return dots;
        }
    }
}
