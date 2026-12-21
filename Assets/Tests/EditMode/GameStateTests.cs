using CardArrows.Core;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class GameStateTests
    {
        static GameState Make(Board b, int topRank, params int[] stock)
        {
            var s = new System.Collections.Generic.List<FaceCard>();
            foreach (int r in stock) s.Add(new FaceCard(r, 0));
            return new GameState(b, new FaceCard(topRank, 0), s);
        }

        [Test]
        public void ClearPathAndNeighbourRankIsTaken()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(6, 0, Direction.Up));
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var g = Make(b, 5);
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 1));
            Assert.AreEqual(6, g.Top.Rank);
            Assert.IsFalse(g.Board.Has(1, 1));
            Assert.AreEqual(3, g.Lives);
        }

        [Test]
        public void BlockedPathLosesALifeAndReportsBlocker()
        {
            var b = new Board(3, 3);
            b.Set(1, 2, new Card(6, 0, Direction.Up));
            b.Set(1, 0, new Card(9, 0, Direction.Down));
            var g = Make(b, 5, 1);   // one stock card, so the game is not lost at start
            Assert.AreEqual(MoveResult.Blocked, g.TryTake(1, 2));
            Assert.AreEqual(2, g.Lives);
            Assert.AreEqual(1, g.LastBlockerX); Assert.AreEqual(0, g.LastBlockerY);
            Assert.IsTrue(g.Board.Has(1, 2));
        }

        [Test]
        public void WrongRankWithClearPathKeepsLives()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(9, 0, Direction.Up));
            var g = Make(b, 5, 3);
            Assert.AreEqual(MoveResult.WrongRank, g.TryTake(1, 1));
            Assert.AreEqual(3, g.Lives);
            Assert.AreEqual(5, g.Top.Rank);
        }

        [Test]
        public void KingAndAceAreNeighbours()
        {
            Assert.IsTrue(Card.RanksAreNeighbours(13, 1));
            Assert.IsTrue(Card.RanksAreNeighbours(1, 13));
            Assert.IsTrue(Card.RanksAreNeighbours(7, 8));
            Assert.IsFalse(Card.RanksAreNeighbours(7, 7));
            Assert.IsFalse(Card.RanksAreNeighbours(2, 13));
        }

        [Test]
        public void TakingEmptyCellIsIgnored()
        {
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(6, 0, Direction.Up));
            var g = Make(b, 5);
            Assert.AreEqual(MoveResult.EmptyCell, g.TryTake(2, 2));
        }

        [Test]
        public void TakingLastCardWins()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(6, 0, Direction.Up));
            var g = Make(b, 5);
            g.TryTake(1, 1);
            Assert.AreEqual(GameStatus.Won, g.Status);
            Assert.AreEqual(3, g.Stars);
            Assert.AreEqual(MoveResult.GameOver, g.TryTake(1, 1));
        }

        [Test]
        public void ThreeBlockedTapsLose()
        {
            var b = new Board(3, 3);
            b.Set(1, 2, new Card(6, 0, Direction.Up));
            b.Set(1, 0, new Card(9, 0, Direction.Down));
            var g = Make(b, 5, 1, 2, 3);
            g.TryTake(1, 2); g.TryTake(1, 2);
            Assert.AreEqual(GameStatus.Playing, g.Status);
            g.TryTake(1, 2);
            Assert.AreEqual(GameStatus.Lost, g.Status);
            Assert.AreEqual(LoseReason.NoLives, g.LoseReason);
            Assert.IsFalse(g.DrawFromStock());
        }

        [Test]
        public void EmptyStockAndNoMoveLoses()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(9, 0, Direction.Up));
            b.Set(0, 0, new Card(7, 0, Direction.Up));
            var g = Make(b, 5, 6);
            Assert.AreEqual(GameStatus.Playing, g.Status);   // stock still has a card
            g.DrawFromStock();                               // top = 6, card 7 can be taken
            Assert.AreEqual(GameStatus.Playing, g.Status);
            g.TryTake(0, 0);                                 // top = 7, 9 is not a neighbour, stock empty
            Assert.AreEqual(GameStatus.Lost, g.Status);
            Assert.AreEqual(LoseReason.NoMoves, g.LoseReason);
        }

        [Test]
        public void DrawingFromStockChangesTopInOrder()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(9, 0, Direction.Up));
            var g = Make(b, 5, 2, 3);
            Assert.AreEqual(2, g.StockCount);
            g.DrawFromStock();
            Assert.AreEqual(2, g.Top.Rank);
            g.DrawFromStock();
            Assert.AreEqual(3, g.Top.Rank);
            Assert.AreEqual(0, g.StockCount);
        }

        [Test]
        public void StarsFollowLostLives()
        {
            Assert.AreEqual(2, WinAfterBlocked(1).Stars);
            Assert.AreEqual(1, WinAfterBlocked(2).Stars);
        }

        static GameState WinAfterBlocked(int blockedTaps)
        {
            var b = new Board(3, 3);
            b.Set(1, 2, new Card(6, 0, Direction.Up));
            b.Set(1, 0, new Card(7, 0, Direction.Left));   // blocker, path to the left is clear
            var g = Make(b, 8);
            for (int i = 0; i < blockedTaps; i++) g.TryTake(1, 2);
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 0));   // 7 next to 8
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 2));   // 6 next to 7
            return g;
        }
    }
}
