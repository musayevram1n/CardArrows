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
            int startRank = rng.Next(1, 13);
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
                    cur = rng.Next(1, 13);
                    stockRanks.Add(cur);
                    drawBefore[i] = true;
                    run = rng.Next(p.RunMin, p.RunMax);
                    dir = rng.NextDouble() < 0.5 ? 1 : -1;
                }
                if (rng.NextDouble() < p.FlipChance) dir = -dir;
                cur = Card.WrapRank(cur + dir);
                order[i] = cur;
                run--;
            }
            for (int i = 0; i < p.Reserve; i++) stockRanks.Add(rng.Next(1, 13));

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
                board.Set(pick[0], pick[1], new Card(order[k], rng.Next(0, 3), (Direction)pick[2]));
                posX[k] = pick[0]; posY[k] = pick[1];
            }

            var top = new FaceCard(startRank, rng.Next(0, 3));
            var stock = new List<FaceCard>(stockRanks.Count);
            foreach (int r in stockRanks) stock.Add(new FaceCard(r, rng.Next(0, 3)));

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
    }
}
