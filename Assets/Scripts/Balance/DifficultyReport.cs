using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using CardArrows.Core;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>
    /// Independent check of levels.json: plays every deal again with other random games than the tuner used,
    /// and writes the table docs/difficulty.md.
    /// </summary>
    public sealed class DifficultyReport
    {
        public const int GamesPerBot = 500;
        const int SeedOffset = 20000000;   // never used by the tuner

        sealed class Row
        {
            public int Number;
            public LevelTag Tag;
            public double Naive, Smart, Low, High;
            public string Stars;
            public int OffTarget;
            public double Rate { get { return (Naive + Smart) / 2; } }
        }

        public string Markdown { get; private set; }
        /// <summary>Levels whose average over the 8 deals is outside the target.</summary>
        public readonly List<int> LevelsOffTarget = new List<int>();
        /// <summary>Single deals more than 5 points outside the target.</summary>
        public int DealsFarOff { get; private set; }

        public static DifficultyReport Create(LevelData[] levels, int threads)
        {
            var rows = new Row[levels.Length];
            Parallel.For(0, levels.Length, new ParallelOptions { MaxDegreeOfParallelism = threads }, i => rows[i] = Measure(levels[i]));
            var r = new DifficultyReport();
            r.Write(rows);
            return r;
        }

        static Row Measure(LevelData data)
        {
            var target = WinTarget.For(data.number);
            var row = new Row { Number = data.number, Low = 100 };
            var stars = new List<string>();
            for (int d = 0; d < data.deals.Length; d++)
            {
                var level = LevelCodec.Decode(data, d);
                row.Tag = level.Tag;
                var s = new DealStats();
                s.Play(level, GamesPerBot, SeedOffset);
                row.Naive += s.Naive / data.deals.Length;
                row.Smart += s.Smart / data.deals.Length;
                row.Low = System.Math.Min(row.Low, s.Rate);
                row.High = System.Math.Max(row.High, s.Rate);
                if (s.Rate < target.Min - 5 || s.Rate > target.Max + 5) row.OffTarget++;
                stars.Add(level.Stock.Count == 0 ? "-" : level.TwoStars + "/" + level.ThreeStars);
            }
            row.Stars = string.Join(" ", stars);
            return row;
        }

        void Write(Row[] rows)
        {
            var sb = new StringBuilder();
            sb.Append("# Çətinlik cədvəli\n\n");
            sb.Append("Bu fayl avtomatik yaradılır: Unity-də **CardArrows > Balance report**. Əllə dəyişmə.\n\n");
            sb.Append("Hər paylamanı iki bot ").Append(GamesPerBot).Append(" dəfə oynayır (ilk cəhd, köməksiz). \"Ağılsız\" bot uyğun gələn istənilən kartı götürür, ");
            sb.Append("\"ağıllı\" bot irəli baxır, amma hərdən səhv edir. Orta = iki botun ortası.\n\n");
            Summary(sb, rows);
            sb.Append("\n## Səviyyələr\n\n\"Paylamalar\" ən çətin və ən asan paylamanın faizidir. Ulduz həddi 8 paylama üçün ayrıca yazılıb: 2 ulduz/3 ulduz üçün kolodada qalmalı kart sayı.\n\n");
            sb.Append("| Səviyyə | Nişan | Ağılsız | Ağıllı | Orta | Paylamalar | Ulduz həddləri |\n|---|---|---|---|---|---|---|\n");
            foreach (var r in rows)
            {
                sb.Append("| ").Append(r.Number).Append(" | ").Append(Name(r.Tag, r.Number)).Append(" | ").Append(P(r.Naive)).Append(" | ").Append(P(r.Smart));
                sb.Append(" | **").Append(P(r.Rate)).Append("** | ").Append(P(r.Low)).Append("–").Append(P(r.High)).Append(" | ").Append(r.Stars).Append(" |\n");
                DealsFarOff += r.OffTarget;
                if (!WinTarget.For(r.Number).Contains(r.Rate)) LevelsOffTarget.Add(r.Number);
            }
            Markdown = sb.ToString();
        }

        static void Summary(StringBuilder sb, Row[] rows)
        {
            sb.Append("| Qrup | Səviyyə sayı | Hədəf | Orta | Səviyyələr (ən az–ən çox) | Ağıllı botun üstünlüyü |\n|---|---|---|---|---|---|\n");
            for (int g = 0; g < 4; g++)
            {
                int n = 0;
                double sum = 0, low = 100, high = 0, gap = 0;
                var target = new WinTarget();
                string name = "";
                foreach (var r in rows)
                {
                    bool easy = r.Number <= LevelParams.LastEasyLevel;
                    if (g == 0 ? !easy : easy || (int)r.Tag != g - 1) continue;
                    n++; sum += r.Rate; gap += r.Smart - r.Naive;
                    low = System.Math.Min(low, r.Rate); high = System.Math.Max(high, r.Rate);
                    target = WinTarget.For(r.Number);
                    name = easy ? "1–10" : Name(r.Tag, r.Number);
                }
                if (n == 0) continue;
                sb.Append("| ").Append(name).Append(" | ").Append(n).Append(" | ").Append(P(target.Min)).Append("–").Append(P(target.Max)).Append(" | **");
                sb.Append(P(sum / n)).Append("** | ").Append(P(low)).Append("–").Append(P(high)).Append(" | +").Append(P(gap / n)).Append(" |\n");
            }
        }

        static string Name(LevelTag tag, int number)
        {
            return tag == LevelTag.Hard ? "Çətin" : tag == LevelTag.Extreme ? "Çox çətin" : number <= LevelParams.LastEasyLevel ? "asan" : "adi";
        }

        static string P(double v) { return v.ToString("0", CultureInfo.InvariantCulture) + "%"; }
    }
}
