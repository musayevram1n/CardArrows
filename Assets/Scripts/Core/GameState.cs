using System.Collections.Generic;

namespace CardArrows.Core
{
    public enum MoveResult
    {
        Taken,          // card flew to the foundation
        Blocked,        // arrow path blocked: a life is lost
        WrongRank,      // path clear but rank does not match: a life is lost too
        IceBroken,      // first tap on an ice card with a clear path: the card stays, the ice is gone
        EmptyCell,      // nothing there
        GameOver        // game already finished
    }

    public enum GameStatus { Playing, Won, Lost }

    public enum LoseReason { None, NoLives, NoMoves }

    public enum MoveKind { Take, Draw, Joker }

    /// <summary>One move of the history. X and Y only for a taken card.</summary>
    public struct PlayedMove
    {
        public MoveKind Kind;
        public int X, Y;
    }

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

        // The start position never changes; all copies of a state share it.
        readonly BoardIndex _index;
        readonly FaceCard _startTop;
        readonly uint _luckSeed;
        readonly LuckProfile _profile;
        List<FaceCard> _stock;
        HiddenLuck _luck;
        DeckState _deck;
        public int StockCount { get { return _stock.Count - _deck.DrawCount; } }
        /// <summary>How many stock cards were already drawn.</summary>
        public int DrawCount { get { return _deck.DrawCount; } }

        /// <summary>Extra cards given by an offer ("+3 cards"); they do not count for stars.</summary>
        public int BonusCards { get; private set; }

        public uint LuckSeed { get { return _luckSeed; } }

        /// <summary>Puts extra cards under the stock (an accepted offer). A game lost for lack of moves goes on.</summary>
        public void AddStock(IList<FaceCard> cards)
        {
            _stock = new List<FaceCard>(_stock);   // copies of this state share the old list
            _stock.AddRange(cards);
            _luck = new HiddenLuck(_index, _startTop, _stock, _luckSeed, _profile);
            BonusCards += cards.Count;
            UpdateStatus();
        }

        /// <summary>Lives given back by an accepted "continue" offer (GDD 6.3).</summary>
        public const int ContinueLives = 3;

        /// <summary>One more life. A game lost for lack of lives goes on.</summary>
        public void AddLife() { Lives++; UpdateStatus(); }

        /// <summary>Full lives again (an accepted offer). A game lost for lack of lives goes on.</summary>
        public void RefillLives() { Lives = ContinueLives; UpdateStatus(); }

        /// <summary>Position as the solver and the balance bot see it.</summary>
        public BoardIndex Index { get { return _index; } }
        public HiddenLuck Luck { get { return _luck; } }
        public DeckState Deck { get { return _deck; } }
        /// <summary>Rank of the table card, 0 for a joker.</summary>
        public int TopRank { get { return Top.IsJoker ? 0 : Top.Rank; } }

        /// <summary>Level 3: the stock can be drawn only while no card can be taken, so no draw can spoil the level.</summary>
        public bool DrawOnlyWhenStuck { get; set; }
        public bool CanDraw { get { return Status == GameStatus.Playing && StockCount > 0 && !(DrawOnlyWhenStuck && AnyMove()); } }

        /// <summary>Set by the last Blocked move: the card that blocks the path.</summary>
        public int LastBlockerX { get; private set; }
        public int LastBlockerY { get; private set; }

        // ---------- special cards (GDD 4.3) ----------

        /// <summary>Cells whose card still lies face down: its rank is hidden until its path is clear. Bit y * Cols + x.</summary>
        public ulong Closed { get; private set; }
        /// <summary>Cells whose card is still under ice: the first tap breaks it, the second takes the card.</summary>
        public ulong Ice { get; private set; }

        /// <summary>Sets the special cards of a new game.</summary>
        public void SetSpecials(ulong closed, ulong ice)
        {
            Closed = closed & Board.Mask;
            Ice = ice & Board.Mask & ~Closed;
            OpenClearCards();
        }

        public bool IsClosed(int x, int y) { return (Closed & Bit(x, y)) != 0; }
        public bool IsIce(int x, int y) { return (Ice & Bit(x, y)) != 0; }
        ulong Bit(int x, int y) { return 1UL << (y * Board.Cols + x); }

        /// <summary>A card whose path became clear turns over. It stays open: after an Undo the player already knows it.</summary>
        void OpenClearCards()
        {
            if (Closed == 0) return;
            for (int y = 0; y < Board.Rows; y++)
                for (int x = 0; x < Board.Cols; x++)
                    if (IsClosed(x, y) && (!Board.Has(x, y) || IsClear(x, y))) Closed &= ~Bit(x, y);
        }

        // Undo history: state before each successful take, draw or joker.
        struct Snapshot
        {
            public Board Board;
            public FaceCard Top;
            public DeckState Deck;
            public PlayedMove Move;
        }
        readonly Stack<Snapshot> _history = new Stack<Snapshot>();
        public bool CanUndo { get { return _history.Count > 0 && Status == GameStatus.Playing; } }

        /// <summary>Moves that can be looked at again, also after the end of the level.</summary>
        public int HistoryCount { get { return _history.Count; } }

