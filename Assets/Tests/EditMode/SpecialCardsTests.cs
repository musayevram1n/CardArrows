using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>Closed cards and ice (GDD 4.3).</summary>
    public class SpecialCardsTests
    {
        [Test]
        public void ClosedCardsStartAtLevel41AndIceAtLevel101()
        {
            foreach (int n in new[] { 1, 40, 41, 60, 61, 100, 101, 150, 201, 300 })
            {
                var g = LevelGenerator.Generate(n).CreateGame();
                Assert.AreEqual(SpecialCards.ClosedCount(n), Bits.Count(g.Closed), "closed on level " + n);
                Assert.AreEqual(SpecialCards.IceCount(n), Bits.Count(g.Ice), "ice on level " + n);
                Assert.AreEqual(n >= 41, g.Closed != 0);
                Assert.AreEqual(n >= 101, g.Ice != 0);
                Assert.AreEqual(0UL, g.Closed & g.Ice, "a card is only one of both");
                for (int y = 0; y < g.Board.Rows; y++)
                    for (int x = 0; x < g.Board.Cols; x++)
                        if (g.IsClosed(x, y)) Assert.IsFalse(g.IsClear(x, y), "a closed card is blocked");
            }
        }

        [Test]
        public void ADealAlwaysHasTheSameSpecialCards()
        {
            GameState a = LevelGenerator.Generate(150).CreateGame(), b = LevelGenerator.Generate(150).CreateGame();
            Assert.AreEqual(a.Closed, b.Closed);
            Assert.AreEqual(a.Ice, b.Ice);
        }

        [Test]
        public void ThePlannedSolutionStillWinsWithOneMoreTapPerIceCard()
        {
            for (int n = 41; n <= 300; n += 13)
            {
                var level = LevelGenerator.Generate(n);
                var g = level.CreateGame();
                foreach (var s in level.Solution)
                {
                    if (s.IsDraw) { Assert.IsTrue(g.DrawFromStock()); continue; }
                    Assert.IsFalse(g.IsClosed(s.X, s.Y), "level " + n + ": a free card lies closed");
                    if (g.IsIce(s.X, s.Y)) Assert.AreEqual(MoveResult.IceBroken, g.TryTake(s.X, s.Y));
                    Assert.AreEqual(MoveResult.Taken, g.TryTake(s.X, s.Y), "level " + n);
                }
                Assert.AreEqual(GameStatus.Won, g.Status, "level " + n);
                Assert.AreEqual(GameState.StartLives, g.Lives);
            }
        }

        /// <summary>A 7 pointing right at a 6 pointing up; the table card is a 5.</summary>
        static GameState Pair()
        {
            var b = new Board(2, 1);
            b.Set(0, 0, new Card(7, 0, Direction.Right));
            b.Set(1, 0, new Card(6, 0, Direction.Up));
            return new GameState(b, new FaceCard(5, 0), new[] { new FaceCard(2, 0) });
        }

        [Test]
        public void AClosedCardOpensWhenItsPathIsClearAndStaysOpenAfterUndo()
        {
            var g = Pair();
            g.SetSpecials(1UL | 2UL, 0);
            Assert.IsTrue(g.IsClosed(0, 0));
            Assert.IsFalse(g.IsClosed(1, 0), "a free card cannot be closed");
            g.TryTake(1, 0);
            Assert.IsFalse(g.IsClosed(0, 0));
            int x, y;
            g.Undo(out x, out y);
            Assert.IsFalse(g.IsClosed(0, 0), "the player has seen it");
        }

        [Test]
        public void IceBreaksOnlyWithAClearPathAndCostsNoMove()
        {
            var g = Pair();
            g.SetSpecials(0, 1UL | 2UL);
            Assert.AreEqual(MoveResult.Blocked, g.TryTake(0, 0));
            Assert.IsTrue(g.IsIce(0, 0));
            Assert.AreEqual(2, g.Lives);
            Assert.AreEqual(MoveResult.IceBroken, g.TryTake(1, 0));
            Assert.IsFalse(g.CanUndo, "breaking ice is no move");
            Assert.AreEqual(2, g.Lives, "breaking ice costs no life");
            Assert.AreEqual(MoveResult.Taken, g.TryTake(1, 0));
        }
    }
}
