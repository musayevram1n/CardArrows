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
            var s = TableGeometry.FitCard(1000, 1200, 6, 7);
            Assert.AreEqual(5f / 7f, s.x / s.y, 0.001f);
            Assert.AreEqual(1200f, 7 * s.y + 6 * TableGeometry.Gap, 0.5f);   // height-limited: fills the height
            var w = TableGeometry.FitCard(1000, 3000, 5, 6);
            Assert.AreEqual(1000f, 5 * w.x + 4 * TableGeometry.Gap, 0.5f);  // width-limited: fills the width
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

        [Test]
        public void BoardIsCentredInsideTheFrameAndClearOfItsCorners()
        {
            foreach (var size in new[] { new Vector2(1080, 1920), new Vector2(979, 1915), new Vector2(979, 1890), new Vector2(1247, 1663) })
                foreach (var board in new[] { new Vector2Int(4, 5), new Vector2Int(5, 6), new Vector2Int(5, 7), new Vector2Int(6, 7) })
                {
                    var g = TableGeometry.Fit(size, GameScreen.TopPanelHeight, board.x, board.y);
                    string where = size + " " + board;
                    Assert.AreEqual(g.Table.center.x, g.Block.center.x, 0.01f, where);
                    Assert.AreEqual(g.Table.center.x, g.Row.center.x, 0.01f, where);
                    Assert.GreaterOrEqual(g.Block.xMin, g.Safe.xMin - 0.01f, where);
                    Assert.LessOrEqual(g.Block.yMax, g.Safe.yMax + 0.01f, where);
                    Assert.GreaterOrEqual(g.Row.yMin, g.Safe.yMin - 0.01f, where);
                    Assert.GreaterOrEqual(g.Block.yMin, g.Row.yMax + TableGeometry.RowGap - 0.01f, where + ": the board is on the bottom row");
                    // The quarter circle of the frame: centre (38, 45), radius 92 in the 1449 x 2576 picture.
                    float x = (g.Block.xMin - g.Table.xMin) / g.Table.width * 1449 - 38, y = (g.Table.yMax - g.Block.yMax) / g.Table.height * 2576 - 45;
                    Assert.Greater(Mathf.Sqrt(x * x + y * y), 92f, where + ": a corner card touches the frame");
                }
        }

        [Test]
        public void BottomRowIsTheSameOnEveryBoard()
        {
            foreach (var size in new[] { new Vector2(1080, 1920), new Vector2(979, 1890), new Vector2(1247, 1663) })
            {
                var biggest = TableGeometry.Fit(size, GameScreen.TopPanelHeight, 6, 7);
                // The biggest board fills the frame in one direction, with the row as big as its cards.
                var all = Rect.MinMaxRect(biggest.Row.xMin, biggest.Row.yMin, biggest.Block.xMax, biggest.Block.yMax);
                Assert.Less(Mathf.Min(all.xMin - biggest.Safe.xMin, all.yMin - biggest.Safe.yMin), 0.1f, size + "");
                Assert.AreEqual(biggest.RowCard.x, biggest.Card.x, 0.01f, "the biggest board has the cards of the row");
                foreach (var board in new[] { new Vector2Int(4, 5), new Vector2Int(5, 6), new Vector2Int(5, 7) })
                {
                    var g = TableGeometry.Fit(size, GameScreen.TopPanelHeight, board.x, board.y);
                    Assert.AreEqual(biggest.RowCard.x, g.RowCard.x, 0.01f, size + " " + board);
                    Assert.AreEqual(biggest.RowCard.y, g.RowCard.y, 0.01f, size + " " + board);
                    for (int i = 0; i < TableGeometry.Slots; i++)
                        Assert.Less(Vector2.Distance(biggest.BottomCell(i), g.BottomCell(i)), 0.01f, size + " " + board + " place " + i);
                    Assert.GreaterOrEqual(g.Card.x, g.RowCard.x - 0.01f, "smaller boards have bigger cards");
                }
            }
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
