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
        public void ACardIsNeverShownWhileTheSameCardIsVisible()
        {
            // A careless player: draws whenever possible before taking anything, or takes the first card that fits.
            // Repeats are allowed only for cards that were taken, and only when nothing else fits (GDD 2.9): very rare.
            int draws = 0, repeats = 0;
            for (int n = 4; n <= 300; n++)
            {
                var g = LevelGenerator.Generate(n).CreateState();
                var seen = new HashSet<int> { g.Top.Id };
                foreach (int id in OnBoard(g)) seen.Add(id);
                bool drawFirst = n % 2 == 0;
                while (g.Status == GameStatus.Playing)
                {
                    bool took = false;
                    if (!(drawFirst && g.StockCount > 0))
                        for (int y = 0; y < g.Board.Rows && !took; y++)
                            for (int x = 0; x < g.Board.Cols && !took; x++)
                                if (g.CanTake(x, y)) { g.TryTake(x, y); took = true; }
                    if (took) continue;
                    int before = g.Top.Id;
                    g.DrawFromStock();
                    draws++;
                    Assert.AreNotEqual(before, g.Top.Id, "Level " + n + ": the table card came again");
                    CollectionAssert.DoesNotContain(OnBoard(g), g.Top.Id, "Level " + n + ": the card is still on the board");
                    if (!seen.Add(g.Top.Id)) repeats++;
                }
            }
            Assert.Less(repeats, draws * 0.01, repeats + " repeated cards in " + draws + " draws");
        }

        static List<int> OnBoard(GameState g)
        {
            var ids = new List<int>();
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                    if (g.Board.Has(x, y)) ids.Add(new FaceCard(g.Board.Get(x, y).Rank, g.Board.Get(x, y).Suit).Id);
            return ids;
        }
    }
}
