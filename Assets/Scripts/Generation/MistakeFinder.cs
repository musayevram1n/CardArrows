using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>The move that made a lost level unwinnable, and what would have been right instead.</summary>
    public sealed class Mistake
    {
        /// <summary>The position just before the wrong move; it can still be won.</summary>
        public GameState Position;
        public SolutionStep Wrong, Right;
        /// <summary>How many moves before the end it happened (1 = the last move).</summary>
        public int MovesBack;
    }

    /// <summary>
    /// "Show my mistake" (GDD 6.3): walks back from the end of a level that was lost for lack of moves, to the last position the
    /// solver can still win. Pure logic without shared data, so it may run on a worker thread with its own copy of the game.
    /// </summary>
    public static class MistakeFinder
    {
        public const int NodeLimit = 300000;

        /// <param name="lost">The finished game with its history. It is not changed.</param>
        /// <returns>Null when there is nothing sure to show.</returns>
        public static Mistake Find(GameState lost)
        {
            if (lost.Status != GameStatus.Lost || lost.LoseReason != LoseReason.NoMoves) return null;
            for (int back = 1; back <= lost.HistoryCount; back++)
            {
                PlayedMove move;
                var before = lost.PositionBefore(back, out move);
                SolutionStep right;
                switch (Solver.FindHint(before, out right, NodeLimit))
                {
                    case SolveResult.Unsolvable: continue;
                    case SolveResult.TooHard: return null;   // not sure, so nothing is claimed
                }
                if (move.Kind == MoveKind.Joker) return null;   // the sentence only knows cards and draws
                return new Mistake
                {
                    Position = before, MovesBack = back, Right = right,
                    Wrong = move.Kind == MoveKind.Draw ? SolutionStep.Draw() : SolutionStep.Take(move.X, move.Y)
                };
            }
            return null;
        }
    }
}
