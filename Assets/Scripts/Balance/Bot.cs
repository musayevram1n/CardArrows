using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>
    /// Plays a deal with the real rules (BoardIndex + HiddenLuck, the same code the game uses). Neither bot taps blocked
    /// cards, draws while a card can be taken, uses boosters or knows the coming stock cards.
    /// Naive: takes any card that fits. Smart: looks for the longest run it can see, but makes a naive move now and then.
    /// </summary>
    public sealed class Bot
    {
        /// <summary>How often the smart bot does not think (people overlook things).</summary>
        const double SmartSlip = 0.12;
        const int LookAheadNodes = 400;

        public struct Result
        {
            public bool Won;
            public int StockLeft;
            public int CardsLeft;
        }

        /// <summary>One draw, for the hidden-luck statistics.</summary>
        public struct DrawInfo
        {
            public int CardsLeft;      // on the board before the draw
            public bool Useful;        // a card can be taken after it
            public int WaitedDraws;    // useless draws in a row right before it
        }

        readonly BoardIndex _board;
        readonly HiddenLuck _luck;
        readonly int _top;
        readonly bool _smart;
        readonly Prng _rng;
        readonly int[] _path = new int[64], _bestPath = new int[64];
        int _bestLength, _nodes;

        /// <summary>Filled during Play when not null.</summary>
        public List<DrawInfo> Draws;

        public Bot(GameState start, bool smart, uint seed)
        {
            _board = start.Index;
            _luck = start.Luck;
            _top = start.TopRank;
            _smart = smart;
            _rng = new Prng(seed);
        }

        public Result Play()
        {
            ulong mask = _board.StartMask;
            int top = _top, waited = 0;
            var deck = new DeckState();
            while (true)
            {
                int n = 0;
                for (ulong m = mask; m != 0; m &= m - 1) { int i = Bits.Lowest(m); if (_board.CanTake(mask, top, i)) _path[n++] = i; }
                if (n == 0)
                {
                    if (_luck.Left(deck) == 0) return new Result { CardsLeft = Bits.Count(mask) };
                    top = Card.RankOfId(_luck.Draw(ref deck, mask, top));
                    bool useful = _board.AnyMove(mask, top);
                    if (Draws != null) Draws.Add(new DrawInfo { CardsLeft = Bits.Count(mask), Useful = useful, WaitedDraws = waited });
                    waited = useful ? 0 : waited + 1;
                    continue;
                }
                if (!_smart || n == 1 && _rng.NextDouble() < 0.5)
                {
                    Take(ref mask, ref top, _path[_rng.Next(0, n - 1)]);
                    if (mask == 0) break;
                    continue;
                }

                _bestLength = 0; _nodes = 0;
                LongestRun(mask, top, 0);
                int length = _bestLength;
                for (int k = 0; k < length && mask != 0; k++)
                {
                    if (_rng.NextDouble() < SmartSlip) { TakeAny(ref mask, ref top); break; }
                    Take(ref mask, ref top, _bestPath[k]);
                }
                if (mask == 0) break;
            }
            return new Result { Won = true, StockLeft = _luck.Left(deck) };
        }

        void Take(ref ulong mask, ref int top, int cell) { mask &= ~(1UL << cell); top = _board.RankAt(cell); }

        void TakeAny(ref ulong mask, ref int top)
        {
            int n = 0;
            for (ulong m = mask; m != 0; m &= m - 1) { int i = Bits.Lowest(m); if (_board.CanTake(mask, top, i)) _path[n++] = i; }
            if (n > 0) Take(ref mask, ref top, _path[_rng.Next(0, n - 1)]);
        }

        /// <summary>Depth-first search from a random starting cell, so equal runs are chosen at random.</summary>
        void LongestRun(ulong mask, int top, int depth)
        {
            if (depth > _bestLength) { _bestLength = depth; System.Array.Copy(_path, _bestPath, depth); }
            if (mask == 0 || ++_nodes > LookAheadNodes) return;
            int turn = _rng.Next(0, _board.Cells - 1);
            ulong late = mask & ((1UL << turn) - 1);
            for (int half = 0; half < 2; half++)
                for (ulong m = half == 0 ? mask & ~late : late; m != 0; m &= m - 1)
                {
                    int i = Bits.Lowest(m);
                    if (!_board.CanTake(mask, top, i)) continue;
                    _path[depth] = i;
                    LongestRun(mask & ~(1UL << i), _board.RankAt(i), depth + 1);
                    if (_nodes > LookAheadNodes) return;
                }
        }
    }
}
