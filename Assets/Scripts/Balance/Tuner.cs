using System;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>
    /// Finds the 8 deals of a level: makes candidate after candidate and keeps those whose win rate is inside the target.
    /// The spare stock cards and the run length move after every miss, so the search settles near the target by itself.
    /// Fully deterministic: the same code gives the same levels.
    /// </summary>
    public static class Tuner
    {
        const int QuickGames = 40, FullGames = 200, ConfirmGames = 1000;
        const int MaxCandidates = 6000;
        /// <summary>Distance kept from the edges of the target, because a measured rate is never exact.</summary>
        const double Margin = 1.5;
        /// <summary>
        /// Thinking must pay off (GDD 6.5: losing depends on the play, not on luck): above the easy levels the smart bot
        /// has to win at least this many percent more often than the naive one.
        /// </summary>
        public const double MinSkillGap = 5;

        public static List<Level> Tune(int number)
        {
            var target = WinTarget.For(number);
            var start = LevelParams.ForLevel(number);
            var deals = new List<Level>();
            bool tutorial = number <= LevelParams.LastTutorialLevel;
            double ease = 0;   // more = easier
            for (int c = 0; deals.Count < Level.DealCount; c++)
            {
                if (c >= MaxCandidates) throw new InvalidOperationException("Level " + number + ": only " + deals.Count + " good deals in " + c + " tries.");
                uint seed = LevelGenerator.DealSeed(number, c);
                Level level;
                try { level = LevelGenerator.Generate(number, tutorial ? start : Adjust(start, ease, new Prng(seed ^ 0x5bd1e995u)), seed); }
                catch (InvalidOperationException) { ease *= 0.8; continue; }

                var stats = new DealStats();
                stats.Play(level, QuickGames, 1000000);
                double miss = target.Middle - stats.Rate;
                if (!tutorial) ease = Math.Max(-6, Math.Min(10, ease + miss * 0.01));
                if (Math.Abs(miss) > (target.Max - target.Min) / 2 + 9) continue;

                stats = new DealStats();
                stats.Play(level, FullGames, 2000000);
                if (!IsGood(number, stats, target)) continue;
                // Measured again with fresh games: the first result may have been lucky.
                stats = new DealStats();
                stats.Play(level, ConfirmGames, 3000000);
                if (!IsGood(number, stats, target)) continue;
                if (level.Stock.Count > 0 && stats.BestStockLeft < 2) continue;   // 3 different star results must be possible
                stats.SetStars(level);
                deals.Add(level);
            }
            return deals;
        }

        static bool IsGood(int number, DealStats s, WinTarget target)
        {
            double max = target.Max >= 100 ? 100 : target.Max - Margin;
            if (s.Rate < target.Min + Margin || s.Rate > max) return false;
            return number <= LevelParams.LastEasyLevel || s.Smart >= s.Naive + MinSkillGap;
        }

        static LevelParams Adjust(LevelParams start, double ease, Prng rng)
        {
            var p = start.Clone();
            double reserve = start.Reserve + ease + rng.NextDouble();
            p.Reserve = Math.Max(0, Math.Min(12, (int)Math.Floor(reserve)));
            // Out of spare cards and still too easy: shorter runs. Many spare cards and still too hard: longer ones.
            int shift = reserve < 0 ? -1 : reserve > 8 ? 1 : 0;
            p.RunMin = Math.Max(2, start.RunMin + shift);
            p.RunMax = Math.Max(3, start.RunMax + shift);
            return p;
        }
    }
}
