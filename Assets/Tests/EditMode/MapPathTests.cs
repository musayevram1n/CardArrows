using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    public class MapPathTests
    {
        /// <summary>Places of the dots in the mockup 02b (current level 15 at 232, 292).</summary>
        static readonly Vector2[] FromTwelve = { new Vector2(174.1f, 569.1f), new Vector2(219.4f, 543.6f) };
        static readonly Vector2[] FromThirteen = { new Vector2(212.9f, 483.2f), new Vector2(167.8f, 457.3f) };
        static readonly Vector2[] FromFourteen = { new Vector2(175.4f, 429.9f), new Vector2(231.5f, 385.9f) };

        [Test]
        public void DotsAreWhereTheMockupHasThem()
        {
            Check(-3, false, 5, FromTwelve);
            Check(-2, false, 5, FromThirteen);
            Check(-1, true, 7, FromFourteen);
            Check(-1, false, 9, null);
            Check(0, false, 1, new[] { new Vector2(285.9f, 263.5f), new Vector2(285.9f, 263.5f) });
        }

        static void Check(int delta, bool ribbon, int count, Vector2[] ends)
        {
            var dots = MapPath.Dots(delta, ribbon);
            string found = "";
            foreach (var d in dots) found += " (" + d.x.ToString("0.0") + "," + (d.y + 292).ToString("0.0") + ")";
            Assert.AreEqual(count, dots.Count, "from " + delta + ":" + found);
            if (ends == null) return;
            Assert.Less((dots[0] + new Vector2(0, 292) - ends[0]).magnitude, 2.5f, "first from " + delta + ":" + found);
            Assert.Less((dots[dots.Count - 1] + new Vector2(0, 292) - ends[1]).magnitude, 2.5f, "last from " + delta + ":" + found);
        }

        [Test]
        public void NothingOverlapsOnTheWholePath()
        {
            for (int delta = -299; delta < 60; delta++)
            {
                Vector2 a = MapPath.Node(delta), b = MapPath.Node(delta + 1);
                Assert.Greater((a - b).magnitude, 90f, "levels " + delta);
                Assert.Greater(a.y, b.y, "the path always goes up");
                foreach (var d in MapPath.Dots(delta, false))
                {
                    Assert.Greater((d - a).magnitude, 38f, "dot under level " + delta);
                    Assert.Greater((d - b).magnitude, 38f, "dot under level " + (delta + 1));
                }
            }
        }
    }
}
