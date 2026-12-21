using CardArrows.Core;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class PrngTests
    {
        [Test]
        public void SameSeedGivesSameSequence()
        {
            var a = new Prng(123); var b = new Prng(123);
            for (int i = 0; i < 100; i++) Assert.AreEqual(a.NextUInt(), b.NextUInt());
        }

        [Test]
        public void DifferentSeedsDiffer()
        {
            Assert.AreNotEqual(new Prng(1).NextUInt(), new Prng(2).NextUInt());
        }

        [Test]
        public void NextStaysInRangeAndHitsBothEnds()
        {
            var r = new Prng(7);
            bool lo = false, hi = false;
            for (int i = 0; i < 2000; i++)
            {
                int v = r.Next(1, 13);
                Assert.That(v, Is.InRange(1, 13));
                if (v == 1) lo = true;
                if (v == 13) hi = true;
            }
            Assert.IsTrue(lo && hi);
        }

        [Test]
        public void NextDoubleIsBelowOne()
        {
            var r = new Prng(99);
            for (int i = 0; i < 1000; i++) Assert.That(r.NextDouble(), Is.GreaterThanOrEqualTo(0).And.LessThan(1));
        }
    }
}
