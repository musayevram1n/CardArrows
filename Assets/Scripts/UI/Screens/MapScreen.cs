using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// 02b: the path of levels with the current one in the middle. It scrolls: up to the end of the city, and down through all
    /// finished levels, so that every one of them can be played again.
    /// </summary>
    public sealed class MapScreen : IScreen
    {
        /// <summary>Upper and lower edge of the path, and where the current level is (mockup coordinates).</summary>
        const float ViewTop = 216f, ViewBottom = 657f, CurrentY = 292f;
        const float Room = 60f;

        readonly App _app;
        RectTransform _view, _content;
        int _current, _last;
        bool _allDone;   // every level of the game was won
        readonly Dictionary<int, GameObject> _shown = new Dictionary<int, GameObject>();
        float _above;   // content height above the current level

        public MapScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            _shown.Clear();
            _current = _app.Progress.CurrentLevel;
            int city = _app.Progress.CurrentCity;
            _last = Cities.LastLevel(city);
            _allDone = _app.Progress.HighestUnlocked > Cities.TotalLevels;
            CityBackdrop.Menu(_app.Stage, city);
            BuildPath(root);
            var page = MenuPage.Create(_app, root, Localization.City(city), Tab.Home);
            CityChip(page.Top, city);
            MenuPage.DailyButton(_app, page.Middle);
            Parts.Cta(page.Bottom, Localization.T("map.play", _current), 24, () => _app.ShowGame(_current));
        }

        /// <summary>"City 1 / 15 | star 34 / 60" in one chip.</summary>
        void CityChip(RectTransform frame, int city)
        {
            var words = Parts.Chip(frame, "CityChip", Localization.T("city.count", city + 1, Cities.Count), 195, 188);
            var chip = (RectTransform)words.transform.parent;
            float w = words.rectTransform.sizeDelta.x;
            string stars = _app.Progress.StarsInCity(city) + " / " + Economy.LevelsPerCity * 3;
            var number = Kit.Line(chip, "Stars", stars, FontKind.SansSemi, 13, Theme.Cream, 0, 0, 200, 24, TMPro.TextAlignmentOptions.Left);
            float n = Mathf.Ceil(number.GetPreferredValues(stars, 9999, 0).x) + 1, width = 12 + w + 42 + n + 12;
            Kit.Place(chip, 195 - width / 2, 188, width, 24);
            Kit.Pic(chip, "Line", null, 12 + w + 10, 6, 1, 12).color = Theme.Hex(0xA8832F);
            Kit.Icon(chip, "Star", UiIcon.Star, 12 + w + 21, 4.5f, 15, 15);
            Kit.Place(number.rectTransform, 12 + w + 42, 0, n, 24);
        }

        // ---------- the path ----------

        void BuildPath(RectTransform root)
        {
            // The area reaches from under the chip to the main button; both follow their own edge of the safe area.
            var fit = _app.Stage.Fit;
            float top = ViewTop + fit.TopShift, height = ViewBottom + fit.BottomShift - top, currentAt = CurrentY - ViewTop;
            _view = Kit.Rect(root, "Path", (fit.Size.x - ScreenFit.Width) / 2, top, ScreenFit.Width, height);
            _view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 4);
            var touch = _view.gameObject.AddComponent<Image>();
            touch.color = Color.clear;

            float below = MapPath.Node(1 - _current).y + Room;
            _above = Mathf.Max(currentAt, -MapPath.Node(_last - _current).y + (_allDone ? 80 : Room));
            _content = Kit.Rect(_view, "Content", 0, 0, ScreenFit.Width, _above + Mathf.Max(below, height - currentAt));
            _content.pivot = new Vector2(0.5f, 1);
            _content.anchoredPosition = new Vector2(ScreenFit.Width / 2, _above - currentAt);
            var scroll = _view.gameObject.AddComponent<ScrollRect>();
            scroll.content = _content;
            scroll.viewport = _view;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.onValueChanged.AddListener(_ => ShowVisible());
            ShowVisible();
        }

        /// <summary>Only the levels near the visible part exist: a path of 300 levels would be slow.</summary>
        void ShowVisible()
        {
            float from = _content.anchoredPosition.y - _above - 150, to = from + _view.sizeDelta.y + 300;
            for (int level = 1; level <= _last; level++)
            {
                float y = MapPath.Node(level - _current).y;
                bool visible = y >= from && y <= to;
                GameObject part;
                bool exists = _shown.TryGetValue(level, out part);
                if (visible && !exists) _shown[level] = Level(level);
                else if (!visible && exists) { Stage.Remove(part); _shown.Remove(level); }
            }
        }

        GameObject Level(int level)
        {
            int delta = level - _current;
            var part = Kit.Rect(_content, "Level " + level, 0, _above, ScreenFit.Width, 0);
            if (level < _last)
                foreach (var dot in MapPath.Dots(delta, LevelTags.Of(level + 1) != LevelTag.Normal))
                    Kit.Pic(part, "Dot", Art.Ui("path_dot"), dot.x - 4, dot.y - 4, 8, 8);
            Vector2 at = MapPath.Node(delta);
            if (delta == 0 && _allDone) Parts.Chip(part, "Soon", Localization.T("city.soon"), 195, at.y - 78);
            if (delta == 0 && !_allDone) Current(part, at, level);
            else if (delta <= 0) Finished(part, at, level);
            else Locked(part, at);
            // In the finished cities below, a small sign beside its last level tells where each of them ends.
            if (delta < 0 && level % Economy.LevelsPerCity == 0) Parts.Chip(part, "City", Localization.City(Cities.IndexOf(level)), at.x > 195 ? 90 : 300, at.y - 12);
            return part.gameObject;
        }

        void Finished(RectTransform part, Vector2 at, int level)
        {
            var node = Kit.Pic(part, "Node", Art.Ui("level_node_open"), at.x - 33, at.y - 33, 66, 66);
            Kit.Press(node, () => _app.ShowGame(level));
            Kit.Line(node.transform, "Number", level.ToString(), FontKind.SansBold, 21, Theme.Cream, 8, 0, 50, 65).Soft(FontKind.SansBold);
            int stars = _app.Progress.GetStars(level);
            for (int i = 0; i < 3; i++) Kit.Icon(part, "Star" + i, i < stars ? UiIcon.Star : UiIcon.StarEmpty, at.x - 27.5f + i * 19, at.y - 52.5f, 17, 17);
        }

        void Current(RectTransform part, Vector2 at, int level)
        {
            // the picture is bigger than the button: its glow reaches over the edge
            var node = Kit.Pic(part, "Node", Art.Ui("level_node_current"), at.x - 46.9f, at.y - 46.9f, 93.9f, 93.8f);
            Kit.Press(node, () => _app.ShowGame(level));
            Kit.Line(node.transform, "Number", level.ToString(), FontKind.SansBold, 32, Color.white, 14, 0, 65.9f, 92).Soft(FontKind.SansBold);
            var tag = LevelTags.Of(level);
            if (tag != LevelTag.Normal) Parts.TagRibbon(part, tag, at.x - 63, at.y + 31);
        }

        void Locked(RectTransform part, Vector2 at)
        {
            var node = Kit.Pic(part, "Node", Art.Ui("level_node_locked"), at.x - 33, at.y - 33, 66, 66);
            Kit.Press(node, () => { if (Application.isPlaying) _app.StartCoroutine(Anim.Wiggle(node.rectTransform)); });
        }
    }
}
