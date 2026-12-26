using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>
    /// Extra stock cards for the offers "+3 cards" and "start with +2 cards" (GDD 6.3). Only sets that make the level
    /// really winnable are given, so nothing useless is ever offered. Deterministic for a position.
    /// </summary>
    public static class BonusCards
    {
        public const int Continue = 3, HeadStart = 2;
        const int Tries = 30, NodeLimit = 60000;
        const int Salt = 9000;

        /// <summary>Cards that make the position winnable, or null if none were found.</summary>
        public static List<FaceCard> Find(GameState g, int count)
        {
            for (int i = 0; i < Tries; i++)
            {
                var cards = Pick(g, count, new Prng(Prng.SeedFor(Salt + g.DrawCount * Tries + i, (int)g.LuckSeed)));
                if (cards == null) return null;
                var test = g.Clone();
                test.AddStock(cards);
                if (Solver.IsSolvable(test, NodeLimit) == SolveResult.Solvable) return cards;
            }
            return null;
        }

        /// <summary>True if full lives again make the level winnable (the player ran out of lives).</summary>
        public static bool LifeHelps(GameState g)
        {
            var test = g.Clone();
            test.RefillLives();
            return Solver.IsSolvable(test) == SolveResult.Solvable;
        }

        /// <summary>
        /// Random cards that are not in the level; if there are too few, cards that were taken and are out of sight.
        /// Never a card that is on the board, on the table or still in the stock.
        /// </summary>
        static List<FaceCard> Pick(GameState g, int count, Prng rng)
        {
            ulong unused = Bits.AllCards & ~g.Luck.KnownIds(g.Deck);
            ulong gone = g.Luck.KnownIds(g.Deck) & ~g.Luck.UndrawnIds(g.Deck) & ~g.Index.IdsOnBoard(g.Board.Mask);
            if (!g.Top.IsJoker) gone &= ~(1UL << g.Top.Id);
            var cards = new List<FaceCard>();
            while (cards.Count < count)
            {
                ulong from = unused != 0 ? unused : gone;
                if (from == 0) return null;
                for (int skip = rng.Next(0, Bits.Count(from) - 1); skip > 0; skip--) from &= from - 1;
                ulong bit = from & (~from + 1);
                unused &= ~bit;
                gone &= ~bit;
                cards.Add(FaceCard.FromId(Bits.Lowest(bit)));
            }
            return cards;
        }
    }
}
