using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CardArrows.Generation;

namespace CardArrows.Balance
{
    /// <summary>Makes the content of levels.json: balances every level, checks what the game will read, and writes the text.</summary>
    public static class Baker
    {
        /// <param name="threads">Levels made at the same time; the result does not depend on it.</param>
        /// <param name="onLevelDone">Called from worker threads with the number of finished levels.</param>
        public static LevelData[] BakeAll(int total, int threads, Action<int> onLevelDone = null)
        {
            var levels = new LevelData[total];
            int done = 0;
            Parallel.For(0, total, new ParallelOptions { MaxDegreeOfParallelism = threads }, i =>
            {
                levels[i] = Bake(i + 1);
                int n = Interlocked.Increment(ref done);
                if (onLevelDone != null) onLevelDone(n);
            });
            return levels;
        }

        static LevelData Bake(int number)
        {
            var data = LevelCodec.Encode(Tuner.Tune(number));
            for (int d = 0; d < data.deals.Length; d++)
            {
                string problem = LevelValidator.FindProblem(LevelCodec.Decode(data, d));
                if (problem != null) throw new InvalidOperationException("Level " + number + ", deal " + (d + 1) + ": " + problem);
            }
            return data;
        }

        /// <summary>JSON text of the file, one deal per line (readable diffs). No value needs escaping.</summary>
        public static string ToJson(LevelData[] levels)
        {
            var sb = new StringBuilder();
            sb.Append("{\"version\":").Append(LevelFile.CurrentVersion).Append(",\"levels\":[\n");
            for (int i = 0; i < levels.Length; i++)
            {
                var l = levels[i];
                sb.Append("{\"number\":").Append(l.number).Append(",\"tag\":\"").Append(l.tag).Append("\",\"form\":\"").Append(l.form).Append("\",\"deals\":[\n");
                for (int k = 0; k < l.deals.Length; k++)
                {
                    var d = l.deals[k];
                    sb.Append("{\"seed\":").Append(d.seed);
                    Text(sb, "cards", d.cards); Text(sb, "top", d.top); Text(sb, "stock", d.stock); Text(sb, "solution", d.solution);
                    sb.Append(",\"stars2\":").Append(d.stars2).Append(",\"stars3\":").Append(d.stars3);
                    sb.Append(k < l.deals.Length - 1 ? "},\n" : "}\n");
                }
                sb.Append(i < levels.Length - 1 ? "]},\n" : "]}\n");
            }
            return sb.Append("]}\n").ToString();
        }

        static void Text(StringBuilder sb, string name, string value)
        {
            sb.Append(",\"").Append(name).Append("\":\"").Append(value).Append('"');
        }
    }
}
