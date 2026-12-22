using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Which boosters would bring back a way to win from a position that has none (GDD 6.2).</summary>
    public struct Rescue
    {
        public bool Joker;
        public bool Undo;
    }

    public static class RescueFinder
    {
        const int NodeLimit = 100000;

        /// <summary>
        /// Checks each booster the player may use now. Only a proven rescue counts:
        /// a search that is too big does not, so the game never recommends a useless booster.
        /// </summary>
        public static Rescue Find(GameState state, bool jokerAvailable, bool undoAvailable)
        {
            var r = new Rescue();
            if (jokerAvailable && !state.Top.IsJoker)
            {
                var g = state.Clone();
                r.Joker = g.UseJoker() && Solver.IsSolvable(g, NodeLimit) == SolveResult.Solvable;
            }
            if (undoAvailable)
            {
                var g = state.PeekUndo();
                r.Undo = g != null && Solver.IsSolvable(g, NodeLimit) == SolveResult.Solvable;
            }
            return r;
        }
    }
}
