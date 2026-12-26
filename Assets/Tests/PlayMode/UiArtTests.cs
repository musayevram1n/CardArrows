using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The painted interface: icon buttons without text, badges with counts and prices, the streak reward with its amount.</summary>
    public class UiArtTests : PlayTestBase
    {
        [Test]
        public void EveryPaintedPictureIsInTheGame()
        {
            Assert.IsNotNull(Art.Button); Assert.IsNotNull(Art.Plate); Assert.IsNotNull(Art.Tray);
            foreach (UiIcon icon in System.Enum.GetValues(typeof(UiIcon))) Assert.IsNotNull(Art.IconSprite(icon), icon.ToString());
            Assert.AreNotEqual(Vector4.zero, Art.Button.border, "the button is not 9-sliced");
            Assert.AreNotEqual(Vector4.zero, Art.Plate.border, "the plate is not 9-sliced");
            Assert.AreNotEqual(Vector4.zero, Art.Tray.border, "the tray is not 9-sliced");
        }

        [UnityTest]
        public IEnumerator TopButtonsAreIconsWithoutText()
        {
            App_.ShowGame(20);
            yield return null;
            foreach (var name in new[] { "Menu", "Restart" })
            {
                var b = Game.Root.Find(name);
                Assert.IsNull(b.GetComponentInChildren<Text>(), name + " still has a text");
                Assert.IsNotNull(b.Find("Icon").GetComponent<Image>().sprite, name + " has no icon");
            }
        }

        [UnityTest]
        public IEnumerator BoosterBadgeShowsTheCountThenThePrice()
        {
            App_.ShowGame(20);
            yield return null;
            Assert.AreEqual(App_.Boosters.Count(BoosterType.Hint).ToString(), Game.BoosterBadge(BoosterType.Hint));
            var coin = Game.Root.Find("Booster Hint/Badge/Coin").gameObject;
            Assert.IsFalse(coin.activeSelf, "a coin is shown while the player has hints");

            while (App_.Boosters.Count(BoosterType.Hint) > 0) App_.Boosters.TryConsume(BoosterType.Hint);
            App_.ShowGame(20);
            yield return null;
            Assert.AreEqual(Boosters.Price(BoosterType.Hint).ToString(), Game.BoosterBadge(BoosterType.Hint));
            Assert.IsTrue(Game.Root.Find("Booster Hint/Badge/Coin").gameObject.activeSelf, "the price has no coin");
        }

        [UnityTest]
        public IEnumerator StockBadgeShowsTheCardsLeft()
        {
            App_.ShowGame(20);
            yield return null;
            var label = Game.Root.Find("Stock/Count/Fill/Label").GetComponent<Text>();
            Assert.AreEqual(Game.State.StockCount.ToString(), label.text);
            Click(Game.Root, "Stock");
            Assert.AreEqual(Game.State.StockCount.ToString(), label.text);
        }

        [UnityTest]
        public IEnumerator StreakRewardIsShownWithItsAmount()
        {
            App_.ShowGame(20);
            yield return null;
            var amount = Game.Root.Find("Streak/Track/Reward/Amount").GetComponent<Text>();
            Assert.AreEqual("+" + Streak.CoinReward, amount.text, "a coin without a number in the top bar");
        }
    }
}
