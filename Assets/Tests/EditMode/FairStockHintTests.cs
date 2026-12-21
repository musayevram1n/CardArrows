using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>The hint and the solver must count on the fair stock, not on the raw generated stock.</summary>
    public class FairStockHintTests
    {
        static readonly Level NoPlan = new Level { Solution = new List<SolutionStep>() };

        static Board Row(params int[] ranks)
        {
            var b = new Board(6, 3);
            for (int i = 0; i < ranks.Length; i++) b.Set(i, 0, new Card(ranks[i], 0, Direction.Up));
            return b;
        }

        static GameState Make(Board b, int top, FairStock fair, params int[] stock)
        {
            var s = new List<FaceCard>();
            foreach (int r in stock) s.Add(new FaceCard(r, 0));
            return new GameState(b, new FaceCard(top, 0), s, GameState.StartLives, fair);
        }

        [Test]
        public void LastCardRescuedByFairDrawIsSolvable()
        {
            // One card 9, table 5, stock 2: the raw stock loses, the fair stock gives 8 or 10.
            Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(Make(Row(9), 5, null, 2)));
            Assert.AreEqual(SolveResult.Solvable, Solver.IsSolvable(Make(Row(9), 5, new FairStock(false, 7), 2)));
        }

        [Test]
        public void HintPointsAtTheStockWhenTheFairDrawRescues()
        {
            var g = Make(Row(9), 5, new FairStock(true, 7), 2);   // even on a hard level: 1 card left
            SolutionStep step;
            Assert.AreEqual(HintResult.Found, HintFinder.Find(NoPlan, g, out step));
            Assert.IsTrue(step.IsDraw);
        }

        [Test]
        public void StuckOnNormalLevelWithManyCardsHintIsDraw()
        {
            // 4 cards 9, 10, 11, 12 (a chain), table 5, stock 2: fair draw gives a neighbour of a clear card,
            // then the chain can be played; with the raw stock it is lost.
            var fair = Make(Row(9, 10, 11, 12), 5, new FairStock(false, 3), 2, 2, 2);
            var raw = Make(Row(9, 10, 11, 12), 5, null, 2, 2, 2);
            Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(raw));
            Assert.AreEqual(SolveResult.Solvable, Solver.IsSolvable(fair));
            SolutionStep step;
            Assert.AreEqual(HintResult.Found, HintFinder.Find(NoPlan, fair, out step));
            Assert.IsTrue(step.IsDraw);
        }

        [Test]
        public void HardLevelWithManyCardsGetsNoRescue()
        {
            var g = Make(Row(9, 9, 9, 9), 5, new FairStock(true, 7), 2);
            SolutionStep step;
            Assert.AreEqual(HintResult.NoWinningMove, HintFinder.Find(NoPlan, g, out step));
        }

        [Test]
        public void FollowingFairHintsFromAnyDrawOnlyStartStillWins()
        {
            // Player only draws at first (bad play), then follows hints: on normal levels the fair stock
            // usually keeps a way to win, and the hint must find it whenever the solver says solvable.
            foreach (int n in new[] { 7, 13, 22, 38, 61 })
            {
                var level = LevelGenerator.Generate(n);
                var g = level.CreateState();
                while (g.StockCount > 1 && g.DrawFromStock()) { }
                if (Solver.IsSolvable(g) != SolveResult.Solvable) continue;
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
    }
}
