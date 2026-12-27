using System.Collections.Generic;

namespace CardArrows.Meta
{
    /// <summary>What the player owns, and what a purchase gives (GDD 7.2).</summary>
    public sealed class Purchases
    {
        /// <summary>The Starter pack is offered when this level was won.</summary>
        public const int StarterLevel = 15;
        const string KeyRemoveAds = "purchase.remove_ads", KeyStarterShown = "starter.shown", KeyStarterBought = "starter.bought";

        readonly ISaveService _save;
        public Purchases(ISaveService save) { _save = save; }

        /// <summary>"No Ads": gifts that others get for an ad, like +2 cards after 3 losses, are free (GDD 6.3 b).</summary>
        public bool RemoveAds
        {
            get { return _save.GetInt(KeyRemoveAds, 0) != 0; }
            set { _save.SetInt(KeyRemoveAds, value ? 1 : 0); _save.Flush(); }
        }

        /// <summary>Gives the player what was paid.</summary>
        public void Deliver(string product, Progress progress, Boosters boosters)
        {
            if (Products.HasNoAds(product)) RemoveAds = true;
            progress.AddCoins(Products.CoinsIn(product));
            if (product == Products.Starter)
            {
                _save.SetInt(KeyStarterBought, 1);
                boosters.Add(BoosterType.Hint, Products.StarterHints);
                boosters.Add(BoosterType.Joker, Products.StarterJokers);
            }
            _save.Flush();
        }

        /// <summary>Only "No Ads" comes back, also from the Starter pack. Coins and helpers do not.</summary>
        /// <returns>False when there was nothing to bring back.</returns>
        public bool Restore(IEnumerable<string> products)
        {
            bool found = false;
            foreach (var p in products)
            {
                if (Products.HasNoAds(p)) found = true;
                if (p == Products.Starter) _save.SetInt(KeyStarterBought, 1);
            }
            if (found) RemoveAds = true;
            return found;
        }

        /// <summary>One Starter pack per player, from level 15 on, and not for owners of "No Ads".</summary>
        public bool HasStarterOffer(Progress progress)
        {
            return progress.HighestUnlocked > StarterLevel && !RemoveAds && _save.GetInt(KeyStarterBought, 0) == 0;
        }

        /// <summary>True once in the life of a player: the Starter pack opens as a popup.</summary>
        public bool TakeStarterPopup(Progress progress)
        {
            if (!HasStarterOffer(progress) || _save.GetInt(KeyStarterShown, 0) != 0) return false;
            _save.SetInt(KeyStarterShown, 1);
            _save.Flush();
            return true;
        }
    }
}
