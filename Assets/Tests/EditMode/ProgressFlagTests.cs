using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>GameState.HasProgress drives the "leave level?" confirmation.</summary>
    public class ProgressFlagTests
    {
        [Test]
        public void FreshLevelHasNoProgress()
        {
            Assert.IsFalse(LevelGenerator.Generate(7).CreateState().HasProgress);
        }

        [Test]
        public void TakeDrawAndJokerCountAsProgress()
        {
            var level = LevelGenerator.Generate(7);
            var g = level.CreateState();
            var first = level.Solution[0];
            if (first.IsDraw) g.DrawFromStock(); else g.TryTake(first.X, first.Y);
            Assert.IsTrue(g.HasProgress);

            var j = level.CreateState();
            j.UseJoker();
            Assert.IsTrue(j.HasProgress);
        }

        [Test]
        public void ForgivenTutorialMistakeIsNoProgressButALostLifeIs()
        {
            foreach (int n in new[] { 3, 7 })
            {
                var g = LevelGenerator.Generate(n).CreateState();
                bool found = false;
                for (int y = 0; y < g.Board.Rows && !found; y++)
                    for (int x = 0; x < g.Board.Cols && !found; x++)
                        if (g.Board.Has(x, y) && !g.IsClear(x, y)) { g.TryTake(x, y); found = true; }
                if (!found) continue;
                Assert.AreEqual(n > 3, g.HasProgress, "Level " + n);
            }
        }

        [Test]
        public void WrongRankCostsALifeSoItIsProgress()
        {
            var b = new Board(2, 2);
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(2, 1), new[] { new FaceCard(8, 1) });
            Assert.AreEqual(MoveResult.WrongRank, g.TryTake(0, 0));
            Assert.IsTrue(g.HasProgress);
        }
    }
}
