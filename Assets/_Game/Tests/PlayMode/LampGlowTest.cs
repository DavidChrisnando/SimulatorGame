#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The light of the lantern at Kamar 1 on the wall and the step.</summary>
    public sealed class LampGlowTest
    {
        private static readonly string[] Patches = { "Kamar 1 lantern light wall", "Kamar 1 lantern light step" };

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheLanternLightsTheWallAndTheStepOnlyWhileItIsOn()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Room room = game.Rooms[0];
            Assert.IsTrue(game.StartBuilding(room));
            game.FinishBuilding(room);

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

        private static HideWhenBlocking Front() => GameObject.Find("Kamar 1 roof and front").GetComponent<HideWhenBlocking>();

        private static void AssertPatches(bool on, string when)
        {
            Assert.IsNotNull(GameObject.Find("Kamar 1 porch lantern"), "Build Neighbourhood adds it.");
            // Find only sees what is switched on.
            foreach (string name in Patches) Assert.AreEqual(on, GameObject.Find(name) != null, $"{name} {when}");
        }

        /// <summary>Closes the game and continues it at this hour of the first day.</summary>
        private static IEnumerator Open(int hour, TroubleKind trouble)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = GameClock.StartOfDay(1) + hour * 60;
            save.trouble = new TroubleSave { kind = trouble, startedAt = save.minute };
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
