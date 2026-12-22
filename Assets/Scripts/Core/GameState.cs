using System.Collections.Generic;

namespace CardArrows.Core
{
    public enum MoveResult
    {
        Taken,          // card flew to the foundation
        Blocked,        // arrow path blocked: a life is lost
        WrongRank,      // path clear but rank does not match: no life lost
        EmptyCell,      // nothing there
        GameOver        // game already finished
    }

    public enum GameStatus { Playing, Won, Lost }

    public enum LoseReason { None, NoLives, NoMoves }

    /// <summary>Full state of one level in progress. Pure C#, no Unity types.</summary>
    public sealed class GameState
    {
        public const int StartLives = 3;

        public Board Board { get; private set; }
        public FaceCard Top { get; private set; }
        public int Lives { get; private set; }
        public int LivesLost { get { return StartLives - Lives; } }

        /// <summary>
        /// True once something happened that leaving the level would throw away: a take, a draw, a joker or a lost life.
        /// Undo does not clear it (the booster is spent). Used for the "leave level?" confirmation (GDD 10).
        /// </summary>
        public bool HasProgress { get; private set; }
        public GameStatus Status { get; private set; }
        public LoseReason LoseReason { get; private set; }

        readonly List<FaceCard> _stock;
        int _stockIndex;
        // Cards of the level at the start (board + table card), never changed: used to keep every card unique.
        readonly List<FaceCard> _startCards;
        // The card actually shown for each stock position already drawn (differs from _stock when the fair stock helped).
        readonly FaceCard[] _drawn;
        public int StockCount { get { return _stock.Count - _stockIndex; } }
        /// <summary>How many stock cards were already drawn.</summary>
        public int StockIndex { get { return _stockIndex; } }

        /// <summary>Set by the last Blocked move: the card that blocks the path.</summary>
        public int LastBlockerX { get; private set; }
        public int LastBlockerY { get; private set; }

        // Undo history: state before each successful take, draw or joker.
        struct Snapshot
        {
            public Board Board;
            public FaceCard Top;
            public int StockIndex;
            public int TakeX, TakeY;   // -1 when the move was not a take
        }
        readonly Stack<Snapshot> _history = new Stack<Snapshot>();
        public bool CanUndo { get { return _history.Count > 0 && Status == GameStatus.Playing; } }

        /// <summary>Tutorial levels: a blocked tap is shown as a mistake but costs no life (so no star is lost).</summary>
        public bool ForgiveBlocked { get; set; }

        /// <summary>Optional fair-stock rule; null = the stock is drawn exactly as generated.</summary>
        public FairStock Fair { get; private set; }

        public GameState(Board board, FaceCard top, IEnumerable<FaceCard> stock, int lives = StartLives, FairStock fair = null)
        {
            Fair = fair;
            Board = board.Clone();
            Top = top;
            _stock = new List<FaceCard>(stock);
            _drawn = new FaceCard[_stock.Count];
            _startCards = new List<FaceCard> { top };
            for (int y = 0; y < board.Rows; y++)
                for (int x = 0; x < board.Cols; x++)
                    if (board.Has(x, y)) _startCards.Add(new FaceCard(board.Get(x, y).Rank, board.Get(x, y).Suit));
            Lives = lives;
            Status = GameStatus.Playing;
            UpdateStatus();
        }

        GameState(GameState o)
        {
            Fair = o.Fair;
            ForgiveBlocked = o.ForgiveBlocked;
            HasProgress = o.HasProgress;
            Board = o.Board.Clone();
            Top = o.Top;
            _stock = o._stock;          // never modified, safe to share
            _startCards = o._startCards;
            _drawn = (FaceCard[])o._drawn.Clone();
            _stockIndex = o._stockIndex;
            Lives = o.Lives;
            Status = o.Status;
            LoseReason = o.LoseReason;
        }

        /// <summary>
        /// True if the card (rank, suit) already belongs to the level, seen from a draw at stock position drawIndex:
        /// start board, start table card, stock cards still to come after it, and the cards really shown by earlier draws.
        /// Draws later than the current position are taken as generated (the solver uses this for planning).
        /// </summary>
        public bool IsCardUsed(int rank, int suit, int drawIndex)
        {
            foreach (var c in _startCards) if (c.Rank == rank && c.Suit == suit && !c.IsJoker) return true;
            for (int k = 0; k < _stock.Count; k++)
            {
                if (k == drawIndex) continue;
                var c = k < drawIndex && k < _stockIndex ? _drawn[k] : _stock[k];
                if (c.Rank == rank && c.Suit == suit) return true;
            }
            return false;
        }

        public int[] StockSuits()
        {
            var r = new int[_stock.Count];
            for (int i = 0; i < r.Length; i++) r[i] = _stock[i].Suit;
            return r;
        }

