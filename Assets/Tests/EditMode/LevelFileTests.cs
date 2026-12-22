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
        public void EveryShippedLevelIsValidAndSolvable()
        {
            foreach (var d in ReadFile().levels)
                Assert.IsNull(LevelValidator.FindProblem(LevelCodec.Decode(d)), "Level " + d.number);
        }

        [Test]
        public void CodecKeepsEveryDetail()
        {
            for (int n = 1; n <= 300; n++)
            {
                var a = LevelGenerator.Generate(n);
                var b = LevelCodec.Decode(LevelCodec.Encode(a));
                AssertSame(a, b);
            }
        }

        static void AssertSame(Level a, Level b)
        {
            string what = "Level " + a.Number;
            Assert.AreEqual(a.Number, b.Number, what);
            Assert.AreEqual(a.Seed, b.Seed, what);   // the fair stock uses the seed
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
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("7HU --/--", "8S", "", "00")));   // uneven rows
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("7HX", "8S", "", "00")));         // unknown arrow
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("7HU", "1S", "", "00")));         // unknown rank
            Assert.Throws<FormatException>(() => LevelCodec.Decode(Data("7HU --", "8S", "", "10")));      // step on an empty cell
            Assert.DoesNotThrow(() => LevelCodec.Decode(Data("7HU --", "8S", "", "00")));
        }

        [Test]
        public void ValidatorFindsAnUnsolvablePlan()
        {
            var level = LevelGenerator.Generate(4);
            Assert.IsNull(LevelValidator.FindProblem(level));
            level.Solution.RemoveAt(level.Solution.Count - 1);
            Assert.IsNotNull(LevelValidator.FindProblem(level));
        }

        static LevelData Data(string board, string top, string stock, string solution)
        {
            return new LevelData { number = 1, seed = 1, board = board, top = top, stock = stock, solution = solution };
        }
    }
}
