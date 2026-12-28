#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The street past its gateways: neighbours who order something, a slower clock and the way back in one tap.</summary>
    public sealed class VillageTest
    {
        private HotelDirector director;
        private OwnerController owner;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator BothFarNeighboursGetTheirOrderAndTheClockRunsSlowerMeanwhile()
        {
            yield return OpenHotel();
            director.Game.AddTestStays(4); // Bu Sri only asks who knows the work a little.
            yield return null;
            float usual = director.MinutesPerSecond;
            foreach (int day in new[] { 2, 3 })
            {
                SaveData save = director.Game.ToSave();
                save.plannedDay = day;
                save.visitors.Clear();
                save.minute = GameClock.StartOfDay(day) + (day == 2 ? 16 : 17) * 60 + 5;
                SaveFile.Write(save);
                yield return Continue();
                HotelGame game = director.Game;
                // Day 2 starts at the pink house and day 3 at Pak RT's, so the workshop is the second one then.
                if (day == 3)
                {
                    Assert.IsTrue(game.TakeOrder());
                    Assert.IsTrue(game.DeliverOrder(1));
                }
                int place = game.NextOrderPlace;
                Assert.AreEqual(day == 2 ? 3 : 2, place);
                Assert.AreEqual(usual, director.MinutesPerSecond, 0.001f);
                Assert.IsTrue(game.TakeOrder());
                Assert.AreEqual(usual * 0.5f, director.MinutesPerSecond, 0.001f, "Already on the way there.");

                Transform customer = GameObject.Find("Order place " + place).transform;
                Assert.Greater(Mathf.Abs(customer.position.x), 25f, "Past the gateway.");
                Assert.IsNotNull(GameObject.Find("Order customer " + place), "They wait outside.");
                Assert.IsNull(GameObject.Find("Home button"), "The owner is at the hotel.");
                owner.MoveTo(new Vector3(Mathf.Sign(customer.position.x) * 18f, 0f, 0f), Quaternion.identity);
                yield return WalkTo(customer.position + Vector3.back * 0.9f); // Through the gateway.
                var interactor = owner.GetComponent<OwnerInteractor>();
                interactor.PressButton();
                yield return null;
                yield return null;
                interactor.ReleaseButton();
                Assert.AreEqual(0, game.CarriesOrderTo);
                Assert.AreEqual(usual * 0.5f, director.MinutesPerSecond, 0.001f, "Also on the way back.");
                yield return GoHome();
                Assert.AreEqual(usual, director.MinutesPerSecond, 0.001f);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheWayHomeTellsThatAGuestWaits()
        {
            yield return OpenHotel();
            owner.MoveTo(new Vector3(26f, 0f, 0f), Quaternion.identity);
            yield return null;
            yield return null;
            Text words = GameObject.Find("Home button").GetComponentInChildren<Text>();
            Assert.AreEqual(director.Texts.Get("button.home"), words.text);
            Time.timeScale = 4f;
            yield return WaitFor(() => director.Game.GuestAtTable != null, 90f, "the first guest");
            yield return WaitFor(() => words.text == director.Texts.Get("button.home_guest"), 5f, "the words on the button");
            Assert.LessOrEqual(words.preferredHeight, words.rectTransform.rect.height, "Both lines fit.");
            Time.timeScale = 1f;
            yield return GoHome();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheLaneLeadsToTheChildrenAndTheOwnerCanKickTheBall()
        {
            yield return OpenHotel();
            Assert.IsNotNull(GameObject.Find("Edge south lane"), "Closed without a star.");
            SaveData save = director.Game.ToSave();
            save.stars = 1;
            save.plannedDay = 2;
            save.visitors.Clear();
            save.minute = GameClock.StartOfDay(2) + 10 * 60;
            SaveFile.Write(save);
            yield return Continue();
            Assert.IsNull(GameObject.Find("Edge south lane"), "The first star opens it.");
            owner.MoveTo(new Vector3(0f, 0f, -1.5f), Quaternion.identity);
            yield return null;
            yield return WalkTo(new Vector3(0f, 0f, -8f));
            Assert.IsNotNull(GameObject.Find("Home button"), "There is a quick way back.");
            yield return WalkTo(new Vector3(0f, 0f, -21f));

            var life = Object.FindFirstObjectByType<SquareLife>();
            Vector3 before = life.Ball;
            yield return WaitFor(() => Vector3.Distance(life.Ball, before) > 1.5f, 15f, "a child to kick the ball");
            foreach (Vector3 step in new[] { Vector3.left, Vector3.right, Vector3.forward })
            {
                owner.MoveTo(new Vector3(life.Ball.x, 0.1f, life.Ball.z) + step * 0.3f, Quaternion.identity);
                before = life.Ball;
                yield return WaitFor(() => Vector3.Distance(life.Ball, before) > 1f, 4f, "the ball to roll away from the owner");
                yield return new WaitForSeconds(0.7f);
            }
            Assert.IsNotNull(GameObject.Find("Square children"), "Nobody goes away while the owner is there.");
            yield return GoHome();
        }

        private IEnumerator GoHome()
        {
            yield return null;
            GameObject.Find("Home button").GetComponent<Button>().onClick.Invoke();
            Assert.Less(Vector3.Distance(owner.transform.position, new Vector3(0f, 0f, 2.3f)), 0.3f, "In front of the hotel's gate.");
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Home button"));
            Assert.Less(Mathf.Abs(Camera.main.transform.position.x), 3f, "The camera came along at once.");
        }

        private IEnumerator OpenHotel()
        {
            yield return TestScene.LoadNewGame();
            FindParts();
            HotelGame game = director.Game;
            game.TidyLand();
            while (!game.Rooms[0].IsBuilt)
            {
                Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
                game.FinishBuilding(game.Rooms[0]);
            }
            game.OpenBusiness();
            yield return null;
        }

        /// <summary>Opens what was written to the saved game.</summary>
        private IEnumerator Continue()
        {
            yield return TestScene.LoadAgain();
            FindParts();
            Object.FindFirstObjectByType<UI.TitleScreen>().PressUpper();
            yield return null;
        }

        private void FindParts()
        {
            director = Object.FindFirstObjectByType<HotelDirector>();
            owner = director.Owner;
        }

        private IEnumerator WalkTo(Vector3 target)
        {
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
