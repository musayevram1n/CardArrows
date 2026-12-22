using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>Stars come from the stock cards left (GDD 2.6).</summary>
    public class StarsTests
    {
        /// <summary>One card on the board, one move wins; the stock keeps the given number of cards.</summary>
        static Level OneMoveLevel(int stock)
        {
            var b = new Board(1, 1);
            b.Set(0, 0, new Card(5, 0, Direction.Up));
            var cards = new List<FaceCard>();
            for (int i = 0; i < stock; i++) cards.Add(new FaceCard(i == stock - 1 ? 6 : 8 + i, 1));   // only the last one fits
            return new Level { Number = 20, Seed = 1, Board = b, Top = new FaceCard(4, 0), Stock = cards, TwoStars = 1, ThreeStars = 3 };
        }

        static int Win(int stock)
        {
            var level = OneMoveLevel(stock);
            var g = level.CreateRawState();
            Assert.AreEqual(0, level.Stars(g), "not won yet");
            g.TryTake(0, 0);
            return level.Stars(g);
        }

        [Test]
        public void MoreCardsLeftGiveMoreStars()
        {
            var level = OneMoveLevel(4);
            int[] expected = { 3, 3, 2, 2, 1 };   // 4, 3, 2, 1, 0 cards left
            for (int draws = 0; draws <= 4; draws++)
            {
                var g = level.CreateRawState();
                for (int i = 0; i < draws; i++) g.DrawFromStock();
                if (draws > 0) g.UseJoker();   // the drawn cards do not fit
                Assert.AreEqual(MoveResult.Taken, g.TryTake(0, 0));
                Assert.AreEqual(expected[draws], level.Stars(g), draws + " cards drawn");
            }
        }

        [Test]
        public void ALevelWithoutAStockAlwaysGivesThreeStars() { Assert.AreEqual(3, Win(0)); }
    }
}
