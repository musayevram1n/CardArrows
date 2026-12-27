using System.Collections;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>Every card on levels 1-20 must receive a tap at its centre and near all four corners.</summary>
    public class CardTouchTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator EveryCardOnLevels1To20ReceivesTaps()
        {
            var problems = new System.Collections.Generic.List<string>();
            for (int level = 1; level <= 20; level++)
            {
                yield return OpenLevel(level);
                yield return null;
                Assert.Greater(System.Linq.Enumerable.Count(Game.TappableCards()), 0, "Level " + level + " shows no cards");
                foreach (var p in RaycastProbe.CheckCards(Game, App_.Stage.Canvas)) problems.Add("Level " + level + ": " + p);

                // Take one takeable card and probe the others while it is still flying.
                var v = FirstCard(CanTake);
                if (v != null) Tap(v.X, v.Y);
                yield return new WaitForSecondsRealtime(0.1f);
                foreach (var p in RaycastProbe.CheckCards(Game, App_.Stage.Canvas)) problems.Add("Level " + level + " (card flying): " + p);
            }
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }
    }
}
