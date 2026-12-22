using System;
using System.IO;
using CardArrows.Generation;
using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>The shipped levels.json: complete, valid, and read back exactly as it was written.</summary>
    public class LevelFileTests
    {
        static LevelFile ReadFile()
        {
            string path = Path.Combine(Application.dataPath, "Resources", "levels.json");
            return JsonUtility.FromJson<LevelFile>(File.ReadAllText(path));
        }

        [Test]
        public void HasEveryLevelOnceInOrder()
        {
            var file = ReadFile();
            Assert.AreEqual(LevelFile.CurrentVersion, file.version);
            Assert.AreEqual(Cities.TotalLevels, file.levels.Length);
            for (int i = 0; i < file.levels.Length; i++) Assert.AreEqual(i + 1, file.levels[i].number);
        }

        [Test]
        public void EveryShippedDealIsValidAndSolvable()
        {
            foreach (var d in ReadFile().levels)
            {
                Assert.AreEqual(Level.DealCount, d.deals.Length, "Level " + d.number);
                for (int i = 0; i < d.deals.Length; i++)
                    Assert.IsNull(LevelValidator.FindProblem(LevelCodec.Decode(d, i)), "Level " + d.number + ", deal " + (i + 1));
            }
        }

        [Test]
        public void CodecKeepsEveryDetail()
        {
            for (int n = 1; n <= 300; n += 3)
            {
                var a = LevelGenerator.Generate(n);
                a.TwoStars = 1; a.ThreeStars = 3;
                AssertSame(a, LevelCodec.Decode(LevelCodec.Encode(new[] { a }), 0));
            }
        }

        static void AssertSame(Level a, Level b)
        {
            string what = "Level " + a.Number;
            Assert.AreEqual(a.Number, b.Number, what);
            Assert.AreEqual(a.Seed, b.Seed, what);   // the hidden luck uses the seed
            Assert.AreEqual(a.Tag, b.Tag, what);
            Assert.AreEqual(a.TwoStars, b.TwoStars, what);
            Assert.AreEqual(a.ThreeStars, b.ThreeStars, what);
            Assert.AreEqual(a.Top, b.Top, what);
            CollectionAssert.AreEqual(a.Stock, b.Stock, what);
            CollectionAssert.AreEqual(a.Solution, b.Solution, what);
            Assert.AreEqual(a.Board.Cols, b.Board.Cols, what);
            Assert.AreEqual(a.Board.Rows, b.Board.Rows, what);
            Assert.AreEqual(a.Board.Mask, b.Board.Mask, what);
            for (int y = 0; y < a.Board.Rows; y++)
                for (int x = 0; x < a.Board.Cols; x++)
                    if (a.Board.Has(x, y)) Assert.AreEqual(a.Board.Get(x, y), b.Board.Get(x, y), what);
        }

        [Test]
        public void BrokenDataIsRefused()
        {
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("#./.", "7HU", "8S", "00"), 0));    // uneven rows
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("#", "7HX", "8S", "00"), 0));       // unknown arrow
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("#", "7HU", "1S", "00"), 0));       // unknown rank
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("#.", "7HU", "8S", "10"), 0));      // step on an empty cell
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("##", "7HU", "8S", "00"), 0));      // too few cards
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("#.", "7HU", "8S", "00"), 1));      // no such deal
            Assert.DoesNotThrow(() => LevelCodec.Decode(Data("#.", "7HU", "8S", "00"), 0));
        }

        [Test]
        public void ValidatorFindsAnUnsolvablePlan()
        {
            var level = LevelGenerator.Generate(4);
            Assert.IsNull(LevelValidator.FindProblem(level));
            level.Solution.RemoveAt(level.Solution.Count - 1);
            Assert.IsNotNull(LevelValidator.FindProblem(level));
        }

        static LevelData Data(string form, string cards, string top, string solution)
        {
            return new LevelData { number = 1, tag = "normal", form = form,
                deals = new[] { new DealData { seed = 1, cards = cards, top = top, stock = "", solution = solution } } };
        }
    }
}
