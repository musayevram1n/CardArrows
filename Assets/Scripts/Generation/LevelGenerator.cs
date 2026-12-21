using System;
using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>
    /// Builds a level that is always solvable: first an ideal pick order is made (rank series),
    /// then the cards are placed on the board in reverse order so every card's arrow path is
    /// free of the cards picked after it. Port of the prototype's cardGen (GDD section 3).
    /// </summary>
    public static class LevelGenerator
    {
        const int MaxAttempts = 2000;
        /// <summary>Levels with at least this many cards must show at least MinDistinctRanks different ranks.</summary>
        public const int SpreadCardThreshold = 12;
        public const int MinDistinctRanks = 8;
        static readonly Direction[] AllDirections = { Direction.Up, Direction.Right, Direction.Down, Direction.Left };

        public static Level Generate(int levelNumber)
        {
            return Generate(levelNumber, LevelParams.ForLevel(levelNumber), Prng.SeedFor(levelNumber));
        }

        public static Level Generate(int levelNumber, LevelParams p, uint seed)
        {
            var rng = new Prng(seed);
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var level = TryBuild(levelNumber, p, seed, rng);
                if (level != null) return level;
            }
            throw new InvalidOperationException("Could not generate level " + levelNumber + " (seed " + seed + ").");
        }

        static Level TryBuild(int levelNumber, LevelParams p, uint seed, Prng rng)
        {
            int n = p.Cards;
            var count = new int[14];   // copies of each rank in the level: a real deck has only 4 (one per suit)
            int startRank = rng.Next(1, 13);
            count[startRank]++;
            int cur = startRank;
            int run = rng.Next(p.RunMin, p.RunMax);
            int dir = rng.NextDouble() < 0.5 ? 1 : -1;

            var order = new int[n];
            var drawBefore = new bool[n];
            var stockRanks = new List<int>();

            for (int i = 0; i < n; i++)
            {
                if (run == 0)
                {
                    cur = PickNewRunStart(rng, count, cur);
                    if (cur == 0) return null;
                    count[cur]++;
                    stockRanks.Add(cur);
                    drawBefore[i] = true;
                    run = rng.Next(p.RunMin, p.RunMax);
                    dir = rng.NextDouble() < 0.5 ? 1 : -1;
                }
                if (rng.NextDouble() < p.FlipChance) dir = -dir;
                if (count[Card.WrapRank(cur + dir)] >= 4) dir = -dir;      // that rank is used up: turn around
                if (count[Card.WrapRank(cur + dir)] >= 4) return null;     // both neighbours used up: try again
                cur = Card.WrapRank(cur + dir);
                count[cur]++;
                order[i] = cur;
                run--;
            }
            // Wide spread of ranks (owner's feedback: 4..8 only looked repetitive).
            if (n >= SpreadCardThreshold)
            {
                var distinct = new bool[14];
                int d = 0;
                foreach (int r in order) if (!distinct[r]) { distinct[r] = true; d++; }
                if (d < MinDistinctRanks) return null;
            }

            for (int i = 0; i < p.Reserve; i++)
            {
                int r = PickRank(rng, count, 1);
                if (r == 0) return null;
                count[r]++;
                stockRanks.Add(r);
            }

            // Every rank + suit pair appears at most once (GDD 2.1): suits are dealt like a real deck.
            var usedSuits = new int[14];   // bit s set = suit s of that rank is already in the level

            // Place cards in reverse pick order.
            var board = new Board(p.Cols, p.Rows);
            var posX = new int[n];
            var posY = new int[n];
            var cands = new List<int[]>();
            for (int k = n - 1; k >= 0; k--)
            {
                cands.Clear();
                for (int y = 0; y < p.Rows; y++)
                    for (int x = 0; x < p.Cols; x++)
                    {
                        if (board.Has(x, y)) continue;
                        foreach (var d in AllDirections)
                            if (board.IsPathClear(x, y, d)) cands.Add(new[] { x, y, (int)d });
                    }
                if (cands.Count == 0) return null;
                var pick = cands[rng.Next(0, cands.Count - 1)];
                board.Set(pick[0], pick[1], new Card(order[k], DealSuit(rng, usedSuits, order[k]), (Direction)pick[2]));
                posX[k] = pick[0]; posY[k] = pick[1];
            }

            var top = new FaceCard(startRank, DealSuit(rng, usedSuits, startRank));
            var stock = new List<FaceCard>(stockRanks.Count);
            foreach (int r in stockRanks) stock.Add(new FaceCard(r, DealSuit(rng, usedSuits, r)));

            var solution = new List<SolutionStep>(n + stockRanks.Count);
            for (int i = 0; i < n; i++)
            {
                if (drawBefore[i]) solution.Add(SolutionStep.Draw());
                solution.Add(SolutionStep.Take(posX[i], posY[i]));
            }

            return new Level
            {
                Number = levelNumber, Seed = seed, Board = board, Top = top, Stock = stock, Solution = solution
            };
        }

        /// <summary>
        /// Start of a new run: a rank at least 3 steps away from the current one (around the K-A circle),
        /// preferring the least used ranks, so runs spread over the whole A..K range.
        /// </summary>
        static int PickNewRunStart(Prng rng, int[] count, int cur)
        {
            int best = int.MaxValue;
            for (int r = 1; r <= 13; r++)
                if (count[r] < 4 && CircularDistance(r, cur) >= 3 && count[r] < best) best = count[r];
            if (best == int.MaxValue) return PickRank(rng, count, 1);
            int n = 0;
            for (int r = 1; r <= 13; r++) if (count[r] == best && CircularDistance(r, cur) >= 3) n++;
            int pick = rng.Next(0, n - 1);
            for (int r = 1; r <= 13; r++)
                if (count[r] == best && CircularDistance(r, cur) >= 3 && pick-- == 0) return r;
            return 0;
        }

        static int CircularDistance(int a, int b)
        {
            int d = a > b ? a - b : b - a;
            return d < 13 - d ? d : 13 - d;
        }

        /// <summary>Random rank that still has fewer than 4 copies (0 if none).</summary>
        static int PickRank(Prng rng, int[] count, int extra)
        {
            int free = 0;
            for (int r = 1; r <= 13; r++) if (count[r] + extra <= 4) free++;
            if (free == 0) return 0;
            int pick = rng.Next(0, free - 1);
            for (int r = 1; r <= 13; r++)
                if (count[r] + extra <= 4 && pick-- == 0) return r;
            return 0;
        }

        /// <summary>Random suit of this rank that is not used yet in the level; marks it used.</summary>
        static int DealSuit(Prng rng, int[] usedSuits, int rank)
        {
            int free = 0;
            for (int s = 0; s < 4; s++) if ((usedSuits[rank] & (1 << s)) == 0) free++;
            int pick = rng.Next(0, free - 1);
            for (int s = 0; s < 4; s++)
                if ((usedSuits[rank] & (1 << s)) == 0 && pick-- == 0) { usedSuits[rank] |= 1 << s; return s; }
            throw new System.InvalidOperationException("No free suit for rank " + rank);   // counts guarantee one
        }
    }
}
