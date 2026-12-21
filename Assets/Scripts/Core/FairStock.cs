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
        public bool Applies(GameState g) { return Applies(g.Board, g.Top); }

        public bool Applies(Board b, FaceCard top)
        {
            int left = b.Count;
            if (left == 0) return false;
            if (left <= AlwaysFitCardLimit) return true;
            if (AnyMove(b, top)) return false;
            return !_hardLevel || left <= HardLevelCardLimit;
        }

        /// <summary>Returns the card that is actually drawn: the real one, or a fitting replacement.</summary>
        public FaceCard Choose(GameState g, FaceCard natural)
        {
            int index = g.StockIndex;
            return Choose(g.Board, g.Top, index, natural, (r, s) => g.IsCardUsed(r, s, index));
        }

        /// <summary>
        /// Same as Choose(GameState, ...) for a bare position; the solver uses this to plan with fair draws.
        /// isUsed(rank, suit) tells which cards already exist in the level: a replacement never duplicates one.
        /// Candidates are (clear card rank ±1) that still have a free suit; one is picked from a seeded PRNG.
        /// </summary>
        public FaceCard Choose(Board b, FaceCard top, int stockIndex, FaceCard natural, System.Func<int, int, bool> isUsed)
        {
            if (!Applies(b, top)) return natural;

            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (IsClear(b, x, y) && Card.RanksAreNeighbours(b.Get(x, y).Rank, natural.Rank)) return natural;

            // Candidate ranks in a fixed order (reading order of clear cards, +1 then -1), without repeats.
            var ranks = new System.Collections.Generic.List<int>();
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!IsClear(b, x, y)) continue;
                    foreach (int step in new[] { 1, -1 })
                    {
                        int r = Card.WrapRank(b.Get(x, y).Rank + step);
                        if (!ranks.Contains(r) && FreeSuitCount(r, isUsed) > 0) ranks.Add(r);
                    }
                }
            if (ranks.Count == 0) return natural;

            var rng = new Prng(Prng.SeedFor((int)(b.Mask % 1000003UL), (int)(_seed ^ (uint)stockIndex * 2654435761u)));
            int rank = ranks[rng.Next(0, ranks.Count - 1)];
            int pick = rng.Next(0, FreeSuitCount(rank, isUsed) - 1);
            for (int suit = 0; suit < 4; suit++)
                if (!isUsed(rank, suit) && pick-- == 0) return new FaceCard(rank, suit);
            return natural;
        }

        static int FreeSuitCount(int rank, System.Func<int, int, bool> isUsed)
        {
            int n = 0;
            for (int s = 0; s < 4; s++) if (!isUsed(rank, s)) n++;
            return n;
        }

        static bool IsClear(Board b, int x, int y) { return b.Has(x, y) && b.IsPathClear(x, y, b.Get(x, y).Arrow); }

        static bool AnyMove(Board b, FaceCard top)
        {
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (IsClear(b, x, y) && top.Accepts(b.Get(x, y).Rank)) return true;
            return false;
        }
    }
}
