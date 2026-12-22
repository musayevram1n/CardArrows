using System.Collections.Generic;

namespace CardArrows.Generation
{
    /// <summary>Checks a finished level against the GDD rules. Used by the level baker and by the tests of levels.json.</summary>
    public static class LevelValidator
    {
        /// <summary>Null if the level is fine, otherwise a short description of the first problem.</summary>
        public static string FindProblem(Level level)
        {
            var p = LevelParams.ForLevel(level.Number);
            var b = level.Board;
            if (b.Cols != p.Cols || b.Rows != p.Rows) return "board is " + b.Cols + "x" + b.Rows + ", expected " + p.Cols + "x" + p.Rows;
            if (b.Count != p.Cards) return "has " + b.Count + " cards, expected " + p.Cards;

            // GDD 2.1: every rank + suit at most once.
            var seen = new HashSet<int> { level.Top.Rank * 4 + level.Top.Suit };
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (b.Has(x, y) && !seen.Add(b.Get(x, y).Rank * 4 + b.Get(x, y).Suit)) return "duplicate card at " + x + "," + y;
            foreach (var c in level.Stock)
                if (!seen.Add(c.Rank * 4 + c.Suit)) return "duplicate card in the stock";

            return SolutionVerifier.Verify(level) ? null : "planned solution does not work";
        }
    }
}
