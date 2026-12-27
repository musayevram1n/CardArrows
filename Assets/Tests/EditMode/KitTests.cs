using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The shared parts stand where the mockups have them, on every kind of screen.</summary>
    public class KitTests : StageTestBase
    {
        [Test]
        public void PartsStandAtTheirPlacesInTheMockup()
        {
            Make(390, 844, 47, 34);
            var top = Frame.Create(Stage, Stage.Screens, Frame.Side.Top);
            var bottom = Frame.Create(Stage, Stage.Screens, Frame.Side.Bottom);
            Parts.TitlePlate(top, "New York");
            var coins = CoinPill.Menu(top, 16, 58, null);
            var cta = Parts.Cta(bottom, "Play", 24, null);
            TabBar.Create(Stage, bottom, Tab.Home, null);
            AreClose(new Rect(70, 122, 250, 58), OnScreen((RectTransform)top.Find("TitlePlate")), "title plate");
            AreClose(new Rect(16, 58, 148, 44), OnScreen(coins.Rect), "coins");
            AreClose(new Rect(60, 668, 270, 62), OnScreen((RectTransform)cta.transform), "main button");
            AreClose(new Rect(138, 760, 114, 64), OnScreen((RectTransform)bottom.Find("TabBar/Home")), "home tab");
        }

        [Test]
        public void TopAndBottomGroupsFollowTheSafeArea()
        {
            Make(430, 932, 59, 34);
            var top = Frame.Create(Stage, Stage.Screens, Frame.Side.Top);
            var bottom = Frame.Create(Stage, Stage.Screens, Frame.Side.Bottom);
            Parts.TitlePlate(top, "New York");
            var cta = Parts.Cta(bottom, "Play", 24, null);
            float safeTop = Stage.Fit.SafeTop, safeEnd = Stage.Fit.Size.y - Stage.Fit.SafeBottom;
            Assert.AreEqual(122 - 47, OnScreen((RectTransform)top.Find("TitlePlate")).y - safeTop, 0.1f);
            Assert.AreEqual(810 - 668, safeEnd - OnScreen((RectTransform)cta.transform).y, 0.1f);
        }

        [Test]
        public void OnATabletTheColumnStaysInTheMiddleAndTheTabBarReachesTheEdges()
        {
            Make(820, 1180, 24, 20);
            var bottom = Frame.Create(Stage, Stage.Screens, Frame.Side.Bottom);
            var cta = Parts.Cta(bottom, "Play", 24, null);
            TabBar.Create(Stage, bottom, Tab.Home, null);
            Assert.AreEqual(Stage.Fit.Size.x / 2, OnScreen((RectTransform)cta.transform).center.x, 0.1f);
            var ground = OnScreen((RectTransform)bottom.Find("TabBar/Ground"));
            Assert.LessOrEqual(ground.xMin, 0f);
            Assert.GreaterOrEqual(ground.xMax, Stage.Fit.Size.x);
            Assert.GreaterOrEqual(ground.yMax, Stage.Fit.Size.y);
        }

        [Test]
        public void JapaneseAndKoreanLinesEndOnlyBetweenWords()
        {
            Make(390, 844, 47, 34);
            try
            {
                foreach (string lang in new[] { "ja", "ko" })
                {
                    Localization.Load(lang);
                    foreach (string key in new[] { "helper.joker", "helper.undo", "kind.ice_info", "track.text", "mistake.take_take" })
                    {
                        string text = Localization.T(key, "5", "6");
                        var words = new System.Collections.Generic.HashSet<string>();   // what the lines may be made of
                        string[] parts = text.Split('\u200b', ' ');
                        for (int i = 0; i < parts.Length; i++)
                        {
                            string line = "";
                            for (int j = i; j < parts.Length; j++) words.Add(line += parts[j]);
                        }
                        foreach (float width in new[] { 180f, 240f, 300f })
                        {
                            var t = Kit.Block(Stage.Screens, "Text", text, FontKind.Sans, 15, 21, Color.white, 0, 0, width);
                            t.ForceMeshUpdate();
                            if (width < 200f) Assert.Greater(t.textInfo.lineCount, 1, key);
                            for (int l = 0; l < t.textInfo.lineCount; l++)
                            {
                                var info = t.textInfo.lineInfo[l];
                                string line = "";
                                for (int c = info.firstCharacterIndex; c <= info.lastCharacterIndex; c++) line += t.textInfo.characterInfo[c].character;
                                line = line.Replace("\u200b", "").Replace(" ", "");
                                Assert.IsTrue(words.Contains(line), lang + " " + key + ": a word is cut in the line '" + line + "'");
                                Assert.LessOrEqual(info.length, width + 1, key);
                            }
                        }
                    }
                }
            }
            finally { Localization.Load("en"); }
        }

        [Test]
        public void PopupIsAsHighAsItsContentAndCentredWithItsPlate()
        {
            Make(390, 844, 47, 34);
            var p = Popup.Open(Stage, "Test", "Paused");
            p.AddRoundIcon(UiIcon.Warning);
            p.Content.Box("Buttons", 306, 54, 20);
            p.Fit();
            var frame = OnScreen(p.Frame);
            Assert.AreEqual(46 + 80 + 20 + 54 + 37, frame.height, 0.1f);
            Assert.AreEqual(358f, frame.width, 0.1f);
            Assert.AreEqual(422f, (frame.yMin - 29 + frame.yMax) / 2, 0.1f);
            AreClose(new Rect(70, frame.y - 29, 250, 58), OnScreen((RectTransform)p.Frame.Find("TitlePlate")), "plate");
        }

        [Test]
        public void TooLongPopupStaysOnTheScreenAndScrolls()
        {
            Make(375, 667, 20, 0);
            var p = Popup.Open(Stage, "Test", "Long");
            p.Content.Box("Much", 306, 900);
            p.Fit();
            var frame = OnScreen(p.Frame);
            Assert.GreaterOrEqual(frame.yMin - 29, Stage.Fit.SafeTop);
            Assert.LessOrEqual(frame.yMax, Stage.Fit.Size.y);
            Assert.IsNotNull(p.Frame.GetComponentInChildren<ScrollRect>());
        }

        [Test]
        public void LongWordsGetSmallerInsteadOfLeavingTheButton()
        {
            Make(390, 844, 47, 34);
            var b = Parts.Half(Stage.Screens, "Long", Parts.Look.Gold, "Werbung ansehen !", 0, 0, null);
            Canvas.ForceUpdateCanvases();
            var label = b.GetComponentInChildren<TextMeshProUGUI>();
            label.ForceMeshUpdate();
            Assert.AreEqual(1, label.textInfo.lineCount);
            Assert.Less(label.fontSize, 15f);
            Assert.GreaterOrEqual(label.fontSize, Kit.MinText);
            Assert.LessOrEqual(label.textBounds.size.x, 148 - 2 * Kit.ButtonPad + 0.5f);
        }

        /// <summary>Words of the buttons that stand in pairs in a popup, 148 wide; true = with the film icon in front.</summary>
        static readonly Dictionary<string, bool> HalfButtons = new Dictionary<string, bool>
        {
            { "ui.no", false }, { "ui.next", false }, { "win.double", true }, { "ui.watch_ad", true }, { "leave.yes", false }, { "leave.no", false },
            { "restart.yes", false }, { "restart.no", false }, { "ui.close", false }, { "ui.try_again", false }, { "ui.play_again", false },
            { "ui.got_it", false }, { "home.map", false }
        };

        [Test]
        public void EveryWordOfAPairFitsItsButton([Values("en", "de", "fr", "es", "pt-BR", "it", "ru", "tr", "ja", "ko", "az")] string lang)
        {
            Make(390, 844, 47, 34);
            Localization.Load(lang);
            foreach (var kv in HalfButtons)
            {
                var b = Parts.Half(Stage.Screens, kv.Key, Parts.Look.Green, Localization.T(kv.Key), 0, 0, null);
                if (kv.Value) Parts.AddIcon(b, UiIcon.Video, 17, 17, 6);
                Canvas.ForceUpdateCanvases();
                var label = b.GetComponentInChildren<TextMeshProUGUI>();
                label.ForceMeshUpdate();
                Assert.AreEqual(1, label.textInfo.lineCount, lang + " " + kv.Key);
                Assert.LessOrEqual(label.textBounds.size.x, 148 - 2 * Kit.ButtonPad - (kv.Value ? 23 : 0) + 1f, lang + " " + kv.Key + ": " + label.text);
            }
        }

        [Test]
        public void EveryButtonIsBigEnoughForAFingerOnTheSmallestPhone()
        {
            Make(375, 667, 20, 0);
            var close = Kit.Press(Kit.Pic(Stage.Screens, "Close", Art.Ui("btn_close_v1"), 0, 0, 30, 30), null);
            var pad = close.image.raycastPadding;
            float points = Stage.Fit.Scale / 2f;   // points per unit
            Assert.GreaterOrEqual((30 - pad.x - pad.z) * points, 44f);
            Assert.GreaterOrEqual((30 - pad.y - pad.w) * points, 44f);
        }

        [Test]
        public void CardsAreFiveBySevenAndEveryRankHasTheSameHeight()
        {
            Make(390, 844, 47, 34);
            float height = 0;
            for (int rank = 1; rank <= 13; rank++)
            {
                var c = CardPicture.Create(Stage.Screens, "Card", 0, 0, 58);
                c.ShowBoard(new Card(rank, rank % 4, Direction.Up), false);
                Assert.AreEqual(5f / 7f, c.Rect.rect.width / c.Rect.rect.height, 0.001f);
                if (rank == 1) height = c.Rank.rect.height;
                Assert.AreEqual(height, c.Rank.rect.height, 0.01f);
                Assert.Less(c.Rank.anchorMax.x, c.Suit.anchorMin.x, "rank " + rank + " touches the suit");
            }
        }

        [Test]
        public void ColonGetsASmallGapBeforeIt()
        {
            Make(390, 844, 47, 34);
            var t = Kit.Line(Stage.Screens, "T", "Next: Rome", FontKind.Sans, 14, Color.white, 0, 0, 200, 20);
            Assert.AreEqual("Next<space=0.1em>: Rome", t.text);
        }

        [Test]
        public void ALinkHasItsLineFourPointsUnderTheLetters()
        {
            Make(390, 844, 47, 34);
            var t = Kit.Line(Stage.Screens, "T", "Show my mistake", FontKind.SansSemi, 15, Color.white, 0, 0, 300, 44).Underline(Color.white);
            var line = (RectTransform)t.transform.Find("Underline");
            float middle = line.localPosition.y;
            Assert.AreEqual(t.textInfo.lineInfo[0].baseline - 4, middle, 0.1f);
            Assert.AreEqual(t.textBounds.size.x, line.rect.width, 3f);
        }

        [Test]
        public void OnlyTheCityIsSeenBehindAPopup()
        {
            Make(390, 844, 47, 34);
            var behind = Stage.Screens.GetComponentInParent<CanvasGroup>();
            Assert.AreSame(behind, Stage.Shades.GetComponentInParent<CanvasGroup>());
            Assert.IsNull(Stage.Backdrops.GetComponentInParent<CanvasGroup>());
            var popup = Kit.Fill(Stage.Popups, "Popup");
            Stage.HideBehindPopups();
            Assert.AreEqual(0f, behind.alpha);
            Stage.Remove(popup.gameObject);
            Stage.HideBehindPopups();
            Assert.AreEqual(1f, behind.alpha);
        }

        [Test]
        public void TheOfferOfTwoCardsStandsInFrontOfTheCityWithoutTheTable()
        {
            Make(390, 844, 47, 34);
            CityBackdrop.Game(Stage, 0);
            var pause = Kit.Fill(Stage.Popups, "Pause");
            Stage.HideBehindPopups();
            Assert.AreEqual(1f, Stage.Table.alpha, "other popups show the table");
            Stage.Remove(pause.gameObject);
            var offer = Kit.Fill(Stage.Popups, HeadStartPopup.Name);
            Stage.WithoutTable = offer;
            Stage.HideBehindPopups();
            Assert.AreEqual(0f, Stage.Table.alpha);
            Stage.Remove(offer.gameObject);
            Stage.HideBehindPopups();
            Assert.AreEqual(1f, Stage.Table.alpha);
        }

        [Test]
        public void TheCoinNumberIsSmallerFromTenThousandOn()
        {
            Make(390, 844, 47, 34);
            var pill = CoinPill.Game(Stage.Screens, 0, 0);
            var text = pill.Rect.GetComponentInChildren<TMP_Text>();
            pill.Set(9999);
            Assert.AreEqual(16f, text.fontSizeMax);
            pill.Set(12480);
            Assert.AreEqual(14f, text.fontSizeMax);
        }

        [Test]
        public void TheVersionHasThreeNumbers()
        {
            Assert.AreEqual("1.0.0", SettingsPopup.FullVersion("1.0"));
            Assert.AreEqual("1.2.3", SettingsPopup.FullVersion("1.2.3"));
        }

        [Test]
        public void DigitsOfARewardStandCloseTogether()
        {
            Make(390, 844, 47, 34);
            float one = DigitRow.Width("1", 32), two = DigitRow.Width("11", 32);
            Assert.AreEqual(2 * one - 1f, two, 0.05f);   // 10 source pixels of 320 at a height of 32
            Assert.AreEqual(DigitRow.Width("+100", 26), DigitRow.Create(Stage.Screens, "D", "+100", 26, 100, 0, true), 0.01f);
        }
    }
}
