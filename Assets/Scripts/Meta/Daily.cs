using System;

namespace CardArrows.Meta
{
    /// <summary>What solving a daily puzzle paid.</summary>
    public struct DailyReward
    {
        public int Coins;
        /// <summary>One free Hint (every 7th day in a row).</summary>
        public bool Helper;
        /// <summary>Days in a row including this one; 0 for a puzzle of a past day.</summary>
        public int Streak;
    }

    /// <summary>
    /// Daily puzzle (GDD 8): solved days, days in a row and rewards. Every solved day pays 50 coins; in every seven days in a
    /// row the 3rd pays 25 more and the 7th 100 more and a helper. Pure rules: the caller says which day it is.
    /// </summary>
    public sealed class Daily
    {
        /// <summary>The puzzle opens when this level was won.</summary>
        public const int UnlockLevel = 7;
        public const int Coins = 50, SmallBonusDay = 3, SmallBonus = 25, BigBonusDay = 7, BigBonus = 100;
        /// <summary>So many past days can be opened with an ad.</summary>
        public const int PastDays = 7;
        const string KeySolved = "daily.solved.", KeyOpened = "daily.opened";

        readonly Progress _progress;
        readonly Boosters _boosters;

        public Daily(Progress progress, Boosters boosters) { _progress = progress; _boosters = boosters; }

        public bool IsUnlocked { get { return _progress.HighestUnlocked > UnlockLevel; } }

        public bool IsSolved(DateTime day) { return (_progress.Save.GetInt(KeyOf(day), 0) & (1 << day.Day)) != 0; }

        /// <summary>Today, or one of the last seven days.</summary>
        public static bool CanPlay(DateTime day, DateTime today)
        {
            int ago = (today.Date - day.Date).Days;
            return ago >= 0 && ago <= PastDays;
        }

        /// <summary>A past day opens with an ad; today, and a day that was opened already, are free.</summary>
        public bool NeedsAd(DateTime day, DateTime today) { return day.Date != today.Date && _progress.Save.GetInt(KeyOpened, 0) != Id(day); }

        /// <summary>Remembers the past day whose ad was watched, so that it can be tried again.</summary>
        public void Open(DateTime day) { _progress.Save.SetInt(KeyOpened, Id(day)); _progress.Save.Flush(); }

        /// <summary>Solved days in a row up to today, or up to yesterday while today is not solved yet.</summary>
        public int StreakAt(DateTime today)
        {
            var day = IsSolved(today) ? today.Date : today.Date.AddDays(-1);
            int n = 0;
            while (IsSolved(day)) { n++; day = day.AddDays(-1); }
            return n;
        }

        /// <summary>The next number of days in a row that pays a bonus.</summary>
        public static int NextBonusDay(int streak)
        {
            int week = streak / BigBonusDay * BigBonusDay, day = streak - week;
            return week + (day < SmallBonusDay ? SmallBonusDay : BigBonusDay);
        }

        /// <summary>Bonus coins for reaching this many days in a row, usually 0.</summary>
        public static int BonusFor(int streak)
        {
            if (streak <= 0) return 0;
            int day = (streak - 1) % BigBonusDay + 1;
            return day == BigBonusDay ? BigBonus : day == SmallBonusDay ? SmallBonus : 0;
        }

        public static bool GivesHelper(int streak) { return streak > 0 && streak % BigBonusDay == 0; }

        /// <summary>Marks the day and pays its reward once.</summary>
        public DailyReward RecordSolved(DateTime day, DateTime today)
        {
            var r = new DailyReward();
            if (IsSolved(day)) return r;
            string key = KeyOf(day);
            _progress.Save.SetInt(key, _progress.Save.GetInt(key, 0) | 1 << day.Day);
            r.Coins = Coins;
            if (day.Date == today.Date)
            {
                r.Streak = StreakAt(today);
                r.Coins += BonusFor(r.Streak);
                r.Helper = GivesHelper(r.Streak);
            }
            _progress.AddCoins(r.Coins);
            if (r.Helper) _boosters.Add(BoosterType.Hint, 1);
            _progress.Save.Flush();
            return r;
        }

        /// <summary>The calendar can go back from this month: an earlier one (up to a year) has a solved day or a day to play.</summary>
        public bool HasMonthBefore(DateTime month, DateTime today)
        {
            var last = new DateTime(month.Year, month.Month, 1).AddDays(-1);
            if (CanPlay(last, today)) return true;
            for (int i = 0; i < 12; i++, last = new DateTime(last.Year, last.Month, 1).AddDays(-1))
                if (_progress.Save.GetInt(KeyOf(last), 0) != 0) return true;
            return false;
        }

        /// <summary>One number per day: 20261226.</summary>
        public static int Id(DateTime day) { return day.Year * 10000 + day.Month * 100 + day.Day; }

        // one save entry per month; bit d = day d
        static string KeyOf(DateTime day) { return KeySolved + (day.Year * 100 + day.Month); }
    }
}
