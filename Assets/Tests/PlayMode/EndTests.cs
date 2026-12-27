using System.Collections;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>What comes after a level: win popup, the page of a finished city, "Show my mistake".</summary>
    public class EndTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator WinPaysAndCanBeDoubledOnce()
        {
            yield return OpenLevel(15);
            int coins = App_.Progress.Coins;
            yield return Win();
            Assert.IsNotNull(Popup(WinPopup.Name));
            int paid = App_.Progress.Coins - coins;
            Assert.Greater(paid, 0);
            var confetti = FindIn(Popup(WinPopup.Name), "Confetti");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.Greater(confetti.childCount, Fireworks.PerBurst, "it bursts when the popup opens");
            var piece = confetti.GetChild(5);
            Vector3 before = piece.localPosition;
            yield return new WaitForSecondsRealtime(0.1f);
            Assert.AreNotEqual(before, piece.localPosition, "it does not stand still");
            PressIn(WinPopup.Name, "Double");
            yield return null;
            Assert.AreEqual(coins + 2 * paid, App_.Progress.Coins);
            Assert.IsNull(FindIn(Popup(WinPopup.Name), "Double"), "only once");
            PressIn(WinPopup.Name, "Next");
            if (Popup(StarterPopup.Name) != null) PressIn(StarterPopup.Name, "No");   // shown once after level 15
            Assert.AreEqual(16, Game.Level.Number);
        }

        [UnityTest]
        public IEnumerator TheLastLevelOfACityLeadsToItsPage()
        {
            for (int l = 1; l < 20; l++) App_.Progress.RecordWin(l, 1);
            yield return OpenLevel(20);
            int coins = App_.Progress.Coins;
            yield return Win();
            StringAssert.Contains(Localization.T("win.title"), AllText(Popup(WinPopup.Name)));
            Assert.GreaterOrEqual(App_.Progress.Coins - coins, Economy.CityCompleteBonus);
            PressIn(WinPopup.Name, "Next");
            if (Popup(StarterPopup.Name) != null) PressIn(StarterPopup.Name, "No");   // shown once after level 15
            Assert.IsInstanceOf<CityCompletedScreen>(App_.Current);
        }

        /// <summary>Random moves until the level is lost for lack of moves and the mistake was found.</summary>
        IEnumerator LoseWithAMistake()
        {
            for (int attempt = 0; attempt < 8; attempt++)
            {
                yield return OpenLevel(12);
                var rng = new Prng((uint)attempt + 1);
                while (Game.State.Status == GameStatus.Playing)
                {
                    var v = FirstCard(CanTake);
                    if (v == null || Game.State.StockCount > 0 && rng.Next(0, 2) == 0) Press("Stock"); else Tap(v.X, v.Y);
                }
                if (Game.State.Status == GameStatus.Won) continue;
                for (float t = 0; t < 6 && Game.Mistake == null; t += Time.unscaledDeltaTime) yield return null;
                yield return new WaitForSecondsRealtime(0.5f);
                if (Game.Mistake != null) yield break;
            }
            Assert.Fail("no attempt was lost with a clear mistake");
        }

        [UnityTest]
        public IEnumerator ShowMyMistakeGoesBackToTheSameLosePopup()
        {
            yield return LoseWithAMistake();
            bool offer = FindIn(Popup(LosePopup.Name), "Offer") != null;
            int moves = Game.State.HistoryCount, left = Game.State.Board.Count;
            PressIn(LosePopup.Name, "Mistake");
            yield return new WaitForSecondsRealtime(1.3f);
            var page = Popup(MistakeReplay.Name);
            Assert.IsNotNull(page);
            Assert.IsNull(Popup(LosePopup.Name));
            Assert.IsNotNull(FindIn(page, "Tag"), "the wrong and the right move are marked");
            StringAssert.Contains(Localization.T("ui.level", 12), FindIn(page, "When").GetComponentInChildren<TMPro.TMP_Text>().text);
            Assert.AreEqual(GameStatus.Lost, Game.State.Status);
            PressIn(MistakeReplay.Name, "Ok");
            yield return null;
            Assert.IsNull(Popup(MistakeReplay.Name));
            Assert.AreEqual(offer, FindIn(Popup(LosePopup.Name), "Offer") != null, "the offers changed");
            Assert.AreEqual(moves, Game.State.HistoryCount);
            Assert.AreEqual(left, Game.State.Board.Count);
            PressIn(LosePopup.Name, "Mistake");
            PressIn(MistakeReplay.Name, "Again");
            Assert.AreEqual(12, Game.Level.Number);
            Assert.AreEqual(GameStatus.Playing, Game.State.Status);
        }

        [UnityTest]
        public IEnumerator NoMistakeLinkWhenTheLivesRanOut()
        {
            yield return OpenLevel(12);
            yield return LoseLives();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsNull(FindIn(Popup(LosePopup.Name), "Mistake"));
        }
    }
}