        /// <summary>Copy of the position before one of the last moves (1 = the last one), and that move. It can be played on.</summary>
        public GameState PositionBefore(int movesBack, out PlayedMove move)
        {
            var s = _history.ToArray()[movesBack - 1];   // the last move comes first
            var g = Clone();
            g.Board = s.Board.Clone();
            g.Top = s.Top;
            g._deck = s.Deck;
            g.UpdateStatus();
            move = s.Move;
            return g;
        }

        /// <summary>Tutorial levels: a wrong tap is shown as a mistake but costs no life.</summary>
        public bool ForgiveMistakes { get; set; }

        /// <param name="profile">Hidden luck of this deal (GDD 2.9); null = the stock is drawn exactly as dealt.</param>
        public GameState(Board board, FaceCard top, IEnumerable<FaceCard> stock, int lives = StartLives, LuckProfile profile = null, uint luckSeed = 0)
        {
            Board = board.Clone();
            Top = top;
            _index = new BoardIndex(board);
            _startTop = top;
            _profile = profile ?? LuckProfile.None;
            _luckSeed = luckSeed;
            _stock = new List<FaceCard>(stock);
            _luck = new HiddenLuck(_index, _startTop, _stock, _luckSeed, _profile);
            Lives = lives;
            Status = GameStatus.Playing;
            UpdateStatus();
        }

        GameState(GameState o)
        {
            _index = o._index;
            _startTop = o._startTop;
            _profile = o._profile;
            _luckSeed = o._luckSeed;
            _luck = o._luck;
            _deck = o._deck;
            DrawOnlyWhenStuck = o.DrawOnlyWhenStuck;
            BonusCards = o.BonusCards;
            ForgiveMistakes = o.ForgiveMistakes;
            HasProgress = o.HasProgress;
            Closed = o.Closed;
            Ice = o.Ice;
            Board = o.Board.Clone();
            Top = o.Top;
            _stock = o._stock;          // never modified (only replaced), safe to share
            Lives = o.Lives;
            Status = o.Status;
            LoseReason = o.LoseReason;
        }

        /// <summary>Number of legal moves now: takeable cards, plus one if the stock can be drawn.</summary>
        public int LegalMoveCount()
        {
            if (Status != GameStatus.Playing) return 0;
            int n = CanDraw ? 1 : 0;
            for (int y = 0; y < Board.Rows; y++)
                for (int x = 0; x < Board.Cols; x++)
                    if (CanTake(x, y)) n++;
            return n;
        }

        /// <summary>Copy without undo history.</summary>
        public GameState Clone() { return new GameState(this); }

        /// <summary>Copy with all moves, for work on another thread.</summary>
        public GameState CloneWithHistory()
        {
            var g = Clone();
            var moves = _history.ToArray();
            for (int i = moves.Length - 1; i >= 0; i--) g._history.Push(moves[i]);   // snapshots are never modified, safe to share
            return g;
        }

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
                LastBlockerX = bx; LastBlockerY = by;
                LoseLife();
                return MoveResult.Blocked;
            }
            if (IsIce(x, y)) { Ice &= ~Bit(x, y); HasProgress = true; return MoveResult.IceBroken; }
            if (!Top.Accepts(c.Rank)) { LoseLife(); return MoveResult.WrongRank; }

            Push(MoveKind.Take, x, y);
            HasProgress = true;
            Board.Remove(x, y);
            Top = new FaceCard(c.Rank, c.Suit);
            OpenClearCards();
            UpdateStatus();
            return MoveResult.Taken;
        }

        /// <summary>Every wrong tap costs one life (GDD 2.4).</summary>
        void LoseLife()
        {
            if (ForgiveMistakes) return;
            Lives--;
            HasProgress = true;
            UpdateStatus();
        }

        /// <summary>Flips the next stock card onto the foundation. False if stock is empty or game is over.</summary>
        public bool DrawFromStock()
        {
            if (!CanDraw) return false;
            Push(MoveKind.Draw, -1, -1);
            HasProgress = true;
            Top = FaceCard.FromId(_luck.Draw(ref _deck, Board.Mask, TopRank));
            UpdateStatus();
            return true;
        }

        /// <summary>Joker booster: the foundation card becomes a joker that accepts any rank.</summary>
        public bool UseJoker()
        {
            if (Status != GameStatus.Playing || Top.IsJoker) return false;
            Push(MoveKind.Joker, -1, -1);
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
            _deck = s.Deck;
            x = s.Move.X; y = s.Move.Y;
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

        void Push(MoveKind kind, int x, int y)
        {
            _history.Push(new Snapshot { Board = Board.Clone(), Top = Top, Deck = _deck, Move = new PlayedMove { Kind = kind, X = x, Y = y } });
        }

        void UpdateStatus()
        {
            if (Board.Count == 0) { Status = GameStatus.Won; LoseReason = LoseReason.None; }
            else if (Lives <= 0) { Status = GameStatus.Lost; LoseReason = LoseReason.NoLives; }
            else if (StockCount == 0 && !AnyMove()) { Status = GameStatus.Lost; LoseReason = LoseReason.NoMoves; }
            else { Status = GameStatus.Playing; LoseReason = LoseReason.None; }
        }
    }
}
