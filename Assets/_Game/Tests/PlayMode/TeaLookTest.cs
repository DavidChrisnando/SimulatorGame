#if UNITY_EDITOR // TestScene only exists in the Editor.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>A guest comes outside for tea in the evening, thanks the owner, and has a chat afterwards.</summary>
    public sealed class TeaLookTest
    {
        private const int Wednesday = 3; // Not an evening of Pak RT.

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestWaitsOutsideForTeaAndThenHasAChat()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);

            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(Wednesday) + 19 * 60 + 18;
            save.plannedDay = Wednesday;
            save.visitors.Clear();
            save.rooms[0].state = RoomState.Occupied;
            // A pile lies closer to the owner than the guest, and must not take the button from them.
            save.leavesDay = Wednesday;
            save.leaves = new List<int> { 1 };
            save.stays.Add(new Stay
            {
                number = save.stays.Max(stay => stay.number) + 1, roomNumber = 1, guestNumber = 1, arrivedAt = save.minute - 60, paidAt = save.minute - 30,
                checkOutAt = save.minute + 14 * 60, roomPrice = 75000
            });
            yield return Open(save);
            game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
            var inside = GameObject.Find("Kamar 1").GetComponent<RoomGuest>();
            yield return WaitFor(() => inside.IsAsleep, 1f, "the guest to sleep like any other before 19.20");
            yield return WaitFor(() => game.Clock.MinuteOfDay >= 19 * 60 + 30, 15f, "19.30");
            Assert.IsNotNull(SpotWith("Kasih Teh"), "The guest got up and came outside.");
            Assert.IsFalse(inside.IsAsleep || inside.IsAwakeInside, "One guest is in one place.");

            // After closing the game in the middle of it, the guest comes out again.
            yield return Open(game.ToSave());
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game = director.Game;
            inside = GameObject.Find("Kamar 1").GetComponent<RoomGuest>();
            var said = new List<string>();
            director.GuestSpoke += (_, words) => said.Add(words);
            Transform place = GameObject.Find("Point yard 1").transform;
            yield return WaitFor(() => SpotWith("Kasih Teh") is ChatSpot waiting && Vector3.Distance(waiting.transform.position, place.position) < 0.4f, 20f, "the guest at the place in the yard");
            ChatSpot spot = SpotWith("Kasih Teh");
            Assert.IsTrue(spot.IsUrgent);
            StringAssert.Contains("Kamar 1", spot.InfoBody);

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(0.5f, 0f, 7.2f));
            var interactor = UnityEngine.Object.FindFirstObjectByType<OwnerInteractor>();
            Assert.AreEqual(spot, interactor.Current);
            yield return Press(interactor);
            Stay stay = game.GuestIn(game.Rooms[0]).Stay;
            Assert.Greater(stay.teaGivenAt, 0);
            Assert.AreEqual(0, stay.chattedAt);
            string[] thanks = Enumerable.Range(1, director.Texts.CountLines("say.tea_thanks")).Select(line => director.Texts.Get("say.tea_thanks." + line)).ToArray();
            Assert.IsTrue(said.Any(words => thanks.Contains(words)), "The guest says thank you.");
            Vector3 toOwner = director.OwnerPosition - spot.transform.position;
            toOwner.y = 0f;
            Assert.Less(Vector3.Angle(spot.transform.forward, toOwner), 20f, "Looks at the owner.");

            Assert.AreEqual("", spot.ActionLabel, "A second tap doesn't hide the thanks.");
            Assert.IsFalse(spot.IsUrgent);
            yield return new WaitForSeconds(5f);
            Assert.AreEqual("Ngobrol", spot.ActionLabel);
            Assert.IsTrue(spot.isActiveAndEnabled, "There is time for a chat.");
            Assert.AreEqual(spot, interactor.Current);
            yield return Press(interactor);
            Assert.Greater(stay.chattedAt, 0);
            Assert.AreEqual("", spot.ActionLabel);
            Assert.AreEqual("Sapu", interactor.Current.ActionLabel, "After the chat the leaves have their turn.");
            yield return WaitFor(() => inside.IsAsleep || inside.IsAwakeInside, 40f, "the guest to go in again");
        }

        private static ChatSpot SpotWith(string label) => UnityEngine.Object.FindObjectsByType<ChatSpot>(FindObjectsSortMode.None).FirstOrDefault(spot => spot.ActionLabel == label);

        /// <summary>Closes the game and continues with this save.</summary>
        private static IEnumerator Open(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            yield return null; // Saving happens at the end of the frame.
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
        }

        private static IEnumerator Press(OwnerInteractor interactor)
        {
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
        }

        private static IEnumerator WalkTo(Vector3 target)
        {
            var owner = UnityEngine.Object.FindFirstObjectByType<OwnerController>();
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < 0.2f;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 10f, "the owner to reach " + target);
            yield return null; // Gives the interactor a frame to notice where the owner is.
            yield return null;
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
