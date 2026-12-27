using CardArrows.Core;

namespace CardArrows.Generation
{
    public enum HintResult { Found, NoWinningMove }

    /// <summary>
    /// Hint booster (GDD 6.2): a move that keeps the level solvable.
    /// 1. If the level's planned solution still works from here, its next step is the hint (instant).
    /// 2. Otherwise the solver searches (fast once some cards are gone).
    /// 3. If the search is too big, any legal move is shown as a best effort.
    /// </summary>
    public static class HintFinder
    {
        public const int NodeLimit = 600000;

        public static HintResult Find(Level level, GameState state, out SolutionStep step)
        {
            if (PlannedContinuation(level, state, out step)) return HintResult.Found;

            switch (Solver.FindHint(state, out step, NodeLimit))
            {
                case SolveResult.Solvable: return HintResult.Found;
                case SolveResult.Unsolvable: return HintResult.NoWinningMove;
            }
            return AnyMove(state, out step) ? HintResult.Found : HintResult.NoWinningMove;
        }

        /// <summary>Replays the rest of the planned solution from the current state, skipping cards already taken.</summary>
        public static bool PlannedContinuation(Level level, GameState state, out SolutionStep first)
        {
            first = default(SolutionStep);
            if (state.Status != GameStatus.Playing) return false;
            var g = state.Clone();
            g.SetSpecials(0, 0);   // ice needs one more tap, but it changes no plan
            int drawsToSkip = state.DrawCount;
            bool haveFirst = false;
            foreach (var s in level.Solution)
            {
                if (s.IsDraw)
                {
                    if (drawsToSkip > 0) { drawsToSkip--; continue; }
                    if (!g.DrawFromStock()) return false;
                }
                else
                {
                    if (!g.Board.Has(s.X, s.Y)) continue;
                    if (g.TryTake(s.X, s.Y) != MoveResult.Taken) return false;
                }
                if (!haveFirst) { first = s; haveFirst = true; }
                if (g.Status == GameStatus.Won) return true;
            }
            return g.Status == GameStatus.Won && haveFirst;
        }

        static bool AnyMove(GameState g, out SolutionStep step)
        {
            for (int y = 0; y < g.Board.Rows; y++)
                for (int x = 0; x < g.Board.Cols; x++)
                    if (g.CanTake(x, y)) { step = SolutionStep.Take(x, y); return true; }
            step = SolutionStep.Draw();
            return g.StockCount > 0;
        }
    }
}
