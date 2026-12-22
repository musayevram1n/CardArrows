using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Meta
{
    public enum StreakReward { None, Coins, Joker }

    /// <summary>
    /// Streak bar and colour chain (GDD 2.8): every card taken without drawing gives a point, x2 if it has the suit of the
    /// table card, x1.5 if only the colour. Points are counted in halves, so everything stays a whole number.
    /// Drawing empties the bar. The first full bar of an attempt gives coins, the second a Joker.
    /// </summary>
    public sealed class Streak
    {
        public const int FirstLevel = 11;
        public const int CoinReward = 15;
        public const int MaxFills = 2;

        struct Snapshot { public int Points, Fills; }
        readonly Stack<Snapshot> _history = new Stack<Snapshot>();

        /// <summary>Half-points for a full bar. Follows the number of cards, so about 3 of 4 games fill it once
        /// and about 1 of 5 twice on every board size (measured with the bot).</summary>
        public readonly int Capacity;

        public Streak(int cardsOnBoard) { Capacity = cardsOnBoard + 2; }

        public static bool IsActiveAt(int level) { return level >= FirstLevel; }

        /// <summary>Half-points in the bar now, 0..Capacity.</summary>
        public int Points { get; private set; }
        /// <summary>Full bars in this attempt, 0..MaxFills.</summary>
        public int Fills { get; private set; }
        /// <summary>How full the bar is, 0..1. After the last reward it stays full.</summary>
        public float Fill { get { return Fills >= MaxFills ? 1f : (float)Points / Capacity; } }

        /// <summary>Half-points for taking this card from that table card: 2, 3 (same colour) or 4 (same suit). A joker has no suit.</summary>
        public static int PointsFor(FaceCard table, Card taken)
        {
            if (table.IsJoker) return 2;
            if (table.Suit == taken.Suit) return 4;
            return table.IsRedSuit == taken.IsRedSuit ? 3 : 2;
        }

        /// <summary>A card was taken. Returns the reward of the bar that became full, if any.</summary>
        public StreakReward Take(FaceCard table, Card taken)
        {
            Remember();
            if (Fills >= MaxFills) return StreakReward.None;
            Points += PointsFor(table, taken);
            if (Points < Capacity) return StreakReward.None;
            Points -= Capacity;
            return RewardOf(++Fills);
        }

        public void Draw() { Remember(); Points = 0; }

        /// <summary>A joker changes the table card but not the streak.</summary>
        public void Joker() { Remember(); }

        /// <summary>Back to the state before the last move.</summary>
        public void Undo()
        {
            if (_history.Count == 0) return;
            var s = _history.Pop();
            Points = s.Points;
            Fills = s.Fills;
        }

        public static StreakReward RewardOf(int fill) { return fill == 1 ? StreakReward.Coins : fill == 2 ? StreakReward.Joker : StreakReward.None; }

        void Remember() { _history.Push(new Snapshot { Points = Points, Fills = Fills }); }

        // ---------- each reward only once per level ----------

        const string KeyPaid = "streak.paid.";

        /// <summary>How many of the level's rewards the player already got.</summary>
        public static int Paid(ISaveService save, int level) { return save.GetInt(KeyPaid + level, 0); }

        /// <summary>Pays the reward of this fill, unless the player got it before (Undo or another attempt). True if paid.</summary>
        public static bool TryPay(Progress progress, Boosters boosters, int level, int fill)
        {
            if (fill != Paid(progress.Save, level) + 1 || fill > MaxFills) return false;
            progress.Save.SetInt(KeyPaid + level, fill);
            if (RewardOf(fill) == StreakReward.Coins) progress.AddCoins(CoinReward); else boosters.Add(BoosterType.Joker, 1);
            progress.Save.Flush();
            return true;
        }
    }
}
