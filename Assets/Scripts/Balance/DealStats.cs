using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>What the two bots achieved on one deal.</summary>
    public sealed class DealStats
    {
        public int Games;          // per bot
        public int NaiveWins, SmartWins;
        readonly List<int> _stockLeft = new List<int>();   // of all wins

        public double Naive { get { return 100.0 * NaiveWins / Games; } }
        public double Smart { get { return 100.0 * SmartWins / Games; } }
        /// <summary>Win rate of the "average player" in percent.</summary>
        public double Rate { get { return (Naive + Smart) / 2; } }

        /// <summary>Plays more games with each bot. The seed offset keeps separate measurements independent.</summary>
        public void Play(Level level, int games, int seedOffset)
        {
            var start = level.CreateState();
            for (int i = 0; i < games; i++)
                for (int smart = 0; smart < 2; smart++)
                {
                    var r = new Bot(start, smart == 1, Prng.SeedFor(seedOffset + i, (int)level.Seed + smart)).Play();
                    if (!r.Won) continue;
                    if (smart == 1) SmartWins++; else NaiveWins++;
                    _stockLeft.Add(r.StockLeft);
                }
            Games += games;
        }

        /// <summary>
        /// Star thresholds from the wins: about 30% of them earn 3 stars and about 70% at least 2 (GDD 2.6).
        /// Without a stock every win is 3 stars.
        /// </summary>
        public void SetStars(Level level)
        {
            level.TwoStars = level.ThreeStars = 0;
            if (level.Stock.Count == 0 || _stockLeft.Count == 0) return;
            _stockLeft.Sort();
            int best = _stockLeft[_stockLeft.Count - 1];
            int three = _stockLeft[(int)(_stockLeft.Count * 0.70)], two = _stockLeft[(int)(_stockLeft.Count * 0.30)];
            three = System.Math.Min(best, System.Math.Max(three, 2));
            two = System.Math.Min(three - 1, System.Math.Max(two, 1));
            level.ThreeStars = System.Math.Max(three, 1);
            level.TwoStars = System.Math.Max(two, 1);
        }

        /// <summary>Most stock cards any win left over.</summary>
        public int BestStockLeft { get { int b = 0; foreach (int s in _stockLeft) if (s > b) b = s; return b; } }
    }
}
