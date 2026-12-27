using System;

namespace CardArrows.Services
{
    /// <summary>The App Store (GDD 7.2). The real one comes with M6.</summary>
    public interface IIapService
    {
        /// <summary>The price as the store writes it in the player's country and currency.</summary>
        string Price(string product);
        /// <summary>Calls onDone(true) when the product was paid.</summary>
        void Buy(string product, Action<bool> onDone);
        /// <summary>Calls onDone with the products this Apple account bought before; null = no connection.</summary>
        void Restore(Action<string[]> onDone);
    }
}
