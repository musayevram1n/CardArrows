using System.Collections.Generic;
using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Paper pieces and sparkles that stand still, as in the mockups; only for previews. The game shows Fireworks.</summary>
    public static class Confetti
    {
        /// <param name="area">Where pieces may be, in the coordinates of the parent.</param>
        /// <param name="keepOut">Areas without pieces (words, popup, pictures).</param>
        public static void Scatter(RectTransform parent, Rect area, IList<Rect> keepOut, int pieces, int sparkles, uint seed)
        {
            var rng = new Prng(seed);
            var placed = new List<Rect>();
            for (int i = 0; i < pieces + sparkles; i++)
            {
                bool sparkle = i >= pieces;
                float size = sparkle ? 16 + 6 * (float)rng.NextDouble() : 8 + 4 * (float)rng.NextDouble();
                for (int attempt = 0; attempt < 40; attempt++)
                {
                    var r = new Rect(area.x + (float)rng.NextDouble() * (area.width - size), area.y + (float)rng.NextDouble() * (area.height - size), size, size);
                    if (Hits(r, keepOut, 6) || Hits(r, placed, 9)) continue;
                    placed.Add(r);
                    string file = sparkle ? "FX/fx_sparkle_" + (1 + i % Art.SparkleCount).ToString("00") : "FX/fx_confetti_" + (1 + i % Art.ConfettiCount).ToString("00");
                    var img = Kit.Pic(parent, sparkle ? "Sparkle" : "Confetti", Art.Get(file), r.x, r.y, size, size);
                    img.preserveAspect = true;
                    break;
                }
            }
        }

        static bool Hits(Rect r, IList<Rect> others, float gap)
        {
            foreach (var o in others)
                if (r.xMax + gap > o.xMin && r.xMin - gap < o.xMax && r.yMax + gap > o.yMin && r.yMin - gap < o.yMax) return true;
            return false;
        }
    }
}
