namespace CardArrows.Meta
{
    /// <summary>When and for how much the player may go on after losing (GDD 6.3 a).</summary>
    public static class ContinueRules
    {
        public const int MaxPerAttempt = 2;
        /// <summary>With this many cards left or fewer the offer says "So close!".</summary>
        public const int AlmostCards = 5;

        /// <param name="used">Continues already used in this attempt.</param>
        public static bool IsAllowed(int used) { return used < MaxPerAttempt; }
        public static int Price(int used) { return used == 0 ? 120 : 240; }
        /// <summary>Only the first continue can be paid with an ad.</summary>
        public static bool ByAd(int used) { return used == 0; }
    }
}
