using System.Text;

namespace CardArrows.Meta
{
    /// <summary>Writes whole numbers the way a language does: 1,268 / 1.268 / 1 268 (with a thin space that never breaks a line).</summary>
    public static class Numbers
    {
        const char ThinSpace = '\u202f';

        public static string Format(int number, string language)
        {
            string digits = System.Math.Abs((long)number).ToString();
            char separator;
            int from = 4;   // the shortest number that gets a separator
            switch (language)
            {
                case "az": case "ru": case "fr": separator = ThinSpace; break;
                case "de": case "it": case "tr": case "pt-BR": separator = '.'; break;
                case "es": separator = '.'; from = 5; break;   // Spanish writes 1268, but 12.345
                default: separator = ','; break;
            }
            var s = new StringBuilder(digits);
            if (digits.Length >= from)
                for (int i = digits.Length - 3; i > 0; i -= 3) s.Insert(i, separator);
            return (number < 0 ? "-" : "") + s;
        }
    }
}
