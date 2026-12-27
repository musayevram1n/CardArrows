using CardArrows.Meta;
using CardArrows.Services;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>What purchases give and what "Restore" brings back (GDD 7.2, 13).</summary>
    public class PurchasesTests
    {
        MemorySaveService _save;
        Progress _progress;
        Boosters _boosters;
        Purchases _purchases;

        [SetUp]
        public void SetUp()
        {
            _save = new MemorySaveService();
            _progress = new Progress(_save);
            _boosters = new Boosters(_progress);
            _purchases = new Purchases(_save);
        }

        void Win(int upTo) { for (int l = 1; l <= upTo; l++) _progress.RecordWin(l, 1); }

        [Test]
        public void StarterPackGivesNoAdsCoinsAndHelpers()
        {
            Win(15);
            int coins = _progress.Coins, hints = _boosters.Count(BoosterType.Hint), jokers = _boosters.Count(BoosterType.Joker);
            _purchases.Deliver(Products.Starter, _progress, _boosters);
            Assert.IsTrue(_purchases.RemoveAds);
            Assert.AreEqual(coins + 1000, _progress.Coins);
            Assert.AreEqual(hints + 3, _boosters.Count(BoosterType.Hint));
            Assert.AreEqual(jokers + 3, _boosters.Count(BoosterType.Joker));
            Assert.IsFalse(_purchases.HasStarterOffer(_progress));
        }

        [Test]
        public void CoinPacksGiveOnlyCoins()
        {
            int coins = _progress.Coins;
            foreach (var p in Products.CoinPacks) _purchases.Deliver(p, _progress, _boosters);
            Assert.AreEqual(coins + 500 + 1200 + 3000, _progress.Coins);
            Assert.IsFalse(_purchases.RemoveAds);
        }

        [Test]
        public void StarterPackIsOfferedAfterLevel15AndItsPopupOnlyOnce()
        {
            Win(14);
            Assert.IsFalse(_purchases.HasStarterOffer(_progress));
            Assert.IsFalse(_purchases.TakeStarterPopup(_progress));
            _progress.RecordWin(15, 1);
            Assert.IsTrue(_purchases.HasStarterOffer(_progress));
            Assert.IsTrue(_purchases.TakeStarterPopup(_progress));
            Assert.IsFalse(_purchases.TakeStarterPopup(_progress));
            Assert.IsTrue(_purchases.HasStarterOffer(_progress), "it stays in the Shop");
            _purchases.RemoveAds = true;
            Assert.IsFalse(_purchases.HasStarterOffer(_progress), "owners of No Ads do not see it");
        }

        [Test]
        public void RestoreBringsBackOnlyNoAds([Values(Products.NoAds, Products.Starter)] string product)
        {
            int coins = _progress.Coins;
            var store = new MockIapService(new MemorySaveService());
            bool paid = false;
            store.Buy(product, ok => paid = ok);
            store.Buy(Products.Coins500, ok => { });
            Assert.IsTrue(paid);
            store.Restore(list => Assert.IsTrue(_purchases.Restore(list)));
            Assert.IsTrue(_purchases.RemoveAds);
            Assert.AreEqual(coins, _progress.Coins);
        }

        [Test]
        public void RestoreAnswersNothingFoundAndNoConnection()
        {
            var store = new MockIapService(new MemorySaveService());
            store.Restore(list => { Assert.IsNotNull(list); Assert.IsFalse(_purchases.Restore(list)); });
            store.Offline = true;
            store.Restore(list => Assert.IsNull(list));
        }
    }
}
