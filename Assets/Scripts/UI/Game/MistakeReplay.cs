using System;
using System.Collections;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// 10: "Show my mistake". The board as it was when the win was lost: the wrong card in red, the right one in gold, everything else
    /// dark. Only for looking; it changes nothing in the game.
    /// </summary>
    public sealed class MistakeReplay
    {
        public const string Name = "Mistake";
        const float BoardTop = 146, PanelTop = 582, PanelHeight = 246, Gap = 4.35f, MaxCard = 60;

        readonly App _app;
        readonly Mistake _m;
        RectTransform _root, _field, _table;
        readonly Dictionary<int, CardPicture> _cards = new Dictionary<int, CardPicture>();
        readonly List<Rect> _busy = new List<Rect>();   // marked cards and tags: no tag covers them
        Rect _first;

        MistakeReplay(App app, Mistake m) { _app = app; _m = m; }

        /// <param name="where">"Level 15" or the name of the daily puzzle.</param>
        /// <param name="end">The board at the end of the level: cards that were taken after the mistake fly back.</param>
        public static void Show(App app, string where, Mistake m, Board end, Action onBack, Action onAgain)
        {
            var r = new MistakeReplay(app, m);
            r.Build(where, end, onBack, onAgain);
        }

        void Build(string where, Board end, Action onBack, Action onAgain)
        {
            var stage = _app.Stage;
            _root = Kit.Fill(stage.Popups, Name);
            var dark = _root.gameObject.AddComponent<Image>();
            dark.color = Theme.Hex(0x030814, 0.25f);
            var top = Frame.Create(stage, _root, Frame.Side.Top);
            Parts.TitlePlate(top, Localization.T("mistake.title"), 84, 54, 222, 52, 21);
            Parts.Chip(top, "When", Localization.Many("mistake.when", _m.MovesBack, where, _m.MovesBack), 195, 113);

            var bottom = Frame.Create(stage, _root, Frame.Side.Bottom);
            Panel(bottom, onBack, onAgain);

            // the board fills the room between the title and the panel
            float shift = stage.Fit.BottomShift - stage.Fit.TopShift;
            _field = Kit.Rect(top, "Field", 0, BoardTop, ScreenFit.Width, PanelTop - 10 + shift - BoardTop);
            DrawBoard(end);
        }

        // ---------- board ----------

        Rect PlaceOf(int x, int y) { return new Rect(_first.x + x * (_first.width + Gap), _first.y + y * (_first.height + Gap), _first.width, _first.height); }

        void DrawBoard(Board end)
        {
            var g = _m.Position;
            var b = g.Board;
            float w = Mathf.Min(MaxCard, (_field.sizeDelta.y - (b.Rows - 1) * Gap) / b.Rows / CardPicture.Aspect), h = w * CardPicture.Aspect;
            _first = new Rect((ScreenFit.Width - b.Cols * w - (b.Cols - 1) * Gap) / 2, 0, w, h);

            var back = new List<RectTransform>();
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                {
                    if (!b.Has(x, y)) continue;
                    var r = PlaceOf(x, y);
                    var c = CardPicture.Create(_field, "Card " + x + "," + y, r.x, r.y, w);
                    if (g.IsClosed(x, y)) c.ShowClosed(b.Get(x, y).Arrow); else c.ShowBoard(b.Get(x, y), g.IsIce(x, y));
                    _cards[y * b.Cols + x] = c;
                    if (!end.Has(x, y)) back.Add(c.Rect);
                }
            if (!Application.isPlaying || back.Count == 0) { Mark(); return; }
            _app.Play(FlyBack(back));
        }

        IEnumerator FlyBack(List<RectTransform> cards)
        {
            const float flight = 0.35f, all = 1f;
            Vector3 from = _table.TransformPoint(_table.rect.center);
            for (int i = 0; i < cards.Count; i++)
            {
                var rt = cards[i];
                var to = new Rect(rt.anchoredPosition.x - rt.sizeDelta.x / 2, -rt.anchoredPosition.y - rt.sizeDelta.y / 2, rt.sizeDelta.x, rt.sizeDelta.y);
                rt.position = from;
                rt.localScale = Vector3.one * (_table.rect.width / rt.rect.width);
                _app.Play(Anim.MoveTo(rt, to, (cards.Count - 1 - i) * (all - flight) / cards.Count, flight));
            }
            yield return new WaitForSecondsRealtime(all + 0.05f);
            if (_root != null) Mark();
        }

        /// <summary>Everything gets dark except the wrong and the right card; both get a frame and a word.</summary>
        void Mark()
        {
            int cols = _m.Position.Board.Cols;
            foreach (var kv in _cards)
                if (!Is(_m.Wrong, kv.Key, cols) && !Is(_m.Right, kv.Key, cols)) kv.Value.Fade(0.7f, 0.5f);
            Rect wrong = MarkCard(_m.Wrong, true), right = MarkCard(_m.Right, false);
            _busy.Add(wrong); _busy.Add(right);
            Tag(wrong, Localization.T(_m.Wrong.IsDraw ? "mistake.drew" : "mistake.took"), Theme.Red, Color.white);
            Tag(right, Localization.T(_m.Right.IsDraw ? "mistake.draw" : "mistake.right"), Theme.Hex(0xE3B85C), Theme.OnGold);
        }

        static bool Is(SolutionStep s, int cell, int cols) { return !s.IsDraw && s.Y * cols + s.X == cell; }

        /// <summary>Red or golden frame; for a draw a stock appears beside the board. Returns the area of the frame.</summary>
        Rect MarkCard(SolutionStep s, bool red)
        {
            CardPicture card;
            Rect r;
            var b = _m.Position.Board;
            if (s.IsDraw)
            {
                float edge = PlaceOf(b.Cols - 1, 0).xMax;
                r = PlaceOf(0, b.Rows - 1);
                r.x = edge + (ScreenFit.Width - edge - r.width) / 2;
                card = CardPicture.Create(_field, "Stock", r.x, r.y, r.width);
                card.ShowBack();
            }
            else { r = PlaceOf(s.X, s.Y); card = _cards[s.Y * b.Cols + s.X]; }
            card.Rect.SetAsLastSibling();
            card.AddGlow(red);
            float m = 0.1434f * r.width;
            return Rect.MinMaxRect(r.x - m, r.y - m, r.xMax + m, r.yMax + m);
        }

        /// <summary>The word stands right of its card; if there is no room, left, above or below it.</summary>
        void Tag(Rect card, string text, Color ground, Color ink)
        {
            const float h = 28;
            var box = Kit.Rect(_field, "Tag", 0, 0, 160, h);
            Kit.Slice(Kit.Fill(box, "Rim"), Shapes.Rounded(h / 2), 1f).color = Theme.GoldLight;
            Kit.Slice(Kit.Fill(box, "Ground", 2), Shapes.Rounded(h / 2 - 2), 1f).color = ground;
            var t = Kit.Line(box, "Label", text, FontKind.SansBold, 13, ink, 10, 0, 140, h - 1);
            float w = Mathf.Min(160, t.GetPreferredValues(t.text, 9999, 0).x * 13 / t.fontSize + 28);
            var places = new[]
            {
                new Rect(card.xMax + 4, card.center.y - h / 2, w, h), new Rect(card.xMin - 4 - w, card.center.y - h / 2, w, h),
                new Rect(card.center.x - w / 2, card.yMin - 2 - h, w, h), new Rect(card.center.x - w / 2, card.yMax + 2, w, h)
            };
            var room = new Rect(6, -6, ScreenFit.Width - 12, _field.sizeDelta.y + 12);
            Rect best = places[0];
            float least = float.MaxValue;
            foreach (var p in places)
            {
                float bad = (p.width * p.height - HandPlacer.Overlap(p, room)) * 10;
                foreach (var o in _busy) bad += HandPlacer.Overlap(p, o);
                if (bad < least - 1) { least = bad; best = p; }
            }
            _busy.Add(best);
            Kit.Place(box, best.x, best.y, w, h);
            Kit.Place(t.rectTransform, 10, 0, w - 20, h - 1);
        }

        // ---------- panel ----------

        void Panel(RectTransform bottom, Action onBack, Action onAgain)
        {
            var p = Kit.Rect(bottom, "Panel", 16, PanelTop, Popup.Width, PanelHeight);
            Kit.Slice(Kit.Fill(p, "Gold"), Art.Ui("popup_frame_v1"), 0.28f);
            Kit.Line(p, "Title", Localization.T("mistake.lost_here"), FontKind.Serif, 18, Theme.GoldLight, 26, 24, 306, 26);

            var table = CardPicture.Create(p, "TableCard", 34 + 9, 60, 44);
            table.ShowTable(_m.Position.Top);
            _table = table.Rect;
            Kit.Line(p, "TableLabel", Localization.T("mistake.table"), FontKind.Sans, 12, Theme.Sand, 24, 125.6f, 82, 16);

            var text = Kit.Block(p, "Sentence", Sentence(), FontKind.Sans, 15, 22, Theme.Cream, 110, 60, 214, TextAlignmentOptions.Left, false);
            if (Kit.HeightOf(text) > 90)
            {
                Stage.Remove(text.gameObject);
                text = Kit.Block(p, "Sentence", Sentence(), FontKind.Sans, 13, 18, Theme.Cream, 110, 60, 214, TextAlignmentOptions.Left, false);
            }
            Kit.Place(text.rectTransform, 110, 60 + (81.6f - Kit.HeightOf(text)) / 2, 214, Kit.HeightOf(text));

            Parts.Half(p, "Ok", Parts.Look.Navy, Localization.T("ui.got_it"), 26, 155.6f, onBack);
            Parts.Half(p, "Again", Parts.Look.Gold, Localization.T("ui.play_again"), 26 + 158, 155.6f, onAgain);
        }

        string Sentence()
        {
            string wrong = CardWords(_m.Wrong, "#FF8A8F"), right = CardWords(_m.Right, "#F3D48A");
            if (_m.Wrong.IsDraw) return Localization.T("mistake.take_draw", right);
            if (_m.Right.IsDraw) return Localization.T("mistake.draw_take", wrong);
            return Localization.T("mistake.take_take", right, wrong);
        }

        string CardWords(SolutionStep s, string color)
        {
            if (s.IsDraw) return "";
            var c = _m.Position.Board.Get(s.X, s.Y);
            return "<b><color=" + color + ">" + CardName(c.Rank, c.Suit) + "</color></b>";
        }

        /// <summary>"J♠" (suits: spade, heart, diamond, club).</summary>
        public static string CardName(int rank, int suit) { return Theme.Ranks[rank] + "\u2660\u2665\u2666\u2663"[suit]; }
    }
}
