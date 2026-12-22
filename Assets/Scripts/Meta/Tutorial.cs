namespace CardArrows.Meta
{
    /// <summary>Which tutorial line and pointer to show on levels 1-3 (GDD 9). Pure rules, used by the play screen.</summary>
    public static class Tutorial
    {
        public const int LastLevel = 3;

        public static bool IsTutorial(int level) { return level >= 1 && level <= LastLevel; }

        /// <summary>
        /// Localization key of the lesson line, or null on normal levels. Level 11 explains the streak bar.
        /// Level 3 says "No moves? Draw from the stock" only while no card can be taken and the stock is not empty;
        /// otherwise it shows the general rule.
        /// </summary>
        public static string MessageKey(int level, bool anyMove, int stockCount)
        {
            if (level == Streak.FirstLevel) return "streak.intro";
            if (!IsTutorial(level)) return null;
            if (level == 3) return !anyMove && stockCount > 0 ? "tutorial.3" : "msg.hint";
            return "tutorial." + level;
        }

        /// <summary>Level 3: the hand points at the stock only when the player is stuck and can draw.</summary>
        public static bool PointAtStock(int level, bool anyMove, int stockCount)
        {
            return level == 3 && !anyMove && stockCount > 0;
        }
    }
}
