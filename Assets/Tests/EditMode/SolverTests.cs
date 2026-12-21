using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class SolverTests
    {
        [Test]
        public void SolverNeverCallsAGeneratedLevelUnsolvable()
        {
            for (int n = 1; n <= 300; n += 7)
                Assert.AreNotEqual(SolveResult.Unsolvable, Solver.IsSolvable(LevelGenerator.Generate(n).CreateState(), 200000), "Level " + n);
        }

        [Test]
        public void SolverProvesSmallLevelsSolvable()
        {
            for (int n = 1; n <= 60; n += 3)
                Assert.AreEqual(SolveResult.Solvable, Solver.IsSolvable(LevelGenerator.Generate(n).CreateState()), "Level " + n);
        }

        [Test]
        public void HintFinderLeadsToAWinFromTheStart()
        {
            foreach (int n in new[] { 3, 50, 183, 246, 300 })
            {
                var level = LevelGenerator.Generate(n);
                var g = level.CreateState();
                for (int guard = 0; guard < 200 && g.Status == GameStatus.Playing; guard++)
                {
                    SolutionStep s;
                    Assert.AreEqual(HintResult.Found, HintFinder.Find(level, g, out s), "Level " + n);
                    if (s.IsDraw) Assert.IsTrue(g.DrawFromStock());
                    else Assert.AreEqual(MoveResult.Taken, g.TryTake(s.X, s.Y));
                }
                Assert.AreEqual(GameStatus.Won, g.Status, "Level " + n);
            }
        }

        [Test]
        public void HintFinderRecoversAfterTheFirstPlayerMoveDiffersFromThePlan()
        {
            int found = 0;
            for (int n = 20; n <= 300; n += 20)
            {
                var level = LevelGenerator.Generate(n);
                var g = level.CreateState();
                // Player takes the last takeable card in reading order instead of the planned one.
                int lx = -1, ly = -1;
                for (int y = 0; y < g.Board.Rows; y++)
                    for (int x = 0; x < g.Board.Cols; x++)
                        if (g.CanTake(x, y)) { lx = x; ly = y; }
                if (lx < 0) g.DrawFromStock(); else g.TryTake(lx, ly);
                SolutionStep s;
                if (HintFinder.Find(level, g, out s) == HintResult.Found) found++;
            }
            Assert.Greater(found, 0);
        }

        [Test]
        public void FollowingHintsAlwaysWins()
        {
            foreach (int n in new[] { 1, 4, 13, 40, 99, 160, 250, 300 })
            {
                var g = LevelGenerator.Generate(n).CreateState();
                for (int guard = 0; guard < 200 && g.Status == GameStatus.Playing; guard++)
                {
                    SolutionStep s;
                    Assert.AreEqual(SolveResult.Solvable, Solver.FindHint(g, out s), "Level " + n);
                    if (s.IsDraw) Assert.IsTrue(g.DrawFromStock());
                    else Assert.AreEqual(MoveResult.Taken, g.TryTake(s.X, s.Y));
                }
                Assert.AreEqual(GameStatus.Won, g.Status, "Level " + n);
                Assert.AreEqual(3, g.Lives);
            }
        }

        [Test]
        public void DeadEndIsReportedUnsolvable()
        {
            // Two cards that block each other's arrows and one useless stock card.
            var b = new Board(3, 3);
            b.Set(1, 0, new Card(6, 0, Direction.Down));
            b.Set(1, 2, new Card(4, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(5, 0), new List<FaceCard> { new FaceCard(9, 0) });
            Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(g));
            SolutionStep s;
            Assert.AreEqual(SolveResult.Unsolvable, Solver.FindHint(g, out s));
        }

        [Test]
        public void HintAvoidsATrap()
        {
            // Top 5. Taking 6 (left) leads nowhere; taking 4 first then 3 wins... set up so only one order works:
            // cards: A=4 at (0,0) arrow Left (free), B=6 at (2,0) arrow Right (free), C=3 at (1,1) arrow Down (free).
            // Taking 6 first: top 6, then 4 and 3 cannot be taken (no stock) -> lost.
            // Taking 4 first: top 4, then 3 -> top 3... 6 is not next to 3 -> also lost. So add a stock 7 card:
            // 4, 3, draw 7, 6 wins. Taking 6 first: 6, draw 7, then 4/3 dead -> lost.
            var b = new Board(3, 2);
            b.Set(0, 0, new Card(4, 0, Direction.Left));
            b.Set(2, 0, new Card(6, 0, Direction.Right));
            b.Set(1, 1, new Card(3, 0, Direction.Down));
            var g = new GameState(b, new FaceCard(5, 0), new List<FaceCard> { new FaceCard(7, 0) });
            SolutionStep s;
            Assert.AreEqual(SolveResult.Solvable, Solver.FindHint(g, out s));
            Assert.IsFalse(s.IsDraw);
            Assert.AreEqual(0, s.X); Assert.AreEqual(0, s.Y);
        }
    }
}
