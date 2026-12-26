#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>Vehicles that pass never drive through anyone, and the animals sleep or leave at the right time.</summary>
    public sealed class AnimalAndTrafficTest
    {
        private const float Lane = -1.8f;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator VehiclesWaitForPeopleAndForDeliveries()
        {
            int animals = AnimalShapes.All().Triangles;
            int[] rides = new[] { TrafficShapes.Motorbike(), TrafficShapes.Scooter(), TrafficShapes.Car(), TrafficShapes.Becak(), TrafficShapes.FoodCart() }.Select(shape => shape.Triangles).OrderByDescending(count => count).ToArray();
            Assert.LessOrEqual(animals + rides[0] + rides[1], 6000, "Two vehicles pass at once at most.");

            yield return TestScene.LoadNewGame();
            var traffic = Object.FindFirstObjectByType<TrafficLife>();
            Assert.IsNotNull(traffic, "Run Build Neighbourhood.");
            foreach (Renderer item in traffic.GetComponentsInChildren<Renderer>(true))
            {
                Assert.IsNull(item.GetComponent<Collider>(), item.name + ": only the box inside it is solid, see VehicleTest.");
                Assert.AreEqual(ShadowCastingMode.Off, item.shadowCastingMode, item.name);
                Assert.IsFalse(ShaderUtil.ShaderHasError(item.sharedMaterial.shader), "The shader has a mistake.");
                Assert.IsTrue(item.sharedMaterial.shader.isSupported, "This computer can't use the shader.");
            }

            Transform owner = Object.FindFirstObjectByType<OwnerController>().transform;
            Time.timeScale = 3f;
            // While a truck is there nothing comes by itself, only what the test sends.
            GameObject truck = Object.FindFirstObjectByType<DeliveryView>().transform.Find("Delivery truck").gameObject;
            truck.SetActive(true);
            foreach (Ride ride in new[] { Ride.Becak, Ride.Car })
            {
                Put(owner, 1.5f);
                yield return SmallLifeTest.WaitUntil(() => traffic.Count == 0, "The street is free again.");
                Put(owner, Lane);
                traffic.Send(ride);
                float closest = float.MaxValue;
                yield return SmallLifeTest.WaitUntil(() =>
                {
                    closest = Mathf.Min(closest, traffic.PlaceOf(ride).x - owner.position.x);
                    return traffic.IsAskingToPass(ride);
                }, ride + " waits.");
                Assert.Greater(closest, 1.7f, ride + " stops before the owner. Half of it is about 1.3 metres long.");
                Assert.Less(closest, 6f, ride + " comes close before it stops.");
                if (ride == Ride.Becak)
                {
                    var sounds = Object.FindFirstObjectByType<GameSounds>();
                    yield return SmallLifeTest.WaitUntil(() => sounds.TimesPlayed(SoundKind.BikeBell) > 0, "The driver rings his bell.");
                }
                Put(owner, 1.5f);
                yield return SmallLifeTest.WaitUntil(() => traffic.PlaceOf(ride).x < owner.position.x - 2f, ride + " goes on.");
            }

            // A truck at the gate keeps the next ones away.
            yield return SmallLifeTest.WaitUntil(() => traffic.Count == 0, "The last one is gone.");
            Time.timeScale = 8f;
            float end = Time.time + 70f;
            while (Time.time < end)
            {
                Assert.AreEqual(0, traffic.Count, "Nothing comes during a delivery.");
                yield return null;
            }
            truck.SetActive(false);
            yield return SmallLifeTest.WaitUntil(() => traffic.Count > 0, "Afterwards something comes again.");
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator AnimalsSleepAtNightAndHideFromTheRain()
        {
            TestScene.HasRain = true;
            yield return TestScene.LoadNewGame();
            yield return SmallLifeTest.Open(1, 12);
            var animals = Object.FindFirstObjectByType<AnimalLife>();
            Assert.IsNotNull(animals, "Run Build Neighbourhood.");
            Assert.IsTrue(animals.DovesAreHere && animals.ChickensAreOut, "At noon the birds sit there and the chickens walk.");
            Assert.AreEqual(0f, animals.Gecko);

            yield return SmallLifeTest.Open(1, 23);
            animals = Object.FindFirstObjectByType<AnimalLife>();
            Assert.IsTrue(animals.BirdsAreGone && animals.ChickensAreUnderRoof, "At night all of them sleep.");
            Assert.AreEqual(1f, animals.Gecko, "The gecko waits at the lamp.");
            Assert.AreEqual(0f, TrafficLife.Pause(23f), "Nothing drives so late.");

            yield return SmallLifeTest.Open(SmallLifeTest.FindRainyAfternoon());
            animals = Object.FindFirstObjectByType<AnimalLife>();
            Assert.IsTrue(animals.BirdsAreGone && animals.ChickensAreUnderRoof, "In the rain they are somewhere dry.");
        }

        private static void Put(Transform owner, float z)
        {
            var body = owner.GetComponent<CharacterController>();
            body.enabled = false; // Otherwise it ignores a new position.
            owner.position = new Vector3(3f, 0.1f, z);
            body.enabled = true;
        }
    }
}
#endif
