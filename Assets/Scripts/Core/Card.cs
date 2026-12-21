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

        /// <summary>Wraps any integer to 1..13.</summary>
        public static int WrapRank(int r) { return ((r - 1) % 13 + 13) % 13 + 1; }
    }

    /// <summary>The card shown in the foundation / stock (no arrow).</summary>
    public readonly struct FaceCard
    {
        public readonly int Rank;
        public readonly int Suit;
        public FaceCard(int rank, int suit) { Rank = rank; Suit = suit; }
        public bool IsRedSuit { get { return Suit == 1 || Suit == 2; } }
    }
}
