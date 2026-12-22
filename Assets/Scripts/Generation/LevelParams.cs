using System;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Everything the generator needs for the form of a level and its deals (GDD section 4).</summary>
    public sealed class LevelParams
    {
        public const int LastTutorialLevel = 3;
        /// <summary>Levels up to this one are easy for everybody and highlight the cards that can be taken (GDD 2.7).</summary>
        public const int LastEasyLevel = 10;

        public int Cols;
        public int Rows;
        public int Cards;      // cards on the board
        public int RunMin;     // shortest rank series before a stock card is needed
        public int RunMax;
        public int Reserve;    // stock cards the planned solution does not need
        public LevelTag Tag;
        public double FlipChance = 0.25;   // chance that a run changes direction (up/down) at each card

        public LevelParams Clone() { return (LevelParams)MemberwiseClone(); }

        /// <summary>
        /// Tutorial levels (GDD 9). 1: six cards in one straight run (only the arrow rule). 2: one run that changes
        /// direction (rank rule). Both have no stock. 3: short runs, so the stock must be used.
        /// </summary>
        static LevelParams Tutorial(int level)
        {
            switch (level)
            {
                case 1: return new LevelParams { Cols = 4, Rows = 5, Cards = 6, RunMin = 20, RunMax = 20, Reserve = 0, FlipChance = 0 };
                case 2: return new LevelParams { Cols = 4, Rows = 5, Cards = 8, RunMin = 20, RunMax = 20, Reserve = 0, FlipChance = 0.25 };
                default: return new LevelParams { Cols = 4, Rows = 5, Cards = 10, RunMin = 4, RunMax = 5, Reserve = 4, FlipChance = 0.25 };
            }
        }

        /// <summary>
        /// Board size and card count follow the GDD 4.2 table. Run length and reserve are only the starting point:
        /// the balance tool (CardArrows.Balance) tunes them until the bots reach the target win rate.
        /// </summary>
        public static LevelParams ForLevel(int level)
        {
            if (level < 1) level = 1;
            if (level <= LastTutorialLevel) return Tutorial(level);
            var tag = LevelTags.Of(level);

            int cols, rows, lo, hi, tierStart, tierEnd;
            if (level <= 20)       { cols = 5; rows = 6; lo = 12; hi = 18; tierStart = 4;   tierEnd = 20; }
            else if (level <= 60)  { cols = 5; rows = 6; lo = 18; hi = 22; tierStart = 21;  tierEnd = 60; }
            else if (level <= 120) { cols = 5; rows = 7; lo = 20; hi = 24; tierStart = 61;  tierEnd = 120; }
            else if (level <= 200) { cols = 6; rows = 7; lo = 22; hi = 28; tierStart = 121; tierEnd = 200; }
            else                   { cols = 6; rows = 7; lo = 26; hi = 32; tierStart = 201; tierEnd = 300; }

            double t = (double)(Math.Min(level, tierEnd) - tierStart) / (tierEnd - tierStart);
            if (tag != LevelTag.Normal) t += 0.2;
            else if (LevelTags.Of(level - 1) != LevelTag.Normal) t -= 0.2;   // easy breather after a hard level
            t = Math.Max(0, Math.Min(1, t));

            bool easy = level <= LastEasyLevel;
            return new LevelParams
            {
                Cols = cols,
                Rows = rows,
                Cards = lo + (int)Math.Round((hi - lo) * t),
                RunMin = easy ? 5 : 4,
                RunMax = easy ? 7 : 6,
                Reserve = easy ? 4 : tag == LevelTag.Normal ? 3 : tag == LevelTag.Hard ? 2 : 1,
                Tag = tag
            };
        }
    }
}
