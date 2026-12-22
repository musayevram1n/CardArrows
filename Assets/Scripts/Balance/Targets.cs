using CardArrows.Core;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>Target win rates in percent (GDD 4.2). A win rate is the average of the naive and the smart bot.</summary>
    public struct WinTarget
    {
        public double Min, Max;
        public double Middle { get { return (Min + Max) / 2; } }
        public bool Contains(double percent) { return percent >= Min && percent <= Max; }

        public static WinTarget For(int level)
        {
            if (level <= LevelParams.LastEasyLevel) return new WinTarget { Min = 90, Max = 100 };
            switch (LevelTags.Of(level))
            {
                case LevelTag.Hard: return new WinTarget { Min = 40, Max = 55 };
                case LevelTag.Extreme: return new WinTarget { Min = 25, Max = 35 };
                default: return new WinTarget { Min = 70, Max = 85 };
            }
        }
    }
}
