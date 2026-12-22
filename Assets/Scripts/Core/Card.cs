namespace CardArrows.Core
{
    /// <summary>One card. Rank 1..13 (A..K). Suit 0..3 (spade, heart, diamond, club) is only for looks.</summary>
    public readonly struct Card
    {
        public readonly int Rank;
        public readonly int Suit;
        public readonly Direction Arrow;

        public Card(int rank, int suit, Direction arrow) { Rank = rank; Suit = suit; Arrow = arrow; }

        public bool IsRedSuit { get { return Suit == 1 || Suit == 2; } }

        /// <summary>True if the two ranks differ by one; K and A are neighbours.</summary>
        public static bool RanksAreNeighbours(int a, int b)
        {
            int diff = a > b ? a - b : b - a;
            return diff == 1 || diff == 12;
        }

        /// <summary>For a set of ranks (bit r = rank r): all ranks that fit next to one of them.</summary>
        public static int NeighbourRanks(int ranks)
        {
            const int all = 0x3FFE;   // bits 1..13
            int r = ((ranks << 1) | (ranks >> 1)) & all;
            if ((ranks & (1 << 13)) != 0) r |= 1 << 1;
            if ((ranks & (1 << 1)) != 0) r |= 1 << 13;
            return r;
        }

        /// <summary>Rank of a card id (see FaceCard.Id).</summary>
        public static int RankOfId(int id) { return id / 4 + 1; }

        /// <summary>Wraps any integer to 1..13.</summary>
        public static int WrapRank(int r) { return ((r - 1) % 13 + 13) % 13 + 1; }
    }

    /// <summary>The card shown in the foundation / stock (no arrow).</summary>
    public readonly struct FaceCard
    {
        public readonly int Rank;
        public readonly int Suit;
        /// <summary>A joker on the foundation matches any rank (GDD 6.2).</summary>
        public readonly bool IsJoker;

        public FaceCard(int rank, int suit) { Rank = rank; Suit = suit; IsJoker = false; }
        FaceCard(bool joker) { Rank = 0; Suit = 0; IsJoker = joker; }

        /// <summary>0..51, one number per card of the deck. Not for jokers.</summary>
        public int Id { get { return (Rank - 1) * 4 + Suit; } }
        public static FaceCard FromId(int id) { return new FaceCard(id / 4 + 1, id % 4); }

        public static FaceCard Joker() { return new FaceCard(true); }

        public bool IsRedSuit { get { return !IsJoker && (Suit == 1 || Suit == 2); } }

        /// <summary>True if a board card of this rank may be placed on this foundation card.</summary>
        public bool Accepts(int rank) { return IsJoker || Card.RanksAreNeighbours(rank, Rank); }
    }
}
