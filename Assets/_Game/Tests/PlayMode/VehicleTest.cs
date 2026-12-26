#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The owner can't get into a vehicle, and a hit is only a push.</summary>
    public sealed class VehicleTest
    {
        private const float Lane = -1.8f;
        private const float DeliveryLane = 1.6f;
        private const float Radius = 0.3f; // Of the owner.

        private static readonly string[] Names =
        {
            "Passing motorbike", "Passing scooter", "Passing car", "Passing becak", "Passing food cart",
            "Delivery motorbike", "Delivery truck", "Delivery car"
        };

        private HotelDirector director;
        private OwnerController owner;
        private TrafficLife traffic;
        private DeliveryView deliveries;
        private OwnerBump bump;
        private int bumps;

        private IEnumerator Load()
        {
            yield return TestScene.LoadNewGame();
            director = Object.FindFirstObjectByType<HotelDirector>();
            owner = director.Owner;
            traffic = Object.FindFirstObjectByType<TrafficLife>();
            deliveries = Object.FindFirstObjectByType<DeliveryView>();
            bump = owner.GetComponent<OwnerBump>();
            Assert.IsNotNull(bump, "Run Build Neighbourhood.");
            bumps = 0;
            bump.Happened += _ => bumps++;
            Object.FindFirstObjectByType<ClinicVisit>().enabled = false; // Otherwise the owner wakes up at the clinic. PathBehindTest looks at that.
        }

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator EveryVehicleIsSolidButNotForTheCameraAndTheWalkableArea()
        {
            yield return Load();
            foreach (string name in Names)
            {
                Transform vehicle = Vehicle(name);
                Transform solid = vehicle.Find(name + " solid");
                Assert.IsNotNull(solid, name + " isn't solid. Run Build Neighbourhood.");
                Assert.IsTrue(solid.TryGetComponent(out BoxCollider box) && box.enabled && !box.isTrigger, name);
                Assert.AreEqual(0, Physics.DefaultRaycastLayers & (1 << solid.gameObject.layer), name + " would be in the way of the camera.");
                Assert.IsTrue(vehicle.TryGetComponent(out Rigidbody body) && body.isKinematic, name);
                Assert.IsTrue(vehicle.TryGetComponent(out NavMeshObstacle obstacle) && !obstacle.carving, name);

                // The box is about as large as the picture, and too tall to climb.
                Assert.Greater(solid.localScale.y, 1.75f, name);
                Transform model = vehicle.Find(name + " model"); // Those that pass have wider bounds on purpose, so they don't vanish at the edge.
                if (model == null) continue;
                Bounds picture = model.GetComponent<MeshFilter>().sharedMesh.bounds;
                Assert.AreEqual(picture.size.x, solid.localScale.x, 0.25f, name + " is this long.");
                Assert.AreEqual(picture.size.z, solid.localScale.z, 0.45f, name + " is this wide, with its mirrors.");
            }

            // The rooms that somebody builds while a car passes leave no hole in the street.
            foreach (string name in new[] { "Passing car", "Delivery truck" })
            {
                Transform vehicle = Vehicle(name);
                vehicle.position = new Vector3(6f, 0f, name == "Passing car" ? Lane + 0.4f : DeliveryLane);
                vehicle.gameObject.SetActive(true);
                Physics.SyncTransforms();
                Object.FindFirstObjectByType<RuntimeNavMesh>().Refresh();
                Assert.IsTrue(NavMesh.SamplePosition(vehicle.position, out _, 0.3f, NavMesh.AllAreas), name + " made a hole.");
                vehicle.gameObject.SetActive(false);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerWalksAroundATruckAndNeverIntoIt()
        {
            yield return Load();
            Transform truck = Vehicle("Delivery truck");
            truck.position = new Vector3(4f, 0f, DeliveryLane);
            truck.gameObject.SetActive(true);
            yield return Put(new Vector3(4f, 0.1f, -0.4f));
            yield return Walk(Vector2.up, 1.5f, truck);
            Assert.Less(owner.transform.position.z, DeliveryLane - 0.75f, "It stops the owner.");
            yield return Walk(new Vector2(-0.7f, 0.7f), 2.5f, truck);
            Assert.Greater(owner.transform.position.z, DeliveryLane, "Diagonally they slide along it and get past.");
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SomeoneWhoRunsInFrontGetsASmallPushOnce()
        {
            yield return Load();
            var sounds = Object.FindFirstObjectByType<GameSounds>();
            Transform bike = Vehicle("Passing motorbike");
            yield return JumpInFront(Ride.Motorbike, bike);
            Assert.AreEqual(1, bumps, "It can't stop so fast.");
            Assert.AreEqual(1, sounds.TimesPlayed(SoundKind.Bump));
            owner.TouchMove = Vector2.right;
            float before = owner.transform.position.x;
            yield return Watch(bike, 0.6f);
            Assert.Less(Mathf.Abs(owner.transform.position.x - before), 1f, "For a moment they can't steer.");
            owner.TouchMove = Vector2.zero;
            yield return Watch(bike, 0.3f);
            float z = owner.transform.position.z;
            Assert.That(z - Lane, Is.InRange(0.95f, 1.7f), "Out of the way, and not farther.");
            Assert.Less(owner.transform.position.y, 0.2f, "Not lifted.");
            Assert.Less(traffic.SpeedOf(Ride.Motorbike), 0.05f, "The driver stops.");
            float place = bike.position.x;
            yield return Watch(bike, 3f);
            Assert.Less(bike.position.x, place - 1f, "Then he goes on.");
            Assert.AreEqual(1, bumps);

            yield return SmallLifeTest.WaitUntil(() => traffic.Count == 0 || bike.position.x < -30f, "The street is free.");
            yield return JumpInFront(Ride.SecondMotorbike, Vehicle("Passing scooter"));
            yield return Watch(Vehicle("Passing scooter"), 1f);
            Assert.Greater(owner.transform.position.z, Lane + 0.7f, "The owner is pushed again,");
            // The first one may be longer ago than 20 seconds on a slow computer.
            Assert.LessOrEqual(bumps, 2);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator NobodyIsHitWhileAScreenIsOpen()
        {
            yield return Load();
            owner.SetBlocked(this, true);
            Transform bike = Vehicle("Passing motorbike");
            yield return JumpInFront(Ride.Motorbike, bike);
            Vector3 place = owner.transform.position;
            yield return Watch(bike, 1f);
            Assert.AreEqual(0, bumps);
            Assert.Less(Vector3.Distance(place, owner.transform.position), 0.15f, "The vehicle simply stops.");
            owner.SetBlocked(this, false);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ADeliveryRingsAndMakesRoomForItself()
        {
            TestScene.BoxesWaitAtGate = true;
            yield return Load();
            HotelGame game = director.Game;
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return null;
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            game.PassTime(50);
            yield return Put(new Vector3(-12f, 0.1f, DeliveryLane));
            yield return SmallLifeTest.WaitUntil(() => deliveries.Current != null, "The courier sets out.");
            Transform bike = deliveries.Current;
            yield return Watch(bike, () => deliveries.IsAskingToPass, 15f, "The courier waits.");
            Assert.Less(bike.position.x, owner.transform.position.x - 1.3f);
            Vector3 gate = GameObject.Find("Point delivery gate").transform.position;
            yield return Watch(bike, () => Vector3.Distance(bike.position, gate) < 0.05f, 25f, "The courier gets to the gate.");
            Assert.IsTrue(game.Stock.HasBoxesAtGate);
            Assert.Greater(Mathf.Abs(owner.transform.position.z - DeliveryLane), 0.85f, "He made room for himself.");
            Assert.AreEqual(0, bumps, "That is no hit.");
        }

        /// <summary>The owner is suddenly half a metre in front of it.</summary>
        private IEnumerator JumpInFront(Ride ride, Transform vehicle)
        {
            // While a truck is there nothing else comes by itself.
            Vehicle("Delivery truck").gameObject.SetActive(true);
            yield return Put(new Vector3(3f, 0.1f, 2.8f));
            traffic.Send(ride);
            yield return SmallLifeTest.WaitUntil(() => vehicle.position.x < 10f, ride + " comes.");
            Assert.Greater(traffic.SpeedOf(ride), 0.8f, "The road is free. Was somebody else near?");
            owner.MoveTo(new Vector3(vehicle.position.x - TrafficLife.SizeOf(ride).x * 0.5f - 0.75f, 0.1f, Lane), Quaternion.identity);
            yield return Watch(vehicle, 0.4f);
        }

        private Transform Vehicle(string name)
        {
            foreach (Transform item in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (item.name == name) return item;
            }
            Assert.Fail(name + " is missing. Run Build Neighbourhood.");
            return null;
        }

        private IEnumerator Put(Vector3 place)
        {
            owner.MoveTo(place, Quaternion.identity);
            yield return null;
        }

        private IEnumerator Walk(Vector2 direction, float seconds, Transform vehicle)
        {
            owner.TouchMove = direction;
            yield return Watch(vehicle, seconds);
            owner.TouchMove = Vector2.zero;
        }

        private IEnumerator Watch(Transform vehicle, float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end)
            {
                yield return null;
                AssertOutside(vehicle);
            }
        }

        private IEnumerator Watch(Transform vehicle, System.Func<bool> happens, float seconds, string what)
        {
            float end = Time.time + seconds;
            while (!happens() && Time.time < end)
            {
                yield return null;
                AssertOutside(vehicle);
            }
            Assert.IsTrue(happens(), what);
        }

        private void AssertOutside(Transform vehicle)
        {
            if (!vehicle.gameObject.activeSelf) return;
            Transform solid = vehicle.Find(vehicle.name + " solid");
            Vector3 offset = owner.transform.position - solid.position, size = solid.localScale;
            float x = Mathf.Max(0f, Mathf.Abs(offset.x) - size.x * 0.5f), z = Mathf.Max(0f, Mathf.Abs(offset.z) - size.z * 0.5f);
            Assert.Greater(Mathf.Sqrt(x * x + z * z), Radius - 0.03f, vehicle.name + " and the owner overlap.");
            Assert.Less(owner.transform.position.y, 0.35f, "The owner doesn't climb on it.");
        }
    }
}
#endif
