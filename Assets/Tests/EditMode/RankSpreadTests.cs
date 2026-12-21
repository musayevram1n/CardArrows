using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>Owner's feedback: level 6 had only ranks 4..8. Levels with 12+ cards must show 8+ different ranks.</summary>
    public class RankSpreadTests
    {
        static int Distinct(Level l)
        {
            var seen = new bool[14];
            int d = 0;
            for (int y = 0; y < l.Board.Rows; y++)
                for (int x = 0; x < l.Board.Cols; x++)
                    if (l.Board.Has(x, y) && !seen[l.Board.Get(x, y).Rank]) { seen[l.Board.Get(x, y).Rank] = true; d++; }
            return d;
        }

        [Test]
        public void Levels4To300WithTwelveOrMoreCardsShowEightOrMoreRanks()
        {
            for (int n = 4; n <= 300; n++)
            {
                var level = LevelGenerator.Generate(n);
                if (level.Board.Count < LevelGenerator.SpreadCardThreshold) continue;
                Assert.GreaterOrEqual(Distinct(level), LevelGenerator.MinDistinctRanks, "Level " + n);
            }
        }

        [Test]
        public void Level4OnwardsAllHaveTwelveOrMoreCards()
        {
            for (int n = 4; n <= 300; n++)
                Assert.GreaterOrEqual(LevelGenerator.Generate(n).Board.Count, 12, "Level " + n);
        }
    }
}
