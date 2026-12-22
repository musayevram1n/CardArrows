// Dev tool: adds the popups (lose panel, win panel, leave confirmation) to the screen preview export.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    [InitializeOnLoad]
    static class PopupPreviews
    {
        static PopupPreviews()
        {
            ScreenPreview.ExtraScreens = new Dictionary<string, Action<App>>
            {
                { "lose", app => Popup(app, root => EndPanel.Show(app, root, false, 0, Localization.T("lose.lives"),
                    Localization.T("lose.cards_left", 7), Localization.T("ui.retry"), () => { }, Localization.T("ui.menu"), () => { })) },
                { "win", app => Popup(app, root => EndPanel.Show(app, root, true, 2, Localization.T("win.title"),
                    Localization.T("win.coins", 40) + "\n" + Localization.T("win.city"), Localization.T("ui.next"), () => { },
                    Localization.T("ui.menu"), () => { })) },
                { "offer", app => Popup(app, root => OfferPanel.Show(app, root, Localization.T("offer.almost"),
                    Localization.T("offer.continue", Localization.T("offer.gift_cards", 3)),
                    Offer("Ad", Localization.T("offer.ad", Localization.T("offer.gift_cards", 3)), Theme.ButtonGreen),
                    Offer("Coins", Localization.T("offer.coins", 120, Localization.T("offer.gift_cards", 3)), Theme.ButtonBlue),
                    Offer("No", Localization.T("ui.no"), Theme.ButtonBlue))) },
                { "confirm", app => Popup(app, root => ConfirmDialog.Show(app, root, Localization.T("confirm.leave"), () => { })) },
            };
        }

        static OfferPanel.Choice Offer(string name, string text, Color color)
        {
            return new OfferPanel.Choice { Name = name, Text = text, Color = color, Enabled = true, OnClick = () => { } };
        }

        static void Popup(App app, Action<RectTransform> show)
        {
            app.ShowGame(21);
            var root = ((GameScreen)app.Current).Root;
            show(root);
            // Outside Play mode the scale-in animations stop at their first frame: show the final state.
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "Box" || t.name.StartsWith("Star")) t.localScale = Vector3.one;
        }
    }
}
#endif
