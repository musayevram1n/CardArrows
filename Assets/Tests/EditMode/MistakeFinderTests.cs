using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.UI;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>"Show my mistake" (GDD 6.3) on baked deals.</summary>
    public class MistakeFinderTests
    {
        /// <summary>Plays any legal moves until the end.</summary>
        static GameState PlayBadly(Level level, uint seed)
        {
            var g = level.CreateGame();
            var rng = new Prng(seed);
            while (g.Status == GameStatus.Playing)
            {
                int options = g.LegalMoveCount(), pick = rng.Next(0, options - 1);
                bool moved = false;
                for (int y = 0; y < g.Board.Rows && !moved; y++)
                    for (int x = 0; x < g.Board.Cols && !moved; x++)
                        if (g.CanTake(x, y) && pick-- == 0) { while (g.TryTake(x, y) == MoveResult.IceBroken) { } moved = true; }
                if (!moved) g.DrawFromStock();
            }
            return g;
        }

        [Test]
        public void ThePositionBeforeTheMistakeCanBeWonAndTheOneAfterItCannot()
        {
            int found = 0;
            foreach (int number in new[] { 6, 12, 15, 25, 45, 101, 150 })
                for (int deal = 0; deal < 2; deal++)
                {
                    var g = PlayBadly(LevelLibrary.Get(number, deal), (uint)(number * 10 + deal));
                    if (g.Status != GameStatus.Lost) continue;
                    int cards = g.Board.Count, moves = g.HistoryCount;
                    var m = MistakeFinder.Find(g);
                    Assert.AreEqual(cards, g.Board.Count, "the lost game was changed");
                    Assert.AreEqual(moves, g.HistoryCount, "the lost game was changed");
                    if (m == null) continue;
                    found++;
                    string where = "level " + number + " deal " + (deal + 1);
                    Assert.AreEqual(SolveResult.Solvable, Solver.IsSolvable(m.Position, MistakeFinder.NodeLimit), where);
                    var after = m.Position.Clone();
                    Play(after, m.Wrong);
                    Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(after, MistakeFinder.NodeLimit), where);
                    after = m.Position.Clone();
                    Play(after, m.Right);
                    Assert.AreNotEqual(SolveResult.Unsolvable, Solver.IsSolvable(after, MistakeFinder.NodeLimit), where);
                    Assert.That(m.MovesBack, Is.InRange(1, moves));
                }
            Assert.Greater(found, 3, "too few examples");
        }

        static void Play(GameState g, SolutionStep s)
        {
            if (s.IsDraw) { Assert.IsTrue(g.DrawFromStock()); return; }
            var r = g.TryTake(s.X, s.Y);
            if (r == MoveResult.IceBroken) r = g.TryTake(s.X, s.Y);
            Assert.AreEqual(MoveResult.Taken, r);
        }

        [Test]
        public void NothingIsShownForLostLivesOrARunningGame()
        {
            var g = LevelLibrary.Get(12, 0).CreateGame();
            Assert.IsNull(MistakeFinder.Find(g));
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                    while (g.Board.Has(x, y) && !g.IsClear(x, y) && g.Status == GameStatus.Playing) g.TryTake(x, y);
            Assert.AreEqual(LoseReason.NoLives, g.LoseReason);
            Assert.IsNull(MistakeFinder.Find(g));
        }

        [Test]
        public void HistorySurvivesTheEndButCannotBeUndone()
        {
            var g = PlayBadly(LevelLibrary.Get(12, 0), 3);
            Assert.AreNotEqual(GameStatus.Playing, g.Status);
            Assert.IsFalse(g.CanUndo);
            PlayedMove move;
            var start = g.PositionBefore(g.HistoryCount, out move);
            Assert.AreEqual(LevelLibrary.Get(12, 0).Board.Count, start.Board.Count);
            Assert.AreEqual(LevelLibrary.Get(12, 0).Top, start.Top);
        }
    }
}
