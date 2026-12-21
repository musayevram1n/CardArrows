namespace CardArrows.Meta
{
    /// <summary>Coin numbers from GDD 6.1. Starting values, to be tuned after playtests.</summary>
    public static class Economy
    {
        public const int StartCoins = 200;
        public const int CityCompleteBonus = 100;
        public const int LevelsPerCity = 20;

        /// <summary>Win reward: 10 + 5 per star, doubled on hard levels.</summary>
        public static int WinCoins(int stars, bool hard)
        {
            int c = 10 + 5 * stars;
            return hard ? c * 2 : c;
        }

        public static bool IsHardLevel(int level) { return level % 5 == 0; }
    }
}
