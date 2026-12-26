#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The light of the lantern at Kamar 1, the windows with curtains, the lamps on the hotel's sign and the lanterns of the restaurant.</summary>
    public sealed class LampGlowTest
    {
        private static readonly string[] Patches = { "Kamar 1 lantern light wall", "Kamar 1 lantern light step" };

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheLanternLightsTheWallAndTheStepOnlyWhileItIsOn()
        {
            yield return StartWithOneRoom();
            Assert.IsNull(GameObject.Find("Kamar 1 window light"), "Without curtains there is no window.");

            yield return Open(12, TroubleKind.None);
            AssertPatches(false, "at noon");
            HideWhenBlocking front = Front();
            front.SetOpenedUp(true);
            front.SetOpenedUp(false);
            yield return null;
            AssertPatches(false, "at noon, after the front was hidden and came back");

            yield return Open(20, TroubleKind.None);
            AssertPatches(true, "in the evening");
            front = Front();
            var lights = System.Array.ConvertAll(Patches, name => GameObject.Find(name).GetComponent<Renderer>());
            foreach (Renderer light in lights)
            {
                Assert.AreEqual(ShadowCastingMode.Off, light.shadowCastingMode);
                Assert.IsNull(light.GetComponent<Collider>());
            }
            front.SetOpenedUp(true);
            foreach (Renderer light in lights) Assert.IsFalse(light.enabled, light.name + " hides together with the front.");
            front.SetOpenedUp(false);
            front.SetBlocksCamera(false);
            foreach (Renderer light in lights) Assert.IsTrue(light.enabled, light.name + " comes back with the front.");

            yield return Open(20, TroubleKind.Power);
            AssertPatches(false, "in a power failure");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator WindowsAndSignLampsShineInTheEveningAndTheWindowsGoDarkAtBedtime()
        {
            yield return StartWithOneRoom();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.OpenBusiness();
            game.AddTestStays(12);
            Assert.GreaterOrEqual(game.Level, 3, "The lamps on the sign come with level 3.");

            // The second style, so this also shows that the light works in front of a curtain with another colour.
            yield return Open(12, TroubleKind.None, true);
            AssertWindow(false, "at noon");
            AssertGroundLights(false, "at noon");

            yield return Open(20, TroubleKind.None);
            AssertWindow(true, "in the evening");
            AssertGroundLights(true, "in the evening");
            Assert.AreEqual("Curtain cream", GameObject.Find("Kamar 1 window").GetComponentsInChildren<Renderer>().Select(part => part.sharedMaterial.name).FirstOrDefault(name => name.StartsWith("Curtain")), "The light leaves the chosen curtains alone.");
            Renderer window = GameObject.Find("Kamar 1 window light").GetComponent<Renderer>();
            AssertHidesWith(Front(), window);
            Renderer gate = GameObject.Find("Gate light ground").GetComponent<Renderer>();
            GameObject.Find("Business sign").GetComponent<HideWhenBlocking>().SetBlocksCamera(true);
            Assert.IsTrue(gate.enabled && gate.gameObject.activeInHierarchy, "The light at the gate stays while the owner walks through it.");

            yield return Open(20, TroubleKind.Power);
            AssertWindow(false, "in a power failure");
            AssertGroundLights(false, "in a power failure");

            yield return Open(23, TroubleKind.None);
            AssertWindow(false, "at 23.00, when people sleep");
            AssertGroundLights(true, "at 23.00");
            AssertPatches(true, "at 23.00");
        }

        private static IEnumerator StartWithOneRoom()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Room room = game.Rooms[0];
            Assert.IsTrue(game.StartBuilding(room));
            game.FinishBuilding(room);
        }

        private static void AssertWindow(bool on, string when)
        {
            Assert.IsNotNull(GameObject.Find("Kamar 1 window"), "Build Neighbourhood adds it, and the curtains show it.");
            Assert.AreEqual(on, GameObject.Find("Kamar 1 window light") != null, "The light of the window " + when);
            Assert.AreEqual(on ? "Window lit" : "Tiles", GameObject.Find("Kamar 1 window glass").GetComponent<Renderer>().sharedMaterial.name, "The glass " + when);
        }

        private static void AssertGroundLights(bool on, string when)
        {
            foreach (string name in new[] { "Gate light ground", "Restaurant lanterns light ground" }) Assert.AreEqual(on, GameObject.Find(name) != null, $"{name} {when}");
        }

        private static void AssertHidesWith(HideWhenBlocking item, Renderer light)
        {
            Assert.AreEqual(ShadowCastingMode.Off, light.shadowCastingMode);
            Assert.IsNull(light.GetComponent<Collider>());
            item.SetOpenedUp(true);
            Assert.IsFalse(light.enabled, light.name + " hides together with its lamp.");
            item.SetOpenedUp(false);
            item.SetBlocksCamera(false);
            Assert.IsTrue(light.enabled, light.name + " comes back with its lamp.");
        }

        private static HideWhenBlocking Front() => GameObject.Find("Kamar 1 roof and front").GetComponent<HideWhenBlocking>();

        private static void AssertPatches(bool on, string when)
        {
            Assert.IsNotNull(GameObject.Find("Kamar 1 porch lantern"), "Build Neighbourhood adds it.");
            // Find only sees what is switched on.
            foreach (string name in Patches) Assert.AreEqual(on, GameObject.Find(name) != null, $"{name} {when}");
        }

        /// <summary>Closes the game and continues it at this hour of the first day, if asked with all decoration and the whole restaurant.</summary>
        private static IEnumerator Open(int hour, TroubleKind trouble, bool addEverything = false)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = GameClock.StartOfDay(1) + hour * 60;
            save.trouble = new TroubleSave { kind = trouble, startedAt = save.minute };
            save.decor[(int)DecorSlot.Doorway] = 1; // With it comes the lantern.
            if (addEverything)
            {
                save.decor = Enumerable.Repeat(2, System.Enum.GetValues(typeof(DecorSlot)).Length).ToList();
                save.restaurantLevel = 3;
            }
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
