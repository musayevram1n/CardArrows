using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>
    /// AUDIT problem 2: the hint sometimes said "no winning move" although one existed, or led into a dead end.
    /// The solver is compared with a plain search that plays real GameStates, on the levels where the audit bot
    /// found the mistakes (31, 33, 44, 47, 52, 53, 56, 57, 29) and some others.
    /// </summary>
    public class SolverExactTests
    {
        static readonly int[] AuditLevels = { 29, 31, 33, 44, 47, 52, 53, 56, 57, 25, 30, 62, 121 };

        /// <summary>Random play for some moves, now and then with a needless draw.</summary>
        static GameState RandomPosition(Level level, Prng rng, int moves)
        {
            var g = level.CreateState();
            for (int i = 0; i < moves && g.Status == GameStatus.Playing; i++)
            {
                var takes = Takes(g);
                if (takes.Count > 0 && !(g.StockCount > 0 && rng.Next(0, 9) == 0))
                {
                    int c = takes[rng.Next(0, takes.Count - 1)];
                    g.TryTake(c % g.Board.Cols, c / g.Board.Cols);
                }
                else g.DrawFromStock();
            }
            return g;
        }

        static List<int> Takes(GameState g)
        {
            var l = new List<int>();
            for (int i = 0; i < g.Board.Cols * g.Board.Rows; i++) if (g.CanTake(i % g.Board.Cols, i / g.Board.Cols)) l.Add(i);
            return l;
        }

        /// <summary>1 = a win exists, 0 = none, -1 = too big. Uses only what the player can do.</summary>
        static int Exact(GameState g, HashSet<string> dead, string drawn, ref int nodes)
        {
            if (g.Status == GameStatus.Won) return 1;
            if (g.Status == GameStatus.Lost) return 0;
            if (++nodes > 4000) return -1;
            string key = g.Board.Mask + "/" + g.TopRank + "/" + drawn;   // the cards drawn so far tell everything about the stock
            if (dead.Contains(key)) return 0;
            foreach (int c in Takes(g))
            {
                var n = g.Clone();
                n.TryTake(c % g.Board.Cols, c / g.Board.Cols);
                int r = Exact(n, dead, drawn, ref nodes);
                if (r != 0) return r;
            }
            if (g.StockCount > 0)
            {
                var n = g.Clone();
                n.DrawFromStock();
                int r = Exact(n, dead, drawn + "," + n.Top.Id + (n.AnyMove() ? "" : "-"), ref nodes);
                if (r != 0) return r;
            }
            dead.Add(key);
            return 0;
        }

        [Test]
        public void SolverAgreesWithPlainSearchOnRealGames()
        {
            int compared = 0, unsolvable = 0;
            foreach (int n in AuditLevels)
            {
                var rng = new Prng((uint)n);
                for (int deal = 0; deal < 3; deal++)
                {
                    var level = LevelGenerator.Generate(n, LevelParams.ForLevel(n), LevelGenerator.DealSeed(n, deal));
                    for (int round = 0; round < 25; round++)
                    {
                        var g = RandomPosition(level, rng, rng.Next(5, level.Board.Count + 4));
                        if (g.Status != GameStatus.Playing) continue;
                        int nodes = 0;
                        int exact = Exact(g, new HashSet<string>(), "", ref nodes);
                        if (exact < 0) continue;
                        compared++;
                        if (exact == 0) unsolvable++;
                        Assert.AreEqual(exact == 1 ? SolveResult.Solvable : SolveResult.Unsolvable, Solver.IsSolvable(g),
                            "Level " + n + ", deal " + deal + ", round " + round);
                    }
                }
            }
            Assert.Greater(compared, 300);
            Assert.Greater(unsolvable, 50);
        }

        [Test]
        public void AHintNeverLeadsIntoADeadEnd()
        {
            foreach (int n in AuditLevels)
            {
                var level = LevelGenerator.Generate(n);
                var rng = new Prng((uint)n * 7);
                for (int round = 0; round < 12; round++)
                {
                    var g = RandomPosition(level, rng, rng.Next(4, level.Board.Count));
                    SolutionStep s;
                    if (g.Status != GameStatus.Playing || HintFinder.Find(level, g, out s) != HintResult.Found) continue;
                    if (Solver.IsSolvable(g, HintFinder.NodeLimit) != SolveResult.Solvable) continue;   // only a best effort was possible
                    while (g.Status == GameStatus.Playing)
                    {
                        Assert.AreEqual(HintResult.Found, HintFinder.Find(level, g, out s), "Level " + n + ": hint, then 'no winning move'");
                        if (s.IsDraw) Assert.IsTrue(g.DrawFromStock());
                        else Assert.AreEqual(MoveResult.Taken, g.TryTake(s.X, s.Y));
                    }
                    Assert.AreEqual(GameStatus.Won, g.Status, "Level " + n + ": followed all hints and lost");
                }
            }
        }

        [Test]
        public void LastCardRescuedByHiddenHelpIsFound()
        {
            // One card 9, table 5, stock 2, 2, 2: without luck lost; with it the solver must see the helping card.
            var b = new Board(6, 3);
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var stock = new List<FaceCard> { new FaceCard(2, 0), new FaceCard(2, 1), new FaceCard(2, 2) };
            Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(new GameState(b, new FaceCard(5, 0), stock)));
            int solvable = 0;
            for (uint seed = 1; seed <= 200; seed++)
            {
                var g = new GameState(b, new FaceCard(5, 0), stock, GameState.StartLives, LuckProfile.For(seed, LevelTag.Normal), seed);
                bool said = Solver.IsSolvable(g) == SolveResult.Solvable;
                while (g.Status == GameStatus.Playing && !g.AnyMove()) g.DrawFromStock();
                Assert.AreEqual(g.AnyMove(), said, "seed " + seed);
                if (said) solvable++;
            }
            Assert.Greater(solvable, 180);
        }
    }
}
