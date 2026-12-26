using System.Collections;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>Attempts and deals on the play screen (GDD 3.0), and the tutorial without a stock (GDD 9).</summary>
    public class DealTests : PlayTestBase
    {
        static string Cards(GameScreen g) { return LevelCodec.Encode(new[] { g.Level }).deals[0].cards; }

        [UnityTest]
        public IEnumerator AMoveMakesTheNextAttemptUseTheNextDeal()
        {
            App_.ShowGame(20);
            yield return null;
            string first = Cards(Game);
            ulong form = Game.State.Board.Mask;
            App_.ShowGame(20);
            yield return null;
            Assert.AreEqual(first, Cards(Game), "no move was made: the same deal again");

            var s = Game.Level.Solution[0];
            if (s.IsDraw) Click(Game.Root, "Stock"); else Tap(s.X, s.Y);
            App_.ShowGame(20);
            yield return null;
            Assert.AreNotEqual(first, Cards(Game));
            Assert.AreEqual(form, Game.State.Board.Mask, "the form never changes");
        }

        [UnityTest]
        public IEnumerator LevelsWithoutAStockHideTheDrawButton()
        {
            for (int level = 1; level <= 3; level++)
            {
                App_.ShowGame(level);
                yield return null;
                var stock = Game.Root.Find("Stock").gameObject;
                Assert.AreEqual(level == 3, stock.activeSelf, "Level " + level);
                float x = ((RectTransform)Game.Root.Find("Top")).anchoredPosition.x;
                Assert.AreEqual(Game.Layout.Geometry.BottomCell(TableGeometry.TableCardSlot).x, x, 0.1f, "Level " + level + ": the table card keeps its place");
            }
        }
    }
}
