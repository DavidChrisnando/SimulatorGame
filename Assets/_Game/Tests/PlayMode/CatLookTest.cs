#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// <summary>The cat strolls through the yard without walking through anything, and the owner can pet it and choose its name.</summary>
    public sealed class CatLookTest
    {
        private const int FirstInYard = 2;

        private HotelDirector director;
        private CatSpot cat;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheOwnerPetsTheCatAndChoosesItsName()
        {
            yield return OpenHotel();
            yield return Continue(2, 12 * 60 + 58, _ => { });
            Assert.IsFalse(IsShown());
            Assert.AreEqual("", cat.ActionLabel);
            yield return WaitFor(() => director.Game.Clock.MinuteOfDay >= 13 * 60 + 5, 10f, "13.05");
            Assert.IsTrue(IsShown());
            Assert.AreEqual("Elus", cat.ActionLabel);
            Assert.IsEmpty(cat.GetComponentsInChildren<Collider>(true), "It never blocks anyone.");
            Assert.IsTrue(cat.GivesWay, "Everything else is more important.");
            yield return WaitFor(() => cat.transform.position.z > 4.5f, 20f, "the cat to come in through the gate");

            yield return Continue(4, 13 * 60 + 5, save =>
            {
                save.catPets = 2;
                save.catPettedDay = 3;
                save.leavesDay = 4;
                save.leaves = new List<int> { 0 };
            });
            HotelGame game = director.Game;
            Assert.IsTrue(IsShown(), "In a saved game it is there straight away.");
            Assert.AreEqual(director.Texts.Get("cat.title"), cat.InfoTitle);
            long balance = game.Wallet.Balance;
            yield return WalkToCat();
            Vector3 place = cat.transform.position;
            // Leaves right beside the cat don't take the button from it.
            var leaves = GameObject.Find("Leaves 1 spot").GetComponent<ActionSpot>();
            leaves.transform.position = 0.5f * (place + director.OwnerPosition);
            Assert.AreSame(cat, ActionSpot.Closest(director.OwnerPosition, leaves));
            yield return Press();
            Assert.AreSame(leaves, ActionSpot.Closest(director.OwnerPosition, cat), "After petting, the leaves have their turn.");
            Assert.AreEqual(3, game.CatPets);
            Assert.AreEqual(balance, game.Wallet.Balance);
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            Assert.IsTrue(panel.IsOpen, "The third time it can get a name.");
            for (int name = 1; name <= HotelGame.CatNames; name++)
            {
                Assert.AreEqual(director.Texts.Get("cat.name." + name), GameObject.Find("Choice " + name).GetComponentInChildren<Text>().text);
            }
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(place, cat.transform.position, "It sits still while the owner pets it.");
            Assert.IsNotNull(GameObject.Find("Cat sitting"));
            Vector3 toOwner = director.OwnerPosition - place;
            toOwner.y = 0f;
            Assert.Less(Vector3.Angle(cat.transform.forward, toOwner), 20f, "It looks at the owner.");
            panel.Choose(HotelGame.CatNames); // Not now.
            Assert.IsFalse(panel.IsOpen);
            Assert.IsFalse(game.HasCatName);
            Assert.AreEqual("", cat.ActionLabel, "Once a day.");

            yield return Continue(5, 13 * 60 + 5, _ => { });
            yield return WalkToCat();
            yield return Press();
            panel = Object.FindFirstObjectByType<ChoicePanel>();
            Assert.IsTrue(panel.IsOpen, "It asks again.");
            panel.Choose(0);
            Assert.IsFalse(panel.IsOpen);
            Assert.AreEqual(director.Texts.Get("cat.name.1"), cat.InfoTitle);

            yield return Continue(6, 16 * 60 + 58, _ => { });
            Assert.IsTrue(IsShown());
            yield return WaitFor(() => !IsShown(), 45f, "the cat to go home after 17.00");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator NothingStandsInItsWay()
        {
            yield return OpenHotel();
            yield return Continue(2, 13 * 60 + 5, _ => { });
            AssertWayIsFree(0, "in a simple hotel");
            yield return Continue(2, 13 * 60 + 5, save =>
            {
                save.stars = 3;
                save.hasUpstairs = save.hasLaundry = save.hasToilet = save.hasBreakfastDisplay = save.hasCanopy = true;
                save.restaurantLevel = 3;
                save.decor = Enumerable.Repeat(2, Enum.GetValues(typeof(DecorSlot)).Length).ToList();
            });
            foreach (string item in new[] { "Stairs", "Yard plants 2", "Breakfast big display", "Canopy", "Star 3 look", "Lights style 2" }) Assert.IsNotNull(GameObject.Find(item), item);
            AssertWayIsFree(5, "with everything");
        }

        private void AssertWayIsFree(int expectedLamps, string when)
        {
            var places = (Vector3[])typeof(CatSpot).GetField("places", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cat);
            Vector3 table = GameObject.Find("Point table").transform.position;
            var way = new NavMeshPath();
            // Lamps aren't solid, but the cat walks around them too.
            Vector3[] lamps = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(item => item.name.StartsWith("Lights ") && item.name.EndsWith(" post")).Select(item => item.position).ToArray();
            Assert.AreEqual(expectedLamps, lamps.Length);
            for (int i = 0; i < places.Length; i++)
            {
                Vector3 from = places[i], to = places[i + 1 < places.Length ? i + 1 : FirstInYard];
                foreach (RaycastHit hit in Physics.SphereCastAll(from + Vector3.up * 0.25f, 0.15f, to - from, Vector3.Distance(from, to)))
                {
                    bool isPerson = hit.collider is CharacterController || hit.collider is CapsuleCollider;
                    Assert.IsTrue(isPerson, $"{hit.collider.name} stands between {from} and {to} {when}.");
                }
                foreach (Vector3 lamp in lamps)
                {
                    Vector3 line = to - from;
                    var post = new Vector3(lamp.x, 0f, lamp.z);
                    Vector3 closest = from + line * Mathf.Clamp01(Vector3.Dot(post - from, line) / line.sqrMagnitude);
                    Assert.Greater(Vector3.Distance(post, closest), 0.3f, $"A lamp stands between {from} and {to} {when}.");
                }
                Assert.IsTrue(NavMesh.SamplePosition(from, out NavMeshHit place, 0.3f, NavMesh.AllAreas), $"The owner can't reach {from} {when}.");
                NavMesh.CalculatePath(table, place.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, $"The owner can't reach {from} {when}.");
            }
        }

        // Find only sees what is switched on.
        private static bool IsShown() => GameObject.Find("Cat standing") != null || GameObject.Find("Cat sitting") != null;

        private IEnumerator OpenHotel()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
        }

        /// <summary>Closes the game and continues it at this time of a day on which nobody comes by themselves.</summary>
        private IEnumerator Continue(int day, int minuteOfDay, Action<SaveData> change)
        {
            yield return null; // Saving happens at the end of the frame.
            director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            change(save);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
            yield return null; // By now the walkable area knows everything.
            director = Object.FindFirstObjectByType<HotelDirector>();
            cat = Object.FindFirstObjectByType<CatSpot>();
        }

        /// <summary>Through the gate and then straight to the cat, which waits as soon as the owner is close.</summary>
        private IEnumerator WalkToCat()
        {
            yield return WalkTo(() => new Vector3(0f, 0f, 3f), 0.2f);
            yield return WalkTo(() => new Vector3(-0.6f, 0f, 6f), 0.2f);
            yield return WalkTo(() => cat.transform.position, 0.9f);
        }

        private IEnumerator WalkTo(Func<Vector3> target, float distance)
        {
            OwnerController owner = director.Owner;
            yield return WaitFor(() =>
            {
                Vector3 offset = target() - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < distance;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 15f, "the owner to reach " + target());
            yield return null; // Gives the interactor a frame to notice where the owner is.
            yield return null;
        }

        private IEnumerator Press()
        {
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == cat, 5f, "the button of the cat");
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
