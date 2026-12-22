namespace CardArrows.Core
{
    /// <summary>
    /// Numbers of the hidden luck for one deal (GDD 2.9), all taken from the deal's seed, so no fixed count can be learned.
    /// Chances are in percent; the step is added for every useless draw in a row.
    /// </summary>
    public sealed class LuckProfile
    {
        /// <summary>Highest chance of the last-cards rule: near certain, never certain.</summary>
        public const int MaxLastChance = 97;
        const int MaxChance = 90;

        public readonly bool IsActive;
        public readonly int Start, Step, HelpLimit;               // layer 2
        public readonly int LastCards, LastStart, LastStep;       // layer 3
        readonly bool _certain;

        /// <summary>The stock exactly as dealt, no help at all (tests and tools).</summary>
        public static readonly LuckProfile None = new LuckProfile(false, false, 0, 0, 0, 0, 0, 0);
        /// <summary>Tutorial levels: every draw while stuck fits.</summary>
        public static readonly LuckProfile Tutorial = new LuckProfile(true, true, 100, 0, 99, 0, 0, 0);

        LuckProfile(bool active, bool certain, int start, int step, int helpLimit, int lastCards, int lastStart, int lastStep)
        {
            IsActive = active; _certain = certain;
            Start = start; Step = step; HelpLimit = helpLimit;
            LastCards = lastCards; LastStart = lastStart; LastStep = lastStep;
        }

        public static LuckProfile For(uint seed, LevelTag tag)
        {
            var rng = new Prng(Prng.SeedFor(77, (int)seed));
            switch (tag)
            {
                case LevelTag.Hard:
                    return new LuckProfile(true, false, rng.Next(0, 12), rng.Next(8, 22), rng.Next(1, 2), 2, rng.Next(50, 70), rng.Next(18, 30));
                case LevelTag.Extreme:
                    return new LuckProfile(true, false, rng.Next(0, 6), rng.Next(5, 15), 1, 1, rng.Next(35, 50), rng.Next(22, 32));
                default:
                    return new LuckProfile(true, false, rng.Next(5, 30), rng.Next(10, 35), rng.Next(1, 3), 2, rng.Next(65, 85), rng.Next(15, 30));
            }
        }

        /// <summary>Layer 2 chance after this many useless draws in a row.</summary>
        public int Chance(int dry) { return _certain ? 100 : System.Math.Min(MaxChance, Start + Step * dry); }

        /// <summary>Layer 3 chance (only LastCards or fewer cards on the board).</summary>
        public int LastChance(int dry) { return System.Math.Min(MaxLastChance, LastStart + LastStep * dry); }
    }
}
