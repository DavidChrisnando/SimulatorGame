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
    /// <summary>People of the street exercise and make music in front of the gate, and the owner can join them.</summary>
    public sealed class GatheringLookTest
    {
        private const int Friday = 5;
        private const int Sunday = 7;

        private HotelDirector director;
        private GatheringSpot spot;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheStreetExercisesOnSundayAndTheOwnerJoins()
        {
            yield return OpenOn(Sunday, HotelGame.ExerciseStarts - 2);
            Assert.AreEqual("", spot.ActionLabel);
            Assert.AreEqual(0, PeopleWho(PersonMove.Exercise));
            yield return WaitFor(() => PeopleWho(PersonMove.Exercise) == 4, 25f, "four people to exercise");
            foreach (InviteSpot person in Object.FindObjectsByType<InviteSpot>(FindObjectsSortMode.None))
            {
                if (WalkMotion.Of(person) != null && WalkMotion.Of(person).Playing == PersonMove.Exercise) Assert.AreEqual("", person.ActionLabel, "They can't be invited.");
            }

            yield return WalkTo(new Vector3(-2.6f, 0f, 1.7f));
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == spot, 2f, "the button");
            Assert.AreEqual(director.Texts.Get("action.join_exercise"), spot.ActionLabel);
            var said = "";
            director.GuestSpoke += (_, words) => said = words;
            spot.Act();
            Assert.AreEqual(PersonMove.Exercise, WalkMotion.Of(director.Owner).Playing);
            Assert.AreEqual(1, director.Game.GatheringsJoined);
            Assert.AreNotEqual("", said);
            Assert.AreEqual("", spot.ActionLabel);

            yield return WaitFor(() => director.Game.GatheringNow == Gathering.None, 60f, "the end");
            yield return null;
            yield return null;
            Assert.AreEqual(PersonMove.None, WalkMotion.Of(director.Owner).Playing);
            Assert.AreEqual(0, PeopleWho(PersonMove.Exercise));
            Assert.AreEqual("", spot.InfoTitle);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator SomeoneWhoIsPushedGoesOnExercising()
        {
            yield return OpenOn(Sunday, HotelGame.ExerciseStarts + 10);
            yield return WaitFor(() => PeopleWho(PersonMove.Exercise) == 4, 3f, "the people, who are there already");
            GuestActor pushed = Object.FindObjectsByType<GuestActor>(FindObjectsSortMode.None).First(actor => WalkMotion.Of(actor) != null && WalkMotion.Of(actor).Playing == PersonMove.Exercise);
            var ended = false;
            for (int i = 0; i < 40; i++)
            {
                pushed.GetComponent<NavMeshAgent>().Move(Vector3.back * Time.deltaTime);
                yield return null;
                ended |= WalkMotion.Of(pushed).Playing != PersonMove.Exercise;
            }
            yield return WaitFor(() => PeopleWho(PersonMove.Exercise) == 4, 1f, ended ? "them to start again" : "all four to go on");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheyAreThereWhenItStarts()
        {
            yield return OpenOn(Sunday, HotelGame.ExerciseStarts - HotelGame.MinutesToGather - 4);
            yield return WaitFor(() => director.Game.GatheringNow == Gathering.Exercise, 40f, "ten past six");
            yield return WaitFor(() => PeopleWho(PersonMove.Exercise) == 4, 8f, "four people to exercise");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator OnFridayASingerPlaysAndASavedGameGoesOnWithIt()
        {
            yield return OpenOn(Friday, HotelGame.MusicStarts + 10);
            GameObject guitar = Object.FindFirstObjectByType<GeneratedRoot>().GetComponentsInChildren<Transform>(true).Single(item => item.name == "Street guitar").gameObject;
            yield return WaitFor(() => PeopleWho(PersonMove.PlayGuitar) == 1, 2f, "the singer, who is there already");
            Assert.AreEqual(3, PeopleWho(PersonMove.Clap) + PeopleWho(PersonMove.Dance));
            Assert.IsTrue(guitar.activeInHierarchy);
            int[] looks = Object.FindObjectsByType<GuestActor>(FindObjectsSortMode.None)
                .Where(actor => WalkMotion.Of(actor) != null && WalkMotion.Of(actor).Playing is PersonMove.PlayGuitar or PersonMove.Clap or PersonMove.Dance).Select(actor => actor.Look).ToArray();
            CollectionAssert.AllItemsAreUnique(looks, "Nobody has a twin.");
            Assert.Less(Vector3.Distance(guitar.transform.position, GameObject.Find("Point music 1").transform.position), 0.3f);
            Assert.AreEqual(director.Texts.Get("action.join_music"), spot.ActionLabel);

            yield return WaitFor(() => director.Game.GatheringNow == Gathering.None && !guitar.activeInHierarchy, 90f, "the singer to go home");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheyLeaveRoomForEverybodyElse()
        {
            yield return OpenOn(Friday, 12 * 60);
            Vector3 table = GameObject.Find("Point table").transform.position;
            Vector3 arrival = GameObject.Find("Point arrival").transform.position;
            var way = new NavMeshPath();
            NavMesh.CalculatePath(arrival, table, NavMesh.AllAreas, way);
            Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status);
            Transform[] places = GameObject.Find("Gathering points").GetComponentsInChildren<Transform>().Where(item => item.name.StartsWith("Point ")).ToArray();
            Assert.AreEqual(9, places.Length);
            float sign = GameObject.Find("Point toilet").transform.position.x - 1.8f; // On the fence, see BuildToilet.
            foreach (Transform place in places)
            {
                Assert.IsTrue(NavMesh.SamplePosition(place.position, out _, 0.15f, NavMesh.AllAreas), "Something stands at " + place.name);
                Assert.Greater(Mathf.Abs(place.position.x - sign), 0.85f, place.name + " covers the sign of the toilet.");
                for (int i = 1; i < way.corners.Length; i++)
                {
                    Assert.Greater(DistanceToLine(place.position, way.corners[i - 1], way.corners[i]), 0.55f, "In the way of arriving guests: " + place.name);
                }
            }
        }

        private static int PeopleWho(PersonMove move) =>
            Object.FindObjectsByType<GuestActor>(FindObjectsSortMode.None).Count(actor => WalkMotion.Of(actor) != null && WalkMotion.Of(actor).Playing == move);

        private static float DistanceToLine(Vector3 point, Vector3 from, Vector3 to)
        {
            point.y = from.y = to.y = 0f;
            Vector3 line = to - from;
            float along = line == Vector3.zero ? 0f : Mathf.Clamp01(Vector3.Dot(point - from, line) / line.sqrMagnitude);
            return Vector3.Distance(point, from + along * line);
        }

        /// <summary>A hotel with some stays, on a day without visitors.</summary>
        private IEnumerator OpenOn(int day, int minuteOfDay)
        {
            TestScene.HasGatherings = true;
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            save.warungDay = day;
            Assert.IsNull(save.FindProblem());
            yield return null; // Saving happens at the end of the frame.
            Object.FindFirstObjectByType<HotelDirector>().enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            for (int i = 0; i < 4; i++) yield return null;
            director = Object.FindFirstObjectByType<HotelDirector>();
            spot = Object.FindFirstObjectByType<GatheringSpot>();
            Assert.IsNotNull(spot, "Run Build Neighbourhood.");
        }

        private IEnumerator WalkTo(Vector3 target)
        {
            OwnerController owner = director.Owner;
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < 0.3f;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 15f, "the owner to reach " + target);
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds, string what)
        {
            float giveUpAt = Time.time + seconds;
            while (!condition())
            {
                Assert.Less(Time.time, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif
