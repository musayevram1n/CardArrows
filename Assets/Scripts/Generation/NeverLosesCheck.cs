using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>
    /// Tutorial levels 1-3 (GDD 2.4): walks through every position the player can reach and makes sure none is lost.
    /// Every order of moves then ends in a win. Only for small levels.
    /// </summary>
    public static class NeverLosesCheck
    {
        public static bool Passes(Level level)
        {
            return Walk(level.CreateState(), new HashSet<string>());
        }

        static bool Walk(GameState g, HashSet<string> seen)
        {
            if (g.Status == GameStatus.Won) return true;
            if (g.Status == GameStatus.Lost) return false;
            var d = g.Deck;
            if (!seen.Add(g.Board.Mask + "/" + g.TopRank + "/" + d.Drawn + "/" + d.Extra + "/" + d.Dry + "/" + d.Helps)) return true;
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                {
                    if (!g.CanTake(x, y)) continue;
                    var next = g.Clone();
                    next.TryTake(x, y);
                    if (!Walk(next, seen)) return false;
                }
            if (!g.CanDraw) return true;
            var drawn = g.Clone();
            drawn.DrawFromStock();
            return Walk(drawn, seen);
        }
    }
}
