using System.Collections.Generic;
using System.Linq;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The confetti after a win bursts like fireworks and never stands still.</summary>
    public class FireworksTests : StageTestBase
    {
        static readonly Rect Area = new Rect(150, 200, 90, 40);
        RectTransform _layer;

        Fireworks Begin(uint seed, bool volley = true, params Rect[] keepOut)
        {
            if (Stage == null) Make(390, 844, 47, 34);
            _layer = Kit.Rect(Stage.Popups, "Confetti", 0, 0, ScreenFit.Width, ScreenFit.Height);
            return new Fireworks(_layer, new[] { Area }, keepOut, seed, volley);
        }

        static void Run(Fireworks f, float seconds) { for (float t = 0; t < seconds; t += 0.02f) f.Step(0.02f); }

        List<Image> Pieces() { return _layer.GetComponentsInChildren<Image>().Where(i => i.enabled).ToList(); }
        static Vector2 At(Image i) { var p = i.rectTransform.anchoredPosition; return new Vector2(p.x, -p.y); }

        [Test]
        public void PiecesFlyApartFromOnePoint()
        {
            var f = Begin(1, false);
            f.Step(0.001f);
            var start = Pieces().Select(At).ToList();
            Assert.AreEqual(Fireworks.PerBurst + 1, start.Count, "the pieces of one burst and its flash");
            Assert.Less(start.Max(p => Vector2.Distance(p, start[0])), 3f);
            Assert.IsTrue(Area.Contains(start[0]));
            Run(f, 0.25f);
            var later = Pieces().Select(At).ToList();
            Assert.Greater(later.Max(p => p.x) - later.Min(p => p.x), 100f);
            Assert.Greater(later.Max(p => p.y) - later.Min(p => p.y), 100f);
        }

        [Test]
        public void NothingStandsStillAsLongAsThePageIsOpen()
        {
            var f = Begin(2);
            for (int second = 0; second < 20; second++)
            {
                Run(f, 1);
                Assert.Greater(f.Alive, 0);
                Assert.LessOrEqual(f.Alive, Fireworks.MaxPieces);
                var before = Pieces().ToDictionary(i => i, At);
                f.Step(0.05f);
                foreach (var i in Pieces().Where(before.ContainsKey)) Assert.AreNotEqual(before[i], At(i));
            }
            Assert.LessOrEqual(_layer.childCount, Fireworks.MaxPieces, "old pieces are used again");
        }

        [Test]
        public void TheStartIsAVolleyAndEveryTimeIsDifferent()
        {
            var volley = Begin(3);
            Run(volley, 1);
            var first = Pieces().Select(At).ToList();
            var calm = Begin(4, false);
            Run(calm, 1);
            Assert.Greater(volley.Alive, 2 * calm.Alive);
            Begin(5);
            var other = Begin(6);
            Run(other, 1);
            CollectionAssert.AreNotEqual(first, Pieces().Select(At).ToList());
        }

        [Test]
        public void PiecesAreInvisibleBehindWords()
        {
            var words = new Rect(0, 230, 390, 70);
            var f = Begin(7, true, words);
            int hidden = 0, seen = 0;
            for (int i = 0; i < 60; i++)
            {
                Run(f, 0.1f);
                foreach (var p in Pieces())
                {
                    float r = p.rectTransform.sizeDelta.x / 2;
                    if (!new Rect(words.x - r, words.y - r, words.width + 2 * r, words.height + 2 * r).Contains(At(p))) { seen++; continue; }
                    hidden++;
                    Assert.AreEqual(0f, p.canvasRenderer.GetAlpha());
                }
            }
            Assert.Greater(hidden, 0);
            Assert.Greater(seen, 0);
        }
    }
}
