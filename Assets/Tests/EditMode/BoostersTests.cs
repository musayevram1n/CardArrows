using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class BoostersTests
    {
        [Test]
        public void UnlockLevelsFollowGdd()
        {
            Assert.IsFalse(Boosters.IsUnlockedAt(BoosterType.Hint, 4));
            Assert.IsTrue(Boosters.IsUnlockedAt(BoosterType.Hint, 5));
            Assert.IsFalse(Boosters.IsUnlockedAt(BoosterType.Joker, 9));
            Assert.IsTrue(Boosters.IsUnlockedAt(BoosterType.Joker, 10));
            Assert.IsTrue(Boosters.IsUnlockedAt(BoosterType.Undo, 15));
        }

        [Test]
        public void FreeBoostersAreGivenOnceOnUnlock()
        {
            var b = new Boosters(new Progress(new MemorySaveService()));
            Assert.AreEqual(0, b.GrantUnlocks(4).Count);
            var fresh = b.GrantUnlocks(5);
            Assert.AreEqual(1, fresh.Count);
            Assert.AreEqual(3, b.Count(BoosterType.Hint));
            Assert.AreEqual(0, b.GrantUnlocks(6).Count);
            Assert.AreEqual(3, b.Count(BoosterType.Hint));
            Assert.AreEqual(2, b.GrantUnlocks(15).Count);   // joker and undo together
            Assert.AreEqual(2, b.Count(BoosterType.Joker));
            Assert.AreEqual(3, b.Count(BoosterType.Undo));
        }

        [Test]
        public void ConsumeUsesInventoryThenCoins()
        {
            var p = new Progress(new MemorySaveService());
            var b = new Boosters(p);
            b.Add(BoosterType.Undo, 1);
            Assert.IsTrue(b.TryConsume(BoosterType.Undo));
            Assert.AreEqual(Economy.StartCoins, p.Coins);
            Assert.IsTrue(b.TryConsume(BoosterType.Undo));
            Assert.AreEqual(Economy.StartCoins - Boosters.Price(BoosterType.Undo), p.Coins);
        }

        [Test]
        public void CannotBuyWithoutCoins()
        {
            var p = new Progress(new MemorySaveService());
            p.TrySpend(p.Coins);
            var b = new Boosters(p);
            Assert.IsFalse(b.CanAfford(BoosterType.Hint));
            Assert.IsFalse(b.TryConsume(BoosterType.Hint));
        }
    }
}
