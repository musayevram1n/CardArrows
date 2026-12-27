using System;
using System.Collections.Generic;
using System.Globalization;
using CardArrows.Meta;

namespace CardArrows.Services
{
    /// <summary>
    /// Stand-in for the App Store (M6): every purchase works at once and costs nothing, prices are the examples of the mockups.
    /// In the Editor the menu CardArrows > Mock switches the connection off.
    /// </summary>
    public sealed class MockIapService : IIapService
    {
        public const string OfflineSwitch = "CardArrows.MockOffline";
        const string KeyBought = "mock.bought.";

        readonly ISaveService _save;
        public MockIapService(ISaveService save) { _save = save; }

        /// <summary>For tests and previews.</summary>
        public bool Offline { get; set; }

        static readonly Dictionary<string, decimal> Dollars = new Dictionary<string, decimal>
        {
            { Products.NoAds, 4.99m }, { Products.Starter, 6.99m }, { Products.Coins500, 1.99m }, { Products.Coins1200, 3.99m }, { Products.Coins3000, 7.99m }
        };

        public string Price(string product) { return Dollars[product].ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " $"; }

        public void Buy(string product, Action<bool> onDone)
        {
            if (IsOffline) { onDone(false); return; }
            if (!Products.IsConsumable(product)) { _save.SetInt(KeyBought + product, 1); _save.Flush(); }
            onDone(true);
        }

        public void Restore(Action<string[]> onDone)
        {
            if (IsOffline) { onDone(null); return; }
            var list = new List<string>();
            foreach (var p in Dollars.Keys) if (_save.GetInt(KeyBought + p, 0) != 0) list.Add(p);
            onDone(list.ToArray());
        }

        bool IsOffline
        {
            get
            {
#if UNITY_EDITOR
                if (UnityEditor.EditorPrefs.GetBool(OfflineSwitch, false)) return true;
#endif
                return Offline;
            }
        }
    }
}
