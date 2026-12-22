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
                for (int d = 0; d < Level.DealCount; d++)
                {
                    Level level;
                    Assert.IsTrue(LevelLibrary.TryGetBaked(n, d, out level), "Level " + n + ", deal " + (d + 1));
                    Assert.AreEqual(n, level.Number);
                }
            }
        }
    }
}
