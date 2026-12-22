using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    public enum SolveResult { Solvable, Unsolvable, TooHard }

    /// <summary>
    /// Depth-first search with memory of dead positions. Lives do not matter: the solver never makes a blocked move.
    /// A position holds everything the next draw depends on (cards left, table rank, and the whole DeckState of the
    /// hidden luck), and draws are made by HiddenLuck itself, so the search sees exactly the cards the game would give.
    /// </summary>
    public sealed class Solver
    {
        public const int DefaultNodeLimit = 2000000;

        readonly BoardIndex _board;
        readonly HiddenLuck _luck;
        readonly bool _drawOnlyWhenStuck;
        readonly int _limit;
        readonly HashSet<Key> _dead = new HashSet<Key>();
        int _nodes;
        bool _aborted;

        Solver(GameState g, int limit)
        {
            _board = g.Index;
            _luck = g.Luck;
            _drawOnlyWhenStuck = g.DrawOnlyWhenStuck;
            _limit = limit;
        }

        /// <summary>Finds a first move that keeps the level solvable. step is only valid when Solvable.</summary>
        public static SolveResult FindHint(GameState state, out SolutionStep step, int nodeLimit = DefaultNodeLimit)
        {
            step = default(SolutionStep);
            if (state.Status != GameStatus.Playing) return SolveResult.Unsolvable;
            var s = new Solver(state, nodeLimit);
            ulong mask = state.Board.Mask;
            int top = state.TopRank;

            for (ulong m = mask; m != 0; m &= m - 1)
            {
                int i = Bits.Lowest(m);
                if (!s._board.CanTake(mask, top, i)) continue;
                bool ok = s.Solve(mask & ~(1UL << i), s._board.RankAt(i), state.Deck);
                if (s._aborted) return SolveResult.TooHard;
                if (ok) { step = SolutionStep.Take(i % s._board.Cols, i / s._board.Cols); return SolveResult.Solvable; }
            }
            if (state.CanDraw)
            {
                bool ok = s.SolveAfterDraw(mask, top, state.Deck);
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
            bool ok = s.Solve(state.Board.Mask, state.TopRank, state.Deck);
            return s._aborted ? SolveResult.TooHard : ok ? SolveResult.Solvable : SolveResult.Unsolvable;
        }

        struct Key : System.IEquatable<Key>
        {
            public ulong Mask, Drawn, Extra;
            public int Small;   // table rank, useless draws in a row, helps used
            public bool Equals(Key o) { return Mask == o.Mask && Drawn == o.Drawn && Extra == o.Extra && Small == o.Small; }
            public override bool Equals(object o) { return o is Key && Equals((Key)o); }
            public override int GetHashCode()
            {
                unchecked
                {
                    ulong h = Mask * 0x9E3779B97F4A7C15UL ^ Drawn * 0xC2B2AE3D27D4EB4FUL ^ Extra * 0x165667B19E3779F9UL ^ (uint)Small * 0xD6E8FEB86659FD93UL;
                    return (int)(h ^ (h >> 32));
                }
            }
        }

        bool SolveAfterDraw(ulong mask, int top, DeckState deck)
        {
            int id = _luck.Draw(ref deck, mask, top);
            return Solve(mask, Card.RankOfId(id), deck);
        }

        bool Solve(ulong mask, int top, DeckState deck)
        {
            if (mask == 0) return true;
            if (++_nodes > _limit) { _aborted = true; return false; }
            var key = new Key { Mask = mask, Drawn = deck.Drawn, Extra = deck.Extra, Small = top | deck.Dry << 4 | deck.Helps << 8 };
            if (_dead.Contains(key)) return false;

            bool stuck = true;
            for (ulong m = mask; m != 0; m &= m - 1)
            {
                int i = Bits.Lowest(m);
                if (!_board.CanTake(mask, top, i)) continue;
                stuck = false;
                if (Solve(mask & ~(1UL << i), _board.RankAt(i), deck)) return true;
                if (_aborted) return false;
            }
            if (_luck.Left(deck) > 0 && (stuck || !_drawOnlyWhenStuck))
            {
                if (SolveAfterDraw(mask, top, deck)) return true;
                if (_aborted) return false;
            }
            _dead.Add(key);
            return false;
        }
    }
}
