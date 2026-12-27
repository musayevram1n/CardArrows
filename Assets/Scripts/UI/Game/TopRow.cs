using System;
using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The upper part of the game screen: home, title, restart; under them lives, streak bar with its next reward, and coins.</summary>
    public sealed class TopRow
    {
        const float Hearts = 16, HeartGap = 2;

        /// <summary>Everything below the title; hidden on small phones while a message is shown.</summary>
        public CanvasGroup Second { get; private set; }
        public CoinPill Coins { get; private set; }
        public Image[] Lives { get; private set; }
        /// <summary>Coin or Joker with its amount; it pops when the reward is paid.</summary>
        public RectTransform Reward { get; private set; }

        RectTransform _fill;
        Image _rewardIcon;
        TextMeshProUGUI _rewardText;
        string _amount = "";

        /// <param name="streak">False on levels without streak rewards: no bar.</param>
        public TopRow(RectTransform area, GameLayout l, string title, bool streak, Action onHome, Action onRestart)
        {
            float side = l.TitleHeight, icon = l.Small ? 23 : 27, y = l.TitleY;
            Parts.IconButton(area, "Home", UiIcon.Home, 16, y, side, icon, onHome);
            Parts.TitlePlate(area, title, l.Width / 2 - 111, y, 222, side, l.Small ? 19 : 21);
            Parts.IconButton(area, "Restart", UiIcon.Restart, l.Width - 16 - side, y, side, icon, onRestart);

            var row = Kit.Rect(area, "Second", 0, l.RowY, l.Width, GameLayout.RowHeight);
            Second = row.gameObject.AddComponent<CanvasGroup>();
            Second.blocksRaycasts = false;
            Lives = new Image[GameState.StartLives];
            float heart = l.Small ? 24 : 26;
            for (int i = 0; i < Lives.Length; i++) Lives[i] = Kit.Icon(row, "Heart" + i, UiIcon.HeartRed, Hearts + i * (heart + HeartGap), l.Small ? 5 : 4, heart, heart);
            Coins = CoinPill.Game(row, l.Width - 16 - 98, 0);
            if (streak) BuildStreak(row, l);
        }

        void BuildStreak(RectTransform row, GameLayout l)
        {
            float x = l.Small ? 96 : 104, w = l.Small ? 94 : 102;
            _fill = Parts.ProgressBar(row, "Streak", 0, x, 8, w, 18);
            var chip = Kit.Round(row, "Reward", Theme.ChipDark, 12, x + w + 5, 5, 60, 24);
            Reward = chip.rectTransform;
            _rewardIcon = Kit.Icon(chip.transform, "Icon", UiIcon.Coin, 0, 3, 18, 18);
            _rewardText = Kit.Line(chip.transform, "Amount", "", FontKind.SansBold, 13, Theme.GoldLight, 0, 0, 40, 24);
        }

        public bool HasStreak { get { return _fill != null; } }
        /// <summary>True while the bar shows some gold (for tests).</summary>
        public bool StreakFilled { get { return _fill != null && _fill.gameObject.activeSelf; } }

        public void ShowLives(int lives)
        {
            for (int i = 0; i < Lives.Length; i++) Lives[i].sprite = Art.IconSprite(i < lives ? UiIcon.HeartRed : UiIcon.HeartEmpty);
        }

        /// <param name="paid">Rewards of this level the player already has: they are not offered again.</param>
        public void ShowStreak(Streak s, int paid)
        {
            Parts.SetFill(_fill, s.Fill);
            int next = Mathf.Max(s.Fills, paid) + 1;
            bool joker = Streak.RewardOf(next) == StreakReward.Joker;
            Reward.gameObject.SetActive(next <= Streak.MaxFills);
            _rewardIcon.sprite = Art.IconSprite(joker ? UiIcon.Joker : UiIcon.Coin);
            _amount = "+" + (joker ? 1 : Streak.CoinReward);
            ShowInChip(_amount, true);
        }

        /// <summary>Shows for a moment that a card counted x2 or x1.5.</summary>
        public IEnumerator ShowBonus(int halfPoints)
        {
            if (halfPoints < 3 || !Reward.gameObject.activeSelf) yield break;
            ShowInChip(Localization.T(halfPoints == 4 ? "streak.x2" : "streak.x15"), false);
            yield return new WaitForSecondsRealtime(0.9f);
            if (_rewardText != null) ShowInChip(_amount, true);
        }

        void ShowInChip(string text, bool icon)
        {
            _rewardText.text = text;
            _rewardIcon.gameObject.SetActive(icon);
            float t = Mathf.Min(38, _rewardText.GetPreferredValues(text, 999, 0).x * 13f / _rewardText.fontSize), all = t + (icon ? 21 : 0), left = (60 - all) / 2;
            Kit.Place(_rewardIcon.rectTransform, left, 3, 18, 18);
            Kit.Place(_rewardText.rectTransform, left + all - t, 0, t + 1, 24);
        }
    }
}
