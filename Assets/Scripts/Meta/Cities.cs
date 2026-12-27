namespace CardArrows.Meta
{
    /// <summary>
    /// Travel map cities (GDD 5.3), each with 20 levels. IndexOf(level) is the only source of truth: the picture, the table,
    /// the postcard, the name and "City 2 / 15" of every screen come from this one index.
    /// </summary>
    public static class Cities
    {
        public static readonly string[] Keys =
        {
            "newyork", "istanbul", "baku", "rome", "paris", "london", "amsterdam", "barcelona",
            "cairo", "dubai", "mumbai", "bangkok", "tokyo", "sydney", "rio"
        };

        public static int Count { get { return Keys.Length; } }
        public static int TotalLevels { get { return Keys.Length * Economy.LevelsPerCity; } }

        /// <summary>0-based city index for a level number (1-based).</summary>
        public static int IndexOf(int level)
        {
            int i = (level - 1) / Economy.LevelsPerCity;
            return i < 0 ? 0 : i >= Keys.Length ? Keys.Length - 1 : i;
        }

        public static int FirstLevel(int cityIndex) { return cityIndex * Economy.LevelsPerCity + 1; }
        public static int LastLevel(int cityIndex) { return FirstLevel(cityIndex) + Economy.LevelsPerCity - 1; }

        /// <summary>The postcard of a city is in the album once its last level was won.</summary>
        public static bool IsCompleted(int cityIndex, int highestUnlocked) { return highestUnlocked > LastLevel(cityIndex); }
    }
}
