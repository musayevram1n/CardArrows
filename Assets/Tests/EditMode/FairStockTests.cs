using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class FairStockTests
    {
        static GameState Make(Board b, int top, bool hard, params int[] stock)
        {
            var s = new List<FaceCard>();
            foreach (int r in stock) s.Add(new FaceCard(r, 0));
            return new GameState(b, new FaceCard(top, 0), s, GameState.StartLives, new FairStock(hard, 12345));
        }

        /// <summary>Board with n cards in the top row, all arrows Up (all clear), ranks from the list.</summary>
        static Board Row(params int[] ranks)
        {
            var b = new Board(6, 3);
            for (int i = 0; i < ranks.Length; i++) b.Set(i, 0, new Card(ranks[i], 0, Direction.Up));
            return b;
        }

        static bool FitsAClearCard(GameState g)
        {
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                    if (g.CanTake(x, y)) return true;
            return false;
        }

        [Test]
        public void StuckOnNormalLevelDrawFitsAClearCard()
        {
            var g = Make(Row(9, 9, 9, 9), 5, false, 2, 2, 2);   // nothing fits 5; stock is all 2s
            Assert.IsFalse(g.AnyMove());
            Assert.IsTrue(g.DrawFromStock());
            Assert.That(g.Top.Rank, Is.EqualTo(8).Or.EqualTo(10));
            Assert.IsTrue(FitsAClearCard(g));
        }

        [Test]
        public void EveryStuckDrawFitsOnNormalLevel()
        {
            var g = Make(Row(9, 4, 12, 7), 1, false, 1, 1, 1);
            for (int i = 0; i < 3; i++)
            {
                if (!g.AnyMove()) { g.DrawFromStock(); Assert.IsTrue(FitsAClearCard(g), "draw " + i); }
                // take one fitting card, then put an unrelated top back by drawing again next loop
                for (int y = 0; y < g.Board.Rows; y++)
                    for (int x = 0; x < g.Board.Cols; x++)
                        if (g.CanTake(x, y)) { g.TryTake(x, y); x = 99; y = 99; }
            }
        }

        [Test]
        public void NotStuckStockStaysAsGenerated()
        {
            var g = Make(Row(6, 9, 11, 3), 5, false, 2, 2);   // 6 fits 5, so the player is not stuck
            Assert.IsTrue(g.AnyMove());
            g.DrawFromStock();
            Assert.AreEqual(2, g.Top.Rank);
        }

        [Test]
        public void NaturalCardThatAlreadyFitsIsKept()
        {
            var g = Make(Row(9, 9, 9), 5, false, 10);   // stuck, but the real card 10 fits 9
            g.DrawFromStock();
            Assert.AreEqual(10, g.Top.Rank);
        }

        [Test]
        public void LastCardDrawAlwaysFitsEvenWhenNotStuck()
        {
            var g = Make(Row(13), 12, true, 5, 5);   // K fits Q, so not stuck; hard level
            Assert.IsTrue(g.AnyMove());
            g.DrawFromStock();
            Assert.That(g.Top.Rank, Is.EqualTo(12).Or.EqualTo(1));   // Q or A (K-A wrap)
        }

        [Test]
        public void TwoCardsLeftDrawAlwaysFits()
        {
            var g = Make(Row(4, 9), 1, true, 7, 7);
            g.DrawFromStock();
            Assert.IsTrue(FitsAClearCard(g));
        }

        [Test]
        public void HardLevelWithMoreThanThreeCardsGetsNoHelp()
        {
            var g = Make(Row(9, 9, 9, 9), 5, true, 2, 2);
            Assert.IsFalse(g.AnyMove());
            g.DrawFromStock();
            Assert.AreEqual(2, g.Top.Rank);
        }

        [Test]
        public void HardLevelWithThreeCardsStuckGetsHelp()
        {
            var g = Make(Row(9, 9, 9), 5, true, 2, 2);
            g.DrawFromStock();
            Assert.That(g.Top.Rank, Is.EqualTo(8).Or.EqualTo(10));
        }

        [Test]
        public void BlockedCardsDoNotCount()
        {
            // Card 9 at (0,2) points Up and is blocked by card 4 at (0,0). Only 4 (Left, free) is clear.
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(4, 0, Direction.Left));
            b.Set(0, 2, new Card(9, 0, Direction.Up));
            var g = Make(b, 12, false, 12, 12);
            g.DrawFromStock();
            Assert.That(g.Top.Rank, Is.EqualTo(3).Or.EqualTo(5));
        }

        [Test]
        public void UndoThenDrawGivesTheSameCard()
        {
            var g = Make(Row(9, 2, 6, 11), 4, false, 1, 1);
            Assert.IsFalse(g.AnyMove());
            g.DrawFromStock();
            int first = g.Top.Rank;
            int x, y;
            g.Undo(out x, out y);
            g.DrawFromStock();
            Assert.AreEqual(first, g.Top.Rank);
        }

        [Test]
        public void PlannedSolutionsStillWinWithFairStock()
        {
            for (int n = 1; n <= 300; n++)
                Assert.IsTrue(SolutionVerifier.Verify(LevelGenerator.Generate(n)), "Level " + n);
        }

        [Test]
        public void LevelsUseHardRuleEveryFifthLevel()
        {
            Assert.IsTrue(LevelGenerator.Generate(25).IsHard);
            Assert.IsFalse(LevelGenerator.Generate(26).IsHard);
            Assert.IsNotNull(LevelGenerator.Generate(26).CreateState().Fair);
            Assert.IsNull(LevelGenerator.Generate(26).CreateRawState().Fair);
        }

        [Test]
        public void PlayerWhoOnlyDrawsWhenStuckOftenFinishesNormalLevels()
        {
            // Greedy player: takes the first takeable card, draws only when stuck. Fair stock should let
            // many more levels be finished than without it.
            int fairWins = 0, rawWins = 0;
            for (int n = 6; n <= 120; n++)
            {
                if (n % 5 == 0) continue;
                var level = LevelGenerator.Generate(n);
                if (PlayGreedy(level.CreateState())) fairWins++;
                if (PlayGreedy(level.CreateRawState())) rawWins++;
            }
            Assert.Greater(fairWins, rawWins);
        }

        static bool PlayGreedy(GameState g)
        {
            for (int guard = 0; guard < 500 && g.Status == GameStatus.Playing; guard++)
            {
                bool took = false;
                for (int y = 0; y < g.Board.Rows && !took; y++)
                    for (int x = 0; x < g.Board.Cols && !took; x++)
                        if (g.CanTake(x, y)) { g.TryTake(x, y); took = true; }
                if (!took && !g.DrawFromStock()) break;
            }
            return g.Status == GameStatus.Won;
        }
    }
}
