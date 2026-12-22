using CardArrows.Core;
using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class ProgressTests
    {
        static Progress Fresh() { return new Progress(new MemorySaveService()); }

        [Test]
        public void NewPlayerStartsAtLevelOneWithStartCoins()
        {
            var p = Fresh();
            Assert.AreEqual(1, p.HighestUnlocked);
            Assert.AreEqual(Economy.StartCoins, p.Coins);
            Assert.AreEqual(0, p.GetStars(1));
            Assert.IsTrue(p.IsUnlocked(1));
            Assert.IsFalse(p.IsUnlocked(2));
        }

        [Test]
        public void FirstWinUnlocksNextLevelAndPaysFullReward()
        {
            var p = Fresh();
            var r = p.RecordWin(1, 3);
            Assert.IsTrue(r.FirstWin);
            Assert.AreEqual(25, r.Coins);
            Assert.AreEqual(Economy.StartCoins + 25, p.Coins);
            Assert.AreEqual(2, p.HighestUnlocked);
            Assert.AreEqual(3, p.GetStars(1));
        }

        [Test]
        public void HardLevelsPayDoubleAndExtremeOnesTriple()
        {
            Assert.AreEqual(50, Economy.WinCoins(3, LevelTag.Hard));
            Assert.AreEqual(20, Economy.WinCoins(2, LevelTag.Normal));
            Assert.AreEqual(75, Economy.WinCoins(3, LevelTag.Extreme));
            Assert.AreEqual(15, Fresh().RecordWin(5, 1).Coins);
            Assert.AreEqual(30, Fresh().RecordWin(15, 1).Coins);
            Assert.AreEqual(45, Fresh().RecordWin(25, 1).Coins);
        }

        [Test]
        public void ReplayPaysOnlyForNewStarsAndKeepsBest()
        {
            var p = Fresh();
            p.RecordWin(1, 1);
            Assert.AreEqual(0, p.RecordWin(1, 1).Coins);
            Assert.AreEqual(10, p.RecordWin(1, 3).Coins);
            Assert.AreEqual(0, p.RecordWin(1, 2).Coins);
            Assert.AreEqual(3, p.GetStars(1));
        }

        [Test]
        public void ReplayingOldLevelDoesNotLowerUnlocked()
        {
            var p = Fresh();
            p.RecordWin(1, 3); p.RecordWin(2, 3); p.RecordWin(3, 3);
            p.RecordWin(1, 3);
            Assert.AreEqual(4, p.HighestUnlocked);
        }

        [Test]
        public void LastLevelOfCityGivesBonusOnce()
        {
            var p = Fresh();
            var r = p.RecordWin(20, 3);
            Assert.IsTrue(r.CityCompleted);
            Assert.AreEqual(Economy.WinCoins(3, LevelTag.Hard) + Economy.CityCompleteBonus, r.Coins);
            Assert.IsFalse(p.RecordWin(20, 3).CityCompleted);
        }

        [Test]
        public void ProgressSurvivesReloadFromSameSave()
        {
            var save = new MemorySaveService();
            new Progress(save).RecordWin(1, 2);
            var p = new Progress(save);
            Assert.AreEqual(2, p.HighestUnlocked);
            Assert.AreEqual(2, p.GetStars(1));
        }

        [Test]
        public void SpendingNeedsEnoughCoins()
        {
            var p = Fresh();
            Assert.IsFalse(p.TrySpend(Economy.StartCoins + 1));
            Assert.IsTrue(p.TrySpend(60));
            Assert.AreEqual(Economy.StartCoins - 60, p.Coins);
        }
    }
}
