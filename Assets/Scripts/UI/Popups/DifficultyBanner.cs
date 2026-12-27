using System;
using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>11: ribbon at the start of a hard or very hard level. It goes away by itself, or with a tap.</summary>
    public static class DifficultyBanner
    {
        public const string Name = "Banner";
        const float Seconds = 1.6f, Fade = 0.3f;

        public static void Show(App app, int level, LevelTag tag, Action onEnd)
        {
            bool extreme = tag == LevelTag.Extreme;
            var root = Kit.Fill(app.Stage.Popups, Name);
            var dark = root.gameObject.AddComponent<Image>();
            dark.color = Theme.Hex(0x030814, 0.62f);
            var group = root.gameObject.AddComponent<CanvasGroup>();
            Action end = () => { if (root == null) return; Stage.Remove(root.gameObject); if (onEnd != null) onEnd(); };
            var b = root.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => end());

            var f = Frame.Create(app.Stage, root, Frame.Side.Screen);
            Kit.Pic(f, "Light", Shapes.Spot, 0, 330, 390, 190).color = extreme ? Theme.Hex(0xB3202A, 0.55f) : Theme.Hex(0xD9731A, 0.55f);
            Kit.Line(f, "Level", Localization.T("ui.level_caps", level), FontKind.SansBold, 17, Theme.Cream, 14, 326, 362, 24).Spaced(2);
            Parts.Ribbon(f, extreme, Localization.T(extreme ? "tag.extreme" : "tag.hard"), FontKind.Serif, 30, 23, 360, 344, 116);

            var pill = Kit.Slice(f, "Coins", Art.Ui("pill_v1"), 42f / 304f, 120, 492, 150, 42).rectTransform;
            string factor = "×" + Economy.CoinFactor(tag);
            float digits = DigitRow.Width(factor, 20), room = 150 - 24 - 26 - 16 - digits;
            var word = Kit.Line(pill, "Word", Localization.T("ui.coins_title"), FontKind.SansBold, 17, Color.white, 0, 0, room, 42);
            float w = Mathf.Min(room, word.GetPreferredValues(word.text, 9999, 0).x * 17 / word.fontSize), left = (150 - 26 - 16 - w - digits) / 2;
            Kit.Icon(pill, "Coin", UiIcon.Coin, left, 8, 26, 26);
            Kit.Place(word.rectTransform, left + 34, 0, w + 1, 42);
            DigitRow.Create(pill, "Factor", factor, 20, left + 42 + w, 11, false);

            app.Play(Anim.ScaleIn(f));
            app.Play(Anim.FadeOut(group, Seconds, Fade, end));
        }
    }
}
