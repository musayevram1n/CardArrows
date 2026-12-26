namespace CardArrows.Meta
{
    /// <summary>Small rules around the Hint booster (GDD 6.2).</summary>
    public static class HintRules
    {
        /// <summary>Cards that can be taken glow only on the tutorial levels (GDD 2.7).</summary>
        public const int LastHighlightLevel = 3;
        public static bool Highlight(int level) { return level <= LastHighlightLevel; }

        /// <summary>
        /// With highlight on, the only legal move is already glowing (or it is the Draw button),
        /// so the hint just confirms it and costs nothing.
        /// </summary>
        public static bool IsFree(bool highlight, int legalMoves) { return highlight && legalMoves == 1; }

        /// <summary>"No winning move" text: offers only boosters that really bring back a way to win.</summary>
        public static string NoWinningMoveKey(bool jokerHelps, bool undoHelps)
        {
            if (jokerHelps && undoHelps) return "msg.no_winning_move_both";
            if (jokerHelps) return "msg.no_winning_move_joker";
            return undoHelps ? "msg.no_winning_move_undo" : "msg.no_winning_move_restart";
        }
    }
}
