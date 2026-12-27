using System;
using CardArrows.Core;

namespace CardArrows.Meta
{
    /// <summary>Result of recording a win.</summary>
    public struct WinReward
    {
        public int Coins;          // total coins added
        public bool FirstWin;
        public bool CityCompleted; // first time the last level of a city was won
    }

    /// <summary>Player progress: unlocked levels, best stars per level, coins. Saved through ISaveService.</summary>
    public sealed class Progress
    {
        public const string KeyUnlocked = "progress.unlocked";
        const string KeyCoins = "progress.coins";
        const string KeyStars = "progress.stars.";

        readonly ISaveService _save;

        public Progress(ISaveService save) { _save = save; }

        public ISaveService Save { get { return _save; } }

        /// <summary>Highest level the player may play (1 at first start).</summary>
        public int HighestUnlocked { get { return Math.Max(1, _save.GetInt(KeyUnlocked, 1)); } }

        /// <summary>The level the player is at: the highest unlocked one, or the last level when everything is won.</summary>
        public int CurrentLevel { get { return Math.Min(HighestUnlocked, Cities.TotalLevels); } }

        /// <summary>The city of the menus: the one of the current level.</summary>
        public int CurrentCity { get { return Cities.IndexOf(CurrentLevel); } }

        /// <summary>Stars collected in a city, at most 60.</summary>
        public int StarsInCity(int cityIndex)
        {
            int sum = 0;
            for (int level = Cities.FirstLevel(cityIndex); level <= Cities.LastLevel(cityIndex); level++) sum += GetStars(level);
            return sum;
        }

        /// <summary>Levels won in a city, 0 to 20.</summary>
        public int WonInCity(int cityIndex)
        {
            return Math.Max(0, Math.Min(Economy.LevelsPerCity, HighestUnlocked - Cities.FirstLevel(cityIndex)));
        }

        /// <summary>True only the first time it is asked for this thing, for explanations that are shown once.</summary>
        public bool IsFirstTime(string thing)
        {
            if (_save.GetInt("seen." + thing, 0) != 0) return false;
            _save.SetInt("seen." + thing, 1);
            _save.Flush();
            return true;
        }

        public bool IsUnlocked(int level) { return level >= 1 && level <= HighestUnlocked; }

        public int Coins { get { return _save.GetInt(KeyCoins, Economy.StartCoins); } }

        public int GetStars(int level) { return _save.GetInt(KeyStars + level, 0); }

        public void AddCoins(int amount) { _save.SetInt(KeyCoins, Math.Max(0, Coins + amount)); }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Coins < amount) return false;
            _save.SetInt(KeyCoins, Coins - amount);
            return true;
        }

        /// <summary>
        /// Stores a win. The full reward is paid on the first win; replays pay only for new stars,
        /// so an easy level cannot be farmed for coins.
        /// </summary>
        public WinReward RecordWin(int level, int stars)
        {
            stars = Math.Max(1, Math.Min(3, stars));
            int old = GetStars(level);
            var tag = LevelTags.Of(level);
            var r = new WinReward { FirstWin = old == 0 };

            if (old == 0) r.Coins = Economy.WinCoins(stars, tag);
            else if (stars > old) r.Coins = Economy.WinCoins(stars, tag) - Economy.WinCoins(old, tag);

            if (r.FirstWin && level % Economy.LevelsPerCity == 0)
            {
                r.CityCompleted = true;
                r.Coins += Economy.CityCompleteBonus;
            }

            if (stars > old) _save.SetInt(KeyStars + level, stars);
            if (level + 1 > HighestUnlocked) _save.SetInt(KeyUnlocked, level + 1);
            AddCoins(r.Coins);
            _save.Flush();
            return r;
        }
    }
}
