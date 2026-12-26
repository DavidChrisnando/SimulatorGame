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
        private static readonly string[] Early = { "Early sign model", "Early reception model", "Early roof model", "Early wash model", "Early wash suds", "Early street model", "Early house model" };
        private static readonly string[] Usual = { "Reception table", "Reception roof model", "Washing machine", "Washing machine ring", "Washing machine cloth 1", "Washing machine cloth 2", "Asphalt", "Street ground model", "House model" };
        private static readonly string[] Solid = { "Reception table", "Reception roof cover", "Washing machine", "Business sign west post", "Business sign east post", "House walls", "Warung counter" };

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

        [Test]
        public void TheOldThingsCoverTheUsualOnes()
        {
            // The house has the same size, and all of the usual things stay under what covers them.
            SolidShape house = EarlyShapes.House(), usual = HouseShapes.House();
            Assert.AreEqual(usual.Points.Max(point => point.y), house.Points.Max(point => point.y), 0.001f);
            Assert.AreEqual(usual.Points.Min(point => point.x), house.Points.Min(point => point.x), 0.001f);
            Assert.AreEqual(usual.Points.Min(point => point.z), house.Points.Min(point => point.z), 0.001f);
            Assert.IsFalse(house.Tones.Any(tone => tone == (int)SolidShape.Tone.Glass || tone == (int)SolidShape.Tone.HouseWall), "Nothing kept its new look.");
            foreach (SolidShape shape in new[] { house, EarlyShapes.WarungThings() })
            {
                Assert.AreEqual(shape.Points.Count, shape.Tones.Count);
                Assert.AreEqual(shape.Points.Count, shape.Sways.Count);
            }

            SolidShape warung = EarlyShapes.WarungThings();
            Assert.IsTrue(warung.Points.All(point => point.z > -2.155f), "The letters are 2.16 metres before the middle.");
            SolidShape rack = EarlyShapes.Rack();
            Assert.IsTrue(rack.Points.All(point => point.x < 0f ? point.x > -1.03f && Mathf.Abs(point.z) < 0.28f : point.z > -0.4f), "Not in the owner's way.");
            SolidShape spout = EarlyShapes.Spout();
            Assert.IsTrue(spout.Points.All(point => point.y < 0.25f || point.x < 0.23f), "Nobody bumps into the pipe.");
            foreach (Vector3 light in KampungShapes.StreetLamps)
            {
                // The hat begins above the glass, and it is over it.
                Assert.IsTrue(EarlyShapes.PolesAndLamps().Points.Any(point => (point - light - 0.4f * Vector3.up).sqrMagnitude < 0.0001f), "A hat over the lamp at " + light);
            }

            // The shapes that cover something are all more than before. The house is lighter than the usual one.
            int more = house.Triangles - usual.Triangles + warung.Triangles + rack.Triangles + spout.Triangles + EarlyShapes.Cleaning().Triangles + EarlyShapes.PolesAndLamps().Triangles;
            Assert.LessOrEqual(more, 600);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOldThingsGoWithTheFirstStar()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            foreach (int stars in new[] { 0, 1 })
            {
                yield return Open(stars, 12);
                Transform[] all = Object.FindFirstObjectByType<GeneratedRoot>().GetComponentsInChildren<Transform>(true);
                foreach ((string name, string place) in new[]
                {
                    ("Early warung model", "Warung Bu Sri"), ("Early rack model", "Storage"), ("Early spout model", "Yard tap"),
                    ("Early cleaning model", "Sari corner"), ("Early poles model", "Kampung")
                })
                {
                    Transform thing = all.FirstOrDefault(item => item.name == name);
                    Assert.IsNotNull(thing, name + " is missing. Run Build Neighbourhood.");
                    Assert.AreEqual(stars == 0, thing.gameObject.activeSelf, $"{name} with {stars} stars."); // Its place may still be closed.
                    Assert.AreEqual(place, thing.parent.name);
                    Assert.IsEmpty(thing.GetComponentsInChildren<Collider>(true), name + " must not stop anyone.");
                }
            }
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

        [Test]
        public void OldVehiclesFitTheSameBoxesAndAreNoHeavier()
        {
            void Fits(string name, SolidShape old, int most, Vector3 size)
            {
                Assert.LessOrEqual(old.Triangles, most, name);
                Assert.AreEqual(0f, old.Points.Min(point => point.y), 0.03f, name + " stands on the road.");
                float length = old.Points.Max(point => point.x) - old.Points.Min(point => point.x), width = old.Points.Max(point => point.z) - old.Points.Min(point => point.z);
                Assert.AreEqual(size.x, length, 0.2f, name + " is this long.");
                Assert.AreEqual(size.z, width, 0.15f, name + " is this wide.");
                Assert.Less(old.Points.Max(point => point.y), size.y, name + " isn't taller than what is solid.");
            }
            int usual = VehicleShapes.Car(SolidShape.Tone.White, SolidShape.Tone.Orange, SolidShape.Tone.Orange).Triangles;
            Fits("The old motorbike", VehicleShapes.OldMotorbike(true), VehicleShapes.Motorbike(SolidShape.Tone.Red, SolidShape.Tone.RedDark, true).Triangles, DeliveryView.SizeOf(0));
            Fits("The old truck", VehicleShapes.OldTruck(), VehicleShapes.Truck().Triangles, DeliveryView.SizeOf(1));
            Fits("The pickup", VehicleShapes.OldPickup(), usual, DeliveryView.SizeOf(2));
            Fits("The oplet", VehicleShapes.Oplet(), usual, TrafficLife.SizeOf(Ride.Car));

            foreach ((LivingShape old, LivingShape later) in new[]
            {
                (TrafficShapes.OldMotorbike(), TrafficShapes.Motorbike()), (TrafficShapes.LoadedBicycle(), TrafficShapes.Scooter()), (TrafficShapes.Oplet(), TrafficShapes.Car())
            })
            {
                Assert.LessOrEqual(old.Triangles, later.Triangles);
                Assert.AreEqual(later.Room, old.Room, "Unity leaves both out of the picture at the same place.");
                for (int i = 0; i < old.Points.Count; i++)
                {
                    if (old.Owns[i].y != LivingShape.Wheel) continue;
                    // A wheel that turns stays above the road and touches it.
                    Vector4 middle = old.Homes[i];
                    Assert.LessOrEqual(new Vector2(old.Points[i].x, old.Points[i].y).magnitude, middle.y + 0.001f, "Under the road.");
                }
            }
        }

        /// <summary>A vehicle chooses its look where nobody sees it, when it is sent.</summary>
        [UnityTest]
        [Timeout(120000)]
        public IEnumerator OldVehiclesComeUntilTheFirstStar()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            AssertVehicles(true);
            Bounds street = GameObject.Find("Early street model").GetComponent<Renderer>().bounds;
            Assert.IsTrue(street.min.x <= -30f && street.max.x >= 30f, "All of the street.");
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            yield return OpenWithOneStar();
            AssertVehicles(false);
        }

        private static void AssertVehicles(bool isEarly)
        {
            var traffic = Object.FindFirstObjectByType<TrafficLife>();
            foreach (Ride ride in new[] { Ride.Motorbike, Ride.SecondMotorbike, Ride.Car, Ride.Becak }) traffic.Send(ride);
            foreach ((string name, string old, string usual) in new[]
            {
                ("Passing motorbike", "Early passing motorbike", "Passing motorbike"), ("Passing scooter", "Early passing bicycle", "Passing scooter"),
                ("Passing car", "Early passing oplet", "Passing car"), ("Passing becak", "Passing becak", "Passing becak")
            })
            {
                Assert.AreEqual(isEarly ? old : usual, traffic.transform.Find(name).GetComponent<MeshFilter>().sharedMesh.name, "Run Build Neighbourhood.");
            }
            Assert.AreEqual(!isEarly, traffic.HasEngine(Ride.SecondMotorbike), "A bicycle makes no noise.");
            Assert.IsTrue(traffic.HasEngine(Ride.Car) && !traffic.HasEngine(Ride.Becak));

            Transform deliveries = Object.FindFirstObjectByType<DeliveryView>().transform;
            foreach ((string name, string old, string usual) in new[]
            {
                ("Delivery motorbike", "Early motorbike delivery", "Motorbike delivery"), ("Delivery truck", "Early truck", "Truck"), ("Delivery car", "Early pickup", "Car delivery")
            })
            {
                Transform vehicle = deliveries.Find(name);
                vehicle.gameObject.SetActive(true);
                Assert.AreEqual(isEarly ? old : usual, vehicle.Find(name + " model").GetComponent<MeshFilter>().sharedMesh.name, "Run Build Neighbourhood.");
                vehicle.gameObject.SetActive(false);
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
