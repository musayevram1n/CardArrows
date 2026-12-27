using System;
using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>Offers after losing and before an attempt (GDD 6.3).</summary>
    public class OfferTests : PlayTestBase
    {
        const int Level = 12;

        sealed class CountingAds : IRewardedAds
        {
            public int Shown;
            public bool IsReady { get { return true; } }
            public void Show(string placement, Action<bool> onDone) { Shown++; onDone(true); }
        }

        Transform Lose { get { return Popup(LosePopup.Name); } }

        [UnityTest]
        public IEnumerator ContinueByAdThenCoinsThenNoMoreOffers()
        {
            var ads = new CountingAds();
            App_.Ads = ads;
            App_.Progress.AddCoins(1000);
            int coins = App_.Progress.Coins;
            yield return OpenLevel(Level);

            yield return LoseLives();
            Assert.IsNotNull(Lose);
            Assert.IsNotNull(FindIn(Lose, "Hearts"), "lost lives show hearts, not cards");
            Assert.AreEqual(1, App_.Attempts.Losses(Level));
            Assert.IsNotNull(FindIn(Lose, "Coins"));
            PressIn(LosePopup.Name, "Ad");
            yield return null;
            Assert.AreEqual(1, ads.Shown);
            Assert.AreEqual(GameStatus.Playing, Game.State.Status);
            Assert.AreEqual(GameState.ContinueLives, Game.State.Lives);
            Assert.AreEqual(0, App_.Attempts.Losses(Level), "a continued game is no loss");
            Assert.AreEqual(coins, App_.Progress.Coins);
            Assert.IsNull(Lose);

            yield return LoseLives();
            Assert.IsNull(FindIn(Lose, "Ad"), "only the first continue is for an ad");
            PressIn(LosePopup.Name, "Coins");
            yield return null;
            Assert.AreEqual(coins - 240, App_.Progress.Coins);

            yield return LoseLives();
            Assert.IsNull(FindIn(Lose, "Offer"), "two continues per attempt");
            Assert.IsNotNull(FindIn(Lose, "Again"));
            Assert.AreEqual(1, App_.Attempts.Losses(Level));
            PressIn(LosePopup.Name, "Map");
            Assert.IsInstanceOf<MapScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator NoShowsOnlyPlayAgainAndMap()
        {
            yield return OpenLevel(Level);
            yield return LoseLives();
            PressIn(LosePopup.Name, "No");
            yield return null;
            Assert.IsNull(FindIn(Lose, "Offer"));
            var before = Game;
            PressIn(LosePopup.Name, "Again");
            Assert.AreNotSame(before, App_.Current);
            Assert.AreEqual(Level, Game.Level.Number);
        }

        [UnityTest]
        public IEnumerator WithoutCoinsThereIsNoCoinButton()
        {
            App_.Progress.TrySpend(App_.Progress.Coins);
            yield return OpenLevel(Level);
            yield return LoseLives();
            Assert.IsNotNull(FindIn(Lose, "Ad"));
            Assert.IsNull(FindIn(Lose, "Coins"));
        }

        [UnityTest]
        public IEnumerator HeadStartAfterThreeLosses([Values("Yes", "No")] string answer, [Values(false, true)] bool removeAds)
        {
            var ads = new CountingAds();
            App_.Ads = ads;
            App_.Purchases.RemoveAds = removeAds;
            if (removeAds && answer == "No") yield break;   // owners of No Ads see only one button
            for (int i = 0; i < 3; i++)
            {
                yield return OpenLevel(Level);
                Assert.IsNull(Popup(HeadStartPopup.Name));
                App_.Attempts.RecordLoss(Level);
            }
            yield return OpenLevel(Level);
            Assert.IsNotNull(Popup(HeadStartPopup.Name));
            Assert.AreEqual(removeAds, FindIn(Popup(HeadStartPopup.Name), "No") == null);
            int stock = Game.State.StockCount;
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(0f, App_.Stage.Table.alpha, "only the city behind the offer");
            PressIn(HeadStartPopup.Name, answer);
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(1f, App_.Stage.Table.alpha);
            Assert.AreEqual(stock + (answer == "Yes" ? 2 : 0), Game.State.StockCount);
            Assert.AreEqual(answer == "Yes" && !removeAds ? 1 : 0, ads.Shown);
            yield return OpenLevel(Level);
            Assert.IsNull(Popup(HeadStartPopup.Name), "not asked again before 3 more losses");
        }
    }
}
