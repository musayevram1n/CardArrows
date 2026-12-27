using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>
    /// Which cards of a deal lie face down or under ice (GDD 4.3). It follows from the level number and the seed of the deal,
    /// so a deal always looks the same. Special cards change no rank and no arrow: the planned solution stays valid.
    /// </summary>
    public static class SpecialCards
    {
        public const int FirstClosedLevel = 41, FirstIceLevel = 101;
        const int Salt = 4300;

        public static int ClosedCount(int level) { return level < FirstClosedLevel ? 0 : level <= 60 ? 2 : level <= 200 ? 3 : 4; }
        public static int IceCount(int level) { return level < FirstIceLevel ? 0 : level <= 200 ? 2 : 3; }

        /// <summary>Bit y * Cols + x of every special card. Only cards whose path is blocked at the start lie face down.</summary>
        public static void Pick(Level level, out ulong closed, out ulong ice)
        {
            closed = ice = 0;
            if (level.Number < FirstClosedLevel) return;
            var b = level.Board;
            var blocked = new List<int>();
            var all = new List<int>();
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    all.Add(y * b.Cols + x);
                    if (!b.IsPathClear(x, y, b.Get(x, y).Arrow)) blocked.Add(y * b.Cols + x);
                }
            var rng = new Prng(Prng.SeedFor(Salt + level.Number, (int)level.Seed));
            closed = Take(blocked, ClosedCount(level.Number), rng);
            for (int i = all.Count - 1; i >= 0; i--) if ((closed & (1UL << all[i])) != 0) all.RemoveAt(i);
            ice = Take(all, IceCount(level.Number), rng);
        }

        static ulong Take(List<int> cells, int count, Prng rng)
        {
            ulong mask = 0;
            for (; count > 0 && cells.Count > 0; count--)
            {
                int i = rng.Next(0, cells.Count - 1);
                mask |= 1UL << cells[i];
                cells.RemoveAt(i);
            }
            return mask;
        }
    }
}
