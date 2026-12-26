#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>Fireflies, petals, butterflies, sparrows and steam: there at the right time, and never in anyone's way.</summary>
    public sealed class SmallLifeTest
    {
        private const float LongestWait = 90f; // Real seconds. It goes on as soon as the thing happens.

        private EconomyConfig economy;
        private float usualRain;

        [SetUp]
        public void SetUp()
        {
            economy = AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset");
            usualRain = economy.rainChance;
        }

        [TearDown]
        public void TearDown()
        {
            economy.rainChance = usualRain;
            TestScene.CleanUp();
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator EverythingIsThereAtItsOwnHourAndInNobodysWay()
        {
            Assert.LessOrEqual(LifeShapes.Fireflies().Triangles + LifeShapes.Daytime().Triangles + LifeShapes.Steam().Triangles * 2, 700);
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Room room = game.Rooms[0];
            Assert.IsTrue(game.StartBuilding(room));
            game.FinishBuilding(room);

            yield return Open(1, 12);
            foreach (string name in new[] { "Fireflies", "Petals, butterflies and sparrows", "Restaurant steam", "Warung steam" })
            {
                Renderer item = Find(name);
                Assert.IsNull(item.GetComponent<Collider>(), name + " must not stop anyone.");
                Assert.AreEqual(ShadowCastingMode.Off, item.shadowCastingMode, name);
                Assert.IsFalse(ShaderUtil.ShaderHasError(item.sharedMaterial.shader), name + ": the shader has a mistake.");
                Assert.IsTrue(item.sharedMaterial.shader.isSupported, name + ": this computer can't use the shader.");
            }
            AssertShown(false, true, true, "at noon");
            Assert.IsFalse(Find("Restaurant steam").gameObject.activeInHierarchy, "Without the food stall there is no steam.");

            var life = Object.FindFirstObjectByType<SmallLife>();
            Assert.IsTrue(life.SparrowsAreHere, "The day starts with the sparrows on the ground.");
            Vector3 before = life.SparrowSpot;
            Transform owner = Object.FindFirstObjectByType<OwnerController>().transform;
            var body = owner.GetComponent<CharacterController>();
            body.enabled = false; // Otherwise it ignores a new position.
            owner.position = before + new Vector3(0.5f, 0.1f, before.z > 0f ? -1.2f : 1.2f);
            body.enabled = true;
            yield return WaitUntil(() => life.SparrowsAreGone, "The sparrows fly off when the owner comes near.");
            yield return WaitUntil(() => life.SparrowsAreHere, "The sparrows come back.");
            Assert.Greater(Vector3.Distance(owner.position, life.SparrowSpot), 3f, "They land away from the owner.");

            yield return Open(1, 20);
            AssertShown(true, false, true, "in the evening");
            yield return Open(1, 23);
            AssertShown(true, false, false, "at 23.00, when nobody cooks");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator OnlyTheSteamStaysInTheRain()
        {
            economy.rainChance = 1f;
            yield return TestScene.LoadNewGame();
            Object.FindFirstObjectByType<HotelDirector>().Game.TidyLand();
            yield return null;
            long rainy = FindRainyAfternoon();
            var hour = (int)(rainy % GameClock.MinutesPerDay / 60);

            yield return Open(1, hour);
            AssertShown(false, true, true, "at the same hour of a dry day");
            yield return Open(rainy);
            Assert.Greater(Object.FindFirstObjectByType<HotelDirector>().Game.RainStrength, 0.1, "It rains now.");
            AssertShown(false, false, true, "in the rain");
            Assert.IsTrue(Object.FindFirstObjectByType<SmallLife>().SparrowsAreGone, "The sparrows are somewhere dry.");
        }

        /// <summary>The minute of the first heavy rain before 17.00. Rain is fixed for every day of a game.</summary>
        private long FindRainyAfternoon()
        {
            SaveData save = Object.FindFirstObjectByType<HotelDirector>().Game.ToSave();
            for (int day = 3; day < 40; day++)
            {
                for (int minute = 13 * 60 + 30; minute < 17 * 60; minute += 5)
                {
                    save.minute = GameClock.StartOfDay(day) + minute;
                    if (new HotelGame(economy.ToValues(), () => 0.5, save).RainStrength >= 1) return save.minute;
                }
            }
            Assert.Fail("It never rains in the afternoon.");
            return 0;
        }

        private static IEnumerator WaitUntil(Func<bool> happens, string what)
        {
            float end = Time.realtimeSinceStartup + LongestWait;
            while (!happens() && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue(happens(), what);
        }

        private static void AssertShown(bool fireflies, bool daytime, bool warungSteam, string when)
        {
            Assert.AreEqual(fireflies, Find("Fireflies").enabled, "Fireflies " + when);
            Assert.AreEqual(daytime, Find("Petals, butterflies and sparrows").enabled, "Petals, butterflies and sparrows " + when);
            Assert.AreEqual(warungSteam, Find("Warung steam").enabled, "Bu Sri's steam " + when);
        }

        private static Renderer Find(string name)
        {
            foreach (Renderer item in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (item.name == name) return item;
            }
            Assert.Fail(name + " is missing. Run Build Neighbourhood.");
            return null;
        }

        /// <summary>Closes the game and continues it at this minute.</summary>
        private static IEnumerator Open(int day, int hour) => Open(GameClock.StartOfDay(day) + hour * 60);

        private static IEnumerator Open(long minute)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = minute;
            save.plannedDay = (int)(minute / GameClock.MinutesPerDay) + 1;
            save.visitors.Clear();
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
        }
    }
}
#endif
