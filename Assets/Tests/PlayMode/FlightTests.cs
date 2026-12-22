using System.Collections;
using CardArrows.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class FlightTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator TableCardChangesOnlyWhenTheFlyingCardLands()
        {
            App_.ShowGame(1);
            yield return null;
            FaceCard before = Game.State.Top;
            var card = Game.PointerTarget;
            card.GetComponent<Button>().onClick.Invoke();
            Assert.AreNotEqual(before, Game.State.Top, "the card was not taken");
            Assert.AreEqual(before, Game.ShownTop, "the table card changed before the card landed");

            // The flying card is drawn below the lesson text (earlier sibling = behind).
            Assert.AreEqual("Flight", card.parent.name);
            Assert.Less(card.parent.GetSiblingIndex(), Game.Root.Find("Message").GetSiblingIndex());

            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
        }

        [UnityTest]
        public IEnumerator DrawDuringAFlightIsNotOverwrittenByTheLandingCard()
        {
            App_.ShowGame(12);
            yield return null;
            foreach (var v in Game.TappableCards())
                if (Game.State.CanTake(v.X, v.Y)) { v.Rect.GetComponent<Button>().onClick.Invoke(); break; }
            Click(Game.Root, "Stock");
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
        }
    }
}
