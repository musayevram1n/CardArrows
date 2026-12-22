using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Checks a finished deal against the GDD rules. Used by the level baker and by the tests of levels.json.</summary>
    public static class LevelValidator
    {
        /// <summary>Null if the deal is fine, otherwise a short description of the first problem.</summary>
        public static string FindProblem(Level level)
        {
            var form = LevelGenerator.FormFor(level.Number);
            var b = level.Board;
            if (b.Cols != form.Cols || b.Rows != form.Rows) return "board is " + b.Cols + "x" + b.Rows + ", expected " + form.Cols + "x" + form.Rows;
            if (b.Mask != form.Cells) return "the cells with cards differ from the level's form";
            if (level.Tag != LevelTags.Of(level.Number)) return "tag is " + level.Tag + ", expected " + LevelTags.Of(level.Number);

            // GDD 2.1: every rank + suit at most once.
            var seen = new HashSet<int> { level.Top.Id };
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (b.Has(x, y) && !seen.Add(new FaceCard(b.Get(x, y).Rank, b.Get(x, y).Suit).Id)) return "duplicate card at " + x + "," + y;
            foreach (var c in level.Stock)
                if (!seen.Add(c.Id)) return "duplicate card in the stock";

            if (level.TwoStars > level.ThreeStars || level.ThreeStars > level.Stock.Count) return "star thresholds are not possible";
            if (level.IsTutorial && !NeverLosesCheck.Passes(level)) return "a tutorial level can be lost";
            return SolutionVerifier.Verify(level) ? null : "planned solution does not work";
        }
    }
}
