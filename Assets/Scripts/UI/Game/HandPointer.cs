using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>The white glove that points at a card or at the stock (tutorial and Hint).</summary>
    public sealed class HandPointer
    {
        public RectTransform Rect { get; private set; }
        public RectTransform Target { get; private set; }
        public HandPlacer.Placement Place { get; private set; }

        readonly App _app;
        readonly RectTransform _area;
        readonly Func<List<Rect>> _avoid;
        Coroutine _bob;

        /// <param name="avoid">What the hand must not cover, in the coordinates of the area.</param>
        public HandPointer(App app, RectTransform area, Func<List<Rect>> avoid)
        {
            _app = app; _area = area; _avoid = avoid;
            Rect = Kit.Rect(area, "Pointer", 0, 0, 86, 86 * HandPlacer.Aspect);
            Rect.pivot = new Vector2(HandPlacer.Tip.x, 1 - HandPlacer.Tip.y / HandPlacer.Aspect);
            var shadow = Kit.Pic(Kit.Fill(Rect, "Shadow"), Art.Ui("tutorial_hand"));
            shadow.color = new Color(0, 0, 0, 0.35f);
            Kit.Pic(Kit.Fill(Rect, "Hand"), Art.Ui("tutorial_hand"));
            Rect.gameObject.SetActive(false);
        }

        public void Show(RectTransform target)
        {
            Hide();
            Target = target;
            Place = HandPlacer.Find(GameScreen.RectIn(_area, target), new Rect(0, 0, _area.rect.width, _area.rect.height), _avoid());
            Rect.gameObject.SetActive(true);
            Rect.SetAsLastSibling();
            Rect.sizeDelta = new Vector2(Place.Size, Place.Size * HandPlacer.Aspect);
            Rect.localScale = new Vector3(Place.Mirror ? -1 : 1, 1, 1);
            Rect.localEulerAngles = new Vector3(0, 0, Place.Angle);
            // the shadow falls down on the screen, however the hand is turned
            Rect.Find("Shadow").position = Rect.Find("Hand").position + Vector3.down * 3f * Rect.lossyScale.y;
            Move(0);
            _bob = _app.Play(Bob());
        }

        public void Hide()
        {
            Target = null;
            if (_bob != null) _app.StopCoroutine(_bob);
            _bob = null;
            if (Rect != null) Rect.gameObject.SetActive(false);
        }

        void Move(float back)
        {
            Vector2 p = Place.Position + Place.Back * back;
            Rect.anchoredPosition = new Vector2(p.x, -p.y);
        }

        IEnumerator Bob()
        {
            for (float t = 0; Rect != null && Target != null; t += Time.unscaledDeltaTime)
            {
                Move(Mathf.Abs(Mathf.Sin(t * 4f)) * HandPlacer.Bob);
                yield return null;
            }
        }
    }
}
