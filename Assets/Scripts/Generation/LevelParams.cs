using System;

namespace CardArrows.Generation
{
    /// <summary>Everything the generator needs to build one level (GDD section 4).</summary>
    public sealed class LevelParams
    {
        public int Cols;
        public int Rows;
        public int Cards;      // cards on the board
        public int RunMin;     // shortest rank series before a stock card is needed
        public int RunMax;
        public int Reserve;    // extra useless cards at the end of the stock
        public bool IsHard;    // every 5th level
        public double FlipChance = 0.25;   // chance that a run changes direction (up/down) at each card

        /// <summary>
        /// Tutorial levels (GDD 9). 1: six cards in one straight run, no stock needed (only the arrow rule).
        /// 2: one run that changes direction (rank rule). 3: short runs, so the stock must be used.
        /// </summary>
        static LevelParams Tutorial(int level)
        {
            switch (level)
            {
                case 1: return new LevelParams { Cols = 4, Rows = 5, Cards = 6, RunMin = 20, RunMax = 20, Reserve = 1, FlipChance = 0 };
                case 2: return new LevelParams { Cols = 4, Rows = 5, Cards = 8, RunMin = 20, RunMax = 20, Reserve = 2, FlipChance = 0.25 };
                default: return new LevelParams { Cols = 4, Rows = 5, Cards = 10, RunMin = 4, RunMax = 5, Reserve = 2, FlipChance = 0.25 };
            }
        }

        /// <summary>Difficulty by level number, following the GDD 4.2 table and the saw-tooth curve.</summary>
        public static LevelParams ForLevel(int level)
        {
            if (level < 1) level = 1;
            if (level <= 3) return Tutorial(level);
            bool hard = level % 5 == 0;

            int cols, rows, lo, hi, tierStart, tierEnd;
            if (level <= 3)        { cols = 4; rows = 5; lo = 8;  hi = 10; tierStart = 1;   tierEnd = 3; }
            else if (level <= 20)  { cols = 5; rows = 6; lo = 12; hi = 18; tierStart = 4;   tierEnd = 20; }
            else if (level <= 60)  { cols = 5; rows = 6; lo = 18; hi = 22; tierStart = 21;  tierEnd = 60; }
            else if (level <= 120) { cols = 5; rows = 7; lo = 20; hi = 24; tierStart = 61;  tierEnd = 120; }
            else if (level <= 200) { cols = 6; rows = 7; lo = 22; hi = 28; tierStart = 121; tierEnd = 200; }
            else                   { cols = 6; rows = 7; lo = 26; hi = 32; tierStart = 201; tierEnd = 300; }

            int capped = Math.Min(level, tierEnd);
            double t = tierEnd == tierStart ? 0 : (double)(capped - tierStart) / (tierEnd - tierStart);
            if (hard) t += 0.2;
            else if (level % 5 == 1 && level > 1) t -= 0.2;   // easy breather after a hard level
            t = Math.Max(0, Math.Min(1, t));

            double d = Math.Min(1.0, (level - 1) / 299.0);
            if (hard) d = Math.Min(1.0, d + 0.15);
            else if (level % 5 == 1 && level > 1) d = Math.Max(0.0, d - 0.15);

            return new LevelParams
            {
                Cols = cols,
                Rows = rows,
                Cards = lo + (int)Math.Round((hi - lo) * t),
                RunMin = (int)Math.Round(6 - 3 * d),
                RunMax = (int)Math.Round(8 - 3 * d),
                Reserve = (int)Math.Round(4 - 4 * d),
                IsHard = hard
            };
        }
    }
}
