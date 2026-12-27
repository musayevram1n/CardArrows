using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The painted interface: icon buttons without text, badges with counts and prices, locked helpers.</summary>
    public class UiArtTests : PlayTestBase
    {
        [Test]
        public void EveryPaintedPictureIsInTheGame()
        {
            Assert.IsNotNull(Art.Button); Assert.IsNotNull(Art.Plate); Assert.IsNotNull(Art.Tray);
            foreach (UiIcon icon in System.Enum.GetValues(typeof(UiIcon))) Assert.IsNotNull(Art.IconSprite(icon), icon.ToString());
            Assert.AreNotEqual(Vector4.zero, Art.Tray.border, "the tray is not 9-sliced");
        }

        [UnityTest]
        public IEnumerator TopButtonsAreIconsWithoutText()
        {
            yield return OpenLevel(20);
            foreach (var name in new[] { "Home", "Restart" })
            {
                var b = Find(name);
                Assert.IsNull(b.GetComponentInChildren<TMP_Text>(), name + " has a text");
                Assert.IsNotNull(b.Find("Icon").GetComponent<Image>().sprite, name + " has no icon");
            }
        }

        [UnityTest]
        public IEnumerator HelperBadgeShowsTheCountThenThePrice()
        {
            yield return OpenLevel(20);
            Assert.AreEqual(App_.Boosters.Count(BoosterType.Hint).ToString(), Game.HelperBadge(BoosterType.Hint));
            Assert.IsFalse(Find("Helper Hint/Badge/Coin").gameObject.activeSelf, "a coin is shown while the player has hints");
            while (App_.Boosters.Count(BoosterType.Hint) > 0) App_.Boosters.TryConsume(BoosterType.Hint);
            yield return OpenLevel(20);
            Assert.AreEqual(Boosters.Price(BoosterType.Hint).ToString(), Game.HelperBadge(BoosterType.Hint));
            Assert.IsTrue(Find("Helper Hint/Badge/Coin").gameObject.activeSelf, "the price has no coin");
        }

        [UnityTest]
        public IEnumerator ALockedHelperTellsWhenItOpens()
        {
            yield return OpenLevel(7);
            Assert.IsFalse(Game.Helper(BoosterType.Hint).Locked);
            Assert.IsTrue(Game.Helper(BoosterType.Joker).Locked);
            Press("Helper Undo");
            Assert.AreEqual(Localization.T("msg.opens_at", 15), Game.MessageText);
        }

        [UnityTest]
        public IEnumerator ANewHelperIsExplainedOnce()
        {
            App_.Boosters.GrantUnlocks(9);
            App_.ShowGame(10);
            yield return null;
            PressIn(NewPopup.Name, "Ok");
            Assert.IsNull(Popup(NewPopup.Name));
            Assert.AreEqual("2", Game.HelperBadge(BoosterType.Joker));
            App_.ShowGame(10);
            yield return null;
            Assert.IsNull(Popup(NewPopup.Name));
        }

        [UnityTest]
        public IEnumerator StockBadgeShowsTheCardsLeft()
        {
            yield return OpenLevel(20);
            Assert.AreEqual(Game.State.StockCount.ToString(), TextOf("Count"));
            Press("Stock");
            Assert.AreEqual(Game.State.StockCount.ToString(), TextOf("Count"));
        }
    }
}
