namespace CardArrows.Meta
{
    /// <summary>What the player bought. The shop comes with M3; until then nothing sets these flags in the game.</summary>
    public sealed class Purchases
    {
        const string KeyRemoveAds = "purchase.remove_ads";

        readonly ISaveService _save;
        public Purchases(ISaveService save) { _save = save; }

        /// <summary>"Remove ads": gifts that others get for an ad, like +2 cards after 3 losses, are free (GDD 6.3 b).</summary>
        public bool RemoveAds
        {
            get { return _save.GetInt(KeyRemoveAds, 0) != 0; }
            set { _save.SetInt(KeyRemoveAds, value ? 1 : 0); _save.Flush(); }
        }
    }
}
