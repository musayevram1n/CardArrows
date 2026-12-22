using System;
using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Layer 1 of the hidden luck (GDD 2.9): where the cards the plan does not need lie in the stock.</summary>
    public enum StockCharacter
    {
        Generous,   // useful cards first, spare ones mostly at the end
        Stingy,     // spare cards mostly in front of the useful ones
        Wavy        // one stretch of the stock is full of spare cards, the rest is good
    }

    /// <summary>
    /// Builds deals that are always solvable (GDD section 3). The form (cells with cards) is fixed per level.
    /// A deal first gets an ideal pick order (rank series), then the cards are laid on the form in that order:
    /// each one goes to a cell whose arrow path is free of the cards picked after it. Such a cell always exists,
    /// because the outermost remaining card of any row or column can point outwards.
    /// </summary>
    public static class LevelGenerator
    {
        const int MaxAttempts = 4000;
        const int FormSalt = 0, DealSalt = 100;
        /// <summary>Levels with at least this many cards must show at least MinDistinctRanks different ranks.</summary>
        public const int SpreadCardThreshold = 12;
        public const int MinDistinctRanks = 8;
        static readonly Direction[] AllDirections = { Direction.Up, Direction.Right, Direction.Down, Direction.Left };

        /// <summary>The level's form: always the same for a level number.</summary>
        public static LevelForm FormFor(int levelNumber)
        {
            var p = LevelParams.ForLevel(levelNumber);
            var rng = new Prng(Prng.SeedFor(levelNumber, FormSalt));
            var cells = new List<int>();
            for (int i = 0; i < p.Cols * p.Rows; i++) cells.Add(i);
            ulong mask = 0;
            for (int n = 0; n < p.Cards; n++)
            {
                int k = rng.Next(0, cells.Count - 1);
                mask |= 1UL << cells[k];
                cells.RemoveAt(k);
            }
            return new LevelForm { Number = levelNumber, Cols = p.Cols, Rows = p.Rows, Cells = mask, Tag = p.Tag };
        }

        /// <summary>First deal of a level without balancing. The game uses it only if levels.json has no such level.</summary>
        public static Level Generate(int levelNumber)
        {
            return Generate(levelNumber, LevelParams.ForLevel(levelNumber), DealSeed(levelNumber, 0));
        }

        /// <summary>Seed of the n-th candidate deal of a level.</summary>
        public static uint DealSeed(int levelNumber, int candidate) { return Prng.SeedFor(levelNumber, DealSalt + candidate); }

        /// <summary>One deal on the level's form.</summary>
        public static Level Generate(int levelNumber, LevelParams p, uint seed)
        {
            var form = FormFor(levelNumber);
            var rng = new Prng(seed);
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var level = TryDeal(form, p, seed, rng);
                if (level == null || !SolutionVerifier.Verify(level)) continue;   // hidden help may spoil a plan: rare
                if (level.IsTutorial && !NeverLosesCheck.Passes(level)) continue;
                return level;
            }
            throw new InvalidOperationException("Could not generate level " + levelNumber + " (seed " + seed + ").");
        }

        static Level TryDeal(LevelForm form, LevelParams p, uint seed, Prng rng)
        {
            int n = form.CardCount;
            var count = new int[14];   // copies of each rank in the level: a real deck has only 4 (one per suit)
            int startRank = rng.Next(1, 13);
            count[startRank]++;
            int cur = startRank;
            int run = rng.Next(p.RunMin, p.RunMax);
            int dir = rng.NextDouble() < 0.5 ? 1 : -1;

            var order = new int[n];
            var drawBefore = new bool[n];
            var needed = new List<int>();   // stock cards of the plan

            for (int i = 0; i < n; i++)
            {
                if (run == 0)
                {
                    cur = PickNewRunStart(rng, count, cur);
                    if (cur == 0) return null;
                    count[cur]++;
                    needed.Add(cur);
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
                int d = 0;
                var distinct = new bool[14];
                foreach (int r in order) if (!distinct[r]) { distinct[r] = true; d++; }
                if (d < MinDistinctRanks) return null;
            }

            // Every rank + suit pair appears at most once (GDD 2.1): suits are dealt like a real deck.
            var usedSuits = new int[14];   // bit s set = suit s of that rank is already in the level

            // Lay the cards on the form in pick order.
            var board = new Board(form.Cols, form.Rows);
            var left = new Board(form.Cols, form.Rows);   // cells still without a card = cards picked later
            for (int i = 0; i < form.Cols * form.Rows; i++)
                if ((form.Cells & (1UL << i)) != 0) left.Set(i % form.Cols, i / form.Cols, new Card());
            var solution = new List<SolutionStep>(n + needed.Count + p.Reserve);
            var gaps = SpareCards(rng, needed.Count + 1, p.Reserve);   // spare cards in front of each needed one, and at the end
            int draws = 0;
            var cands = new List<int[]>();
            for (int k = 0; k < n; k++)
            {
                cands.Clear();
                for (int y = 0; y < form.Rows; y++)
                    for (int x = 0; x < form.Cols; x++)
                    {
                        if (!left.Has(x, y)) continue;
                        foreach (var d in AllDirections)
                            if (left.IsPathClear(x, y, d)) cands.Add(new[] { x, y, (int)d });
                    }
                var pick = cands[rng.Next(0, cands.Count - 1)];
                left.Remove(pick[0], pick[1]);
                board.Set(pick[0], pick[1], new Card(order[k], DealSuit(rng, usedSuits, order[k]), (Direction)pick[2]));
                if (drawBefore[k])
                    for (int i = 0; i <= gaps[draws]; i++) solution.Add(SolutionStep.Draw());
                if (drawBefore[k]) draws++;
                solution.Add(SolutionStep.Take(pick[0], pick[1]));
            }

            var top = new FaceCard(startRank, DealSuit(rng, usedSuits, startRank));
            var stock = new List<FaceCard>();
            for (int g = 0; g < gaps.Length; g++)
            {
                for (int i = 0; i < gaps[g]; i++)
                {
                    int r = PickRank(rng, count);
                    if (r == 0) return null;
                    count[r]++;
                    stock.Add(new FaceCard(r, DealSuit(rng, usedSuits, r)));
                }
                if (g < needed.Count) stock.Add(new FaceCard(needed[g], DealSuit(rng, usedSuits, needed[g])));
            }

            return new Level
            {
                Number = form.Number, Tag = form.Tag, Seed = seed, Board = board, Top = top, Stock = stock, Solution = solution
            };
        }

        /// <summary>
        /// Splits the spare stock cards over the gaps (in front of each needed card, last gap = end of the stock)
        /// following a random character. The weights are random too, so two deals of one character still differ.
        /// </summary>
        static int[] SpareCards(Prng rng, int gapCount, int spare)
        {
            var character = (StockCharacter)rng.Next(0, 2);
            var weight = new double[gapCount];
            int waveStart = rng.Next(0, gapCount - 1), waveLength = rng.Next(1, 2);
            double sum = 0;
            for (int g = 0; g < gapCount; g++)
            {
                bool end = g == gapCount - 1;
                double w = 0.2 + rng.NextDouble();
                switch (character)
                {
                    case StockCharacter.Generous: w *= end ? 4 : 0.5; break;
                    case StockCharacter.Stingy: w *= end ? 0.3 : 1.5; break;
                    default: w *= g >= waveStart && g < waveStart + waveLength ? 6 : 0.3; break;
                }
                weight[g] = w;
                sum += w;
            }
            var gaps = new int[gapCount];
            for (int i = 0; i < spare; i++)
            {
                double at = rng.NextDouble() * sum;
                int g = 0;
                while (g < gapCount - 1 && at >= weight[g]) at -= weight[g++];
                gaps[g]++;
            }
            return gaps;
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
            if (best == int.MaxValue) return PickRank(rng, count);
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
        static int PickRank(Prng rng, int[] count)
        {
            int free = 0;
            for (int r = 1; r <= 13; r++) if (count[r] < 4) free++;
            if (free == 0) return 0;
            int pick = rng.Next(0, free - 1);
            for (int r = 1; r <= 13; r++)
                if (count[r] < 4 && pick-- == 0) return r;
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
            throw new InvalidOperationException("No free suit for rank " + rank);   // counts guarantee one
        }
    }
}
