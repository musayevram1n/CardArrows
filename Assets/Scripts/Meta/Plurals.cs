namespace CardArrows.Meta
{
    /// <summary>Which form of a word goes with a number: "one", "few", "many" or "other" (rules of the languages of the game).</summary>
    public static class Plurals
    {
        public static string FormOf(string language, int n)
        {
            if (n < 0) n = -n;
            switch (language)
            {
                case "ru":
                    int tens = n % 100, units = n % 10;
                    if (units == 1 && tens != 11) return "one";
                    if (units >= 2 && units <= 4 && (tens < 12 || tens > 14)) return "few";
                    return "many";
                case "fr": case "pt-BR": return n <= 1 ? "one" : "other";
                case "en": case "de": case "es": case "it": return n == 1 ? "one" : "other";
                default: return "other";   // Azerbaijani, Turkish, Japanese and Korean do not change the word
            }
        }
    }
}
