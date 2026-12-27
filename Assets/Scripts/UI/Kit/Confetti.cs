using System.Collections;
using System.Collections.Generic;
using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Paper pieces and sparkles around a win. They stay out of the given areas: never behind words, never over a popup.</summary>
    public static class Confetti
    {
        /// <param name="area">Where pieces may be, in the coordinates of the parent.</param>
        /// <param name="keepOut">Areas without pieces (words, popup, pictures).</param>
        public static List<Image> Scatter(RectTransform parent, Rect area, IList<Rect> keepOut, int pieces, int sparkles, uint seed)
        {
            var rng = new Prng(seed);
            var placed = new List<Rect>();
            var list = new List<Image>();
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
                    list.Add(img);
                    break;
                }
            }
            return list;
        }

        static bool Hits(Rect r, IList<Rect> others, float gap)
        {
            foreach (var o in others)
                if (r.xMax + gap > o.xMin && r.xMin - gap < o.xMax && r.yMax + gap > o.yMin && r.yMin - gap < o.yMax) return true;
            return false;
        }

        /// <summary>The pieces pop up one after the other, then the sparkles twinkle.</summary>
        public static IEnumerator Play(List<Image> pieces)
        {
            foreach (var p in pieces) p.transform.localScale = Vector3.zero;
            for (float t = 0; ; t += Time.unscaledDeltaTime)
            {
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i] == null) yield break;
                    float k = Mathf.Clamp01((t - i * 0.02f) / 0.3f), twinkle = pieces[i].name == "Sparkle" ? 0.12f * Mathf.Sin(t * 3f + i) : 0;
                    pieces[i].transform.localScale = Vector3.one * (k + Mathf.Sin(k * Mathf.PI) * 0.3f + (k >= 1 ? twinkle : 0));
                }
                yield return null;
            }
        }
    }
}
