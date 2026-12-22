using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The hand must not cover the rank, suit or arrow of any card, and must stay on screen.</summary>
    public class PointerTests
    {
        App _app;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            _app = new GameObject("TestApp").AddComponent<App>();
            var save = new MemorySaveService();
            _app.Init(save, false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_app != null) Object.Destroy(_app.gameObject);
            App.AutoStart = true;
            yield return null;
        }

        static Rect WorldRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(Mathf.Min(c[0].x, c[2].x), Mathf.Min(c[0].y, c[2].y), Mathf.Max(c[0].x, c[2].x), Mathf.Max(c[0].y, c[2].y));
        }

        static void CheckPointer(GameScreen s, string where, bool strict)
        {
            Assert.IsNotNull(s.PointerTarget, where + ": no pointer");
            var hand = WorldRect(s.Pointer);
            var root = WorldRect(s.Root);
            Assert.GreaterOrEqual(hand.xMin, root.xMin - 1, where + ": hand leaves the screen on the left");
            Assert.LessOrEqual(hand.xMax, root.xMax + 1, where + ": hand leaves the screen on the right");
            Assert.GreaterOrEqual(hand.yMin, root.yMin - 1, where + ": hand leaves the screen at the bottom");
            if (!strict) return;
            foreach (float back in new[] { 0f, HandPlacer.Bob })
                foreach (var part in HandPlacer.Parts(s.HandPlace, back))
                    foreach (var info in s.CardInfoRects())
                        Assert.AreEqual(0f, HandPlacer.Overlap(part, info), 0.5f, where + ": the hand covers a rank, suit or arrow");
        }

        [UnityTest]
        public IEnumerator TutorialHandOnLevel1PointsBesideTheArrow()
        {
            _app.ShowGame(1);
            yield return null;
            var s = (GameScreen)_app.Current;
            // follow the hand through the whole level
            for (int i = 0; i < 12 && s.PointerTarget != null; i++)
            {
                CheckPointer(s, "Level 1 step " + i, true);
                s.PointerTarget.GetComponent<Button>().onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.35f);
            }
        }

        [UnityTest]
        public IEnumerator HintHandStaysOnScreenOnLevels5To20()
        {
            for (int level = 5; level <= 20; level++)
            {
                _app.Progress.AddCoins(100);   // free hints run out by level 8; the test must not run out of coins
                _app.ShowGame(level);
                yield return null;
                var s = (GameScreen)_app.Current;
                var hint = s.Root.Find("Booster Hint");
                Assert.IsNotNull(hint, "Level " + level + ": no hint button");
                hint.GetComponent<Button>().onClick.Invoke();
                yield return null;
                CheckPointer(s, "Level " + level, false);
            }
        }
    }
}
