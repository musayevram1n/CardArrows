using System.Collections.Generic;
using System.IO;
using CardArrows.Balance;
using CardArrows.Core;
using CardArrows.Generation;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>A quick sample of docs/difficulty.md: the shipped deals still hit their targets (GDD 4.2).</summary>
    public class BalanceTests
    {
        [Test]
        public void SampleOfShippedLevelsIsInsideTheTarget()
        {
            var file = JsonUtility.FromJson<LevelFile>(File.ReadAllText(Path.Combine(Application.dataPath, "Resources", "levels.json")));
            var problems = new List<string>();
            foreach (int n in new[] { 1, 6, 10, 12, 15, 25, 42, 60, 87, 150, 230, 300 })
            {
                var target = WinTarget.For(n);
                double sum = 0;
                for (int d = 0; d < Level.DealCount; d++)
                {
                    var s = new DealStats();
                    s.Play(LevelCodec.Decode(file.levels[n - 1], d), 60, 40000000);
                    sum += s.Rate / Level.DealCount;
                }
                // About 1000 games per level: 4 points of random error are allowed.
                if (sum < target.Min - 4 || sum > target.Max + 4) problems.Add("level " + n + ": " + sum.ToString("0") + "%");
            }
            Assert.IsEmpty(problems, string.Join(", ", problems));
        }

        [Test]
        public void TheBotIsRepeatable()
        {
            var start = LevelGenerator.Generate(80).CreateState();
            for (uint seed = 0; seed < 20; seed++)
            {
                var a = new Bot(start, true, seed).Play();
                var b = new Bot(start, true, seed).Play();
                Assert.AreEqual(a.Won, b.Won);
                Assert.AreEqual(a.StockLeft, b.StockLeft);
                Assert.AreEqual(a.CardsLeft, b.CardsLeft);
            }
        }

        [Test]
        public void StarThresholdsAllowEveryResult()
        {
            var file = JsonUtility.FromJson<LevelFile>(File.ReadAllText(Path.Combine(Application.dataPath, "Resources", "levels.json")));
            foreach (var l in file.levels)
                for (int d = 0; d < l.deals.Length; d++)
                {
                    var level = LevelCodec.Decode(l, d);
                    if (level.Stock.Count == 0) continue;
                    Assert.IsTrue(1 <= level.TwoStars && level.TwoStars < level.ThreeStars, "Level " + l.number + ", deal " + (d + 1));
                }
        }
    }
}
