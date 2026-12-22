using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class TutorialRulesTests
    {
        /// <summary>Finds a card whose arrow path is blocked, or returns false.</summary>
        static bool FindBlocked(GameState g, out int bx, out int by)
        {
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                    if (g.Board.Has(x, y) && !g.IsClear(x, y)) { bx = x; by = y; return true; }
            bx = by = -1;
            return false;
        }

        [Test]
        public void TutorialLevelsForgiveBlockedTaps()
        {
            foreach (int n in new[] { 1, 2, 3 })
            {
                var g = LevelGenerator.Generate(n).CreateState();
                int x, y;
                if (!FindBlocked(g, out x, out y)) continue;
                for (int i = 0; i < 5; i++) Assert.AreEqual(MoveResult.Blocked, g.TryTake(x, y), "Level " + n);
                Assert.AreEqual(GameState.StartLives, g.Lives, "Level " + n);
                Assert.AreEqual(GameStatus.Playing, g.Status);
            }
        }

        [Test]
        public void TutorialWinAfterMistakesStillGivesThreeStars()
        {
            var level = LevelGenerator.Generate(1);
            var g = level.CreateState();
            int x, y;
            if (FindBlocked(g, out x, out y)) g.TryTake(x, y);
            foreach (var s in level.Solution) { if (s.IsDraw) g.DrawFromStock(); else g.TryTake(s.X, s.Y); }
            Assert.AreEqual(GameStatus.Won, g.Status);
            Assert.AreEqual(3, level.Stars(g));
        }

        [Test]
        public void Level4CostsALife()
        {
            var g = LevelGenerator.Generate(4).CreateState();
            int x, y;
            Assert.IsTrue(FindBlocked(g, out x, out y));
            g.TryTake(x, y);
            Assert.AreEqual(GameState.StartLives - 1, g.Lives);
        }
    }
}
