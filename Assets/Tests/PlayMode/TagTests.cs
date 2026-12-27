using System.Collections;
using CardArrows.Core;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class TagTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator BannerAppearsOnlyOnTaggedLevelsAndGoesAway()
        {
            foreach (int level in new[] { 14, 15, 25 })
            {
                App_.ShowGame(level);
                yield return null;
                var tag = LevelTags.Of(level);
                var banner = Game.Root.Find(TagBadge.BannerName);
                Assert.AreEqual(tag != LevelTag.Normal, banner != null, "Level " + level);
                if (banner == null) continue;
                Assert.AreEqual(TagBadge.Text(tag), banner.Find("Label").GetComponent<Text>().text);
                Assert.IsFalse(banner.GetComponent<CanvasGroup>().blocksRaycasts, "the banner must not catch taps");
                yield return new WaitForSecondsRealtime(2f);
                Assert.IsNull(Game.Root.Find(TagBadge.BannerName), "Level " + level + ": the banner stays");
            }
        }
    }
}
