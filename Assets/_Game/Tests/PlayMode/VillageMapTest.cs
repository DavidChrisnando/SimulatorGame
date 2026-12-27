#if UNITY_EDITOR // The words and prices are read from the project, which only works in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace HotelJuragan.Tests
{
    /// <summary>The map of the village on its own page, without the scene.</summary>
    public sealed class VillageMapTest
    {
        private GameObject page;
        private VillageMap map;
        private GameTexts texts;
        private EconomyValues values;

        [SetUp]
        public void SetUp()
        {
            texts = new GameTexts(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Game/Data/Texts.txt").text);
            values = AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset").ToValues();
            page = new GameObject("Map page", typeof(Canvas));
            page.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var item = new GameObject("Map", typeof(RectTransform), typeof(CanvasRenderer), typeof(VillageMap));
            item.transform.SetParent(page.transform, false);
            ((RectTransform)item.transform).sizeDelta = new Vector2(1460f, 620f);
            map = item.GetComponent<VillageMap>();
            Time.timeScale = 0f; // The phone stops the time.
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            Object.DestroyImmediate(page);
        }

        [UnityTest]
        public IEnumerator AStarOpensThePathBehindTheHotel()
        {
            map.Show(GameWith(0), texts);
            yield return null;
            Assert.AreEqual(AreaLook.Open, map.LookOf(VillageArea.Street));
            Assert.AreEqual(AreaLook.Closed, map.LookOf(VillageArea.PathBehind));
            int parts = map.transform.childCount;

            map.Show(GameWith(1), texts, Vector3.zero);
            yield return null;
            Assert.AreEqual(AreaLook.Open, map.LookOf(VillageArea.PathBehind));
            Assert.AreEqual(parts, map.transform.childCount, "It is built only once.");
            Assert.IsTrue(map.transform.Find("Map owner").gameObject.activeSelf);
            foreach (VillageArea area in new[] { VillageArea.Street, VillageArea.PathBehind, VillageArea.Fields, VillageArea.Square, VillageArea.Market })
            {
                Assert.AreEqual(!HotelGame.IsMade(area), map.transform.Find("Map soon " + area).gameObject.activeSelf, area.ToString());
            }
            Assert.IsEmpty(page.GetComponentsInChildren<Graphic>(true).Where(item => item.raycastTarget), "The map takes no taps.");
        }

        [UnityTest]
        public IEnumerator TheNamesAreLargeAndKeepApart([Values("", "Melati", "Penginapan Melati Indah")] string hotelName, [Values(-9f, 9f)] float ownerX)
        {
            map.Show(GameWith(1, hotelName), texts, new Vector3(ownerX, 0f, 0f));
            yield return null;
            Text[] words = map.GetComponentsInChildren<Text>();
            Assert.GreaterOrEqual(words.Length, 7);
            foreach (Text one in words)
            {
                Assert.GreaterOrEqual(one.fontSize, 32, one.name);
                Assert.IsFalse(one.text.StartsWith("["), one.text);
                Assert.IsTrue(Contains(map.rectTransform.rect, PlaceOf(one)), one.name + " is on the map.");
                foreach (Text other in words) Assert.IsFalse(one != other && PlaceOf(one).Overlaps(PlaceOf(other)), one.name + " covers " + other.name);
            }
        }

        /// <summary>The place of the words, with the edge of their sign.</summary>
        private static Rect PlaceOf(Text words)
        {
            var size = new Vector2(words.preferredWidth + 30f, 48f);
            return new Rect(words.rectTransform.anchoredPosition - 0.5f * size, size);
        }

        private static bool Contains(Rect box, Rect part) => part.xMin >= box.xMin && part.xMax <= box.xMax && part.yMin >= box.yMin && part.yMax <= box.yMax;

        private HotelGame GameWith(int stars, string hotelName = "")
        {
            SaveData save = new HotelGame(values, () => 0.5).ToSave();
            save.stars = stars;
            save.hotelName = hotelName;
            return new HotelGame(values, () => 0.5, save);
        }
    }
}
#endif
