using System;

namespace CardArrows.Generation
{
    /// <summary>
    /// One level as stored in Resources/levels.json. Short text codes keep the file small and readable:
    /// card = rank + suit (A 2..9 T J Q K, S H D C), board card = card + arrow (U R D L), "--" = empty cell.
    /// Board rows are separated by "/". Solution: "D" = draw, "xy" = take the card in column x, row y.
    /// Field names are the JSON keys; do not rename them.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int number;
        public uint seed;
        public string board;
        public string top;
        public string stock;
        public string solution;
    }

    /// <summary>The whole levels.json file.</summary>
    [Serializable]
    public sealed class LevelFile
    {
        public const int CurrentVersion = 1;
        public int version;
        public LevelData[] levels;
    }
}
