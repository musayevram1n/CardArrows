using CardArrows.Core;
using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class StreakTests
    {
        const int Spade = 0, Heart = 1, Diamond = 2, Club = 3;

        static Card C(int suit) { return new Card(5, suit, Direction.Up); }
        static FaceCard T(int suit) { return new FaceCard(4, suit); }

        [Test]
        public void SameSuitCountsDoubleAndSameColourOneAndAHalf()
        {
            Assert.AreEqual(4, Streak.PointsFor(T(Heart), C(Heart)));
            Assert.AreEqual(3, Streak.PointsFor(T(Heart), C(Diamond)));
            Assert.AreEqual(3, Streak.PointsFor(T(Spade), C(Club)));
            Assert.AreEqual(2, Streak.PointsFor(T(Heart), C(Club)));
            Assert.AreEqual(2, Streak.PointsFor(FaceCard.Joker(), C(Heart)), "a joker has no suit");
        }

        [Test]
        public void DrawEmptiesTheBar()
        {
            var s = new Streak(18);
            s.Take(T(Heart), C(Heart));
            Assert.AreEqual(4, s.Points);
            s.Draw();
            Assert.AreEqual(0, s.Points);
        }

        [Test]
        public void FirstFullBarGivesCoinsSecondAJokerThenNothing()
        {
            var s = new Streak(18);   // full at 20 half-points = 5 cards of the same suit
            for (int fill = 1; fill <= 3; fill++)
                for (int i = 1; i <= 5; i++)
                {
                    var expected = i < 5 || fill > 2 ? StreakReward.None : fill == 1 ? StreakReward.Coins : StreakReward.Joker;
                    Assert.AreEqual(expected, s.Take(T(Heart), C(Heart)), "fill " + fill + ", card " + i);
                }
            Assert.AreEqual(1f, s.Fill);
        }

        [Test]
        public void UndoRestoresTheStreak()
        {
            var s = new Streak(18);
            for (int i = 0; i < 4; i++) s.Take(T(Heart), C(Heart));
            s.Draw();
            s.Undo();
            Assert.AreEqual(16, s.Points);
            Assert.AreEqual(StreakReward.Coins, s.Take(T(Heart), C(Heart)));
            s.Undo();
            Assert.AreEqual(0, s.Fills);
            Assert.AreEqual(16, s.Points);
            s.Joker();
            s.Undo();
            Assert.AreEqual(16, s.Points);
        }

        [Test]
        public void EachRewardIsPaidOnlyOncePerLevel()
        {
            var p = new Progress(new MemorySaveService());
            var b = new Boosters(p);
            Assert.IsTrue(Streak.TryPay(p, b, 12, 1));
            Assert.IsFalse(Streak.TryPay(p, b, 12, 1), "after Undo or in another attempt");
            Assert.AreEqual(Economy.StartCoins + Streak.CoinReward, p.Coins);
            Assert.IsTrue(Streak.TryPay(p, b, 12, 2));
            Assert.IsFalse(Streak.TryPay(p, b, 12, 2));
            Assert.AreEqual(1, b.Count(BoosterType.Joker));
            Assert.IsTrue(Streak.TryPay(p, b, 13, 1), "another level pays again");
        }

        [Test]
        public void StartsAtLevel11()
        {
            Assert.IsFalse(Streak.IsActiveAt(10));
            Assert.IsTrue(Streak.IsActiveAt(11));
        }
    }
}
