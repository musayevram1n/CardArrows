namespace CardArrows.Core
{
    /// <summary>Difficulty badge of a level (GDD 4.2). Normal levels show no badge.</summary>
    public enum LevelTag { Normal = 0, Hard = 1, Extreme = 2 }

    /// <summary>
    /// Which level has which badge: levels 1-10 none, Extreme about every 12-13 levels from 25 on,
    /// Hard about every 5th level from 15 on, never right next to an Extreme one (saw-tooth curve).
    /// </summary>
    public static class LevelTags
    {
        public const int FirstHard = 15, FirstExtreme = 25;

        public static LevelTag Of(int level)
        {
            if (IsExtreme(level)) return LevelTag.Extreme;
            if (level < FirstHard || level % 5 != 0) return LevelTag.Normal;
            for (int d = 1; d <= 2; d++) if (IsExtreme(level - d) || IsExtreme(level + d)) return LevelTag.Normal;
            return LevelTag.Hard;
        }

        /// <summary>25, 37, 50, 62, 75, 87, 100, ...</summary>
        static bool IsExtreme(int level) { return level >= FirstExtreme && (level % 25 == 0 || level % 25 == 12); }
    }
}
