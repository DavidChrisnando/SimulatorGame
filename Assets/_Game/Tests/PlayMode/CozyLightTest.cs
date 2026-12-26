#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The game's own shader, the sun and moon, and the lamps that light what is around them.</summary>
    public sealed class CozyLightTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void TheMaterialsUseTheShaderAndItWorksHere()
        {
            var cozy = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Art/Lighting/CozyLit.shader");
            Assert.IsNotNull(cozy, "The shader is missing or has a mistake.");
            Assert.IsTrue(cozy.isSupported, "This computer can't use the shader.");
            Assert.IsFalse(ShaderUtil.ShaderHasError(cozy), "The shader has a mistake. Click it to see which.");

            Material[] materials = AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Game/Art/Placeholder" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid))).ToArray();
            string[] old = materials.Where(material => material.shader.name == "Universal Render Pipeline/Simple Lit").Select(material => material.name).ToArray();
            CollectionAssert.IsEmpty(old, "Run Build Neighbourhood, which gives these the shader.");
            string[] empty = materials.Where(material => material.shader == cozy && material.GetTexture("_SurfaceMap") == null).Select(material => material.name).ToArray();
            CollectionAssert.IsEmpty(empty, "These miss the picture with the soft marks. Run Build Neighbourhood.");
        }

        [Test]
        public void TheSkyAndTheEveningLightsWorkHere()
        {
            foreach (string name in new[] { "Sky", "Evening lights" })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>($"Assets/_Game/Art/Lighting/{name}.mat");
                Assert.IsNotNull(material, name + " is missing.");
                Assert.IsTrue(material.shader.isSupported, name + " can't be drawn here.");
                Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader), name + " has a mistake in its shader. Click it to see which.");
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheSkyFollowsTheHourAndTheEveningGetsItsLights()
        {
            yield return StartWithOneRoom();

            yield return Open(12, TroubleKind.None);
            Assert.AreEqual("Sky", RenderSettings.skybox.name, "Build Neighbourhood connects it.");
            Assert.AreEqual(0f, Shader.GetGlobalVector("_CozySkyTop").w, "No stars at noon.");
            Assert.IsNull(GameObject.Find("Evening lights model"), "No pools of light at noon.");
            Vector4 haze = Shader.GetGlobalVector("_CozyHazeFrom");
            Vector3 owner = Object.FindFirstObjectByType<OwnerController>().transform.position;
            float away = (new Vector2(owner.x, owner.z) - new Vector2(haze.x, haze.y)).sqrMagnitude;
            Assert.Greater(haze.z, 0f, "Far away there is haze.");
            Assert.Less(away * haze.z - haze.w, 0f, "The owner stands in clear air.");

            yield return Open(20, TroubleKind.None);
            Assert.Greater(Shader.GetGlobalVector("_CozySkyTop").w, 0.5f, "Stars in the evening.");
            Assert.IsNotNull(GameObject.Find("Evening lights model"), "Light from windows and street lamps.");
            Assert.AreEqual(1f, Shader.GetGlobalVector("_CozyEvening").y, "The neighbours are awake.");
            Assert.IsTrue(Shader.GetGlobalVectorArray("_CozyHalo").Any(halo => halo.w > 0f), "The bulb above the door has a halo.");

            yield return Open(23, TroubleKind.None);
            Assert.AreEqual(0f, Shader.GetGlobalVector("_CozyEvening").y, "The neighbours sleep.");
            Assert.IsNotNull(GameObject.Find("Evening lights model"), "The street lamps stay on.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheSunCrossesTheSkyAndTheNightIsNeverBlack()
        {
            yield return StartWithOneRoom();

            yield return Open(8, TroubleKind.None);
            Vector3 morning = AssertLight("in the morning");
            yield return Open(12, TroubleKind.None);
            Vector3 noon = AssertLight("at noon");
            yield return Open(17, TroubleKind.None);
            Vector3 afternoon = AssertLight("in the afternoon");
            yield return Open(23, TroubleKind.None);
            AssertLight("at night");

            Assert.Less(morning.x, 0f, "In the morning shadows point west.");
            Assert.Greater(afternoon.x, 0f, "In the afternoon shadows point east.");
            Assert.Less(noon.y, morning.y, "The sun is higher at noon than in the morning.");
            Assert.Less(noon.y, afternoon.y, "The sun is higher at noon than in the afternoon.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator LampsLightTheirSurroundingsOnlyWhileTheyAreOn()
        {
            yield return StartWithOneRoom();

            yield return Open(12, TroubleKind.None);
            Assert.AreEqual(0, Lamps().Count, "at noon");
            Assert.AreEqual(0f, Shader.GetGlobalFloat("_CozyLampsOn"), "At noon the shader skips the lamps, which saves time.");

            yield return Open(20, TroubleKind.None);
            LampLight bulb = Light("Kamar 1 bulb light");
            LampLight inside = Light("Kamar 1 light inside");
            Assert.IsTrue(Lamps().Shows(bulb), "The bulb above the door in the evening.");
            Assert.IsFalse(Lamps().Shows(inside), "The light inside stays behind the wall.");
            Assert.AreEqual(1f, Shader.GetGlobalFloat("_CozyLampsOn"));
            Assert.AreEqual(1, GameObject.Find("Kamar 1 bulb").GetComponentsInChildren<Renderer>().Count(part => part.sharedMaterial.name == "Lamp lit"), "The bulb itself shines too.");

            GameObject.Find("Kamar 1 roof and front").GetComponent<HideWhenBlocking>().SetOpenedUp(true);
            yield return new WaitForSeconds(1.5f); // The lights change over softly.
            Assert.IsTrue(Lamps().Shows(inside), "With the front hidden, the light inside is on.");
            Assert.IsFalse(Lamps().Shows(bulb), "The bulb is hidden together with the front.");

            yield return Open(20, TroubleKind.Power);
            Assert.AreEqual(0, Lamps().Count, "in a power failure");
        }

        private static LampLights Lamps() => Object.FindFirstObjectByType<LampLights>();

        private static LampLight Light(string name)
        {
            GameObject place = GameObject.Find(name);
            Assert.IsNotNull(place, name + " is missing. Build Neighbourhood adds it.");
            return place.GetComponent<LampLight>();
        }

        /// <summary>Gives the direction in which the light shines.</summary>
        private static Vector3 AssertLight(string when)
        {
            var light = Object.FindFirstObjectByType<DayLight>();
            Assert.Greater(light.GetComponent<Light>().intensity, 0.3f, "The sun or the moon " + when);
            Vector4 shade = Shader.GetGlobalVector("_CozySide");
            Assert.Greater((shade.x + shade.y + shade.z) / 3f, 0.08f, "The shade isn't black " + when);
            Assert.AreEqual(1f, Shader.GetGlobalVector("_CozySky").w, "The shader gets the colours of the day " + when);
            Assert.Less(light.Direction.y, -0.2f, "It shines down " + when);
            Assert.Greater(light.Direction.z, 0f, "It shines on the fronts, which the player sees, " + when);
            return light.Direction;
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
            for (int i = 0; i < 5; i++) yield return null;
        }
    }
}
#endif
