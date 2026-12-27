using System.Collections;
using CardArrows.Core;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    public class TagTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator BannerAppearsOnlyOnTaggedLevelsAndGoesAway()
        {
            App_.Boosters.GrantUnlocks(25);
            foreach (int level in new[] { 14, 15, 25 })
            {
                App_.ShowGame(level);
                yield return null;
                var banner = Popup(DifficultyBanner.Name);
                Assert.AreEqual(LevelTags.Of(level) != LevelTag.Normal, banner != null, "Level " + level);
                if (banner == null) continue;
                yield return new WaitForSecondsRealtime(2.3f);
                Assert.IsNull(Popup(DifficultyBanner.Name), "Level " + level + ": the banner stays");
            }
        }
    }
}
