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
