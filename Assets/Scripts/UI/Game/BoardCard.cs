using System;
using CardArrows.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>One card of the board on screen. The button is on Rect; Rect flies to the table card when the card is taken.</summary>
    public sealed class BoardCard
    {
        static readonly Color Yellow = Theme.Hex(0xFFD45A);

        public int X { get; private set; }
        public int Y { get; private set; }
        public RectTransform Rect { get; private set; }
        public CardPicture Picture { get; private set; }
        public bool Flying;
        public bool Closed { get; private set; }

        GameObject _playable, _red;

        public static BoardCard Create(Transform board, Rect place, int x, int y, Action onClick)
        {
            var v = new BoardCard { X = x, Y = y, Rect = Kit.Rect(board, "Card " + x + "," + y, place.x, place.y, place.width, place.height) };
            // yellow light of a card that can be taken (levels 1 to 5), behind the card
            float r = place.width * Art.CornerShare;
            var light = Kit.Fill(v.Rect, "Playable");
            Kit.Slice(Kit.Fill(light, "Glow", -18), Shapes.Soft(Mathf.Round(r) + 4, 14), 1f).color = new Color(Yellow.r, Yellow.g, Yellow.b, 0.8f);
            Kit.Slice(Kit.Fill(light, "Ring", -2.5f), Shapes.Rounded(r + 2.5f), 1f).color = Yellow;
            v._playable = light.gameObject;
            v.Picture = CardPicture.Create(v.Rect);
            v._playable.transform.SetSiblingIndex(1);   // over the shadow, under the face
            v.Picture.Ground.raycastTarget = true;
            var b = v.Rect.gameObject.AddComponent<Button>();
            b.targetGraphic = v.Picture.Ground;
            b.onClick.AddListener(() => onClick());
            v._red = v.Picture.AddGlow(true).gameObject;
            v._red.SetActive(false);
            v.ShowPlayable(false);
            return v;
        }

        public void Show(Card card, bool closed, bool ice)
        {
            Closed = closed;
            if (closed) Picture.ShowClosed(card.Arrow); else Picture.ShowBoard(card, ice);
        }

        public void ShowPlayable(bool on) { _playable.SetActive(on); }
        public bool IsPlayableShown { get { return _playable.activeSelf; } }

        /// <summary>Red frame of the card that blocks a path; it lies over the cards around it.</summary>
        public void ShowBlocker(bool on)
        {
            if (Rect == null) return;
            _red.SetActive(on);
            if (on) Rect.SetAsLastSibling();
        }
        public bool IsBlockerShown { get { return _red != null && _red.activeSelf; } }
    }
}
