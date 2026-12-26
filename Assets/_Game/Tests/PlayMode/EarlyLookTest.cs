#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>Before the first star the hotel looks simple. With it the usual look comes by itself, and nobody walks differently.</summary>
    public sealed class EarlyLookTest
    {
        private static readonly string[] Early = { "Early sign model", "Early reception model", "Early roof model", "Early wash model", "Early wash suds" };
        private static readonly string[] Usual = { "Reception table", "Reception roof model", "Washing machine", "Washing machine ring", "Washing machine cloth 1", "Washing machine cloth 2" };
        private static readonly string[] Solid = { "Reception table", "Reception roof cover", "Washing machine", "Business sign west post", "Business sign east post" };

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void TheSimpleThingsStayInTheirPlacesAndAreLight()
        {
            // The table stands in its box, and its top is where the guest book and the lamp stand.
            SolidShape table = EarlyShapes.Table();
            Assert.IsTrue(table.Points.All(point => Mathf.Abs(point.x) <= 0.901f && Mathf.Abs(point.z) <= 0.351f), "The table fills its box.");
            Assert.AreEqual(0.9f, table.Points.Where(point => point.x < 0.5f).Max(point => point.y), 0.001f);
            foreach (Vector3 point in EarlyShapes.PalmRoof().Points)
            {
                Assert.IsTrue(point.y > 2.4f || Mathf.Abs(point.x) < 0.92f, "A pole beside the table: " + point);
                Assert.IsTrue(point.y > 1.9f || Mathf.Abs(point.z) < 0.4f, "In somebody's way: " + point);
            }
            foreach (Vector3 point in EarlyShapes.Sign().Points)
            {
                Assert.IsTrue(point.y > 2.1f || Mathf.Abs(Mathf.Abs(point.x) - 1.65f) < 0.13f || point.y > 1.7f, "In the gate: " + point);
                bool isBehindWords = Mathf.Abs(point.x) < 1.75f && point.y > 2.42f && point.y < 3.18f;
                if (isBehindWords) Assert.Greater(point.z, -0.055f, "Before the name of the hotel: " + point);
            }
            // The towels lie on the plank, where the top of the machine is.
            SolidShape wash = EarlyShapes.Wash();
            Assert.AreEqual(0.85f, wash.Points.Max(point => point.y), 0.001f);
            Assert.IsTrue(wash.Points.All(point => point.z > -0.55f && point.x > -0.05f && point.x < 0.8f), "Between the shelf and the basket, and not under the owner's feet.");

            int machine = 2 * 12 + 12 + 80; // Two pieces of cloth, the box and the ring.
            int replaced = 12 + HouseShapes.ReceptionRoof().Triangles + machine;
            int early = EarlyShapes.Sign().Triangles + table.Triangles + EarlyShapes.PalmRoof().Triangles + wash.Triangles + EarlyShapes.Suds().Triangles;
            Assert.LessOrEqual(early, replaced + 600);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheFirstStarBringsTheUsualLook()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            var director = Object.FindFirstObjectByType<HotelDirector>();
            HotelGame game = director.Game;
            Assert.IsNull(GameObject.Find("Early sign model"), "The sign comes with Kamar 1.");
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(12);
            yield return null;
            yield return null;
            Assert.AreEqual(0, game.Stars);
            AssertLook(true, "before the first star");

            // The camera hides the simple things together with the others, and brings back only what belongs to this look.
            HideWhenBlocking roof = GameObject.Find("Reception roof").GetComponent<HideWhenBlocking>();
            var leaves = GameObject.Find("Early roof model").GetComponent<Renderer>();
            roof.SetBlocksCamera(true);
            Assert.AreEqual(ShadowCastingMode.ShadowsOnly, leaves.shadowCastingMode);
            roof.SetBlocksCamera(false);
            Assert.AreEqual(ShadowCastingMode.On, leaves.shadowCastingMode);
            AssertLook(true, "after the camera passed behind the roof");

            Assert.AreEqual(game.Laundry.IsRunning, GameObject.Find("Early wash suds").GetComponent<Spin>().enabled);

            Bounds[] before = Solid.Select(BoundsOf).ToArray();
            yield return OpenWithOneStar();
            AssertLook(false, "with one star");
            Bounds[] after = Solid.Select(BoundsOf).ToArray();
            for (int i = 0; i < Solid.Length; i++) Assert.AreEqual(before[i], after[i], Solid[i] + " stops people in the same place.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheLampOnTheTableLightsUpInBothLooks()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            foreach (int stars in new[] { 0, 1 })
            {
                yield return Open(stars, 20);
                var lamp = GameObject.Find("Reception lamp").GetComponent<NightLamps>();
                Assert.IsTrue(lamp.IsLit && lamp.IsInView, $"Lit in the evening with {stars} stars.");
                Assert.AreEqual(stars == 0, GameObject.Find("Early reception model") != null);
            }
        }

        private static void AssertLook(bool isEarly, string when)
        {
            foreach (string name in Early)
            {
                GameObject item = GameObject.Find(name); // Only finds what is switched on.
                Assert.AreEqual(isEarly, item != null, $"{name} {when}. Without it, run Build Neighbourhood.");
                if (item != null) Assert.IsEmpty(item.GetComponentsInChildren<Collider>(), name + " must not stop anyone.");
            }
            foreach (string name in Usual) Assert.AreEqual(isEarly, GameObject.Find(name).GetComponent<Renderer>().forceRenderingOff, $"{name} {when}");
        }

        private static Bounds BoundsOf(string name) => GameObject.Find(name).GetComponent<Collider>().bounds;

        private static IEnumerator OpenWithOneStar() => Open(1, 12);

        /// <summary>Closes the game and continues it with this many stars, at this hour of the first day.</summary>
        private static IEnumerator Open(int stars, int hour)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.stars = stars;
            save.minute = GameClock.StartOfDay(1) + hour * 60;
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
