using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class AttemptsTests
    {
        [Test]
        public void EveryAttemptGetsTheNextDealAndTheCycleRepeats()
        {
            var a = new Attempts(new MemorySaveService());
            for (int i = 0; i < 20; i++)
            {
                Assert.AreEqual(i % 8, a.NextDeal(7, 8));
                Assert.AreEqual(i % 8, a.NextDeal(7, 8), "looking does not change the deal");
                a.Start(7, 8);
            }
        }

        [Test]
        public void HeadStartIsOfferedAfterThreeRealLossesInARow()
        {
            var a = new Attempts(new MemorySaveService());
            a.RecordLoss(7); a.RecordLoss(7);
            a.RecordLoss(7); a.TakeBackLoss(7);   // continued: no real loss
            Assert.IsFalse(a.OffersHeadStart(7));
            a.RecordLoss(7);
            Assert.IsTrue(a.OffersHeadStart(7));
            Assert.IsFalse(a.OffersHeadStart(8), "other levels are counted alone");
            a.ClearLosses(7);
            for (int i = 0; i < 3; i++) { Assert.IsFalse(a.OffersHeadStart(7)); a.RecordLoss(7); }
            Assert.IsTrue(a.OffersHeadStart(7), "asked again after 3 more losses");
        }

        [Test]
        public void DealsAreRememberedPerLevelAndSaved()
        {
            var save = new MemorySaveService();
            new Attempts(save).Start(7, 8);
            var again = new Attempts(save);
            Assert.AreEqual(1, again.NextDeal(7, 8));
            Assert.AreEqual(0, again.NextDeal(8, 8));
        }
    }
}
