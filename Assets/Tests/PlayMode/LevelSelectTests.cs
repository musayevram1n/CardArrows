using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class LevelSelectTests : PlayTestBase
    {
        RectTransform Root { get { return (RectTransform)App_.Canvas.transform.Find("SafeArea").GetChild(App_.Canvas.transform.Find("SafeArea").childCount - 1); } }

        void Unlock(int upTo) { for (int l = 1; l < upTo; l++) App_.Progress.RecordWin(l, 1); }

        [UnityTest]
        public IEnumerator LockedLevelSaysWhichLevelComesFirst()
        {
            Unlock(6);
            App_.Show(new LevelSelectScreen(App_, 0));
            yield return null;
            Assert.IsEmpty(Root.Find("Message").GetComponent<Text>().text);
            Click(Root, "Grid/Level 9/Circle");
            Assert.IsInstanceOf<LevelSelectScreen>(App_.Current, "a locked level must not start");
            StringAssert.Contains("6", Root.Find("Message").GetComponent<Text>().text);
            yield return null;
            yield return null;
            Assert.AreNotEqual(0f, ((RectTransform)Root.Find("Grid/Level 9/Circle/LockHolder/Lock")).anchoredPosition.x, "the lock does not shake");
        }

        [UnityTest]
        public IEnumerator CityButtonsOpenOnlyUnlockedCities()
        {
            Unlock(45);   // Baku and Istanbul done, Rome open
            App_.Show(new LevelSelectScreen(App_, 2));
            yield return null;
            Assert.IsNull(Root.Find("NextCity"), "Paris is still locked");
            Click(Root, "PrevCity");
            yield return null;
            Assert.IsNotNull(Root.Find("Grid/Level 21"));
            Assert.IsNotNull(Root.Find("NextCity"));
            Click(Root, "PrevCity");
            yield return null;
            Assert.IsNotNull(Root.Find("Grid/Level 1"));
            Assert.IsNull(Root.Find("PrevCity"));
            Click(Root, "NextCity");
            yield return null;
            Assert.IsNotNull(Root.Find("Grid/Level 40"));
        }
    }
}
