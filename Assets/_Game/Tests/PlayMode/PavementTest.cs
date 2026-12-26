#if UNITY_EDITOR // TestScene only works in the Editor.
using System.Collections;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>People in the street walk on the pavement, cross a road straight, and take the road only when it is quiet.</summary>
    public sealed class PavementTest
    {
        private const float PavementStarts = 2.9f;
        private const float Gateway = 17.3f;

        private HotelDirector director;
        private StreetEnd west, east;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void TheListOfStreetsFitsTogether()
        {
            for (int i = 0; i < StreetPlan.Strips.Count; i++)
            {
                StreetStrip strip = StreetPlan.Strips[i];
                Assert.Greater(strip.Area.width, 0f);
                Assert.Greater(strip.Area.height, 0f);
                for (int other = 0; other < i; other++)
                {
                    // Neighbours share an edge, and a Rect works its far edge out from its size. So the last digit can differ.
                    Rect a = strip.Area, b = StreetPlan.Strips[other].Area;
                    float wide = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin), deep = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
                    Assert.IsFalse(wide > 0.001f && deep > 0.001f, $"{other} and {i} overlap by {wide} x {deep} metres.");
                }
            }
            Assert.IsTrue(StreetPlan.TryFind(new Vector3(4f, 0f, 3.3f), out StreetStrip pavement));
            Assert.AreEqual(StreetGround.Pavement, pavement.Ground);
            Assert.Greater(pavement.LaneFor(-1f), pavement.LaneFor(1f), "Whoever walks west has the fence at the right.");
            Assert.IsFalse(StreetPlan.TryFind(new Vector3(0f, 0f, 2.7f), out _), "The bridge at the gate.");
            Assert.IsTrue(StreetPlan.TryFind(new Vector3(4f, 0f, 2.7f), out StreetStrip gutter));
            Assert.AreEqual(StreetGround.Gutter, gutter.Ground);
        }

        [Test]
        public void OnlyWhoeverHasToCrossesAndStraight()
        {
            Assert.IsFalse(StreetPlan.MustCross(new Vector3(18f, 0f, 3.5f), new Vector3(4.5f, 0f, 5.5f), out _, out _), "To the reception.");
            Assert.IsFalse(StreetPlan.MustCross(new Vector3(38f, 0f, 2.1f), new Vector3(-38f, 0f, 2.1f), out _, out _), "Along the street.");
            Assert.IsTrue(StreetPlan.MustCross(new Vector3(-8f, 0f, 3.5f), new Vector3(5f, 0f, -2.1f), out Vector3 kerb, out Vector3 opposite));
            Assert.AreEqual(kerb.x, opposite.x, 0.001f);
            Assert.Greater(kerb.z, PavementStarts);
            Assert.Less(opposite.z, -2f);
            Assert.IsFalse(StreetPlan.TryFind(new Vector3(kerb.x, 0f, 2.7f), out _), "They use a bridge over the gutter.");
            Assert.IsTrue(StreetPlan.MustCross(new Vector3(5f, 0f, -2.1f), new Vector3(-8f, 0f, 3.5f), out kerb, out opposite));
            Assert.Less(Mathf.Abs(kerb.x - 5f), 3f, "There is no pavement on that side, so they cross at once.");
            Assert.Greater(opposite.z, PavementStarts);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheGroundKeepsItsKindsAndPeopleComeFromWhereNobodyLooks()
        {
            yield return Open(12);
            for (int round = 0; round < 2; round++)
            {
                AssertGround(new Vector3(5f, 0f, 3.4f), StreetGround.Pavement);
                AssertGround(new Vector3(-9f, 0f, 3.4f), StreetGround.Pavement);
                AssertGround(new Vector3(5f, 0f, 2f), StreetGround.RoadEdge);
                AssertGround(new Vector3(5f, 0f, -1f), StreetGround.Road);
                AssertGround(new Vector3(5f, 0f, 2.73f), StreetGround.Gutter);
                Assert.IsTrue(NavMesh.SamplePosition(new Vector3(0f, 0f, 2.73f), out NavMeshHit bridge, 0.2f, NavMesh.AllAreas));
                Assert.AreEqual(1, bridge.mask, "The bridge at the gate is ordinary ground.");
                var way = new NavMeshPath();
                NavMesh.CalculatePath(west.transform.position, east.transform.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, "The invisible walls stop only the owner.");
                director.GetComponent<RuntimeNavMesh>().Refresh(); // As after building something.
                yield return null;
            }

            Assert.AreEqual(18f, east.PlaceToAppear().x, 0.01f, "From the yard nobody sees the gateway.");
            Assert.AreEqual(-18f, west.PlaceToAppear().x, 0.01f);
            foreach (float x in new[] { 15f, 28.5f })
            {
                director.Owner.MoveTo(new Vector3(x, 0f, 0f), Quaternion.identity);
                Camera.main.GetComponent<FollowCamera>().JumpToOwner(); // It follows softly, and would still be at the hotel.
                yield return null;
                yield return null;
                Vector3 place = east.PlaceToAppear();
                Assert.Greater(place.x, x + 4f, "Outside the picture.");
                Assert.IsTrue(!QuietStreet.Here.IsSeen(place) || place.x > 39f, "In a very wide picture the end itself is the best place.");
                Assert.IsFalse(east.HasLeft(new Vector3(x + 1f, 0f, 3.3f)), "They don't vanish beside the owner.");
            }
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TwoWhoMeetStayOnThePavementAndPass()
        {
            yield return Open(12);
            // While a truck is there nobody wants to walk on the road.
            Object.FindFirstObjectByType<DeliveryView>().transform.Find("Delivery truck").gameObject.SetActive(true);
            GuestActor first = director.TakeActor(null), second = director.TakeActor(null);
            first.Appear(east.transform);
            second.Appear(west.transform);
            Assert.Greater(first.transform.position.x, 17f);
            first.Stroll(1.3f);
            Time.timeScale = 3f;
            bool firstDone = false, secondDone = false;
            first.StartCoroutine(Walk(first, west.transform, () => firstDone = true));
            second.StartCoroutine(Walk(second, east.transform, () => secondDone = true));
            Assert.IsFalse(first.PrefersRoad || second.PrefersRoad);
            float started = Time.time, closest = float.MaxValue;
            while (!firstDone || !secondDone)
            {
                Assert.Less(Time.time - started, 45f, "Somebody is stuck.");
                foreach (GuestActor person in new[] { first, second })
                {
                    Vector3 place = person.transform.position;
                    if (person.IsVisible && Mathf.Abs(place.x) < Gateway) Assert.Greater(place.z, PavementStarts, "On the pavement at " + place.x);
                }
                if (!firstDone && !secondDone) closest = Mathf.Min(closest, Vector3.Distance(first.transform.position, second.transform.position));
                yield return null;
            }
            Assert.Greater(closest, 0.3f, "They pass beside each other.");
            Assert.Less(closest, 1.2f, "They met.");
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator PeopleWhoStandOnThePavementAreInNobodysWay()
        {
            yield return Open(12);
            Object.FindFirstObjectByType<DeliveryView>().transform.Find("Delivery truck").gameObject.SetActive(true);
            // Pak RT has news while a room is finished. He leaves no hole behind.
            Transform pakRt = Object.FindFirstObjectByType<PakRtSpot>().transform;
            var body = pakRt.GetComponent<Collider>();
            director.CallPakRt();
            yield return SmallLifeTest.WaitUntil(() => body.enabled, "Pak RT stands at the gate.");
            director.GetComponent<RuntimeNavMesh>().Refresh();
            AssertGround(new Vector3(pakRt.position.x, 0f, 3.2f), StreetGround.Pavement);

            // Three as on a Friday evening. One walks past them along the fence, and one the other way past Pak RT.
            foreach (float x in new[] { -2.4f, -3.5f, -4.6f }) director.TakeActor(null).Appear(Point(new Vector3(x, 0f, 3.55f)));
            Transform right = Point(new Vector3(6f, 0f, 3.5f)), left = Point(new Vector3(-9f, 0f, 3.1f));
            GuestActor walker = director.TakeActor(null);
            walker.Appear(right);
            foreach (Transform target in new[] { left, right })
            {
                bool isDone = false;
                float started = Time.time;
                walker.StartCoroutine(Walk(walker, target, () => isDone = true));
                while (!isDone)
                {
                    Assert.Less(Time.time - started, 16f, "Stuck on the way to " + target.position);
                    foreach (GuestActor other in director.PeopleNear(walker.transform.position, 3f))
                    {
                        if (other != walker) Assert.Greater(Vector3.Distance(other.transform.position, walker.transform.position), 0.25f, "Through somebody.");
                    }
                    if (body.enabled) Assert.Greater(Vector3.Distance(pakRt.position, walker.transform.position), 0.3f, "Through Pak RT.");
                    yield return null;
                }
                walker = director.TakeActor(null);
                walker.Appear(target);
            }
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SomeoneWaitsAtTheKerbAndCrossesStraight()
        {
            yield return Open(12);
            var traffic = Object.FindFirstObjectByType<TrafficLife>();
            Transform start = Point(new Vector3(6f, 0f, 3.1f)), other = Point(new Vector3(8.6f, 0f, -2.05f));
            GuestActor person = director.TakeActor(null);
            person.Appear(start);
            traffic.Send(Ride.Car);
            yield return SmallLifeTest.WaitUntil(() => traffic.PlaceOf(Ride.Car).x < 24f, "The car comes.");
            bool isDone = false;
            person.StartCoroutine(Walk(person, other, () => isDone = true));
            float started = Time.time, waited = 0f, west = float.MaxValue, east = float.MinValue;
            while (!isDone)
            {
                Assert.Less(Time.time - started, 20f, "Stuck at the kerb.");
                Vector3 place = person.transform.position;
                if (place.z > PavementStarts && QuietStreet.Here.IsVehicleNear(place)) waited += Time.deltaTime;
                if (place.z < 2f && place.z > -1.8f)
                {
                    west = Mathf.Min(west, place.x);
                    east = Mathf.Max(east, place.x);
                }
                if (traffic.IsPassing(Ride.Car)) Assert.Greater(Vector3.Distance(place, traffic.PlaceOf(Ride.Car)), 0.9f, "The car never touches them.");
                yield return null;
            }
            Assert.Greater(waited, 1f, "They let the car pass.");
            Assert.Less(east - west, 0.6f, "Straight over.");
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator LateTheRoadIsTheirsUntilAVehicleComes()
        {
            yield return Open(23);
            Assert.IsTrue(QuietStreet.Here.IsQuiet);
            GuestActor person = director.TakeActor(null);
            for (int i = 0; i < 40 && !person.PrefersRoad; i++)
            {
                person.StopAllCoroutines();
                person.Appear(east.transform);
                person.StartCoroutine(person.WalkTo(west.transform));
            }
            Assert.IsTrue(person.PrefersRoad, "Late many people like the road.");
            yield return SmallLifeTest.WaitUntil(() => person.transform.position.x < 12f, "They walk on.");
            Assert.Less(person.transform.position.z, 2.5f, "On the road.");
            Assert.Greater(person.transform.position.z, 1.3f, "At its edge.");

            var traffic = Object.FindFirstObjectByType<TrafficLife>();
            traffic.Send(Ride.Motorbike);
            yield return SmallLifeTest.WaitUntil(() => !person.PrefersRoad, "They see it.");
            Assert.Greater(traffic.PlaceOf(Ride.Motorbike).x, person.transform.position.x, "Before it is there.");
            yield return new WaitForSeconds(0.5f);
            Assert.Greater(person.transform.position.z, PavementStarts, "They are on the pavement.");
            person.EndVisit();
        }

        private static IEnumerator Walk(GuestActor person, Transform target, System.Action whenDone)
        {
            yield return person.WalkTo(target);
            whenDone();
            person.EndVisit();
        }

        private static void AssertGround(Vector3 place, StreetGround ground)
        {
            // The walkable area lies up to a tenth of a metre above the ground.
            Assert.IsTrue(NavMesh.SamplePosition(place, out NavMeshHit hit, 0.2f, NavMesh.AllAreas), "Nobody can walk at " + place);
            Assert.AreEqual(1 << (int)ground, hit.mask, ground + " at " + place);
        }

        private static Transform Point(Vector3 place)
        {
            Transform point = new GameObject("Point for this test").transform;
            point.position = place;
            return point;
        }

        /// <summary>A hotel that isn't open yet, so nobody else is in the street. The owner is in the yard.</summary>
        private IEnumerator Open(int hour)
        {
            yield return TestScene.LoadNewGame();
            yield return SmallLifeTest.Open(1, hour);
            director = Object.FindFirstObjectByType<HotelDirector>();
            Assert.IsNotNull(QuietStreet.Here, "Run Build Neighbourhood.");
            director.Owner.MoveTo(new Vector3(0f, 0f, 7f), Quaternion.identity);
            west = GameObject.Find("Point street west").GetComponent<StreetEnd>();
            east = GameObject.Find("Point street east").GetComponent<StreetEnd>();
            yield return null;
            yield return null;
        }
    }
}
#endif
