namespace CardArrows.Core
{
    /// <summary>
    /// Read-only lookup tables of a level's start board, for fast simulation. A position is a bit mask:
    /// bit i set = the card of cell i (y * Cols + x) is still there. Each arrow path is a mask too,
    /// so "path clear" is one AND operation.
    /// </summary>
    public sealed class BoardIndex
    {
        public readonly int Cols;
        public readonly int Cells;
        public readonly ulong StartMask;
        /// <summary>Ids of all cards on the start board.</summary>
        public readonly ulong AllIds;
        readonly byte[] _rank;    // 0 = no card at the start
        readonly byte[] _id;
        readonly ulong[] _ray;    // cells on the arrow path

        public BoardIndex(Board b)
        {
            Cols = b.Cols;
            Cells = b.Cols * b.Rows;
            StartMask = b.Mask;
            _rank = new byte[Cells];
            _id = new byte[Cells];
            _ray = new ulong[Cells];
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    var c = b.Get(x, y);
                    int i = y * Cols + x;
                    _rank[i] = (byte)c.Rank;
                    _id[i] = (byte)new FaceCard(c.Rank, c.Suit).Id;
                    AllIds |= 1UL << _id[i];
                    int dx = c.Arrow.Dx(), dy = c.Arrow.Dy(), cx = x + dx, cy = y + dy;
                    while (b.InBounds(cx, cy)) { _ray[i] |= 1UL << (cy * Cols + cx); cx += dx; cy += dy; }
                }
        }

        public int RankAt(int cell) { return _rank[cell]; }
        public int IdAt(int cell) { return _id[cell]; }

        public bool IsClear(ulong mask, int cell) { return (mask & (1UL << cell)) != 0 && (_ray[cell] & mask) == 0; }

        /// <summary>topRank 0 = joker, fits everything.</summary>
        public bool CanTake(ulong mask, int topRank, int cell)
        {
            return IsClear(mask, cell) && (topRank == 0 || Card.RanksAreNeighbours(_rank[cell], topRank));
        }

        public bool AnyMove(ulong mask, int topRank)
        {
            for (ulong m = mask; m != 0; m &= m - 1) if (CanTake(mask, topRank, Bits.Lowest(m))) return true;
            return false;
        }

        /// <summary>Bit r set = a card of rank r has a free arrow path.</summary>
        public int ClearRanks(ulong mask)
        {
            int ranks = 0;
            for (ulong m = mask; m != 0; m &= m - 1)
            {
                int i = Bits.Lowest(m);
                if ((_ray[i] & mask) == 0) ranks |= 1 << _rank[i];
            }
            return ranks;
        }

        public ulong IdsOnBoard(ulong mask)
        {
            ulong ids = 0;
            for (ulong m = mask; m != 0; m &= m - 1) ids |= 1UL << _id[Bits.Lowest(m)];
            return ids;
        }

        /// <summary>Longest run of cards that can be taken from this table rank without drawing, up to limit.</summary>
        public int Chain(ulong mask, int topRank, int limit)
        {
            if (limit == 0) return 0;
            int best = 0;
            for (ulong m = mask; m != 0 && best < limit; m &= m - 1)
            {
                int i = Bits.Lowest(m);
                if (!CanTake(mask, topRank, i)) continue;
                int n = 1 + Chain(mask & ~(1UL << i), _rank[i], limit - 1);
                if (n > best) best = n;
            }
            return best;
        }
    }

    /// <summary>Small bit helpers (System.Numerics.BitOperations is not available in Unity's profile).</summary>
    public static class Bits
    {
        /// <summary>One bit per card id, 52 cards.</summary>
        public const ulong AllCards = (1UL << 52) - 1;

        public static int Count(ulong v)
        {
            v -= (v >> 1) & 0x5555555555555555UL;
            v = (v & 0x3333333333333333UL) + ((v >> 2) & 0x3333333333333333UL);
            v = (v + (v >> 4)) & 0x0F0F0F0F0F0F0F0FUL;
            return (int)(unchecked(v * 0x0101010101010101UL) >> 56);
        }

        /// <summary>Index of the lowest set bit; 64 if none.</summary>
        public static int Lowest(ulong v) { return v == 0 ? 64 : Count((v & (~v + 1)) - 1); }

        /// <summary>The four suit bits of a rank in a set of card ids.</summary>
        public static int SuitsOf(ulong ids, int rank) { return (int)((ids >> ((rank - 1) * 4)) & 15UL); }
    }
}
