using System.Collections.Generic;

namespace CardArrows.Meta
{
    public enum BoosterType { Hint, Joker, Undo }

    /// <summary>Booster inventory, unlocks and prices from GDD 6.2. Counts are saved with the progress.</summary>
    public sealed class Boosters
    {
        public static readonly BoosterType[] All = { BoosterType.Hint, BoosterType.Joker, BoosterType.Undo };

        readonly Progress _progress;

        public Boosters(Progress progress) { _progress = progress; }

        public static int UnlockLevel(BoosterType t)
        {
            switch (t) { case BoosterType.Hint: return 5; case BoosterType.Joker: return 10; default: return 15; }
        }

        public static int FreeAmount(BoosterType t)
        {
            switch (t) { case BoosterType.Hint: return 3; case BoosterType.Joker: return 2; default: return 3; }
        }

        public static int Price(BoosterType t)
        {
            switch (t) { case BoosterType.Hint: return 60; case BoosterType.Joker: return 90; default: return 40; }
        }

        public static bool IsUnlockedAt(BoosterType t, int level) { return level >= UnlockLevel(t); }

        public int Count(BoosterType t) { return _progress.Save.GetInt(CountKey(t), 0); }

        /// <summary>
        /// Gives the free boosters once, the first time the player reaches the unlock level.
        /// Returns the boosters that were unlocked just now (for a short message).
        /// </summary>
        public List<BoosterType> GrantUnlocks(int level)
        {
            var fresh = new List<BoosterType>();
            foreach (var t in All)
            {
                if (!IsUnlockedAt(t, level)) continue;
                string k = "booster.granted." + t;
                if (_progress.Save.GetInt(k, 0) != 0) continue;
                _progress.Save.SetInt(k, 1);
                _progress.Save.SetInt(CountKey(t), Count(t) + FreeAmount(t));
                fresh.Add(t);
            }
            if (fresh.Count > 0) _progress.Save.Flush();
            return fresh;
        }

        /// <summary>True if the player can use one now: has one, or enough coins to buy one.</summary>
        public bool CanAfford(BoosterType t) { return Count(t) > 0 || _progress.Coins >= Price(t); }

        /// <summary>Uses one from the inventory, or buys one with coins if none are left.</summary>
        public bool TryConsume(BoosterType t)
        {
            int c = Count(t);
            if (c > 0) _progress.Save.SetInt(CountKey(t), c - 1);
            else if (!_progress.TrySpend(Price(t))) return false;
            _progress.Save.Flush();
            return true;
        }

        public void Add(BoosterType t, int amount) { _progress.Save.SetInt(CountKey(t), Count(t) + amount); }

        static string CountKey(BoosterType t) { return "booster.count." + t; }
    }
}
