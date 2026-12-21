namespace CardArrows.Core
{
    /// <summary>
    /// "Fair stock" (GDD 2.2): when the player is stuck, the next stock card is quietly chosen so that it fits
    /// (±1, K and A are neighbours) one of the cards whose arrow path is clear.
    /// - Normal levels: on every draw made while stuck.
    /// - Hard levels: only while stuck with 3 or fewer cards on the board.
    /// - 1 or 2 cards left: every draw fits, stuck or not, on any level.
    /// - Not stuck (and more than 2 cards): the stock card is unchanged.
    /// If the real stock card already fits a clear card it is kept, so planned solutions never change.
    /// The choice depends only on the seed, the stock position and the cards left, so Undo + draw gives the same card.
    /// </summary>
    public sealed class FairStock
    {
        public const int HardLevelCardLimit = 3;
        public const int AlwaysFitCardLimit = 2;

        readonly bool _hardLevel;
        readonly uint _seed;

        public FairStock(bool hardLevel, uint seed)
        {
            _hardLevel = hardLevel;
            _seed = seed;
        }

        /// <summary>True if the rule should act on a draw from this position (before the draw).</summary>
        public bool Applies(GameState g)
        {
            int left = g.Board.Count;
            if (left == 0) return false;
            if (left <= AlwaysFitCardLimit) return true;
            if (g.AnyMove()) return false;
            return !_hardLevel || left <= HardLevelCardLimit;
        }

        /// <summary>Returns the card that is actually drawn: the real one, or a fitting replacement.</summary>
        public FaceCard Choose(GameState g, FaceCard natural)
        {
            if (!Applies(g)) return natural;

            var b = g.Board;
            int clearCount = 0;
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (g.IsClear(x, y))
                    {
                        if (Card.RanksAreNeighbours(b.Get(x, y).Rank, natural.Rank)) return natural;
                        clearCount++;
                    }
            if (clearCount == 0) return natural;

            var rng = new Prng(Prng.SeedFor((int)(b.Mask % 1000003UL), (int)(_seed ^ (uint)g.StockIndex * 2654435761u)));
            int pick = rng.Next(0, clearCount - 1);
            int step = rng.NextDouble() < 0.5 ? 1 : -1;
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (g.IsClear(x, y) && pick-- == 0)
                        return new FaceCard(Card.WrapRank(b.Get(x, y).Rank + step), natural.Suit);
            return natural;
        }
    }
}
