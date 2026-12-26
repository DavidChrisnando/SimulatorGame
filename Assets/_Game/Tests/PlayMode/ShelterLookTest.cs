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
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>Someone from the street hurries under the roof when it rains, blocks nobody, and takes a room or leaves when it is dry.</summary>
    public sealed class ShelterLookTest
    {
        private const int RainyDay = 3;
        private const int BeforeRain = 13 * 60 + 20;

        private HotelDirector director;
        private ShelterSpot spot;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SomeoneHurriesInAndTakesTheFreeRoom()
        {
            yield return OpenHotel();
            yield return Continue(save => SetTime(save, RainyDay, BeforeRain));
            Assert.AreEqual("", spot.InfoTitle, "Nobody is here while it is dry.");
            AssertPlaceIsFree();

            LetItRain();
            yield return WaitFor(() => PeopleFromStreet().Length > 0, 10f, "someone to run for shelter");
            GuestActor body = PeopleFromStreet().Single();
            Assert.Greater(Mathf.Abs(body.transform.position.x), 15f, "They come from an end of the street.");
            Assert.AreEqual("", spot.ActionLabel, "They have to arrive first.");
            yield return WalkTo(new Vector3(0f, 0f, 3f), 0.2f);
            yield return WalkTo(new Vector3(-0.6f, 0f, 6f), 0.2f);
            yield return WalkTo(spot.transform.position, 0.5f);
            yield return WaitFor(() => spot.ActionLabel != "", 15f, "someone to reach the roof");
            Assert.AreEqual(director.Texts.Get("action.shelter"), spot.ActionLabel);
            Assert.AreEqual(director.Texts.Get("shelter.info"), spot.InfoBody);
            var arrow = Object.FindFirstObjectByType<GoalArrow>();
            Assert.AreEqual("Point shelter arrow", arrow.Target.name, "The first time, the game shows where.");
            AssertStandsUnderRoof(body);
            Assert.Less(Quaternion.Angle(body.transform.rotation, Quaternion.Euler(0f, 180f, 0f)), 5f, "They look at the yard.");
            Assert.AreEqual(1, PeopleFromStreet().Length, "Nobody strolls in the rain.");

            yield return Press();
            AssertSays("shelter.yes");
            Assert.IsNull(arrow.Target);
            Assert.AreEqual(1, director.Game.InvitedGuests);
            Vector3 toOwner = director.OwnerPosition - body.transform.position;
            toOwner.y = 0f;
            Assert.Less(Vector3.Angle(body.transform.forward, toOwner), 45f, "They look at the owner.");
            yield return WaitFor(() => director.Game.GuestAtTable != null, 30f, "the guest to reach the reception");
            Assert.Less(Vector3.Distance(body.transform.position, GameObject.Find("Point table").transform.position), 0.5f, "It is the same person.");
            Assert.AreEqual("", spot.InfoTitle);
            while (director.Game.IsRaining)
            {
                Assert.AreEqual(1, PeopleFromStreet().Length, "Nobody else comes in this rain.");
                yield return null;
            }
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator WithoutAFreeRoomTheyStayUntilItIsDry()
        {
            yield return OpenHotel();
            yield return Continue(save =>
            {
                SetTime(save, RainyDay, BeforeRain);
                save.rooms[0].state = RoomState.Dirty;
            });
            LetItRain();
            yield return WaitFor(() => spot.ActionLabel != "", 25f, "someone to reach the roof");
            GuestActor body = PeopleFromStreet().Single();
            // The door of Kamar 1 is so close that it would take the button.
            var kamar1 = GameObject.Find("Kamar 1 spot").GetComponent<ActionSpot>();
            foreach (Vector3 side in new[] { Vector3.right * 0.5f, Vector3.left * 0.5f, Vector3.back, GameObject.Find("Point door 1").transform.position - spot.transform.position })
            {
                Assert.AreSame(spot, ActionSpot.Closest(spot.transform.position + side, kamar1), "The person goes first at " + side);
            }
            spot.Act();
            AssertSays("shelter.no");
            Assert.AreEqual("", spot.ActionLabel, "Only once.");
            Assert.IsFalse(director.Game.IsGuestDue);
            yield return new WaitForSeconds(4.5f);
            Assert.AreEqual(director.Texts.Get("shelter.info"), spot.InfoBody);
            AssertStandsUnderRoof(body);
            Vector3 door = GameObject.Find("Point door 1").transform.position;
            Assert.AreSame(GameObject.Find("Kamar 1 spot").GetComponent<ActionSpot>(), ActionSpot.Closest(door, null), "The owner can clean the room.");
            Assert.AreSame(GameObject.Find("Kamar 1 spot").GetComponent<ActionSpot>(), ActionSpot.Closest(spot.transform.position, spot), "Work comes before reading, even there.");

            // In a saved game they stand there straight away.
            yield return Continue(_ => { });
            Assert.IsTrue(director.Game.HasShelteringStranger);
            Assert.AreEqual(director.Texts.Get("shelter.info"), spot.InfoBody);
            Assert.AreNotEqual("", spot.InfoTitle);
            Assert.AreEqual("", spot.ActionLabel, "Loading gives no second chance.");
            body = PeopleFromStreet().Single();
            AssertStandsUnderRoof(body);

            bool stopped = false;
            director.Game.RainStopped += () => stopped = true;
            for (int i = 0; i < 3 * 60 && !stopped; i++) director.Game.PassTime(1);
            Assert.IsTrue(stopped);
            yield return null;
            yield return null;
            Assert.AreEqual("", spot.InfoTitle);
            Assert.IsTrue(body.IsVisible, "They walk away.");
            yield return WaitFor(() => !body.IsTaken, 30f, "them to leave the street");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator SkippingTheRainLeavesNobodyBehind()
        {
            yield return OpenHotel();
            yield return Continue(save => SetTime(save, RainyDay, BeforeRain));
            bool wasSkipping = false;
            director.Game.StrangerSheltered += () => wasSkipping = director.Game.IsSkipping;
            LetItRain();
            Assert.IsTrue(director.Game.StartSkipping());
            yield return WaitFor(() => PeopleFromStreet().Length > 0, 5f, "someone to run for shelter");
            Assert.IsTrue(wasSkipping, "Rain doesn't stop Lewati.");
            GuestActor body = PeopleFromStreet().Single();
            yield return WaitFor(() => !director.Game.IsRaining, 10f, "the rain to stop");
            yield return WaitFor(() => !body.IsTaken, 30f, "them to turn back");
            Assert.AreEqual("", spot.InfoTitle);

            // The next day it rains again.
            yield return Continue(save => SetTime(save, RainyDay + 1, BeforeRain));
            Text words = Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(item => item.name == "Guest speech");
            LetItRain();
            yield return WaitFor(() => words.text == director.Texts.Get("rain.first"), 20f, "the message about the rain");
            yield return WaitFor(() => spot.ActionLabel != "", 25f, "someone to reach the roof");
        }

        private void AssertPlaceIsFree()
        {
            Vector3 place = spot.transform.position;
            Assert.IsTrue(NavMesh.SamplePosition(place, out NavMeshHit hit, 0.15f, NavMesh.AllAreas), "Something solid stands under the roof.");
            Vector3 table = GameObject.Find("Point table").transform.position;
            var way = new NavMeshPath();
            foreach (string name in new[] { "Point door 1", "Point door 2", "Point toilet", "Point yard 1", "Point yard 2", "Point Sari room 1", "Point arrival" })
            {
                NavMesh.CalculatePath(table, GameObject.Find(name).transform.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, name);
                for (int i = 1; i < way.corners.Length; i++)
                {
                    Assert.Greater(DistanceToLine(place, way.corners[i - 1], way.corners[i]), 0.6f, "They stand in the way to " + name);
                }
            }
            NavMesh.CalculatePath(table, hit.position, NavMesh.AllAreas, way);
            Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, "The owner can reach them.");
        }

        private static float DistanceToLine(Vector3 point, Vector3 from, Vector3 to)
        {
            point.y = from.y = to.y = 0f;
            Vector3 line = to - from;
            float part = line.sqrMagnitude > 0f ? Mathf.Clamp01(Vector3.Dot(point - from, line) / line.sqrMagnitude) : 0f;
            return Vector3.Distance(point, from + line * part);
        }

        private void AssertStandsUnderRoof(GuestActor body)
        {
            Vector3 place = body.transform.position;
            Assert.Less(Vector3.Distance(place, spot.transform.position), 0.4f);
            Bounds roof = GameObject.Find("Kamar 1 roof").GetComponent<Collider>().bounds;
            Assert.IsTrue(place.x > roof.min.x && place.x < roof.max.x && place.z > roof.min.z && place.y < roof.min.y, "They stay dry.");
        }

        private void AssertSays(string id)
        {
            string[] lines = Enumerable.Range(1, director.Texts.CountLines(id)).Select(number => "\"" + director.Texts.Get(id + "." + number) + "\"").ToArray();
            CollectionAssert.Contains(lines, spot.InfoBody);
        }

        /// <summary>Everyone outside with a guest's body, so not Sari. Nobody stays in the hotel in these tests.</summary>
        private static GuestActor[] PeopleFromStreet() =>
            Object.FindObjectsByType<InviteSpot>(FindObjectsSortMode.None).Select(item => item.GetComponent<GuestActor>()).Where(item => item.IsTaken).ToArray();

        /// <summary>Nobody knows when it rains today, so this moves the clock until it starts.</summary>
        private void LetItRain()
        {
            bool started = false;
            director.Game.RainStarted += () => started = true;
            for (int i = 0; i < 8 * 60 && !started; i++) director.Game.PassTime(1);
            Assert.IsTrue(started, "It doesn't rain today.");
        }

        private IEnumerator OpenHotel()
        {
            TestScene.HasRain = TestScene.HasPeopleInStreet = true;
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
        }

        /// <summary>On a day on which nobody comes by themselves.</summary>
        private static void SetTime(SaveData save, int day, int minuteOfDay)
        {
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            save.warungDay = day; // Otherwise Bu Sri's very first orders stop Lewati at 16.00.
        }

        /// <summary>Closes the game and continues it, with this change in the save.</summary>
        private IEnumerator Continue(Action<SaveData> change)
        {
            yield return null; // Saving happens at the end of the frame.
            director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            change(save);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            for (int i = 0; i < 4; i++) yield return null; // By now the walkable area knows everything, and someone may stand there.
            director = Object.FindFirstObjectByType<HotelDirector>();
            spot = Object.FindFirstObjectByType<ShelterSpot>();
        }

        private IEnumerator WalkTo(Vector3 target, float distance)
        {
            OwnerController owner = director.Owner;
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < distance;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 15f, "the owner to reach " + target);
        }

        private IEnumerator Press()
        {
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == spot, 3f, "the button of the person");
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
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
