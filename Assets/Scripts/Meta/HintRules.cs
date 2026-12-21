namespace CardArrows.Meta
{
    /// <summary>Small rules around the Hint booster (GDD 6.2).</summary>
    public static class HintRules
    {
        /// <summary>
        /// With highlight on, the only legal move is already glowing (or it is the Draw button),
        /// so the hint just confirms it and costs nothing.
        /// </summary>
        public static bool IsFree(bool highlight, int legalMoves) { return highlight && legalMoves == 1; }

        /// <summary>"No winning move" text: names Undo only when the player already has it.</summary>
        public static string NoWinningMoveKey(int level)
        {
            return Boosters.IsUnlockedAt(BoosterType.Undo, level) ? "msg.no_winning_move" : "msg.no_winning_move_restart";
        }
    }
}
