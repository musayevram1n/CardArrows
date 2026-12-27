using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class CitiesTests
    {
        [Test]
        public void FifteenCitiesOfTwentyLevels()
        {
            Assert.AreEqual(15, Cities.Count);
            Assert.AreEqual(300, Cities.TotalLevels);
            Assert.AreEqual("newyork", Cities.Keys[0]);
            Assert.AreEqual("istanbul", Cities.Keys[1]);
            Assert.AreEqual("baku", Cities.Keys[2]);
            Assert.AreEqual("rio", Cities.Keys[14]);
        }

        [Test]
        public void LevelsMapToCities()
        {
            Assert.AreEqual(0, Cities.IndexOf(1));
            Assert.AreEqual(0, Cities.IndexOf(20));
            Assert.AreEqual(1, Cities.IndexOf(21));
            Assert.AreEqual(14, Cities.IndexOf(300));
            Assert.AreEqual(21, Cities.FirstLevel(1));
            Assert.AreEqual(40, Cities.LastLevel(1));
        }

        [Test]
        public void MenusFollowTheHighestUnlockedLevel()
        {
            var p = new Progress(new MemorySaveService());
            Assert.AreEqual(0, p.CurrentCity);
            for (int l = 1; l <= 20; l++) p.RecordWin(l, 3);
            Assert.AreEqual(1, p.CurrentCity, "level 21 opens Istanbul");
            Assert.AreEqual(60, p.StarsInCity(0));
            Assert.AreEqual(0, p.StarsInCity(1));
            Assert.AreEqual(20, p.WonInCity(0));
            Assert.AreEqual(0, p.WonInCity(1));
            Assert.IsTrue(Cities.IsCompleted(0, p.HighestUnlocked));
            Assert.IsFalse(Cities.IsCompleted(1, p.HighestUnlocked));
        }

        [Test]
        public void AfterTheLastLevelTheLastCityStays()
        {
            var save = new MemorySaveService();
            var p = new Progress(save);
            save.SetInt(Progress.KeyUnlocked, 301);
            Assert.AreEqual(300, p.CurrentLevel);
            Assert.AreEqual(14, p.CurrentCity);
            Assert.AreEqual(20, p.WonInCity(14));
            Assert.IsTrue(Cities.IsCompleted(14, p.HighestUnlocked));
        }
    }
}
