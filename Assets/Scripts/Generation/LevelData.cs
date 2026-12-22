using System;

namespace CardArrows.Generation
{
    /// <summary>
    /// One level as stored in Resources/levels.json: the fixed form plus its deals (GDD 3.0).
    /// Form: rows separated by "/", "#" = cell with a card, "." = empty cell.
    /// Field names are the JSON keys; do not rename them.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int number;
        public string tag;     // "normal", "hard" or "extreme"
        public string form;
        public DealData[] deals;
    }

    /// <summary>
    /// One deal. Card = rank + suit (A 2..9 T J Q K, S H D C); board card = card + arrow (U R D L).
    /// cards: the board cards in reading order of the form. Solution: "D" = draw, "xy" = take the card in column x, row y.
    /// </summary>
    [Serializable]
    public sealed class DealData
    {
        public uint seed;
        public string cards;
        public string top;
        public string stock;
        public string solution;
        public int stars2;     // stock cards left for 2 stars
        public int stars3;     // stock cards left for 3 stars
    }

    /// <summary>The whole levels.json file.</summary>
    [Serializable]
    public sealed class LevelFile
    {
        public const int CurrentVersion = 2;
        public int version;
        public LevelData[] levels;
    }
}
