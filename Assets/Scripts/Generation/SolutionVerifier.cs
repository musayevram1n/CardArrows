using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Replays a level's planned solution on a fresh game state. True if every step is legal and the board ends empty.</summary>
    public static class SolutionVerifier
    {
        public static bool Verify(Level level)
        {
            var g = level.CreateState();
            foreach (var step in level.Solution)
            {
                if (g.Status != GameStatus.Playing) return false;
                if (step.IsDraw) { if (!g.DrawFromStock()) return false; }
                else if (g.TryTake(step.X, step.Y) != MoveResult.Taken) return false;
            }
            return g.Status == GameStatus.Won && g.LivesLost == 0;
        }
    }
}
