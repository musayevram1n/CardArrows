namespace CardArrows.Core
{
    /// <summary>
    /// What changes in the stock while playing. Small value type: GameState, the solver and the balance bot
    /// all copy it freely, and all use HiddenLuck.Draw, so they can never disagree about the next card.
    /// </summary>
    public struct DeckState
    {
        /// <summary>Bit i set = stock position i is gone.</summary>
        public ulong Drawn;
        /// <summary>Card ids shown by hidden help that were not part of the deal.</summary>
        public ulong Extra;
        /// <summary>Useless draws in a row (a draw after which no card could be taken).</summary>
        public byte Dry;
        /// <summary>How often layer 2 already helped in this attempt.</summary>
        public byte Helps;

        public int DrawCount { get { return Bits.Count(Drawn); } }
    }

    /// <summary>
    /// The stock of one attempt with the hidden luck of GDD 2.9.
    /// Help is possible only while the player is stuck and the real card does not fit; then a seeded roll against
    /// the current chance decides. The chance grows with every useless draw (layer 2: limited number of helps;
    /// layer 3: last 1-2 cards, high chance). The helping card is, in this order: a card that is not in the level,
    /// a fitting undrawn stock card brought forward, or a card already taken. Never one that is visible:
    /// board cards are excluded, and while stuck the table card fits nothing, so it is never a candidate.
    /// Everything depends only on the seed and the position, so Undo + draw gives the same card.
    /// </summary>
    public sealed class HiddenLuck
    {
        public const int MaxStock = 60;

        readonly BoardIndex _board;
        readonly byte[] _stock;      // card ids in draw order
        readonly ulong _dealt;       // ids of all cards of the deal: board, table card, stock
        readonly ulong _stockIds;
        readonly uint _seed;
        readonly LuckProfile _p;

        public int Count { get { return _stock.Length; } }
        public LuckProfile Profile { get { return _p; } }

        public HiddenLuck(BoardIndex board, FaceCard top, System.Collections.Generic.IList<FaceCard> stock, uint seed, LuckProfile profile)
        {
            if (stock.Count > MaxStock) throw new System.ArgumentException("Stock has more than " + MaxStock + " cards.");
            _board = board;
            _seed = seed;
            _p = profile;
            _stock = new byte[stock.Count];
            for (int i = 0; i < _stock.Length; i++) { _stock[i] = (byte)stock[i].Id; _stockIds |= 1UL << _stock[i]; }
            _dealt = board.AllIds | _stockIds;
            if (!top.IsJoker) _dealt |= 1UL << top.Id;
        }

        public int Left(DeckState s) { return _stock.Length - Bits.Count(s.Drawn); }

        /// <summary>Ids of all cards of the level and of the ones hidden help added.</summary>
        public ulong KnownIds(DeckState s) { return _dealt | s.Extra; }

        /// <summary>Ids of the cards still in the stock.</summary>
        public ulong UndrawnIds(DeckState s)
        {
            ulong ids = 0;
            for (int i = 0; i < _stock.Length; i++) if ((s.Drawn & (1UL << i)) == 0) ids |= 1UL << _stock[i];
            return ids;
        }

        /// <summary>Id of the next real stock card (what a draw gives without help).</summary>
        public int Natural(DeckState s) { return _stock[Bits.Lowest(~s.Drawn)]; }

        /// <summary>Draws one card (the stock must not be empty) and returns its id. topRank 0 = joker.</summary>
        public int Draw(ref DeckState s, ulong mask, int topRank)
        {
            int pos = Bits.Lowest(~s.Drawn);
            int natural = _stock[pos], card = natural;
            int clear = _board.ClearRanks(mask);
            int fit = Card.NeighbourRanks(clear);
            bool stuck = topRank != 0 && (fit & (1 << topRank)) == 0;

            if (stuck && _p.IsActive && (fit & (1 << Card.RankOfId(natural))) == 0)
            {
                bool last = Bits.Count(mask) <= _p.LastCards;
                int chance = last ? _p.LastChance(s.Dry) : s.Helps < _p.HelpLimit ? _p.Chance(s.Dry) : 0;
                if (Hash(DrawSalt + (uint)s.DrawCount) % 100 < chance)
                {
                    int help = FindHelp(ref s, mask, fit, ref pos);
                    if (help >= 0) { card = help; if (!last) s.Helps++; }
                }
            }

            s.Drawn |= 1UL << pos;
            if (_p.IsActive) s.Dry = (fit & (1 << Card.RankOfId(card))) != 0 ? (byte)0 : (byte)System.Math.Min(s.Dry + 1, 9);
            return card;
        }

        const uint DrawSalt = 1000, PickSalt = 5000000;

        /// <summary>Picks the helping card. Changes pos when an undrawn stock card is brought forward.</summary>
        int FindHelp(ref DeckState s, ulong mask, int fit, ref int pos)
        {
            uint h = Hash(PickSalt + (uint)(mask % 1000003UL) * 64 + (uint)s.DrawCount);

            ulong free = Bits.AllCards & ~(_dealt | s.Extra);
            int id = Pick(free, fit, mask, h);
            if (id >= 0) { s.Extra |= 1UL << id; return id; }

            ulong undrawn = UndrawnIds(s);
            id = Pick(undrawn, fit, mask, h);
            if (id >= 0)
            {
                for (int i = 0; i < _stock.Length; i++)
                    if ((s.Drawn & (1UL << i)) == 0 && _stock[i] == id) { pos = i; break; }
                return id;
            }

            id = Pick((_dealt | s.Extra) & ~(undrawn | _board.IdsOnBoard(mask)), fit, mask, h);
            if (id >= 0) s.Extra |= 1UL << id;
            return id;
        }

        /// <summary>
        /// One card of the set that fits a clear card, or -1. Half of the time the rank with the longest
        /// follow-up is taken, otherwise any fitting rank: the help is not always the best card.
        /// </summary>
        int Pick(ulong ids, int fit, ulong mask, uint h)
        {
            int n = 0;
            for (int r = 1; r <= 13; r++) if ((fit & (1 << r)) != 0 && Bits.SuitsOf(ids, r) != 0) n++;
            if (n == 0) return -1;
            bool best = h % 2 == 0;
            int nth = (int)((h >> 1) % (uint)n), rank = 0, bestChain = -1;
            for (int r = 1; r <= 13; r++)
            {
                if ((fit & (1 << r)) == 0 || Bits.SuitsOf(ids, r) == 0) continue;
                if (best)
                {
                    int chain = _board.Chain(mask, r, 4);
                    if (chain > bestChain) { bestChain = chain; rank = r; }
                }
                else if (nth-- == 0) { rank = r; break; }
            }
            int suits = Bits.SuitsOf(ids, rank);
            int pick = (int)((h >> 8) % (uint)Bits.Count((ulong)suits));
            for (int suit = 0; suit < 4; suit++)
                if ((suits & (1 << suit)) != 0 && pick-- == 0) return (rank - 1) * 4 + suit;
            return -1;
        }

        uint Hash(uint salt) { return Prng.SeedFor((int)salt, (int)_seed); }
    }
}
