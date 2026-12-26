using System.Collections;
using CardArrows.Core;
using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    public class StreakBarTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator BarAndGlowAppearFromLevel11()
        {
            foreach (int level in new[] { 10, 11, 60 })
            {
                App_.ShowGame(level);
                yield return null;
                bool active = level >= 11;
                Assert.AreEqual(active, Game.Root.Find("Streak") != null, "Level " + level);
                var glow = Game.Root.Find("Top/SuitGlow");
                Assert.AreEqual(active, glow != null && glow.gameObject.activeSelf, "Level " + level);
            }
        }

        [UnityTest]
        public IEnumerator TakingFillsTheBarAndDrawingEmptiesIt()
        {
            App_.ShowGame(30);
            yield return null;
            for (int i = 0; i < 30 && Game.Streak.Points == 0; i++)
            {
                if (!Game.State.AnyMove()) { Click(Game.Root, "Stock"); continue; }
                foreach (var v in Game.TappableCards())
                    if (Game.State.CanTake(v.X, v.Y)) { Tap(v.X, v.Y); break; }
            }
            Assert.Greater(Game.Streak.Points, 0);
            Assert.IsTrue(Game.Root.Find("Streak/Track/Fill").gameObject.activeSelf);
            Click(Game.Root, "Stock");
            Assert.AreEqual(0, Game.Streak.Points);
            Assert.IsFalse(Game.Root.Find("Streak/Track/Fill").gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator BarIsGoneWhenTheLevelHasNoMoreRewards()
        {
            Streak.TryPay(App_.Progress, App_.Boosters, 30, 1);
            Streak.TryPay(App_.Progress, App_.Boosters, 30, 2);
            App_.ShowGame(30);
            yield return null;
            Assert.IsNull(Game.Root.Find("Streak"));
        }
    }
}
