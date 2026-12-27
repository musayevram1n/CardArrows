using System.Collections;
using System.Collections.Generic;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>Loading, Home, Map, Album and City completed: what they show and where their buttons lead.</summary>
    public class MenuTests : PlayTestBase
    {
        void Unlock(int upTo) { for (int l = 1; l < upTo; l++) App_.Progress.RecordWin(l, 2); }

        Transform Find(string name)
        {
            int slash = name.IndexOf('/');
            string first = slash < 0 ? name : name.Substring(0, slash);
            foreach (var t in App_.Stage.Canvas.GetComponentsInChildren<Transform>(true))
                if (t.name == first) return slash < 0 ? t : t.Find(name.Substring(slash + 1));
            return null;
        }

        string TextOf(string name) { return Find(name).GetComponentInChildren<TMP_Text>().text; }
        void Press(string name) { Find(name).GetComponent<Button>().onClick.Invoke(); }

        [UnityTest]
        public IEnumerator FirstStartLoadsAndGoesStraightToLevelOne()
        {
            App_.Init(Save, true);
            Assert.IsInstanceOf<LoadingScreen>(App_.Current);
            StringAssert.Contains(Localization.City(0), TextOf("Line"));
            StringAssert.StartsWith(Localization.T("loading.begins", ""), TextOf("Line"));
            for (float t = 0; t < 5 && App_.Current is LoadingScreen; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsInstanceOf<GameScreen>(App_.Current);
            Assert.AreEqual(1, Game.Level.Number);
        }

        [UnityTest]
        public IEnumerator AReturningPlayerSeesHome()
        {
            Unlock(22);
            App_.Init(Save, true);
            Assert.AreEqual(Localization.T("loading.continues", Localization.City(1)), TextOf("Line"));
            for (float t = 0; t < 5 && App_.Current is LoadingScreen; t += Time.unscaledDeltaTime) yield return null;
            Assert.IsInstanceOf<HomeScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator HomeShowsTheCurrentLevelAndCity()
        {
            Unlock(22);
            App_.ShowHome();
            yield return null;
            Assert.AreEqual("22", TextOf("Number"));
            Assert.AreEqual(Localization.City(1), TextOf("TitlePlate"));
            Assert.AreEqual(Localization.T("home.levels", 1, 20), TextOf("CityChip"));
            Press("Cta");
            Assert.AreEqual(22, Game.Level.Number);
        }

        [UnityTest]
        public IEnumerator DailyIsHiddenUntilLevelSevenWasWon()
        {
            Unlock(7);
            App_.ShowHome();
            yield return null;
            Assert.IsNull(Find("Daily"));
            App_.Progress.RecordWin(7, 1);
            App_.ShowHome();
            yield return null;
            Assert.IsNotNull(Find("Daily"));
            Assert.IsNotNull(Find("Daily").Find("Badge"), "today's puzzle is not solved");
            App_.Daily.RecordSolved(App_.Today, App_.Today);
            App_.ShowHome();
            yield return null;
            Assert.IsNull(Find("Daily").Find("Badge"));
            Press("Daily");
            Assert.IsInstanceOf<DailyScreen>(App_.Current);
            Press("Back");
            Assert.IsInstanceOf<HomeScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator EveryButtonOfHomeLeadsSomewhere()
        {
            Unlock(9);
            var ways = new Dictionary<string, System.Type>
            {
                { "Map", typeof(MapScreen) }, { "Album", typeof(AlbumScreen) }, { "Shop", typeof(ShopScreen) }, { "Coins", typeof(ShopScreen) },
                { "Settings", typeof(SettingsScreen) }, { "LevelCard", typeof(GameScreen) }
            };
            foreach (var way in ways)
            {
                App_.ShowHome();
                yield return null;
                Press(way.Key);
                Assert.IsInstanceOf(way.Value, App_.Current, way.Key);
            }
            App_.ShowAlbum();
            yield return null;
            Press("Home");
            Assert.IsInstanceOf<HomeScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator MapPlaysFinishedLevelsAgainButNotLockedOnes()
        {
            Unlock(23);
            App_.ShowMap();
            yield return null;
            Press("Level 24/Node");
            Assert.IsInstanceOf<MapScreen>(App_.Current, "a locked level must not start");
            Press("Level 21/Node");
            Assert.AreEqual(21, Game.Level.Number);

            App_.ShowMap();
            yield return null;
            Assert.IsNull(Find("Level 1"), "far levels are made only when they are scrolled into view");
            App_.Stage.Canvas.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition = 0;
            yield return null;
            Press("Level 1/Node");
            Assert.AreEqual(1, Game.Level.Number);
        }

        [UnityTest]
        public IEnumerator TheEndOfACityOpensItsPageAndThenTheNextCity()
        {
            Unlock(21);
            App_.ShowCityCompleted(0);
            yield return null;
            Assert.AreEqual(Localization.T("city.completed", Localization.City(0)), TextOf("Title"));
            Assert.AreEqual("40 / 60", TextOf("Stars"));
            Assert.AreEqual(Localization.City(1), TextOf("NextCity"));
            Press("Cta");
            Assert.IsInstanceOf<MapScreen>(App_.Current);
            Assert.AreEqual(Localization.City(1), TextOf("TitlePlate"));
        }

        [UnityTest]
        public IEnumerator AfterTheLastCityNewOnesAreAnnounced()
        {
            Save.SetInt(Progress.KeyUnlocked, 301);
            App_.ShowCityCompleted(14);
            yield return null;
            Assert.AreEqual(Localization.T("city.soon"), TextOf("Soon"));
            Assert.IsNull(Find("Strip"), "no picture without a next city");
            Press("Cta");
            yield return null;
            Assert.AreEqual(Localization.T("city.soon"), TextOf("Soon"));
            Assert.IsNotNull(Find("Level 300"));
        }

        [UnityTest]
        public IEnumerator AlbumShowsAPictureForEveryFinishedCity()
        {
            Unlock(42);
            App_.ShowAlbum();
            yield return null;
            for (int i = 0; i < Cities.Count; i++)
                Assert.AreEqual(i < 2, Find("Postcard " + Cities.Keys[i]).Find("Photo") != null, Cities.Keys[i]);
            Assert.AreEqual(Localization.T("album.count", 2, 15), TextOf("Count"));
        }
    }
}
