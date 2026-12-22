using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>Rules of the hidden luck (GDD 2.9) on small hand-made boards and on generated deals.</summary>
    public class HiddenLuckTests
    {
        /// <summary>Cards in the top row, all arrows Up (all clear).</summary>
        static Board Row(params int[] ranks)
        {
            var b = new Board(6, 3);
            for (int i = 0; i < ranks.Length; i++) b.Set(i, 0, new Card(ranks[i], i % 4, Direction.Up));
            return b;
        }

        static GameState Make(Board b, int top, LevelTag tag, uint seed, params int[] stock)
        {
            var s = new List<FaceCard>();
            for (int i = 0; i < stock.Length; i++) s.Add(new FaceCard(stock[i], i % 4));
            return new GameState(b, new FaceCard(top, 3), s, GameState.StartLives, LuckProfile.For(seed, tag), seed);
        }

        /// <summary>Share of seeds (in percent) where draw number draws, after only useless ones, is the first useful one.</summary>
        static double FirstDrawHelps(LevelTag tag, params int[] ranks)
        {
            int useful = 0;
            const int seeds = 2000;
            for (uint seed = 1; seed <= seeds; seed++)
            {
                var g = Make(Row(ranks), 4, tag, seed, 2, 2, 2, 2);   // the real cards never fit
                g.DrawFromStock();
                if (g.AnyMove()) useful++;
            }
            return 100.0 * useful / seeds;
        }

        [Test]
        public void NotStuckStockStaysAsDealt()
        {
            for (uint seed = 1; seed <= 300; seed++)
            {
                var g = Make(Row(5, 9, 11, 13), 4, LevelTag.Normal, seed, 2, 7);   // 5 fits 4: not stuck
                g.DrawFromStock();
                Assert.AreEqual(2, g.Top.Rank);
            }
        }

        [Test]
        public void RealCardThatFitsIsKept()
        {
            for (uint seed = 1; seed <= 300; seed++)
            {
                var g = Make(Row(9, 9, 9), 4, LevelTag.Normal, seed, 10);
                g.DrawFromStock();
                Assert.AreEqual(new FaceCard(10, 0), g.Top);
            }
        }

        [Test]
        public void ChanceOfLayer2GrowsWithEveryUselessDraw()
        {
            foreach (LevelTag tag in System.Enum.GetValues(typeof(LevelTag)))
                for (uint seed = 1; seed <= 500; seed++)
                {
                    var p = LuckProfile.For(seed, tag);
                    Assert.Greater(p.Chance(1), p.Chance(0));
                    Assert.Greater(p.Chance(2), p.Chance(1));
                    Assert.That(p.HelpLimit, Is.InRange(1, 3));
                    Assert.Less(p.LastChance(9), 100, "the last cards must never be a certainty");
                }
        }

        [Test]
        public void HarderBadgesGetLessHelp()
        {
            double[] start = new double[3], limit = new double[3], last = new double[3];
            for (uint seed = 1; seed <= 2000; seed++)
                for (int t = 0; t < 3; t++)
                {
                    var p = LuckProfile.For(seed, (LevelTag)t);
                    start[t] += p.Start; limit[t] += p.HelpLimit; last[t] += p.LastStart;
                }
            Assert.Greater(start[0], start[1]); Assert.Greater(start[1], start[2]);
            Assert.Greater(limit[0], limit[1]); Assert.Greater(limit[1], limit[2]);
            Assert.Greater(last[0], last[1]); Assert.Greater(last[1], last[2]);
            Assert.AreEqual(1, LuckProfile.For(5, LevelTag.Extreme).LastCards, "Extreme: only the very last card");
            Assert.AreEqual(2, LuckProfile.For(5, LevelTag.Hard).LastCards);
        }

        [Test]
        public void LastCardsGetMuchMoreHelpButNotAlways()
        {
            double many = FirstDrawHelps(LevelTag.Normal, 9, 7, 11, 13), last = FirstDrawHelps(LevelTag.Normal, 9);
            Assert.That(many, Is.InRange(5, 35));
            Assert.That(last, Is.InRange(65, 90));
            Assert.That(FirstDrawHelps(LevelTag.Extreme, 9), Is.InRange(30, 55));
            Assert.Less(FirstDrawHelps(LevelTag.Extreme, 9, 11), 10, "Extreme: no last-cards help with 2 cards");
        }

        [Test]
        public void LastCardIsNearlyCertainAfterThreeDraws()
        {
            foreach (LevelTag tag in System.Enum.GetValues(typeof(LevelTag)))
            {
                int missed = 0;
                for (uint seed = 1; seed <= 2000; seed++)
                {
                    var g = Make(Row(9), 4, tag, seed, 2, 2, 2);
                    for (int i = 0; i < 3 && !g.AnyMove(); i++) g.DrawFromStock();
                    if (!g.AnyMove()) missed++;
                }
                Assert.Less(missed, 2000 * 0.08, tag + ": still no fitting card after 3 draws");
            }
        }

        [Test]
        public void HelpLimitIsRespected()
        {
            // 12 cards that never form a run: every useful draw is a help.
            for (uint seed = 1; seed <= 300; seed++)
            {
                var b = new Board(6, 3);
                for (int i = 0; i < 12; i++) b.Set(i % 6, i / 6, new Card(9, 0, i < 6 ? Direction.Up : Direction.Down));
                var g = Make(b, 4, LevelTag.Normal, seed, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2);
                int useful = 0;
                while (g.StockCount > 0 && g.Board.Count > 3)
                {
                    if (g.AnyMove())
                    {
                        useful++;
                        for (int y = 0, done = 0; y < 3 && done == 0; y++)
                            for (int x = 0; x < 6 && done == 0; x++) if (g.CanTake(x, y)) { g.TryTake(x, y); done = 1; }
                    }
                    else g.DrawFromStock();
                }
                Assert.LessOrEqual(useful, LuckProfile.For(seed, LevelTag.Normal).HelpLimit, "seed " + seed);
            }
        }

        [Test]
        public void BlockedCardsDoNotCount()
        {
            // 9 at (0,2) points Up and is blocked by 4 at (0,0). Only the 4 is clear, so help is a 3 or a 5.
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(4, 0, Direction.Left));
            b.Set(0, 2, new Card(9, 0, Direction.Up));
            for (uint seed = 1; seed <= 300; seed++)
            {
                var g = Make(b, 12, LevelTag.Normal, seed, 12, 12);
                g.DrawFromStock();
                Assert.That(g.Top.Rank, Is.EqualTo(3).Or.EqualTo(5).Or.EqualTo(12));
            }
        }

        [Test]
        public void HelpPrefersUnusedThenBringsForwardThenRepeatsATakenCard()
        {
            // One card left: 9 of spades. All 8s and 10s belong to the level.
            var b = new Board(6, 3);
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var stock = new List<FaceCard> { new FaceCard(2, 0) };
            for (int s = 0; s < 4; s++) { stock.Add(new FaceCard(8, s)); stock.Add(new FaceCard(10, s)); }
            bool helped = false;
            for (uint seed = 1; seed <= 50; seed++)
            {
                var g = new GameState(b, new FaceCard(4, 0), stock, GameState.StartLives, LuckProfile.For(seed, LevelTag.Normal), seed);
                g.DrawFromStock();
                if (g.Top.Rank == 2) continue;
                helped = true;
                // The card came forward from the stock: it must not come again.
                var seen = new HashSet<int> { g.Top.Id };
                Assert.IsTrue(stock.Contains(g.Top));
                while (g.StockCount > 0) { g.DrawFromStock(); Assert.IsTrue(seen.Add(g.Top.Id), "the same card came twice"); }
                Assert.AreEqual(stock.Count, seen.Count);
            }
            Assert.IsTrue(helped);
        }

        [Test]
        public void RepeatedCardIsNeverOneThatIsVisible()
        {
            // 8s and 10s are all used up: four 8s and three 10s were on the board and are taken, one 10 is still there.
            var b = new Board(6, 3);
            for (int s = 0; s < 4; s++) b.Set(s, 0, new Card(8, s, Direction.Up));
            for (int s = 0; s < 4; s++) b.Set(s, 2, new Card(10, s, Direction.Right));
            b.Set(5, 2, new Card(9, 0, Direction.Down));
            var stock = new List<FaceCard> { new FaceCard(2, 0), new FaceCard(2, 1), new FaceCard(2, 2) };
            var index = new BoardIndex(b);
            // left: the 9 (cell 17), and the 10 of spades (cell 12), blocked by the 9
            ulong mask = (1UL << 17) | (1UL << 12);
            bool repeated = false;
            for (uint seed = 1; seed <= 200; seed++)
            {
                var luck = new HiddenLuck(index, new FaceCard(5, 0), stock, seed, LuckProfile.For(seed, LevelTag.Normal));
                var deck = new DeckState();
                var card = FaceCard.FromId(luck.Draw(ref deck, mask, 5));
                Assert.AreNotEqual(new FaceCard(10, 0), card, "this card is still on the board");
                Assert.AreNotEqual(new FaceCard(9, 0), card, "this card is still on the board");
                if (card.Rank == 8 || card.Rank == 10) repeated = true;
            }
            Assert.IsTrue(repeated);
        }

        [Test]
        public void SameDealAndSameMovesGiveTheSameCardsAlsoAfterUndo()
        {
            for (int n = 4; n <= 300; n += 11)
            {
                var level = LevelGenerator.Generate(n);
                GameState a = level.CreateState(), b = level.CreateState();
                var rng = new Prng((uint)n);
                while (a.Status == GameStatus.Playing)
                {
                    bool draw = a.StockCount > 0 && (!a.AnyMove() || rng.Next(0, 4) == 0);
                    if (draw)
                    {
                        a.DrawFromStock();
                        var card = a.Top;
                        int x, y;
                        if (a.Undo(out x, out y))
                        {
                            a.DrawFromStock();
                            Assert.AreEqual(card, a.Top, "Level " + n + ": undo changed the next card");
                        }
                        b.DrawFromStock();
                    }
                    else
                    {
                        int cell = FirstTake(a);
                        a.TryTake(cell % a.Board.Cols, cell / a.Board.Cols);
                        b.TryTake(cell % a.Board.Cols, cell / a.Board.Cols);
                    }
                    Assert.AreEqual(a.Top, b.Top, "Level " + n);
                    Assert.AreEqual(a.Deck, b.Deck, "Level " + n);
                }
            }
        }

        static int FirstTake(GameState g)
        {
            for (int i = 0; ; i++) if (g.CanTake(i % g.Board.Cols, i / g.Board.Cols)) return i;
        }

        [Test]
        public void NeighbourRanksWrapAround()
        {
            Assert.AreEqual(1 << 2 | 1 << 13, Card.NeighbourRanks(1 << 1));
            Assert.AreEqual(1 << 1 | 1 << 12, Card.NeighbourRanks(1 << 13));
            Assert.AreEqual(1 << 6 | 1 << 8, Card.NeighbourRanks(1 << 7));
        }
    }
}
