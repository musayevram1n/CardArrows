using CardArrows.Core;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class BoardTests
    {
        [Test]
        public void EmptyBoardPathIsClear()
        {
            var b = new Board(5, 6);
            foreach (Direction d in new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left })
                Assert.IsTrue(b.IsPathClear(2, 2, d));
        }

        [Test]
        public void BlockerIsFoundInArrowDirectionOnly()
        {
            var b = new Board(5, 6);
            b.Set(2, 4, new Card(5, 0, Direction.Up));
            int bx, by;
            Assert.IsTrue(b.FindBlocker(2, 1, Direction.Down, out bx, out by));
            Assert.AreEqual(2, bx); Assert.AreEqual(4, by);
            Assert.IsFalse(b.IsPathClear(2, 1, Direction.Down));
            Assert.IsTrue(b.IsPathClear(2, 1, Direction.Up));
            Assert.IsTrue(b.IsPathClear(2, 1, Direction.Left));
        }

        [Test]
        public void CountAndRemoveWork()
        {
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(1, 0, Direction.Up));
            b.Set(1, 1, new Card(2, 0, Direction.Up));
            Assert.AreEqual(2, b.Count);
            b.Remove(0, 0);
            Assert.AreEqual(1, b.Count);
            Assert.IsFalse(b.Has(0, 0));
        }

        [Test]
        public void CloneIsIndependent()
        {
            var b = new Board(3, 3);
            b.Set(1, 1, new Card(2, 0, Direction.Up));
            var c = b.Clone();
            c.Remove(1, 1);
            Assert.IsTrue(b.Has(1, 1));
        }
    }
}
