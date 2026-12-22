namespace CardArrows.Meta
{
    /// <summary>
    /// Attempts and losses per level. Which of a level's deals the player gets (GDD 3.0): every attempt uses the next one, 1 to 8 and around.
    /// An attempt counts from its first move, so opening a level and leaving again does not skip a deal.
    /// </summary>
    public sealed class Attempts
    {
        const string KeyDeal = "attempt.deal.";
        const string KeyLosses = "attempt.losses.";
        /// <summary>After this many losses in a row on one level the next attempt starts with an offer (GDD 6.3 b).</summary>
        public const int LossesForOffer = 3;

        readonly ISaveService _save;

        public Attempts(ISaveService save) { _save = save; }

        /// <summary>0-based deal for the next (or not yet started) attempt.</summary>
        public int NextDeal(int level, int dealCount)
        {
            int d = _save.GetInt(KeyDeal + level, 0);
            return d < 0 ? 0 : d % dealCount;
        }

        /// <summary>Call at the first move: the following attempt gets the next deal.</summary>
        public void Start(int level, int dealCount)
        {
            _save.SetInt(KeyDeal + level, (NextDeal(level, dealCount) + 1) % dealCount);
            _save.Flush();
        }

        /// <summary>Losses in a row on this level since the last win or the last offer.</summary>
        public int Losses(int level) { return _save.GetInt(KeyLosses + level, 0); }
        public bool OffersHeadStart(int level) { return Losses(level) >= LossesForOffer; }

        public void RecordLoss(int level) { SetLosses(level, Losses(level) + 1); }
        /// <summary>The player went on after losing: that was no real loss.</summary>
        public void TakeBackLoss(int level) { SetLosses(level, System.Math.Max(0, Losses(level) - 1)); }
        /// <summary>After a win, and after the offer was answered (yes or no).</summary>
        public void ClearLosses(int level) { SetLosses(level, 0); }

        void SetLosses(int level, int n) { _save.SetInt(KeyLosses + level, n); _save.Flush(); }
    }
}
