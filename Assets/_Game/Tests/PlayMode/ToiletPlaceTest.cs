#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The shared bathroom stands inside the hotel's fence, blocks nobody, and gets its better look with the first star.</summary>
    public sealed class ToiletPlaceTest
    {
        // The hotel's own land in front of the rooms: from the west fence to the east one, and from the front fence to the terrace.
        private const float West = -7f, East = 7f, Front = 4f, Terrace = 9.4f;

        private HotelDirector director;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator BeforeTheFirstStarItIsSimpleAndEverybodyCanWalkAroundIt()
        {
            yield return OpenHotel(0);
            AssertLook(true);
            AssertInsideTheFence();
            AssertWays("Point door 1", "Point door 2");
            yield return WalkAround();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator FromTheFirstStarOnItLooksBetterInTheSamePlace()
        {
            yield return OpenHotel(1);
            AssertLook(false);
            AssertInsideTheFence();
            AssertWays("Point door 1", "Point door 2");
            yield return WalkAround();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator EightRoomsAndEverythingInTheYardLeaveAWayToEachDoor()
        {
            yield return OpenHotel(3);
            Assert.AreEqual(8, director.Game.Rooms.Count(room => room.IsBuilt));
            Assert.IsNotNull(GameObject.Find("Daybed"));
            Assert.IsNotNull(GameObject.Find("Yard tap"));
            AssertLook(false);
            AssertInsideTheFence();
            AssertWays(Enumerable.Range(1, 8).Select(number => "Point door " + number).ToArray());
            yield return WalkAround();
        }

        /// <summary>GameObject.Find only sees what is switched on.</summary>
        private static void AssertLook(bool isSimple)
        {
            Assert.AreEqual(isSimple, GameObject.Find("Toilet simple look") != null, "The brick bathroom");
            Assert.AreEqual(!isSimple, GameObject.Find("Toilet bathroom model") != null, "Jiliani's bathroom");
        }

        private static void AssertInsideTheFence()
        {
            MeshRenderer[] parts = GameObject.Find("Toilet").GetComponentsInChildren<MeshRenderer>();
            Assert.IsNotEmpty(parts);
            foreach (MeshRenderer part in parts)
            {
                Bounds size = part.bounds;
                Assert.IsTrue(size.min.x >= West - 0.1f && size.max.x <= East && size.min.z >= Front - 0.1f && size.max.z <= Terrace, part.name + " reaches out of the yard: " + size);
            }
            Assert.IsNotNull(GameObject.Find("Fence west front"), "The fence closes the corner where the bathroom used to be.");
        }

        /// <summary>From the street through the gate, as a guest and the owner come, to every place that must stay free.</summary>
        private void AssertWays(params string[] doors)
        {
            Vector3 street = GameObject.Find("Point arrival").transform.position;
            var way = new NavMeshPath();
            foreach (string name in doors.Concat(new[] { "Point table", "Point toilet", "Point yard 1", "Point yard 2", "Toilet spot", "Breakfast spot" }))
            {
                Vector3 place = GameObject.Find(name).transform.position;
                foreach (Vector3 from in new[] { street, director.Owner.transform.position })
                {
                    Assert.IsTrue(NavMesh.SamplePosition(from, out NavMeshHit start, 1f, NavMesh.AllAreas), "The way to " + name + " starts on free ground.");
                    NavMesh.CalculatePath(start.position, place, NavMesh.AllAreas, way);
                    Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, "Nothing blocks the way to " + name);
                    Assert.Less(Vector3.Distance(way.corners.Last(), place), 0.4f, "The way ends at " + name);
                }
            }
        }

        /// <summary>The owner really walks through the gate, to the bathroom, to the breakfast display and out again.</summary>
        private IEnumerator WalkAround()
        {
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-0.6f, 0f, 5.4f));
            yield return WalkTo(GameObject.Find("Toilet spot").transform.position);
            yield return WalkTo(GameObject.Find("Breakfast spot").transform.position);
            yield return WalkTo(new Vector3(-0.6f, 0f, 5.4f));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
        }

        /// <summary>Three stars means a complete hotel: eight rooms and everything that can stand in the yard.</summary>
        private IEnumerator OpenHotel(int stars)
        {
            yield return TestScene.LoadNewGame();
            director = Object.FindFirstObjectByType<HotelDirector>();
            HotelGame game = director.Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
            yield return null; // Saving happens at the end of the frame.
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(2) + 9 * 60;
            save.plannedDay = 2; // Nobody comes by themselves.
            save.visitors.Clear();
            save.stars = stars;
            save.hasToilet = save.hasBreakfastDisplay = true;
            save.rooms[1].state = RoomState.Ready;
            if (stars == 3)
            {
                save.hasUpstairs = save.hasWestLand = save.hasLaundry = save.hasCanopy = true;
                save.upstairsStages = 3; // The long floor above Kamar 3 and 4 too.
                save.restaurantLevel = 3;
                foreach (RoomSave room in save.rooms) room.state = RoomState.Ready;
                save.decor = Enumerable.Repeat(2, Enum.GetValues(typeof(DecorSlot)).Length).ToList();
            }
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            for (int i = 0; i < 3; i++) yield return null; // By now the walkable area knows everything.
            director = Object.FindFirstObjectByType<HotelDirector>();
        }

        private IEnumerator WalkTo(Vector3 target)
        {
            OwnerController owner = director.Owner;
            float giveUpAt = Time.time + 15f;
            while (true)
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                if (direction.magnitude < 0.25f) break;
                Assert.Less(Time.time, giveUpAt, "Something stands in the way of the owner to " + target);
                owner.TouchMove = direction.normalized;
                yield return null;
            }
            owner.TouchMove = Vector2.zero;
            yield return null;
        }
    }
}
#endif
