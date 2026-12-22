using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class LevelGeneratorTests
    {
        [Test]
        public void EveryLevelFrom1To300IsSolvableWithPlannedOrder()
        {
            for (int n = 1; n <= 300; n++)
            {
                var level = LevelGenerator.Generate(n);
                Assert.IsTrue(SolutionVerifier.Verify(level), "Level " + n + " planned solution failed.");
            }
        }

        [Test]
        public void ManySeedsAreSolvableOnTheBiggestBoard()
        {
            var p = LevelParams.ForLevel(300);
            for (uint seed = 1; seed <= 500; seed++)
            {
                var level = LevelGenerator.Generate(300, p, Prng.SeedFor(300, (int)seed));
                Assert.IsTrue(SolutionVerifier.Verify(level), "Seed " + seed + " failed.");
            }
        }

        [Test]
        public void ManySeedsAreSolvableOnTheSmallestBoard()
        {
            var p = LevelParams.ForLevel(1);
            for (uint seed = 1; seed <= 500; seed++)
            {
                var level = LevelGenerator.Generate(1, p, Prng.SeedFor(1, (int)seed));
                Assert.IsTrue(SolutionVerifier.Verify(level), "Seed " + seed + " failed.");
            }
        }

        [Test]
        public void SameLevelNumberGivesIdenticalLevel()
        {
            var a = LevelGenerator.Generate(42);
            var b = LevelGenerator.Generate(42);
            Assert.AreEqual(a.Top.Rank, b.Top.Rank);
            Assert.AreEqual(a.Stock.Count, b.Stock.Count);
            Assert.AreEqual(a.Solution.Count, b.Solution.Count);
            for (int y = 0; y < a.Board.Rows; y++)
                for (int x = 0; x < a.Board.Cols; x++)
                {
                    Assert.AreEqual(a.Board.Has(x, y), b.Board.Has(x, y));
                    if (!a.Board.Has(x, y)) continue;
                    Assert.AreEqual(a.Board.Get(x, y).Rank, b.Board.Get(x, y).Rank);
                    Assert.AreEqual(a.Board.Get(x, y).Arrow, b.Board.Get(x, y).Arrow);
                }
        }

        [Test]
        public void DifferentLevelsDiffer()
        {
            var a = LevelGenerator.Generate(10);
            var b = LevelGenerator.Generate(11);
            Assert.AreNotEqual(a.Seed, b.Seed);
        }

        [Test]
        public void BoardHoldsExactlyTheRequestedCardCount()
        {
            foreach (int n in new[] { 1, 7, 25, 80, 150, 250 })
            {
                var p = LevelParams.ForLevel(n);
                var level = LevelGenerator.Generate(n);
                Assert.AreEqual(p.Cards, level.Board.Count);
                Assert.AreEqual(p.Cols, level.Board.Cols);
                Assert.AreEqual(p.Rows, level.Board.Rows);
            }
        }

        [Test]
        public void TutorialLevelsTeachOneThingEach()
        {
            // Level 1 and 2: one run, the stock is never needed. Level 3: the stock is needed.
            Assert.AreEqual(0, Draws(LevelGenerator.Generate(1)));
            Assert.AreEqual(0, Draws(LevelGenerator.Generate(2)));
            Assert.Greater(Draws(LevelGenerator.Generate(3)), 0);
        }

        static int Draws(Level l)
        {
            int n = 0;
            foreach (var s in l.Solution) if (s.IsDraw) n++;
            return n;
        }

        [Test]
        public void ParamsFollowTheGddTable()
        {
            var p1 = LevelParams.ForLevel(2);
            Assert.AreEqual(4, p1.Cols); Assert.AreEqual(5, p1.Rows);
            Assert.That(p1.Cards, Is.InRange(8, 10));
            Assert.AreEqual(6, LevelParams.ForLevel(1).Cards);   // GDD 9: first level has 6 cards

            var p2 = LevelParams.ForLevel(10);
            Assert.AreEqual(5, p2.Cols); Assert.AreEqual(6, p2.Rows);
            Assert.That(p2.Cards, Is.InRange(12, 18));

            var p3 = LevelParams.ForLevel(150);
            Assert.AreEqual(6, p3.Cols); Assert.AreEqual(7, p3.Rows);
            Assert.That(p3.Cards, Is.InRange(22, 28));

            var p4 = LevelParams.ForLevel(280);
            Assert.That(p4.Cards, Is.InRange(26, 32));
        }

        [Test]
        public void BadgesFollowTheGdd()
        {
            for (int n = 1; n < LevelTags.FirstHard; n++) Assert.AreEqual(LevelTag.Normal, LevelTags.Of(n), "Level " + n);
            Assert.AreEqual(LevelTag.Hard, LevelTags.Of(15));
            Assert.AreEqual(LevelTag.Extreme, LevelTags.Of(25));
            int hard = 0, extreme = 0, last = 0;
            for (int n = 1; n <= 300; n++)
            {
                var tag = LevelTags.Of(n);
                if (tag == LevelTag.Hard) hard++;
                if (tag != LevelTag.Extreme) continue;
                extreme++;
                if (last > 0) Assert.That(n - last, Is.InRange(10, 15), "Extreme levels " + last + " and " + n);
                last = n;
            }
            Assert.That(300.0 / (hard + extreme), Is.InRange(4.5, 6.5));
            for (int n = 1; n < 300; n++)
                Assert.IsTrue(LevelTags.Of(n) == LevelTag.Normal || LevelTags.Of(n + 1) == LevelTag.Normal, "no easier level between " + n + " and " + (n + 1));
        }

        [Test]
        public void EveryDealOfALevelHasTheSameFormButOtherCards()
        {
            foreach (int n in new[] { 1, 3, 12, 25, 90, 150, 300 })
            {
                var form = LevelGenerator.FormFor(n);
                var seen = new System.Collections.Generic.HashSet<string>();
                for (int d = 0; d < Level.DealCount; d++)
                {
                    var deal = LevelGenerator.Generate(n, LevelParams.ForLevel(n), LevelGenerator.DealSeed(n, d));
                    Assert.AreEqual(form.Cells, deal.Cells, "Level " + n);
                    Assert.IsTrue(seen.Add(LevelCodec.Encode(new[] { deal }).deals[0].cards), "Level " + n + ": two equal deals");
                }
            }
        }

        [Test]
        public void NoMoveCanLoseATutorialLevel()
        {
            for (int n = 1; n <= 3; n++)
                for (int d = 0; d < 20; d++)
                    Assert.IsTrue(NeverLosesCheck.Passes(LevelGenerator.Generate(n, LevelParams.ForLevel(n), LevelGenerator.DealSeed(n, d))), "Level " + n + ", deal " + d);
            Assert.AreEqual(0, LevelGenerator.Generate(1).Stock.Count);
            Assert.AreEqual(0, LevelGenerator.Generate(2).Stock.Count);
        }

        [Test]
        public void CardsAlwaysFitOnTheBoard()
        {
            for (int n = 1; n <= 300; n++)
            {
                var p = LevelParams.ForLevel(n);
                Assert.LessOrEqual(p.Cards, p.Cols * p.Rows, "Level " + n);
                Assert.LessOrEqual(p.RunMin, p.RunMax);
            }
        }
    }
}
