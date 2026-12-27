using System;
using System.Collections.Generic;
using CardArrows.Generation;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Gives the pre-made levels of Resources/levels.json (GDD 3.3).
    /// If a level is missing or broken, it is generated instead, so the player can always play.
    /// </summary>
    public static class LevelLibrary
    {
        public const string ResourceName = "levels";

        static Dictionary<int, LevelData> _levels;

        /// <summary>Number of pre-made levels.</summary>
        public static int Count { get { EnsureLoaded(); return _levels.Count; } }

        /// <param name="deal">0-based, below Level.DealCount.</param>
        public static Level Get(int number, int deal)
        {
            Level level;
            if (TryGetBaked(number, deal, out level)) return level;
            Debug.LogWarning("[CardArrows] Level " + number + ", deal " + (deal + 1) + " is not in levels.json; generating it.");
            return LevelGenerator.Generate(number, LevelParams.ForLevel(number), LevelGenerator.DealSeed(number, deal));
        }

        public static bool TryGetBaked(int number, int deal, out Level level)
        {
            EnsureLoaded();
            level = null;
            LevelData data;
            if (!_levels.TryGetValue(number, out data)) return false;
            try { level = LevelCodec.Decode(data, deal); return true; }
            catch (FormatException e) { Debug.LogError("[CardArrows] " + e.Message); return false; }
        }

        /// <summary>Reads the file now, so that the first level opens without a pause.</summary>
        public static void Warm() { EnsureLoaded(); }

        /// <summary>Forgets the loaded file (the level baker calls it after writing a new one).</summary>
        public static void Reload() { _levels = null; }

        static void EnsureLoaded()
        {
            if (_levels != null) return;
            _levels = new Dictionary<int, LevelData>();
            var asset = Resources.Load<TextAsset>(ResourceName);
            if (asset == null) return;
            LevelFile file = null;
            try { file = JsonUtility.FromJson<LevelFile>(asset.text); }
            catch (ArgumentException e) { Debug.LogError("[CardArrows] levels.json is not valid JSON: " + e.Message); }
            if (file == null || file.levels == null) return;
            if (file.version != LevelFile.CurrentVersion)
            {
                Debug.LogError("[CardArrows] levels.json has version " + file.version + ", expected " + LevelFile.CurrentVersion + ".");
                return;
            }
            foreach (var d in file.levels) _levels[d.number] = d;
        }
    }
}
