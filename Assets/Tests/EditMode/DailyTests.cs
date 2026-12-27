using System;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class DailyTests
    {
        Progress _progress; Boosters _boosters; Daily _daily;
        static readonly DateTime Today = new DateTime(2026, 12, 26);

        [SetUp]
        public void SetUp()
        {
            _progress = new Progress(new MemorySaveService());
            _boosters = new Boosters(_progress);
            _daily = new Daily(_progress, _boosters);
        }

        [Test]
        public void OpensAfterLevelSeven()
        {
            for (int l = 1; l <= 6; l++) _progress.RecordWin(l, 1);
            Assert.IsFalse(_daily.IsUnlocked);
            _progress.RecordWin(7, 1);
            Assert.IsTrue(_daily.IsUnlocked);
        }

        [Test]
        public void PaysFiftyCoinsOncePerDay()
        {
            int before = _progress.Coins;
            Assert.AreEqual(50, _daily.RecordSolved(Today, Today).Coins);
            Assert.AreEqual(0, _daily.RecordSolved(Today, Today).Coins, "the same day again");
            Assert.AreEqual(before + 50, _progress.Coins);
            Assert.IsTrue(_daily.IsSolved(Today));
            Assert.IsFalse(_daily.IsSolved(Today.AddDays(-1)));
            Assert.IsFalse(_daily.IsSolved(Today.AddMonths(-1)));
        }

        [Test]
        public void ThirdAndSeventhDayInARowPayMore()
        {
            int hints = _boosters.Count(BoosterType.Hint), coins = _progress.Coins;
            for (int i = 1; i <= 10; i++)
            {
                var day = Today.AddDays(i);   // crosses the end of the year
                var r = _daily.RecordSolved(day, day);
                int expected = i == 3 || i == 10 ? 75 : i == 7 ? 150 : 50;
                Assert.AreEqual(expected, r.Coins, "day " + i);
                Assert.AreEqual(i == 7, r.Helper, "day " + i);
                Assert.AreEqual(i, r.Streak);
                coins += r.Coins;
            }
            Assert.AreEqual(coins, _progress.Coins);
            Assert.AreEqual(hints + 1, _boosters.Count(BoosterType.Hint));
        }

        [Test]
        public void StreakSurvivesUntilTheDayIsOver()
        {
            _daily.RecordSolved(Today.AddDays(-2), Today.AddDays(-2));
            _daily.RecordSolved(Today.AddDays(-1), Today.AddDays(-1));
            Assert.AreEqual(2, _daily.StreakAt(Today), "today is not solved yet, but not lost either");
            Assert.AreEqual(0, _daily.StreakAt(Today.AddDays(1)));
        }

        [Test]
        public void APastDayFillsTheGapButPaysNoBonus()
        {
            _daily.RecordSolved(Today.AddDays(-3), Today.AddDays(-3));
            _daily.RecordSolved(Today.AddDays(-2), Today.AddDays(-2));
            var r = _daily.RecordSolved(Today.AddDays(-1), Today);
            Assert.AreEqual(50, r.Coins);
            Assert.AreEqual(0, r.Streak);
            Assert.AreEqual(3, _daily.StreakAt(Today));
        }

        [Test]
        public void OnlyTheLastSevenDaysCanBePlayedAndTheyNeedAnAd()
        {
            Assert.IsTrue(Daily.CanPlay(Today, Today));
            Assert.IsTrue(Daily.CanPlay(Today.AddDays(-7), Today));
            Assert.IsFalse(Daily.CanPlay(Today.AddDays(-8), Today));
            Assert.IsFalse(Daily.CanPlay(Today.AddDays(1), Today));
            Assert.IsFalse(_daily.NeedsAd(Today, Today));
            var day = Today.AddDays(-2);
            Assert.IsTrue(_daily.NeedsAd(day, Today));
            _daily.Open(day);
            Assert.IsFalse(_daily.NeedsAd(day, Today), "a second try of the same day needs no second ad");
            Assert.IsTrue(_daily.NeedsAd(Today.AddDays(-3), Today));
        }

        [TestCase(0, 3)] [TestCase(2, 3)] [TestCase(3, 7)] [TestCase(6, 7)] [TestCase(7, 10)] [TestCase(10, 14)]
        public void NextBonus(int streak, int day) { Assert.AreEqual(day, Daily.NextBonusDay(streak)); }

        [Test]
        public void TheSameDateGivesEveryoneTheSamePuzzle()
        {
            for (int i = 0; i < 40; i++)
            {
                int id = Daily.Id(Today.AddDays(i));
                Level a = DailyPuzzle.Create(id), b = DailyPuzzle.Create(id);
                Assert.AreEqual(Print(a), Print(b));
                Assert.IsTrue(SolutionVerifier.Verify(a), "day " + id);
                Assert.AreEqual(LevelTag.Normal, a.Tag);
                Assert.That(DailyPuzzle.FormNumber(id), Is.InRange(21, 60));
            }
            Assert.AreNotEqual(Print(DailyPuzzle.Create(20261226)), Print(DailyPuzzle.Create(20261227)));
        }

        static string Print(Level level)
        {
            var s = new System.Text.StringBuilder();
            var state = level.CreateState();
            for (int y = 0; y < state.Board.Rows; y++)
                for (int x = 0; x < state.Board.Cols; x++)
                    if (state.Board.Has(x, y)) { var c = state.Board.Get(x, y); s.Append(x).Append(y).Append(':').Append(c.Rank).Append(c.Suit).Append(c.Arrow).Append(' '); }
            return s.Append(state.Top.Rank).Append(state.Top.Suit).ToString();
        }
    }
}
