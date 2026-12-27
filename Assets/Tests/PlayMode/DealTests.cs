using System.Collections;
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
            yield return OpenLevel(20);
            string first = Cards(Game);
            ulong form = Game.State.Board.Mask;
            yield return OpenLevel(20);
            Assert.AreEqual(first, Cards(Game), "no move was made: the same deal again");

            var s = Game.Level.Solution[0];
            if (s.IsDraw) Press("Stock"); else Tap(s.X, s.Y);
            yield return OpenLevel(20);
            Assert.AreNotEqual(first, Cards(Game));
            Assert.AreEqual(form, Game.State.Board.Mask, "the form never changes");
        }

        [UnityTest]
        public IEnumerator LevelsWithoutAStockShowAnEmptyPlace()
        {
            for (int level = 1; level <= 3; level++)
            {
                yield return OpenLevel(level);
                Assert.AreEqual(level == 3, Find("Stock").gameObject.activeSelf, "Level " + level);
                Assert.AreEqual(level != 3, Find("EmptyStock").gameObject.activeSelf, "Level " + level);
            }
        }

        [UnityTest]
        public IEnumerator SpecialCardsAreDrawnAndExplainedOnce()
        {
            App_.Boosters.GrantUnlocks(101);
            App_.ShowGame(101);
            yield return null;
            Assert.IsNotNull(Popup(NewPopup.Name));
            Assert.AreEqual(Localization.T("kind.closed"), FindIn(Popup(NewPopup.Name), "Title").GetComponent<TMPro.TMP_Text>().text.Replace("<space=0.1em>", ""));
            PressIn(NewPopup.Name, "Ok");
            Assert.IsNotNull(Popup(NewPopup.Name), "ice comes next");
            PressIn(NewPopup.Name, "Ok");
            Assert.IsNull(Popup(NewPopup.Name));
            App_.ShowGame(101);
            yield return null;
            Assert.IsNull(Popup(NewPopup.Name), "explained again");

            var closed = FirstCard(v => Game.State.IsClosed(v.X, v.Y));
            Assert.IsNotNull(closed);
            Assert.IsTrue(closed.Closed);
            Assert.IsFalse(closed.Picture.Rank.GetComponent<UnityEngine.UI.Image>().enabled, "a closed card shows its rank");
            foreach (var v in Game.TappableCards())
                Assert.AreEqual(Game.State.IsIce(v.X, v.Y), v.Rect.Find("Ice").GetComponent<UnityEngine.UI.Image>().enabled);
        }
    }
}
