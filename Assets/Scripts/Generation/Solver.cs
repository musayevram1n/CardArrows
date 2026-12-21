using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    public enum SolveResult { Solvable, Unsolvable, TooHard }

    /// <summary>
    /// Depth-first search with memory of dead positions. A position is (cards left as a bit mask,
    /// foundation rank, stock position). Lives do not matter: the solver never makes a blocked move.
    /// Each card's arrow path is precomputed as a bit mask, so "path clear" is one AND operation.
    /// Used by the Hint booster.
    /// When the state has the fair-stock rule, a draw gives the same card the game would give
    /// (the rule is a fixed function of cards left, foundation and stock position), so the search is exact.
    /// </summary>
    public sealed class Solver
    {
        public const int DefaultNodeLimit = 2000000;
        const int JokerRank = 0;

        readonly int _cols;
        readonly int[] _rank;     // per cell, 0 if no card at start
        readonly ulong[] _ray;    // per cell: cells on the arrow path
        readonly int[] _stock;    // ranks of the whole stock
        readonly int _limit;
        readonly FairStock _fair;
        readonly GameState _state;   // for the "card already used" check of fair draws
        readonly int[] _stockSuit;
        readonly Board _template;   // start board; cards not in the mask are removed to rebuild a position
        readonly HashSet<Key> _dead = new HashSet<Key>();
        int _nodes;
        bool _aborted;

        Solver(GameState g, int limit)
        {
            var b = g.Board;
            _cols = b.Cols;
            int n = b.Cols * b.Rows;
            _rank = new int[n];
            _ray = new ulong[n];
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    var c = b.Get(x, y);
                    int i = y * b.Cols + x;
                    _rank[i] = c.Rank;
                    int dx = c.Arrow.Dx(), dy = c.Arrow.Dy(), cx = x + dx, cy = y + dy;
                    while (b.InBounds(cx, cy)) { _ray[i] |= 1UL << (cy * b.Cols + cx); cx += dx; cy += dy; }
                }
            _stock = g.StockRanks();
            _limit = limit;
            _fair = g.Fair;
            _state = g;
            _stockSuit = g.StockSuits();
            _template = b;
        }

        /// <summary>Finds a first move that keeps the level solvable. step is only valid when Solvable.</summary>
        public static SolveResult FindHint(GameState state, out SolutionStep step, int nodeLimit = DefaultNodeLimit)
        {
            step = default(SolutionStep);
            if (state.Status != GameStatus.Playing) return SolveResult.Unsolvable;
            var s = new Solver(state, nodeLimit);
            ulong mask = state.Board.Mask;
            int top = state.Top.IsJoker ? JokerRank : state.Top.Rank;
            int si = state.StockIndex;

            for (int i = 0; i < s._rank.Length; i++)
            {
                if (!s.CanTake(mask, top, i)) continue;
                bool ok = s.Solve(mask & ~(1UL << i), s._rank[i], si);
                if (s._aborted) return SolveResult.TooHard;
                if (ok) { step = SolutionStep.Take(i % s._cols, i / s._cols); return SolveResult.Solvable; }
            }
            if (si < s._stock.Length)
            {
                bool ok = s.Solve(mask, s.DrawRank(mask, top, si), si + 1);
                if (s._aborted) return SolveResult.TooHard;
                if (ok) { step = SolutionStep.Draw(); return SolveResult.Solvable; }
            }
            return SolveResult.Unsolvable;
        }

        public static SolveResult IsSolvable(GameState state, int nodeLimit = DefaultNodeLimit)
        {
            if (state.Status == GameStatus.Won) return SolveResult.Solvable;
            if (state.Status == GameStatus.Lost) return SolveResult.Unsolvable;
            var s = new Solver(state, nodeLimit);
            bool ok = s.Solve(state.Board.Mask, state.Top.IsJoker ? JokerRank : state.Top.Rank, state.StockIndex);
            return s._aborted ? SolveResult.TooHard : ok ? SolveResult.Solvable : SolveResult.Unsolvable;
        }

        struct Key : System.IEquatable<Key>
        {
            public ulong Mask; public int TopAndStock;
            public bool Equals(Key o) { return Mask == o.Mask && TopAndStock == o.TopAndStock; }
            public override bool Equals(object o) { return o is Key && Equals((Key)o); }
            public override int GetHashCode() { unchecked { return ((int)Mask ^ (int)(Mask >> 32)) * 397 ^ TopAndStock; } }
        }

        /// <summary>Rank of the card drawn at stock position si, with the fair-stock rule applied if the level has it.</summary>
        int DrawRank(ulong mask, int top, int si)
        {
            if (_fair == null) return _stock[si];
            var board = _template.Clone();
            for (int i = 0; i < _rank.Length; i++)
                if ((mask & (1UL << i)) == 0 && board.Has(i % _cols, i / _cols)) board.Remove(i % _cols, i / _cols);
            var topCard = top == JokerRank ? FaceCard.Joker() : new FaceCard(top, 0);
            return _fair.Choose(board, topCard, si, new FaceCard(_stock[si], _stockSuit[si]), (r, su) => _state.IsCardUsed(r, su, si)).Rank;
        }

        bool CanTake(ulong mask, int top, int i)
        {
            if ((mask & (1UL << i)) == 0 || (_ray[i] & mask) != 0) return false;
            return top == JokerRank || Card.RanksAreNeighbours(_rank[i], top);
        }

        bool Solve(ulong mask, int top, int si)
        {
            if (mask == 0) return true;
            if (++_nodes > _limit) { _aborted = true; return false; }
            var key = new Key { Mask = mask, TopAndStock = top * 1024 + si };
            if (_dead.Contains(key)) return false;

            for (int i = 0; i < _rank.Length; i++)
            {
                if (!CanTake(mask, top, i)) continue;
                if (Solve(mask & ~(1UL << i), _rank[i], si)) return true;
                if (_aborted) return false;
            }
            if (si < _stock.Length)
            {
                if (Solve(mask, DrawRank(mask, top, si), si + 1)) return true;
                if (_aborted) return false;
            }
            _dead.Add(key);
            return false;
        }
    }
}
