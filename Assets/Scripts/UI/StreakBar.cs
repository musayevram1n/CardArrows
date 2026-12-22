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
            var back = UiFactory.RoundBox(parent, "Streak", Vector2.zero, Vector2.zero, Theme.ButtonDark);
            back.raycastTarget = false;
            UiFactory.Place(back.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), topCentre, new Vector2(Width, Height));
            var fill = UiFactory.RoundBox(back.transform, "Fill", Vector2.zero, Vector2.zero, Theme.StarOn);
            fill.raycastTarget = false;
            _fill = fill.rectTransform;
            _bonus = UiFactory.Label(back.transform, "Bonus", Vector2.zero, Vector2.one, "", 34, Color.white, TextAnchor.MiddleCenter);
            _bonus.fontStyle = FontStyle.Bold;
            _bonus.gameObject.AddComponent<Shadow>();
            _reward = UiFactory.IconImage(back.transform, "Reward", new Vector2(1, 0.5f), new Vector2(1, 0.5f), Icon.Coin, Theme.StarOn);
            _rewardIcon = _reward.rectTransform;
            _rewardIcon.sizeDelta = new Vector2(54, 54);
        }

        /// <param name="paid">Rewards of this level the player already has: they are not offered again.</param>
        public void Show(Streak s, int paid)
        {
            _fill.gameObject.SetActive(s.Fill > 0f);
            _fill.anchorMin = Vector2.zero;
            _fill.anchorMax = new Vector2(Mathf.Clamp01(s.Fill), 1f);
            _fill.offsetMin = new Vector2(Inset, Inset);
            _fill.offsetMax = new Vector2(-Inset, -Inset);
            int next = s.Fills + 1;
            _reward.enabled = next > paid && next <= Streak.MaxFills;
            _reward.sprite = Icons.Get(Streak.RewardOf(next) == StreakReward.Joker ? Icon.Star : Icon.Coin);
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
