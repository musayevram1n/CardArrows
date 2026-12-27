namespace CardArrows.Meta
{
    /// <summary>What the Shop sells (GDD 7.2). The names are the product ids for the App Store.</summary>
    public static class Products
    {
        public const string NoAds = "no_ads", Starter = "starter_pack", Coins500 = "coins_500", Coins1200 = "coins_1200", Coins3000 = "coins_3000";
        public static readonly string[] CoinPacks = { Coins500, Coins1200, Coins3000 };

        /// <summary>Coins in a product; 0 for "No Ads".</summary>
        public static int CoinsIn(string product)
        {
            switch (product)
            {
                case Coins500: return 500;
                case Coins1200: return 1200;
                case Coins3000: return 3000;
                case Starter: return StarterCoins;
                default: return 0;
            }
        }

        public const int StarterCoins = 1000, StarterHints = 3, StarterJokers = 3;

        /// <summary>Can be bought again and again; the others belong to the Apple account for ever.</summary>
        public static bool IsConsumable(string product) { return product != NoAds && product != Starter; }
        public static bool HasNoAds(string product) { return product == NoAds || product == Starter; }
    }
}
