using System.Collections.Generic;
using CardArrows.Core;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class BoosterRulesTests
    {
        static GameState Make(Board b, int topRank, params int[] stock)
        {
            var s = new List<FaceCard>();
            foreach (int r in stock) s.Add(new FaceCard(r, 0));
            return new GameState(b, new FaceCard(topRank, 0), s);
        }

        [Test]
        public void UndoPutsTheCardBackButKeepsLostLives()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(6, 0, Direction.Left));
            b.Set(1, 2, new Card(7, 0, Direction.Up));   // blocked by (1,1)
            b.Set(2, 2, new Card(2, 0, Direction.Down));
            var g = Make(b, 5, 9);
            Assert.AreEqual(MoveResult.Blocked, g.TryTake(1, 2));
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 1));
            int x, y;
            Assert.IsTrue(g.Undo(out x, out y));
            Assert.AreEqual(1, x); Assert.AreEqual(1, y);
            Assert.IsTrue(g.Board.Has(1, 1));
            Assert.AreEqual(5, g.Top.Rank);
            Assert.AreEqual(2, g.Lives);
            Assert.IsFalse(g.CanUndo);
        }

        [Test]
        public void UndoRevertsADraw()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(9, 0, Direction.Up));
            var g = Make(b, 5, 2, 3);
            g.DrawFromStock();
            int x, y;
            Assert.IsTrue(g.Undo(out x, out y));
            Assert.AreEqual(-1, x);
            Assert.AreEqual(5, g.Top.Rank);
            Assert.AreEqual(2, g.StockCount);
        }

        [Test]
        public void NothingToUndoAtStart()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(9, 0, Direction.Up));
            int x, y;
            Assert.IsFalse(Make(b, 5, 2).Undo(out x, out y));
        }

        [Test]
        public void JokerAcceptsAnyRankThenTheTakenCardIsTheNewTop()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(11, 0, Direction.Up));
            b.Set(0, 0, new Card(3, 0, Direction.Up));
            var g = Make(b, 5, 8);
            Assert.IsFalse(g.CanTake(1, 1));
            Assert.IsTrue(g.UseJoker());
            Assert.IsTrue(g.Top.IsJoker);
            Assert.IsFalse(g.UseJoker());   // already a joker
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 1));
            Assert.AreEqual(11, g.Top.Rank);
            Assert.IsFalse(g.Top.IsJoker);
        }

        [Test]
        public void JokerCanBeUndone()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(11, 0, Direction.Up));
            var g = Make(b, 5, 8);
            g.UseJoker();
            int x, y;
            g.Undo(out x, out y);
            Assert.IsFalse(g.Top.IsJoker);
            Assert.AreEqual(5, g.Top.Rank);
        }

        [Test]
        public void CloneIsIndependent()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(6, 0, Direction.Up));
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var g = Make(b, 5, 2);
            var c = g.Clone();
            c.TryTake(1, 1);
            c.DrawFromStock();
            Assert.IsTrue(g.Board.Has(1, 1));
            Assert.AreEqual(1, g.StockCount);
            Assert.AreEqual(5, g.Top.Rank);
        }
    }
}
