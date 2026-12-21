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
        public GameStatus Status { get; private set; }
        public LoseReason LoseReason { get; private set; }

        readonly Queue<FaceCard> _stock;
        public int StockCount { get { return _stock.Count; } }

        /// <summary>Set by the last Blocked move: the card that blocks the path.</summary>
        public int LastBlockerX { get; private set; }
        public int LastBlockerY { get; private set; }

        public GameState(Board board, FaceCard top, IEnumerable<FaceCard> stock, int lives = StartLives)
        {
            Board = board.Clone();
            Top = top;
            _stock = new Queue<FaceCard>(stock);
            Lives = lives;
            Status = GameStatus.Playing;
            UpdateStatus();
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
            return Board.IsPathClear(x, y, c.Arrow) && Card.RanksAreNeighbours(c.Rank, Top.Rank);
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
                Lives--;
                LastBlockerX = bx; LastBlockerY = by;
                UpdateStatus();
                return MoveResult.Blocked;
            }
            if (!Card.RanksAreNeighbours(c.Rank, Top.Rank)) return MoveResult.WrongRank;

            Board.Remove(x, y);
            Top = new FaceCard(c.Rank, c.Suit);
            UpdateStatus();
            return MoveResult.Taken;
        }

        /// <summary>Flips the next stock card onto the foundation. False if stock is empty or game is over.</summary>
        public bool DrawFromStock()
        {
            if (Status != GameStatus.Playing || _stock.Count == 0) return false;
            Top = _stock.Dequeue();
            UpdateStatus();
            return true;
        }

        void UpdateStatus()
        {
            if (Board.Count == 0) { Status = GameStatus.Won; LoseReason = LoseReason.None; }
            else if (Lives <= 0) { Status = GameStatus.Lost; LoseReason = LoseReason.NoLives; }
            else if (_stock.Count == 0 && !AnyMove()) { Status = GameStatus.Lost; LoseReason = LoseReason.NoMoves; }
            else Status = GameStatus.Playing;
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
