using System;
using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>09: explains a helper that was unlocked, or a kind of card the player sees for the first time (GDD 4.3).</summary>
    public static class NewPopup
    {
        public const string Name = "New";
        const float CardWidth = 64;

        public static Popup Helper(App app, BoosterType type, Action onClose)
        {
            string key = type.ToString().ToLowerInvariant();
            var p = Popup.Open(app.Stage, Name, Localization.T("helper.title"));
            var top = p.Content.Box("Icon", 120, 104);
            Kit.Pic(Kit.Rect(top, "Glow", 0, 0, 120, 104), Shapes.Spot).color = new Color(Theme.GoldLight.r, Theme.GoldLight.g, Theme.GoldLight.b, 0.4f);
            Kit.Icon(top, "Picture", type == BoosterType.Hint ? UiIcon.Hint : type == BoosterType.Joker ? UiIcon.Joker : UiIcon.Undo, 14, 6, 92, 92);
            p.Content.Text("Title", Localization.T("booster." + key), FontKind.Serif, 26, 34, Theme.GoldLight);
            p.Content.Text("Info", Localization.T("helper." + key), FontKind.Sans, 16, 22.4f, Theme.Cream, 4);

            Example(p, 16, left =>
            {
                if (type == BoosterType.Joker) left.ShowTable(new FaceCard(7, 1)); else left.ShowBoard(new Card(8, 0, Direction.Up), false);
            }, right =>
            {
                if (type == BoosterType.Joker) { right.ShowTable(FaceCard.Joker()); Light(right.Rect); }
                else if (type == BoosterType.Hint) { right.ShowBoard(new Card(8, 0, Direction.Up), false); right.AddGlow(false); }
                else right.ShowBoard(new Card(8, 0, Direction.Up), false);
            }, type == BoosterType.Undo, type != BoosterType.Joker);

            string gift = Localization.T("helper.gift_" + key, Boosters.FreeAmount(type));
            var chip = p.Content.Box("Gift", 306, 32, 18);
            var t = Kit.Line(chip, "Label", gift, FontKind.SansBold, 14, Color.white, 17, 0, 272, 32);
            float w = Mathf.Min(306, t.GetPreferredValues(t.text, 9999, 0).x * 14 / t.fontSize + 35), x = (306 - w) / 2;
            var ground = Kit.Slice(chip, "Ground", Shapes.Rounded(16), 1f, x, 0, w, 32);
            ground.color = Theme.Hex(0x1E8A55, 0.28f);
            var rim = Kit.Slice(chip, "Rim", Shapes.Ring(16, 1), 1f, x, 0, w, 32);
            rim.color = Theme.Hex(0x34B676);
            t.transform.SetAsLastSibling();

            p.Add(r => Parts.Wide(r, "Ok", Parts.Look.Gold, Localization.T("ui.try"), 0, 0, onClose), 16);
            p.Fit();
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        /// <param name="ice">Ice cards; otherwise closed cards.</param>
        public static Popup Kind(App app, bool ice, Action onClose)
        {
            string key = ice ? "kind.ice" : "kind.closed";
            var card = new Card(9, 1, Direction.Up);
            var p = Popup.Open(app.Stage, Name, Localization.T("kind.title"));
            Example(p, 4, left => { if (ice) left.ShowBoard(card, true); else left.ShowClosed(card.Arrow); }, right => right.ShowBoard(card, false), false);
            p.Content.Text("Title", Localization.T(key), FontKind.Serif, 26, 34, Theme.GoldLight, 14);
            p.Content.Text("Info", Localization.T(key + "_info"), FontKind.Sans, 16, 22.4f, Theme.Cream, 4);
            p.Add(r => Parts.Wide(r, "Ok", Parts.Look.Gold, Localization.T("ui.got_it"), 0, 0, onClose), 20);
            p.Fit();
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        /// <summary>Before and after: card, golden arrow, card.</summary>
        static void Example(Popup p, float gap, Action<CardPicture> left, Action<CardPicture> right, bool backwards, bool shadow = true)
        {
            const float h = CardWidth * CardPicture.Aspect;
            var row = p.Content.Box("Example", 2 * CardWidth + 2 * 14 + 46, h, gap);
            left(CardPicture.Create(row, "Before", 0, 0, CardWidth));
            var arrow = Kit.Pic(row, "Arrow", Art.Ui("arrow_gold"), CardWidth + 14, (h - 30.8f) / 2, 46, 30.8f);
            if (backwards) arrow.transform.localScale = new Vector3(-1, 1, 1);
            right(CardPicture.Create(row, "After", CardWidth + 28 + 46, 0, CardWidth, shadow));
        }

        static void Light(RectTransform card)
        {
            var img = Kit.ShadowOf(card, 7, 0, 16, new Color(Theme.GoldLight.r, Theme.GoldLight.g, Theme.GoldLight.b, 0.75f));
            img.transform.SetAsFirstSibling();
        }
    }
}
