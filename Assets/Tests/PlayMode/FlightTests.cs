using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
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
            yield return OpenLevel(1);
            FaceCard before = Game.State.Top;
            var card = Game.Pointer.Target;
            card.GetComponent<Button>().onClick.Invoke();
            Assert.AreNotEqual(before, Game.State.Top, "the card was not taken");
            Assert.AreEqual(before, Game.ShownTop, "the table card changed before the card landed");

            // The flying card is drawn below the lesson text (earlier sibling = behind) and above the table card.
            yield return null;
            Assert.AreEqual("Flight", card.parent.name);
            Assert.Less(card.parent.GetSiblingIndex(), Game.Area.Find("Message").GetSiblingIndex());
            Assert.Greater(card.parent.GetSiblingIndex(), Game.Area.Find("TableCard").GetSiblingIndex());

            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
        }

        [UnityTest]
        public IEnumerator DrawDuringAFlightIsNotOverwrittenByTheLandingCard()
        {
            yield return OpenLevel(12);
            var v = FirstCard(CanTake);
            if (v != null) Tap(v.X, v.Y);
            Press("Stock");
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Game.State.Top, Game.ShownTop);
        }

        [UnityTest]
        public IEnumerator UndoBringsTheCardBack()
        {
            yield return OpenLevel(16);
            while (FirstCard(CanTake) == null) Press("Stock");
            int cards = System.Linq.Enumerable.Count(Game.TappableCards()), undos = App_.Boosters.Count(BoosterType.Undo);
            FaceCard top = Game.State.Top;
            var v = FirstCard(CanTake);
            Tap(v.X, v.Y);
            Assert.AreEqual(cards - 1, System.Linq.Enumerable.Count(Game.TappableCards()));
            Press("Helper Undo");
            Assert.AreEqual(cards, System.Linq.Enumerable.Count(Game.TappableCards()));
            Assert.AreEqual(top, Game.ShownTop);
            Assert.AreEqual(undos - 1, App_.Boosters.Count(BoosterType.Undo));
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(top, Game.ShownTop, "the landing card changed the table card after an undo");
        }
    }
}
