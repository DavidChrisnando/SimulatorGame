#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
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
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The apps of the phone speak with pictures, colours and bars, and their few words stay large enough to read.</summary>
    public sealed class PhoneLookTest
    {
        private const int SmallestWords = 32;
        private const int MostPages = 12; // More would mean that the button for the next page never ends.

        private static readonly PhonePage[] Pages =
        {
            PhonePage.History, PhonePage.Finance, PhonePage.Reviews, PhonePage.Complaints, PhonePage.Missed, PhonePage.Investments, PhonePage.Level,
            PhonePage.Locked, PhonePage.Skills, PhonePage.Prices, PhonePage.Stock, PhonePage.Bank, PhonePage.Decor
        };

        private HotelGame game;
        private PhoneScreen phone;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void EveryPictureHasItsFile()
        {
            foreach (string name in Enum.GetNames(typeof(PhonePicture)).Skip(1))
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Art/UI/Phone/" + name + ".png"), name);
            }
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator EveryPageHasPicturesAndItsWordsFit([Values(0, 1, 3)] int stars)
        {
            yield return OpenHotel(stars, 12, 12);
            foreach (PhonePage page in Pages)
            {
                phone.OpenApp(page);
                yield return CheckPages(page.ToString());
            }
            phone.OpenApp(PhonePage.Prices);
            phone.Tap(0);
            yield return CheckPages("The price of Kamar 1");
            phone.OpenApp(PhonePage.Stock);
            int soap = Array.FindIndex(Rows(), row => row.name != "" && WordsIn(row).text.StartsWith("Sabun"));
            phone.Tap(soap);
            yield return CheckPages("Ordering soap");
            foreach (int person in Enumerable.Range(0, 2))
            {
                phone.OpenApp(PhonePage.Skills);
                if (person < Rows().Length) phone.Tap(person);
                yield return CheckPages("The skills of person " + person);
            }
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator SuppliesWarnWithTheirColourBeforeTheyAreGone()
        {
            yield return OpenHotel(0, 0, 20);
            phone.OpenApp(PhonePage.Stock);
            PhoneRowView soap = Rows().First(row => WordsIn(row).text.StartsWith("Sabun"));
            PhoneRowView sheets = Rows().First(row => WordsIn(row).text.StartsWith("Seprai"));
            Assert.AreEqual(PhoneTone.Bad, soap.Tone, "No soap is left.");
            Assert.AreEqual(0f, soap.Meter);
            Assert.AreEqual(PhoneTone.Plain, sheets.Tone);
            Assert.Greater(sheets.Meter, 0f);
            phone.Back();
            Assert.IsNotNull(GameObject.Find("Phone stock badge"), "The mark on the shop.");
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AnEmptyPageShowsOneCardWithAPicture()
        {
            yield return OpenHotel(0, 12, 12);
            phone.OpenApp(PhonePage.Stories);
            PhoneRowView card = Rows().Single();
            Assert.AreEqual("Belum ada apa-apa di sini.", WordsIn(card).text);
            Assert.IsNotNull(card.Picture);
            Assert.AreEqual(0f, ((RectTransform)card.transform).anchoredPosition.x, 0.01f, "In the middle.");
            yield return CheckPages("The empty page");
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ABrokenFanMarksTheAppOfTheRooms()
        {
            yield return OpenHotel(0, 12, 12);
            phone.Open();
            Assert.IsNull(GameObject.Find("Phone room badge"), "All rooms are fine.");
            phone.Close();
            yield return OpenHotel(0, 12, 12, true);
            phone.Open();
            Assert.IsNotNull(GameObject.Find("Phone room badge"));
            phone.OpenApp(PhonePage.Prices);
            Assert.AreEqual(PhoneTone.Bad, Rows()[0].Tone);
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheMapOfTheVillageIsAPageOfThePhone()
        {
            yield return OpenHotel(1, 12, 12);
            phone.Open();
            GameObject.Find("Phone map button").GetComponent<Button>().onClick.Invoke();
            yield return null;
            var map = Object.FindFirstObjectByType<VillageMap>();
            Assert.IsNotNull(map);
            Assert.AreEqual(AreaLook.Open, map.LookOf(VillageArea.PathBehind));
            Assert.IsEmpty(Rows(), "The map has the whole page.");
            Assert.AreEqual("", GameObject.Find("Phone receipt words").GetComponent<Text>().text);
            Assert.IsFalse(OnScreen(map.rectTransform).Overlaps(OnScreen((RectTransform)GameObject.Find("Phone back").transform)), "The button stays free.");
            phone.Back();
            Assert.IsNotNull(GameObject.Find("Phone home"));
            Assert.IsNull(Object.FindFirstObjectByType<VillageMap>());
            phone.Close();
        }

        private static Rect OnScreen(RectTransform item)
        {
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static PhoneRowView[] Rows() => Object.FindObjectsByType<PhoneRowView>(FindObjectsSortMode.None).OrderBy(row => row.name).ToArray();

        private static Text WordsIn(PhoneRowView row) => row.transform.Find(row.name + " words").GetComponent<Text>();

        /// <summary>Looks at each page of the list, as far as it goes.</summary>
        private static IEnumerator CheckPages(string page)
        {
            for (int i = 0; i < MostPages; i++)
            {
                yield return null;
                CheckRows(page + ", part " + (i + 1));
                GameObject older = GameObject.Find("Phone older");
                if (older == null) yield break;
                older.GetComponent<Button>().onClick.Invoke();
            }
        }

        private static void CheckRows(string page)
        {
            Rect inside = OnScreen((RectTransform)GameObject.Find("Phone back").transform.parent);
            PhoneRowView[] rows = Rows();
            foreach (PhoneRowView row in rows)
            {
                string where = page + ", " + row.name;
                bool hasFace = row.transform.Find(row.name + " face").gameObject.activeInHierarchy;
                Assert.IsTrue(hasFace || row.Picture != null, where + " has a picture.");
                Rect place = OnScreen((RectTransform)row.transform);
                Assert.GreaterOrEqual(place.xMin, inside.xMin - 1f, where);
                Assert.LessOrEqual(place.xMax, inside.xMax + 1f, where);
                foreach (PhoneRowView other in rows) Assert.IsFalse(row != other && place.Overlaps(OnScreen((RectTransform)other.transform)), where + " lies on " + other.name);
                foreach (Text words in row.GetComponentsInChildren<Text>()) CheckFit(words, where);
            }
        }

        private static void CheckFit(Text words, string where)
        {
            if (words.text == "") return;
            StringAssert.DoesNotContain("[", words.text, where + " has no missing words.");
            StringAssert.DoesNotContain("{", words.text, where);
            Vector2 size = words.rectTransform.rect.size;
            TextGenerationSettings settings = words.GetGenerationSettings(size);
            settings.resizeTextForBestFit = false;
            settings.fontSize = SmallestWords;
            TextGenerator generator = words.cachedTextGeneratorForLayout;
            Assert.LessOrEqual(generator.GetPreferredHeight(words.text, settings) / words.pixelsPerUnit, size.y + 1f, where + " is too high: " + words.text);
            TextGenerationSettings wide = words.GetGenerationSettings(Vector2.zero);
            wide.resizeTextForBestFit = false;
            wide.fontSize = SmallestWords;
            foreach (string word in words.text.Split(' ', '\n'))
            {
                Assert.LessOrEqual(generator.GetPreferredWidth(word, wide) / words.pixelsPerUnit, size.x + 1f, where + " would break inside a word: " + word);
            }
        }

        private IEnumerator OpenHotel(int stars, int soaps, int sheets, bool hasBrokenFan = false)
        {
            yield return TestScene.LoadNewGame();
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(12);
            yield return null; // Saving happens at the end of the frame.
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(5) + 10 * 60;
            save.plannedDay = 5; // Nobody comes by themselves.
            save.visitors.Clear();
            save.stars = stars;
            save.hasToilet = true;
            save.soaps = soaps;
            save.sheets = sheets;
            save.apps = Enum.GetValues(typeof(PhoneApp)).Cast<PhoneApp>().ToList();
            save.rooms[1].state = RoomState.Ready;
            foreach (RoomSave room in save.rooms.Take(2)) room.hasFan = true;
            foreach (MissedReason reason in Enum.GetValues(typeof(MissedReason))) save.missed.Add(new MissedGuest { minute = save.minute - 60, guestNumber = 1, reason = reason });
            if (hasBrokenFan)
            {
                save.brokenFanRoom = 1;
                save.fanBrokenAt = save.minute;
            }
            if (stars == 3)
            {
                save.hasUpstairs = save.hasWestLand = save.hasLaundry = save.hasCanopy = save.hasBreakfastDisplay = true;
                save.upstairsStages = 3;
                save.restaurantLevel = 3;
                foreach (RoomSave room in save.rooms) room.state = RoomState.Ready;
            }
            Assert.IsNull(save.FindProblem());
            Object.FindFirstObjectByType<HotelDirector>().enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            for (int i = 0; i < 3; i++) yield return null;
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            phone = Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
        }
    }
}
#endif
