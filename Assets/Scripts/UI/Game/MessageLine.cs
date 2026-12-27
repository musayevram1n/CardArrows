using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// The line under the lives. A lesson (levels 1 to 3 and 11) stays; an answer ("The path is blocked") goes away after a moment,
    /// then the lesson comes back. On normal levels the line is empty and invisible.
    /// </summary>
    public sealed class MessageLine
    {
        const float Height = 24, Pad = 12;

        public RectTransform Rect { get; private set; }
        readonly TextMeshProUGUI _text;
        readonly App _app;
        readonly float _width, _y;
        readonly CanvasGroup _covers;
        string _lesson = "";
        Coroutine _timer;

        /// <param name="covers">What disappears while a message is shown (second row on small phones), or null.</param>
        public MessageLine(App app, RectTransform area, float width, float y, CanvasGroup covers)
        {
            _app = app; _width = width; _y = y; _covers = covers;
            Rect = Kit.Rect(area, "Message", 0, y, width, Height);
            var bg = Kit.Slice(Rect, Shapes.Rounded(12), 1f);
            bg.color = Theme.ChipDark;
            _text = Kit.Line(Rect, "Label", "", FontKind.SansSemi, 13, Theme.Cream, 0, 0, width, Height);
            Show("");
        }

        /// <summary>The widest text: 334 pt on a normal phone.</summary>
        public static float RoomIn(float width) { return Mathf.Min(334, width - 16 - 2 * Pad); }

        public string Text { get { return _text.text; } }

        /// <summary>Sets the lesson of the level (empty on most levels) and shows it.</summary>
        public void SetLesson(string text) { Stop(); _lesson = text; Show(text); }

        /// <summary>Shows an answer for some seconds; after = what else ends with it.</summary>
        public void Say(string text, float seconds, Action after = null)
        {
            Stop();
            Show(text);
            _timer = _app.Play(BackToLesson(seconds, after));
        }

        IEnumerator BackToLesson(float seconds, Action after)
        {
            yield return new WaitForSecondsRealtime(seconds);
            _timer = null;
            if (_text == null) yield break;
            Show(_lesson);
            if (after != null) after();
        }

        void Stop() { if (_timer != null) _app.StopCoroutine(_timer); _timer = null; }

        void Show(string text)
        {
            Kit.Set(_text, text);
            Rect.gameObject.SetActive(text.Length > 0);
            if (_covers != null) _covers.alpha = text.Length > 0 ? 0 : 1;
            if (text.Length == 0) return;
            float room = RoomIn(_width);
            _text.enableAutoSizing = false;
            _text.fontSize = 13;
            float natural = _text.GetPreferredValues(_text.text, 9999, 0).x;
            if (natural > room) _text.fontSize = Mathf.Max(Kit.MinText, 13 * room / natural);
            float w = Mathf.Min(room, natural * _text.fontSize / 13) + 2 * Pad + 1;
            Kit.Place(Rect, (_width - w) / 2, _y, w, Height);
            Kit.Place(_text.rectTransform, Pad, 0, w - 2 * Pad, Height);
        }
    }
}
