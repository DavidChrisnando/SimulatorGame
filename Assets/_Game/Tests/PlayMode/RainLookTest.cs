#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>What rain looks like: the grey light, the drops, the lamps by day and the wet ground.</summary>
    public sealed class RainLookTest
    {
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

        [Test]
        public void TheShaderOfTheRainWorksHere()
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Art/Lighting/Rain.shader");
            Assert.IsNotNull(shader, "The shader is missing or has a mistake.");
            Assert.IsTrue(shader.isSupported, "This computer can't use the shader.");
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader), "The shader has a mistake. Click it to see which.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator RainMakesTheDayGreyAndTheGroundWetAndThenItDries()
        {
            economy.rainChance = 1f; // It rains on every day from the third to the first event.
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness(); // Before that the clock stands still.
            yield return OpenOnThirdDayAt(13);
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            var look = Object.FindFirstObjectByType<RainLook>();
            Assert.IsNotNull(look, "Build Neighbourhood adds it.");
            var light = Object.FindFirstObjectByType<DayLight>();
            Light sun = light.GetComponent<Light>();
            var drops = GameObject.Find("Rain").GetComponent<Renderer>();

            Assert.AreEqual(0f, light.Rain, "Before the rain.");
            Assert.AreEqual(0f, look.Wetness);
            Assert.AreEqual(0f, Shader.GetGlobalFloat("_CozyWet"), "The shader skips the wet ground, which saves time.");
            Assert.IsFalse(look.ShowsDrops);
            Assert.AreEqual(0f, light.LampStrength, "Lamps rest by day.");
            Assert.AreEqual(ShadowCastingMode.Off, drops.shadowCastingMode);
            Assert.IsNull(drops.GetComponent<Collider>(), "Drops never catch a click.");
            float drySun = sun.intensity;

            for (int i = 0; i < 8 * 60 && game.RainStrength < 1; i++) game.PassTime(1);
            Assert.AreEqual(1, game.RainStrength, "The heaviest rain of the day.");
            yield return new WaitForSeconds(2.5f); // Five minutes of the game.
            Assert.IsTrue(look.ShowsDrops);
            Assert.AreEqual(1f, light.Rain, 0.01f);
            Assert.AreEqual(1f, look.Wetness, 0.01f);
            Assert.Less(sun.intensity, drySun, "The sun is behind the clouds.");
            Vector4 shade = Shader.GetGlobalVector("_CozySide");
            Assert.Greater((shade.x + shade.y + shade.z) / 3f, 0.08f, "But it isn't dark.");
            Assert.Greater(light.LampStrength, 0f, "Lamps glow by day.");
            Assert.IsTrue(look.IsCovered(new Vector3(-13f, 0f, 6f)), "Dry under the roof of the warung.");
            Assert.IsFalse(look.IsCovered(new Vector3(0f, 0f, 0f)), "Wet in the street.");

            for (int i = 0; i < 3 * 60 && game.IsRaining; i++) game.PassTime(1);
            Assert.IsFalse(game.IsRaining);
            yield return new WaitForSeconds(2.5f);
            Assert.IsFalse(look.ShowsDrops, "After the rain.");
            Assert.AreEqual(0f, light.Rain);
            Assert.Greater(look.Wetness, 0.5f, "The ground is still wet.");
            for (int i = 0; i < 130; i++) game.PassTime(1);
            yield return new WaitForSeconds(2.5f);
            Assert.AreEqual(0f, look.Wetness, "Two hours later it is dry.");
            Assert.AreEqual(0f, Shader.GetGlobalFloat("_CozyWet"));
        }

        /// <summary>Closes the game and continues it on the third day.</summary>
        private static IEnumerator OpenOnThirdDayAt(int hour)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = GameClock.StartOfDay(3) + hour * 60;
            save.plannedDay = 3;
            save.visitors.Clear();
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
