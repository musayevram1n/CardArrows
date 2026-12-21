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
            Assert.AreEqual("baku", Cities.Keys[0]);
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
    }
}
