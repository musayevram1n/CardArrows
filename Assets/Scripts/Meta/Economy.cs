using CardArrows.Core;

namespace CardArrows.Meta
{
    /// <summary>Coin numbers from GDD 6.1. Starting values, to be tuned after playtests.</summary>
    public static class Economy
    {
        public const int StartCoins = 200;
        public const int CityCompleteBonus = 100;
        public const int LevelsPerCity = 20;

        /// <summary>Win reward: 10 + 5 per star; Hard levels pay double, Extreme ones triple.</summary>
        public static int WinCoins(int stars, LevelTag tag)
        {
            return (10 + 5 * stars) * CoinFactor(tag);
        }

        public static int CoinFactor(LevelTag tag) { return tag == LevelTag.Extreme ? 3 : tag == LevelTag.Hard ? 2 : 1; }
    }
}
