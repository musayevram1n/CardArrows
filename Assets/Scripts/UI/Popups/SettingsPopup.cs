using System;
using CardArrows.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>16, 16a, 16b: switches, language, restored purchases and links. A popup over the screen it was opened from.</summary>
    public sealed class SettingsPopup
    {
        public const string Name = "Settings", LanguageName = "Languages", RestoreName = "Restore";
        const float Row = 55, Width = Popup.ContentWidth;
        static readonly Color RowLine = new Color(212 / 255f, 168 / 255f, 75 / 255f, 0.25f), ListLine = new Color(212 / 255f, 168 / 255f, 75 / 255f, 0.2f);

        readonly App _app;
        readonly Action _onClose;
        Popup _popup;

        SettingsPopup(App app, Action onClose) { _app = app; _onClose = onClose; }

        public static void Show(App app, Action onClose) { new SettingsPopup(app, onClose).ShowMain(true); }

        void Close() { if (_popup != null) _popup.Close(); _popup = null; }

        void ShowMain(bool animate)
        {
            Close();
            var p = _popup = Popup.Open(_app.Stage, Name, Localization.T("ui.settings"), 54);
            p.AddClose(() => { Close(); _onClose(); });
            var s = _app.Settings;
            Switch("Music", UiIcon.Music, "settings.music", () => s.Music, v => s.Music = v);
            Switch("Sound", UiIcon.Sound, "settings.sound", () => s.Sound, v => s.Sound = v);
            Switch("Vibration", UiIcon.Vibration, "settings.vibration", () => s.Vibration, v => s.Vibration = v);

            var row = MakeRow("Language", UiIcon.Globe, "settings.language", 140);
            var b = Parts.TextButton(row, "Open", Parts.Look.Navy, Localization.T("lang." + Localization.Current), 14, Width - 140, 7, 140, 40, ShowLanguages);
            Forward(b);
            if (_app.Consent.PrivacyOptionsRequired)
            {
                row = MakeRow("AdChoices", UiIcon.Shield, "settings.ads", 44);
                var open = Kit.Area(row, "Open", 0, 0, Width, 54, () => _app.Consent.ShowPrivacyOptions(null));
                Mirrored(open.transform, Width - 29, 20, 14);
            }

            p.Add(r => Parts.TextButton(r, "Restore", Parts.Look.Navy, Localization.T("settings.restore"), 15, 0, 0, 220, 44, Restore), 18);
            Links(p);
            p.Content.Text("Version", Localization.T("settings.version", FullVersion(Application.version)), FontKind.Sans, 12, 16.8f, Theme.Grey, 2);
            p.Fit(28);
            if (animate) _app.Play(Anim.ScaleIn(p.Frame));
        }

        /// <summary>"1.0" as "1.0.0".</summary>
        public static string FullVersion(string version)
        {
            for (int parts = version.Split('.').Length; parts < 3; parts++) version += ".0";
            return version;
        }

        // ---------- rows ----------

        /// <summary>Square with an icon, a word, and room for something at the right end.</summary>
        RectTransform MakeRow(string name, UiIcon icon, string key, float right)
        {
            var row = _popup.Content.Box(name, Width, Row);
            var square = Kit.Pic(row, "Square", Art.Button, 0, 6, 42, 42);
            Kit.Icon(square.transform, "Icon", icon, 10, 10, 22, 22);
            Kit.Line(row, "Label", Localization.T(key), FontKind.SansSemi, 17, Theme.Cream, 54, 0, Width - 54 - 12 - right, 54, TextAlignmentOptions.Left);
            Line(row, 54, RowLine);
            return row;
        }

        static void Line(RectTransform row, float y, Color color)
        {
            var line = Kit.Pic(row, "Line", null, 0, y, Width, 1);
            line.color = color;
        }

        void Switch(string name, UiIcon icon, string key, Func<bool> get, Action<bool> set)
        {
            var row = MakeRow(name, icon, key, 64);
            Image picture = null;
            var b = Kit.Area(row, "Switch", Width - 64, 5, 64, 44, () => { set(!get()); picture.sprite = SwitchPicture(get()); });
            picture = Kit.Pic(b.transform, "Picture", SwitchPicture(get()), 0, 5.5f, 64, 33);
        }

        static Sprite SwitchPicture(bool on) { return Art.Ui(on ? "toggle_on_v1" : "toggle_off_v1"); }

        /// <summary>A small arrow to the right behind the word of a button.</summary>
        static void Forward(Button b)
        {
            const float size = 10, gap = 6;
            var box = (RectTransform)b.transform;
            var label = b.GetComponentInChildren<TextMeshProUGUI>();
            float room = box.sizeDelta.x - 2 * Kit.ButtonPad - size - gap;
            float text = Mathf.Min(room, label.GetPreferredValues(label.text, 9999, 0).x * label.fontSizeMax / label.fontSize), left = (box.sizeDelta.x - text - size - gap) / 2;
            Kit.Place(label.rectTransform, left, 0, text + 1, box.sizeDelta.y - 1);
            Mirrored(box, left + text + gap, (box.sizeDelta.y - 1 - size) / 2, size);
        }

        static void Mirrored(Transform parent, float x, float y, float size)
        {
            Kit.Icon(parent, "Arrow", UiIcon.Back, x, y, size, size).transform.localScale = new Vector3(-1, 1, 1);
        }

        // ---------- links ----------

        /// <summary>Privacy policy | Terms of use. A link without an address is not shown.</summary>
        void Links(Popup p)
        {
            var links = WebLinks.Current;
            bool privacy = !string.IsNullOrEmpty(links.privacyPolicy), terms = !string.IsNullOrEmpty(links.termsOfUse);
            if (!privacy && !terms) { p.Content.Gap(12); return; }
            var row = p.Content.Box("Links", Width, 44, 6);
            float w1 = privacy ? WidthOf("settings.privacy") : 0, w2 = terms ? WidthOf("settings.terms") : 0;
            float k = Mathf.Min(1, (Width - 1) / (w1 + w2)), x = (Width - (w1 + w2) * k - 1) / 2;
            if (privacy) Link(row, "Privacy", "settings.privacy", x, w1 * k, links.privacyPolicy);
            if (privacy && terms) Kit.Pic(row, "Divider", null, x + w1 * k, 15, 1, 14).color = new Color(212 / 255f, 168 / 255f, 75 / 255f, 0.45f);
            if (terms) Link(row, "Terms", "settings.terms", x + w1 * k + (privacy ? 1 : 0), w2 * k, links.termsOfUse);
        }

        const float LinkPad = 10;

        static float WidthOf(string key)
        {
            var t = Kit.Line(null, "Measure", Localization.T(key), FontKind.SansSemi, 13, Color.white, 0, 0, 999, 44);
            float w = t.GetPreferredValues(t.text, 9999, 0).x + 2 * LinkPad + 1;
            Stage.Remove(t.gameObject);
            return w;
        }

        static void Link(RectTransform row, string name, string key, float x, float w, string address)
        {
            var b = Kit.Area(row, name, x, 0, w, 44, () => WebLinks.Open(address));
            Kit.Line(b.transform, "Label", Localization.T(key), FontKind.SansSemi, 13, Theme.Sand, LinkPad, 0, w - 2 * LinkPad, 44)
                .Underline(new Color(Theme.Sand.r, Theme.Sand.g, Theme.Sand.b, 0.5f));
        }

        // ---------- language (16a) ----------

        void ShowLanguages()
        {
            Close();
            var p = _popup = Popup.Open(_app.Stage, LanguageName, Localization.T("settings.language"));
            p.AddClose(() => ShowMain(false));
            for (int i = 0; i < Settings.Languages.Length; i++)
            {
                string lang = Settings.Languages[i];
                bool current = lang == Localization.Current, nextIsCurrent = i + 1 < Settings.Languages.Length && Settings.Languages[i + 1] == Localization.Current;
                var row = p.Content.Box(lang, Width, 44);
                if (current) Kit.Slice(Kit.Fill(row, "Ground"), Shapes.Rounded(10), 1f).color = new Color(212 / 255f, 168 / 255f, 75 / 255f, 0.16f);
                else if (i + 1 < Settings.Languages.Length && !nextIsCurrent) Line(row, 43, ListLine);
                Kit.Line(row, "Label", Localization.T("lang." + lang), current ? FontKind.SansBold : FontKind.SansSemi, 16, current ? Theme.GoldLight : Theme.Cream, 16, 0, 240, 43, TextAlignmentOptions.Left);
                if (current) Kit.Icon(row, "Check", UiIcon.Check, Width - 36, 12, 20, 20);
                Kit.Area(row, "Choose", 0, 0, Width, 44, () => Choose(lang));
            }
            p.Fit(36);
        }

        /// <summary>The game changes at once; the list closes and Settings is seen in the new language.</summary>
        void Choose(string lang)
        {
            _app.Settings.Language = lang;
            Localization.Load(lang);
            _app.Rebuild();
        }

        // ---------- restore (16c, 16d, 16e) ----------

        void Restore()
        {
            _app.Store.Restore(products =>
            {
                Close();
                string answer = products == null ? "offline" : _app.Purchases.Restore(products) ? "ok" : "none";
                var icon = answer == "ok" ? UiIcon.Check : answer == "none" ? UiIcon.Info : UiIcon.Warning;
                Action back = () => ShowMain(false);
                var close = new QuestionPopup.Choice("Close", Localization.T("ui.close"), back);
                _popup = QuestionPopup.Show(_app, RestoreName, Localization.T("restore.title"), icon, Localization.T("restore." + answer), Localization.T("restore." + answer + "_info"),
                    products == null ? close : (QuestionPopup.Choice?)null,
                    products == null ? new QuestionPopup.Choice("Again", Localization.T("ui.try_again"), Restore) : new QuestionPopup.Choice("Ok", Localization.T("ui.ok"), back));
            });
        }
    }
}
