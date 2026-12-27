using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>
    /// The puzzle of a day (GDD 8): the date is the seed, so every player gets the same deal. Medium difficulty: a form from
    /// levels 21 to 60 without a badge, with a fresh deal.
    /// </summary>
    public static class DailyPuzzle
    {
        const int FirstForm = 21, Forms = 40, Salt = 7;

        /// <param name="dayId">The date as one number, like 20261226.</param>
        public static Level Create(int dayId)
        {
            int number = FormNumber(dayId);
            return LevelGenerator.Generate(number, LevelParams.ForLevel(number), Prng.SeedFor(dayId, Salt));
        }

        /// <summary>The level whose form the day uses.</summary>
        public static int FormNumber(int dayId)
        {
            var rng = new Prng(Prng.SeedFor(dayId, Salt + 1));
            int number;
            do number = rng.Next(FirstForm, FirstForm + Forms - 1); while (LevelTags.Of(number) != LevelTag.Normal);
            return number;
        }
    }
}
