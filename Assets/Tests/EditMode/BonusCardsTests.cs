using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;

namespace CardArrows.Tests
{
    /// <summary>Cards given by offers (GDD 6.3): winnable, never visible twice, no help for stars.</summary>
    public class BonusCardsTests
    {
        /// <summary>Plays without thinking until the game ends.</summary>
        static GameState PlayCarelessly(Level level)
        {
            var g = level.CreateState();
            while (g.Status == GameStatus.Playing)
            {
                bool took = false;
                for (int y = 0; y < g.Board.Rows && !took; y++)
                    for (int x = 0; x < g.Board.Cols && !took; x++)
                        if (g.CanTake(x, y)) { g.TryTake(x, y); took = true; }
                if (!took) g.DrawFromStock();
            }
            return g;
        }

        [Test]
        public void ContinueCardsAlwaysMakeTheLevelWinnable()
        {
            int offers = 0, losses = 0;
            for (int n = 12; n <= 300; n += 6)
            {
                var g = PlayCarelessly(LevelGenerator.Generate(n));
                if (g.Status != GameStatus.Lost) continue;
                losses++;
                var cards = BonusCards.Find(g, BonusCards.Continue);
                if (cards == null) continue;
                offers++;
                Assert.AreEqual(3, cards.Count);
                CollectionAssert.AreEqual(cards, BonusCards.Find(g, BonusCards.Continue), "the same offer every time");
                g.AddStock(cards);
                Assert.AreEqual(GameStatus.Playing, g.Status);
                Assert.AreEqual(3, g.StockCount);
                Assert.AreEqual(3, g.BonusCards);
                Assert.AreEqual(SolveResult.Solvable, Solver.IsSolvable(g), "Level " + n);

                var visible = new HashSet<int>();
                for (int y = 0; y < g.Board.Rows; y++)
                    for (int x = 0; x < g.Board.Cols; x++)
                        if (g.Board.Has(x, y)) visible.Add(new FaceCard(g.Board.Get(x, y).Rank, g.Board.Get(x, y).Suit).Id);
                visible.Add(g.Top.Id);
                foreach (var c in cards) Assert.IsTrue(visible.Add(c.Id), "Level " + n + ": bonus card is already visible");
            }
            Assert.Greater(losses, 5);
            Assert.Greater(offers, 0);
        }

        [Test]
        public void HeadStartWorksOnFreshLevels()
        {
            int found = 0, all = 0;
            for (int n = 4; n <= 300; n += 12)
            {
                all++;
                var g = LevelGenerator.Generate(n).CreateState();
                int stock = g.StockCount;
                var cards = BonusCards.Find(g, BonusCards.HeadStart);
                if (cards == null) continue;
                found++;
                g.AddStock(cards);
                Assert.AreEqual(stock + 2, g.StockCount);
            }
            Assert.GreaterOrEqual(found, all * 0.9, found + " of " + all);
        }

        [Test]
        public void BonusCardsDoNotCountForStars()
        {
            var b = new Board(1, 1);
            b.Set(0, 0, new Card(5, 0, Direction.Up));
            var level = new Level { Number = 20, Seed = 1, Board = b, Top = new FaceCard(4, 0), Stock = new List<FaceCard> { new FaceCard(9, 0) },
                TwoStars = 2, ThreeStars = 3 };
            var g = level.CreateRawState();
            g.AddStock(new List<FaceCard> { new FaceCard(9, 1), new FaceCard(9, 2), new FaceCard(9, 3) });
            g.TryTake(0, 0);
            Assert.AreEqual(4, g.StockCount);
            Assert.AreEqual(1, level.Stars(g));
        }

        [Test]
        public void ALifeIsOfferedOnlyWhenItHelps()
        {
            var b = new Board(1, 2);
            b.Set(0, 0, new Card(5, 0, Direction.Up));
            b.Set(0, 1, new Card(6, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(4, 0), new List<FaceCard>());
            for (int i = 0; i < 3; i++) g.TryTake(0, 1);
            Assert.AreEqual(LoseReason.NoLives, g.LoseReason);
            Assert.IsTrue(BonusCards.LifeHelps(g));
            Assert.AreEqual(GameStatus.Lost, g.Status, "looking changes nothing");
            g.AddLife();
            Assert.AreEqual(GameStatus.Playing, g.Status);
            g.TryTake(0, 0); g.TryTake(0, 1);
            Assert.AreEqual(GameStatus.Won, g.Status);
        }

        [Test]
        public void ContinueGivesBackAllThreeLives()
        {
            var b = new Board(1, 2);
            b.Set(0, 0, new Card(5, 0, Direction.Up));
            b.Set(0, 1, new Card(6, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(4, 0), new List<FaceCard>());
            for (int i = 0; i < GameState.StartLives; i++) g.TryTake(0, 1);   // every blocked tap costs one life
            Assert.AreEqual(0, g.Lives);
            Assert.AreEqual(LoseReason.NoLives, g.LoseReason);
            g.RefillLives();
            Assert.AreEqual(3, g.Lives);
            Assert.AreEqual(GameStatus.Playing, g.Status);
        }
    }
}
