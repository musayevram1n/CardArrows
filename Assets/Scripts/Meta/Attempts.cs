namespace CardArrows.Meta
{
    /// <summary>
    /// Which of a level's deals the player gets (GDD 3.0): every attempt uses the next one, 1 to 8 and around.
    /// An attempt counts from its first move, so opening a level and leaving again does not skip a deal.
    /// </summary>
    public sealed class Attempts
    {
        const string KeyDeal = "attempt.deal.";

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
    }
}
