using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    public class LayoutTests
    {
        [Test]
        public void CardsAreFiveBySevenAndAsLargeAsPossible()
        {
            var s = BoardLayout.FitCard(1000, 1200, 6, 7);
            Assert.AreEqual(5f / 7f, s.x / s.y, 0.001f);
            Assert.AreEqual(1200f, 7 * s.y + 6 * BoardLayout.Gap, 0.5f);   // height-limited: fills the height
            var w = BoardLayout.FitCard(1000, 3000, 5, 6);
            Assert.AreEqual(1000f, 5 * w.x + 4 * BoardLayout.Gap, 0.5f);  // width-limited: fills the width
        }

        App _app;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_app != null) Object.Destroy(_app.gameObject);
            App.AutoStart = true;
            App.SafeAreaOverride = null;
            yield return null;
        }

        static Rect WorldRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        [UnityTest]
        public IEnumerator AllRanksHaveTheSameSizeAndFitTheCard()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            _app = new GameObject("TestApp").AddComponent<App>();
            _app.Init(new MemorySaveService(), false);
            foreach (int level in new[] { 1, 20, 300 })
            {
                _app.ShowGame(level);
                yield return null;
                int size = 0;
                foreach (var v in ((GameScreen)_app.Current).TappableCards())
                {
                    var t = v.Rect.Find("Rank").GetComponent<UnityEngine.UI.Text>();
                    if (size == 0) size = t.fontSize;
                    Assert.AreEqual(size, t.fontSize, "Level " + level);
                    Assert.AreEqual(VerticalWrapMode.Truncate, t.verticalOverflow);
                    var box = t.rectTransform.rect.size;
                    Assert.LessOrEqual(t.preferredHeight, box.y, "Level " + level + ": the rank would be cut off");
                    string rank = t.text;
                    t.text = "10";
                    Assert.LessOrEqual(t.preferredWidth, box.x, "Level " + level + ": 10 does not fit");
                    t.text = rank;
                }
            }
        }

        [UnityTest]
        public IEnumerator BoardIsCentredBetweenThePanels()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            App.SafeAreaOverride = new Rect(0, 0.04f, 1, 0.9f);
            _app = new GameObject("TestApp").AddComponent<App>();
            _app.Init(new MemorySaveService(), false);
            _app.ShowGame(12);
            yield return null;
            var layout = Object.FindFirstObjectByType<BoardLayout>();
            var area = (RectTransform)layout.transform;
            // A flat area leaves no free height, a very high one leaves a lot: then the board moves to the middle.
            area.anchorMin = area.anchorMax = new Vector2(0.5f, 0.5f);
            area.sizeDelta = new Vector2(1000, 3000);
            float top = float.MinValue, bottom = float.MaxValue;
            for (int y = 0; y < 6; y += 5)
            {
                var slot = layout.Slot(0, y);
                top = Mathf.Max(top, slot.anchoredPosition.y + slot.sizeDelta.y / 2);
                bottom = Mathf.Min(bottom, slot.anchoredPosition.y - slot.sizeDelta.y / 2);
            }
            float above = 1500 - top, below = bottom + 1500 + GameScreen.MessageHeight;
            Assert.AreEqual(above, below, 1f);
        }

        [UnityTest]
        public IEnumerator BoardCardsStayInsideTheSafeAreaAndBetweenThePanels()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            App.SafeAreaOverride = new Rect(0, 0.05f, 1, 0.88f);   // a notch-like safe area
            _app = new GameObject("TestApp").AddComponent<App>();
            _app.Init(new MemorySaveService(), false);
            foreach (int level in new[] { 1, 7, 20, 61, 121, 300 })
            {
                _app.ShowGame(level);
                yield return null;
                Canvas.ForceUpdateCanvases();
                var s = (GameScreen)_app.Current;
                var root = WorldRect(s.Root);
                var stock = WorldRect((RectTransform)s.Root.Find("Stock"));
                var menu = WorldRect((RectTransform)s.Root.Find("Menu"));
                Assert.Greater(root.yMin, 0.01f * Screen.height, "safe area not applied");
                foreach (var v in s.TappableCards())
                {
                    var r = WorldRect(v.Rect);
                    string where = "Level " + level + " " + v.Rect.name;
                    Assert.AreEqual(5f / 7f, r.width / r.height, 0.01f, where + " is not 5:7");
                    Assert.GreaterOrEqual(r.xMin, root.xMin - 0.5f, where);
                    Assert.LessOrEqual(r.xMax, root.xMax + 0.5f, where);
                    Assert.Greater(r.yMin, stock.yMax, where + " overlaps the bottom panel");
                    Assert.Less(r.yMax, menu.yMin, where + " overlaps the top panel");
                }
            }
        }
    }
}
