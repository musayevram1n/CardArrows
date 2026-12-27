using System.Collections;
using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    public class StreakBarTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator BarAndSuitLightAppearFromLevel11()
        {
            foreach (int level in new[] { 10, 11, 60 })
            {
                yield return OpenLevel(level);
                bool active = level >= 11;
                Assert.AreEqual(active, Game.Top.HasStreak, "Level " + level);
                Assert.AreEqual(active, Find("TableCard/SuitLight").gameObject.activeSelf, "Level " + level);
                if (active) Assert.AreEqual("+" + Streak.CoinReward, TextOf("Reward"));
            }
        }

        [UnityTest]
        public IEnumerator TakingFillsTheBarAndDrawingEmptiesIt()
        {
            yield return OpenLevel(30);
            for (int i = 0; i < 30 && Game.Streak.Points == 0; i++) MakeAMove();
            Assert.Greater(Game.Streak.Points, 0);
            Assert.IsTrue(Game.Top.StreakFilled);
            Press("Stock");
            Assert.AreEqual(0, Game.Streak.Points);
            Assert.IsFalse(Game.Top.StreakFilled);
        }

        [UnityTest]
        public IEnumerator BarIsGoneWhenTheLevelHasNoMoreRewards()
        {
            Streak.TryPay(App_.Progress, App_.Boosters, 30, 1);
            Streak.TryPay(App_.Progress, App_.Boosters, 30, 2);
            yield return OpenLevel(30);
            Assert.IsFalse(Game.Top.HasStreak);
        }
    }
}