        /// <summary>Number of legal moves now: takeable cards, plus one if the stock can be drawn.</summary>
        public int LegalMoveCount()
        {
            if (Status != GameStatus.Playing) return 0;
            int n = _stockIndex < _stock.Count ? 1 : 0;
            for (int y = 0; y < Board.Rows; y++)
                for (int x = 0; x < Board.Cols; x++)
                    if (CanTake(x, y)) n++;
            return n;
        }

        /// <summary>Ranks of the whole stock in draw order (already drawn ones included; see StockIndex).</summary>
        public int[] StockRanks()
        {
            var r = new int[_stock.Count];
            for (int i = 0; i < r.Length; i++) r[i] = _stock[i].Rank;
            return r;
        }

        /// <summary>Copy without undo history.</summary>
        public GameState Clone() { return new GameState(this); }

        public bool IsClear(int x, int y)
        {
            return Board.Has(x, y) && Board.IsPathClear(x, y, Board.Get(x, y).Arrow);
        }

        /// <summary>True if the card at (x,y) can be taken right now: path clear and rank matches.</summary>
        public bool CanTake(int x, int y)
        {
            if (!Board.Has(x, y)) return false;
            var c = Board.Get(x, y);
            return Top.Accepts(c.Rank) && Board.IsPathClear(x, y, c.Arrow);
        }

        public bool AnyMove()
        {
            for (int y = 0; y < Board.Rows; y++)
                for (int x = 0; x < Board.Cols; x++)
                    if (CanTake(x, y)) return true;
            return false;
        }

        public MoveResult TryTake(int x, int y)
        {
            if (Status != GameStatus.Playing) return MoveResult.GameOver;
            if (!Board.Has(x, y)) return MoveResult.EmptyCell;
            var c = Board.Get(x, y);

            int bx, by;
            if (Board.FindBlocker(x, y, c.Arrow, out bx, out by))
            {
                if (!ForgiveBlocked) { Lives--; HasProgress = true; }
                LastBlockerX = bx; LastBlockerY = by;
                UpdateStatus();
                return MoveResult.Blocked;
            }
            if (!Top.Accepts(c.Rank)) return MoveResult.WrongRank;

            Push(x, y);
            HasProgress = true;
            Board.Remove(x, y);
            Top = new FaceCard(c.Rank, c.Suit);
            UpdateStatus();
            return MoveResult.Taken;
        }

        /// <summary>Flips the next stock card onto the foundation. False if stock is empty or game is over.</summary>
        public bool DrawFromStock()
        {
            if (Status != GameStatus.Playing || StockCount == 0) return false;
            Push(-1, -1);
            HasProgress = true;
            var natural = _stock[_stockIndex];
            Top = Fair != null ? Fair.Choose(this, natural) : natural;   // decided before the index moves
            _drawn[_stockIndex] = Top;
            _stockIndex++;
            UpdateStatus();
            return true;
        }

        /// <summary>Joker booster: the foundation card becomes a joker that accepts any rank.</summary>
        public bool UseJoker()
        {
            if (Status != GameStatus.Playing || Top.IsJoker) return false;
            Push(-1, -1);
            HasProgress = true;
            Top = FaceCard.Joker();
            UpdateStatus();
            return true;
        }

        /// <summary>
        /// Undo booster: reverts the last take, draw or joker. Lost lives are not given back (GDD 6.2).
        /// Returns the cell of the card put back, or (-1,-1) if the undone move was not a take.
        /// </summary>
        public bool Undo(out int x, out int y)
        {
            x = -1; y = -1;
            if (!CanUndo) return false;
            var s = _history.Pop();
            Board = s.Board.Clone();
            Top = s.Top;
            _stockIndex = s.StockIndex;
            x = s.TakeX; y = s.TakeY;
            UpdateStatus();
            return true;
        }

        /// <summary>Copy of the position one Undo would return to, or null if there is nothing to undo.</summary>
        public GameState PeekUndo()
        {
            if (!CanUndo) return null;
            var g = Clone();
            g._history.Push(_history.Peek());   // snapshots are never modified, safe to share
            int x, y;
            g.Undo(out x, out y);
            return g;
        }

        void Push(int takeX, int takeY)
        {
            _history.Push(new Snapshot { Board = Board.Clone(), Top = Top, StockIndex = _stockIndex, TakeX = takeX, TakeY = takeY });
        }

        void UpdateStatus()
        {
            if (Board.Count == 0) { Status = GameStatus.Won; LoseReason = LoseReason.None; }
            else if (Lives <= 0) { Status = GameStatus.Lost; LoseReason = LoseReason.NoLives; }
            else if (StockCount == 0 && !AnyMove()) { Status = GameStatus.Lost; LoseReason = LoseReason.NoMoves; }
            else { Status = GameStatus.Playing; LoseReason = LoseReason.None; }
        }

        /// <summary>3 stars with no lost life, 2 with one, 1 otherwise. 0 if not won.</summary>
        public int Stars
        {
            get
            {
                if (Status != GameStatus.Won) return 0;
                return LivesLost == 0 ? 3 : LivesLost == 1 ? 2 : 1;
            }
        }
    }
}
