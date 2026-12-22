using System;
using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
using CardArrows.Services;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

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

        /// <summary>Loses all lives by tapping a blocked card.</summary>
        IEnumerator LoseLives()
        {
            while (Game.State.Status == GameStatus.Playing)
            {
                CardView blocked = null;
                foreach (var v in Game.TappableCards()) if (!Game.State.IsClear(v.X, v.Y)) { blocked = v; break; }
                Assert.IsNotNull(blocked);
                Tap(blocked.X, blocked.Y);
            }
            yield return new WaitForSecondsRealtime(0.6f);
        }

        Transform Offer { get { return Game.Root.Find(OfferPanel.ObjectName); } }
        const string Buttons = OfferPanel.ObjectName + "/Box/";

        [UnityTest]
        public IEnumerator ContinueByAdThenCoinsThenNoMoreOffers()
        {
            var ads = new CountingAds();
            App_.Ads = ads;
            App_.Progress.AddCoins(1000);
            int coins = App_.Progress.Coins;
            App_.ShowGame(Level);
            yield return null;

            yield return LoseLives();
            Assert.IsNotNull(Offer);
            Assert.AreEqual(1, App_.Attempts.Losses(Level));
            var no = ((RectTransform)Offer.Find("Box/No")).rect.size;
            foreach (var b in Offer.GetComponentsInChildren<Button>()) Assert.AreEqual(no, ((RectTransform)b.transform).rect.size, "all buttons have the same size");
            Click(Game.Root, Buttons + "Ad");
            yield return null;
            Assert.AreEqual(1, ads.Shown);
            Assert.AreEqual(GameStatus.Playing, Game.State.Status);
            Assert.AreEqual(0, App_.Attempts.Losses(Level), "a continued game is no loss");
            Assert.AreEqual(coins, App_.Progress.Coins);

            yield return LoseLives();
            Assert.IsNull(Offer.Find("Box/Ad"), "only the first continue is for an ad");
            Click(Game.Root, Buttons + "Coins");
            yield return null;
            Assert.AreEqual(coins - 240, App_.Progress.Coins);

            yield return LoseLives();
            Assert.IsNull(Offer, "two continues per attempt");
            Assert.IsNotNull(Game.Root.Find(EndPanel.ObjectName));
            Assert.AreEqual(1, App_.Attempts.Losses(Level));
        }

        [UnityTest]
        public IEnumerator NoShowsTheNormalLosePanel()
        {
            App_.ShowGame(Level);
            yield return null;
            yield return LoseLives();
            Click(Game.Root, Buttons + "No");
            yield return null;
            Assert.IsNull(Offer);
            Assert.IsNotNull(Game.Root.Find(EndPanel.ObjectName));
        }

        [UnityTest]
        public IEnumerator HeadStartAfterThreeLosses([Values("Ad", "No")] string answer, [Values(false, true)] bool removeAds)
        {
            var ads = new CountingAds();
            App_.Ads = ads;
            App_.Purchases.RemoveAds = removeAds;
            for (int i = 0; i < 3; i++)
            {
                App_.ShowGame(Level);
                yield return null;
                Assert.IsNull(Offer);
                App_.Attempts.RecordLoss(Level);
            }
            App_.ShowGame(Level);
            yield return null;
            Assert.IsNotNull(Offer);
            int stock = Game.State.StockCount;
            Click(Game.Root, Buttons + answer);
            yield return null;
            Assert.AreEqual(stock + (answer == "Ad" ? 2 : 0), Game.State.StockCount);
            Assert.AreEqual(answer == "Ad" && !removeAds ? 1 : 0, ads.Shown);
            App_.ShowGame(Level);
            yield return null;
            Assert.IsNull(Offer, "not asked again before 3 more losses");
        }
    }
}
