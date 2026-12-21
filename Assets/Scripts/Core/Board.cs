namespace CardArrows.Core
{
    /// <summary>Rectangular grid of cards. Empty cells hold no card.</summary>
    public sealed class Board
    {
        public readonly int Cols;
        public readonly int Rows;
        readonly Card[] _cards;
        readonly bool[] _filled;

        public Board(int cols, int rows)
        {
            Cols = cols; Rows = rows;
            _cards = new Card[cols * rows];
            _filled = new bool[cols * rows];
        }

        public Board Clone()
        {
            var b = new Board(Cols, Rows);
            System.Array.Copy(_cards, b._cards, _cards.Length);
            System.Array.Copy(_filled, b._filled, _filled.Length);
            return b;
        }

        public bool InBounds(int x, int y) { return x >= 0 && y >= 0 && x < Cols && y < Rows; }
        public bool Has(int x, int y) { return InBounds(x, y) && _filled[y * Cols + x]; }
        public Card Get(int x, int y) { return _cards[y * Cols + x]; }
        public void Set(int x, int y, Card c) { _cards[y * Cols + x] = c; _filled[y * Cols + x] = true; }
        public void Remove(int x, int y) { _filled[y * Cols + x] = false; }

        /// <summary>Bit i is set when cell i (y * Cols + x) holds a card. Boards are at most 64 cells.</summary>
        public ulong Mask
        {
            get
            {
                ulong m = 0;
                for (int i = 0; i < _filled.Length; i++) if (_filled[i]) m |= 1UL << i;
                return m;
            }
        }

        public int Count
        {
            get { int n = 0; for (int i = 0; i < _filled.Length; i++) if (_filled[i]) n++; return n; }
        }

        /// <summary>First card met when walking from (x,y) in direction d to the edge. False if the path is clear.</summary>
        public bool FindBlocker(int x, int y, Direction d, out int bx, out int by)
        {
            int dx = d.Dx(), dy = d.Dy();
            int cx = x + dx, cy = y + dy;
            while (InBounds(cx, cy))
            {
                if (_filled[cy * Cols + cx]) { bx = cx; by = cy; return true; }
                cx += dx; cy += dy;
            }
            bx = -1; by = -1;
            return false;
        }

        public bool IsPathClear(int x, int y, Direction d)
        {
            int bx, by;
            return !FindBlocker(x, y, d, out bx, out by);
        }
    }
}
