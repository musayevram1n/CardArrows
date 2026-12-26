using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Streak bar in the top panel (GDD 2.8): how full it is, the last chain bonus and the next reward.</summary>
    public sealed class StreakBar
    {
        const float Width = 380f, Height = 46f, Inset = 6f;
        readonly RectTransform _fill, _rewardIcon;
        readonly Image _reward;
        readonly Text _bonus;

        public StreakBar(Transform parent, Vector2 topCentre)
        {
            // a visible gold-rimmed track, so the reward at its end reads as part of the bar, not as a second coin counter
            var rim = UiFactory.RoundBox(parent, "Streak", Vector2.zero, Vector2.zero, Theme.BadgeRim);
            rim.raycastTarget = false;
            UiFactory.Place(rim.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), topCentre - new Vector2(RewardRoom / 2, 0), new Vector2(Width - RewardRoom, Height));
            var back = UiFactory.RoundBox(rim.transform, "Track", Vector2.zero, Vector2.one, Theme.TrackDark);
            back.raycastTarget = false;
            back.rectTransform.offsetMin = new Vector2(3, 3);
            back.rectTransform.offsetMax = new Vector2(-3, -3);
            var fill = UiFactory.RoundBox(back.transform, "Fill", Vector2.zero, Vector2.zero, Theme.StarOn);
            fill.raycastTarget = false;
            _fill = fill.rectTransform;
            _bonus = UiFactory.Label(back.transform, "Bonus", Vector2.zero, Vector2.one, "", 34, Color.white, TextAnchor.MiddleCenter);
            _bonus.fontStyle = FontStyle.Bold;
            _bonus.gameObject.AddComponent<Shadow>();
            // the next reward right of the track: its icon with the amount ("+15" coins, "+1" Joker)
            _reward = UiFactory.ArtIcon(back.transform, "Reward", new Vector2(1, 0.5f), new Vector2(1, 0.5f), UiIcon.Coin);
            _rewardIcon = _reward.rectTransform;
            _rewardIcon.sizeDelta = new Vector2(54, 54);
            _rewardIcon.anchoredPosition = new Vector2(8 + 27, 0);
            _amount = UiFactory.Label(_rewardIcon, "Amount", new Vector2(1, 0), new Vector2(1, 1), "", 32, Color.white, TextAnchor.MiddleLeft);
            _amount.fontStyle = FontStyle.Bold;
            _amount.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
            UiFactory.Place(_amount.rectTransform, new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(2, 0), new Vector2(RewardRoom - 64, 54));
        }

        const float RewardRoom = 130f;   // right of the track: reward icon and amount
        readonly Text _amount;

        /// <param name="paid">Rewards of this level the player already has: they are not offered again.</param>
        public void Show(Streak s, int paid)
        {
            _fill.gameObject.SetActive(s.Fill > 0f);
            _fill.anchorMin = Vector2.zero;
            _fill.anchorMax = new Vector2(Mathf.Clamp01(s.Fill), 1f);
            _fill.offsetMin = new Vector2(Inset, Inset);
            _fill.offsetMax = new Vector2(-Inset, -Inset);
            int next = s.Fills + 1;
            bool shown = next > paid && next <= Streak.MaxFills;
            bool joker = Streak.RewardOf(next) == StreakReward.Joker;
            _reward.enabled = shown;
            _reward.sprite = Art.IconSprite(joker ? UiIcon.Joker : UiIcon.Coin);
            _amount.text = shown ? "+" + (joker ? 1 : Streak.CoinReward) : "";
        }

        /// <summary>"x2" / "x1.5" of the last card, or empty.</summary>
        public void ShowBonus(int points)
        {
            _bonus.text = points == 4 ? Localization.T("streak.x2") : points == 3 ? Localization.T("streak.x15") : "";
        }

        /// <summary>The reward icon (it pops when the reward is paid).</summary>
        public Transform RewardIcon { get { return _rewardIcon; } }
    }
}
