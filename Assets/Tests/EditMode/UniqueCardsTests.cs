using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>GDD 2.1: like a real deck, every rank + suit appears at most once in a level.</summary>
    public class UniqueCardsTests
    {
        static void AssertUnique(Level l, string what)
        {
            var seen = new HashSet<int>();
            System.Action<int, int, string> add = (r, s, where) =>
                Assert.IsTrue(seen.Add(r * 4 + s), what + ": duplicate " + Theme(r, s) + " (" + where + ")");
            add(l.Top.Rank, l.Top.Suit, "table card");
            for (int y = 0; y < l.Board.Rows; y++)
                for (int x = 0; x < l.Board.Cols; x++)
                    if (l.Board.Has(x, y)) add(l.Board.Get(x, y).Rank, l.Board.Get(x, y).Suit, "board");
            foreach (var c in l.Stock) add(c.Rank, c.Suit, "stock");
        }

        static string Theme(int r, int s) { return r + "/" + "SHDC"[s]; }

        [Test]
        public void Levels1To300HaveNoDuplicateCards()
        {
            for (int n = 1; n <= 300; n++) AssertUnique(LevelGenerator.Generate(n), "Level " + n);
        }

        [Test]
        public void ThousandRandomSeedsHaveNoDuplicateCards()
        {
            for (int i = 0; i < 1000; i++)
            {
                int n = 1 + i % 300;
                var level = LevelGenerator.Generate(n, LevelParams.ForLevel(n), Prng.SeedFor(n, 7000 + i));
                AssertUnique(level, "Seed " + i);
                Assert.IsTrue(SolutionVerifier.Verify(level), "Seed " + i + " not solvable");
            }
        }

        [Test]
        public void FairStockNeverCreatesADuplicate()
        {
            // A careless player: draws whenever possible before taking anything, then takes the first takeable card.
            // Every card that ever appears (board, table, each draw) must be unique.
            for (int n = 1; n <= 120; n++)
            {
                var level = LevelGenerator.Generate(n);
                var g = level.CreateState();
                var seen = new HashSet<int>();
                for (int y = 0; y < g.Board.Rows; y++)
                    for (int x = 0; x < g.Board.Cols; x++)
                        if (g.Board.Has(x, y)) seen.Add(g.Board.Get(x, y).Rank * 4 + g.Board.Get(x, y).Suit);
                seen.Add(g.Top.Rank * 4 + g.Top.Suit);
                bool drawFirst = n % 2 == 0;
                for (int guard = 0; guard < 300 && g.Status == GameStatus.Playing; guard++)
                {
                    bool took = false;
                    if (!(drawFirst && g.StockCount > 0))
                        for (int y = 0; y < g.Board.Rows && !took; y++)
                            for (int x = 0; x < g.Board.Cols && !took; x++)
                                if (g.CanTake(x, y)) { g.TryTake(x, y); took = true; }
                    if (took) continue;
                    if (!g.DrawFromStock()) break;
                    Assert.IsTrue(seen.Add(g.Top.Rank * 4 + g.Top.Suit),
                        "Level " + n + ": draw " + g.StockIndex + " duplicates " + Theme(g.Top.Rank, g.Top.Suit));
                }
            }
        }

        [Test]
        public void ReplacementTakesAFreeSuit()
        {
            // Board: 9 of spades and 8 of spades (both clear). 8 of hearts/diamonds and all four 10s are in the stock.
            var b = new Board(4, 4);
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            b.Set(3, 3, new Card(8, 0, Direction.Down));   // last row, points down: clear
            var stock = new List<FaceCard> { new FaceCard(2, 3), new FaceCard(8, 1), new FaceCard(8, 2), new FaceCard(10, 0), new FaceCard(10, 1), new FaceCard(10, 2), new FaceCard(10, 3) };
            var g = new GameState(b, new FaceCard(4, 3), stock, GameState.StartLives, new FairStock(false, 1));
            Assert.IsTrue(g.DrawFromStock());   // 2 cards on board -> must fit
            // Fits 9 -> 8 or 10, fits 8 -> 7 or 9. All 10s are used; of the 8s only clubs is free.
            Assert.IsTrue(g.AnyMove());
            Assert.IsFalse(g.Top.Rank == 10, "all 10s are already in the level");
            if (g.Top.Rank == 8) Assert.AreEqual(3, g.Top.Suit);
        }
    }
}
