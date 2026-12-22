using CardArrows.Generation;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>The running game finds every level in levels.json and never needs the generator.</summary>
    public class LevelLibraryTests
    {
        [Test]
        public void EveryLevelComesFromTheFile()
        {
            LevelLibrary.Reload();
            Assert.AreEqual(Cities.TotalLevels, LevelLibrary.Count);
            for (int n = 1; n <= Cities.TotalLevels; n++)
            {
                Level level;
                Assert.IsTrue(LevelLibrary.TryGetBaked(n, out level), "Level " + n);
                Assert.AreEqual(n, level.Number);
            }
        }
    }
}
