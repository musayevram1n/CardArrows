using System;
using System.Collections.Generic;
using CardArrows.Core;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>All cards of the board in one grid.</summary>
    public sealed class BoardView
    {
        readonly RectTransform _root;
        readonly BoardCard[] _cards;
        readonly int _cols;
        BoardCard _blocker;

        /// <summary>Place of the first card of the grid and the distance to the next ones.</summary>
        public Rect First { get; private set; }
        readonly float _gap;

        public BoardView(RectTransform area, GameState state, Rect first, float gap, Action<int, int> onTap)
        {
            _root = Kit.Fill(area, "Board");
            First = first;
            _gap = gap;
            var b = state.Board;
            _cols = b.Cols;
            _cards = new BoardCard[b.Cols * b.Rows];
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (b.Has(x, y)) Add(state, x, y, onTap);
        }

        void Add(GameState state, int x, int y, Action<int, int> onTap)
        {
            var c = BoardCard.Create(_root, PlaceOf(x, y), x, y, () => onTap(x, y));
            c.Show(state.Board.Get(x, y), state.IsClosed(x, y), state.IsIce(x, y));
            _cards[y * _cols + x] = c;
        }

        public Rect PlaceOf(int x, int y) { return new Rect(First.x + x * (First.width + _gap), First.y + y * (First.height + _gap), First.width, First.height); }

        public BoardCard this[int x, int y] { get { return _cards[y * _cols + x]; } }

        /// <summary>Cards that lie on the board and do not fly.</summary>
        public IEnumerable<BoardCard> Cards()
        {
            foreach (var c in _cards) if (c != null && !c.Flying && c.Rect != null) yield return c;
        }

        /// <summary>After an Undo a card is back: it gets a new view.</summary>
        public void PutBack(GameState state, int x, int y, Action<int, int> onTap)
        {
            var old = this[x, y];
            if (old != null && old.Rect != null) Stage.Remove(old.Rect.gameObject);
            Add(state, x, y, onTap);
        }

        /// <param name="highlight">Cards that can be taken get a yellow light.</param>
        /// <returns>Closed cards that lie open now.</returns>
        public List<BoardCard> Refresh(GameState state, bool highlight)
        {
            var opened = new List<BoardCard>();
            foreach (var c in Cards())
            {
                bool was = c.Closed;
                c.Show(state.Board.Get(c.X, c.Y), state.IsClosed(c.X, c.Y), state.IsIce(c.X, c.Y));
                if (was && !c.Closed) opened.Add(c);
                c.ShowPlayable(highlight && state.Status == GameStatus.Playing && state.CanTake(c.X, c.Y));
            }
            return opened;
        }

        /// <summary>Marks the card that blocks a path, or none.</summary>
        public void ShowBlocker(BoardCard card)
        {
            if (_blocker != null) _blocker.ShowBlocker(false);
            _blocker = card;
            if (card != null) card.ShowBlocker(true);
        }
    }
}
