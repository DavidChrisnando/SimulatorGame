#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace HotelJuragan.Tests
{
    /// <summary>What arrives in the owner's hands pops on the hand list, and a guest says thank you for the towel.</summary>
    public sealed class HandFeedbackTest
    {
        private HotelGame game;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(90000)]
        public IEnumerator ANewThingPopsAndATowelGetsThanks()
        {
            // One room with a guest who waits for a towel, and one towel already in the hands.
            yield return TestScene.LoadNewGame();
            FindGame();
            game.TidyLand();
            Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            for (float time = 0f; game.Rooms[0].State != RoomState.Ready; time += Time.unscaledDeltaTime)
            {
                Assert.Less(time, 20f, "The room isn't finished.");
                yield return null;
            }
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return null;
            SaveData save = game.ToSave();
            long now = save.minute;
            save.towelsInHands = 1;
            save.rooms[0].state = RoomState.Occupied;
            save.visitors.Clear();
            save.stays.Add(new Stay
            {
                number = save.stays.Max(stay => stay.number) + 1, guestNumber = 90, roomNumber = 1, arrivedAt = now - 60, paidAt = now - 50,
                checkOutAt = now + 1200, roomPrice = 75000, towelAskedAt = now, towelDueAt = now + 60
            });
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindGame();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;

            // Kept, because the card is switched off while the hands are empty.
            var row = (RectTransform)GameObject.Find("Hand list 1").transform;
            Assert.AreEqual(Vector3.one, row.localScale, "A saved towel didn't just arrive.");
            Vector2 home = row.anchoredPosition;

            Assert.IsTrue(game.BringTowel(game.Rooms[0]));
            yield return null;
            yield return null;
            StringAssert.Contains("akasih", GameObject.Find("Guest speech").GetComponent<Text>().text);

            // Paused, the pop still ends.
            Time.timeScale = 0f;
            Assert.IsTrue(game.UseStorage(), "A towel for later.");
            Assert.Greater(row.localScale.x, 1f);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return null;
            Assert.AreEqual(Vector3.one, row.localScale);
            Assert.AreEqual(home.y, row.anchoredPosition.y, 0.01f);
        }

        private void FindGame() => game = Object.FindFirstObjectByType<HotelDirector>().Game;
    }
}
#endif
