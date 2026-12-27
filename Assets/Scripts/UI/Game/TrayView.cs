using System;
using CardArrows.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>The bottom row: the table card and the stock on the tray (the helpers are separate, they stand above flying cards).</summary>
    public sealed class TrayView
    {
        public RectTransform TableCard { get; private set; }
        public RectTransform Stock { get; private set; }
        public CardPicture TablePicture { get; private set; }

        readonly GameObject _empty, _light;
        readonly TextMeshProUGUI _count;

        /// <param name="chain">The suit of the table card shines softly, because cards of the same suit count double (GDD 2.8).</param>
        public TrayView(RectTransform area, GameLayout l, bool chain, Action onDraw)
        {
            var t = l.Tray;
            Kit.Slice(area, "Tray", Art.Tray, l.Small ? 0.2f : 0.24f, t.x, t.y, t.width, t.height);
            float w = l.TrayCardWidth, h = w * CardPicture.Aspect, y = l.TrayCardY;

            TablePicture = CardPicture.Create(area, "TableCard", l.SlotX(GameLayout.TableSlot) - w / 2, y, w);
            TableCard = TablePicture.Rect;
            var light = Kit.Pic(TableCard, "SuitLight", Shapes.Spot, w * 0.05f, h * 0.38f, w * 0.9f, w * 0.9f);
            light.transform.SetSiblingIndex(TablePicture.Middle.GetSiblingIndex());
            light.color = Theme.Hex(0xE0B455, 0.55f);
            light.gameObject.AddComponent<Pulse>();
            _light = light.gameObject;
            _light.SetActive(chain);

            float x = l.SlotX(GameLayout.StockSlot) - w / 2;
            var dashes = Kit.Pic(area, "EmptyStock", Shapes.Dashed(w, h, 7, 1.5f, 4.5f, 3.5f), x, y, w, h);
            dashes.color = new Color(Theme.Gold.r, Theme.Gold.g, Theme.Gold.b, 0.38f);
            _empty = dashes.gameObject;

            var back = CardPicture.Create(area, "Stock", x, y, w);
            back.ShowBack();
            back.Ground.raycastTarget = true;
            Stock = back.Rect;
            var b = Stock.gameObject.AddComponent<Button>();
            b.targetGraphic = back.Ground;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => onDraw());
            var badge = Kit.Pic(Stock, "Count", Art.Ui("badge_v1"), w - 15, -7, 24, 24);
            _count = Kit.Line(badge.transform, "Label", "", FontKind.SansBold, 12, Color.white, 2, 0, 20, 23);
        }

        /// <summary>An empty stock leaves a dashed outline.</summary>
        public void ShowStock(int count)
        {
            Stock.gameObject.SetActive(count > 0);
            _empty.SetActive(count <= 0);
            _count.text = count.ToString();
        }

        public void ShowTable(FaceCard card, bool chain)
        {
            TablePicture.ShowTable(card);
            _light.SetActive(chain && !card.IsJoker);
        }
    }
}
