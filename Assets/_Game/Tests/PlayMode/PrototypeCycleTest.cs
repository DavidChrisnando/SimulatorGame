#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>
    /// Plays one whole visit in the real scene, so it fails if the guest can't walk somewhere.
    /// It doesn't cover the controls or the screen. A person has to try those.
    /// </summary>
    public sealed class PrototypeCycleTest
    {
        private const string ScenePath = "Assets/_Game/Scenes/HotelPrototype.unity";

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            yield return null;
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestCanCompleteAWholeVisit()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            Time.timeScale = 4f;
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            HotelGame game = director.Game;

            yield return WaitFor(() => game.Guest == GuestState.WaitingAtReception, "the guest to reach reception");
            Assert.IsTrue(game.AcceptBooking());
            yield return WaitFor(() => game.Guest == GuestState.Staying, "the guest to reach the room");
            yield return WaitFor(() => game.GuestReadyToCheckOut, "the guest to come back to check out");

            director.ServeGuest();
            Assert.AreEqual(RoomState.Dirty, game.Room);
            Assert.IsTrue(game.CleanRoom());
            Assert.IsTrue(game.BuyUpgrade());
            yield return WaitFor(() => game.Guest == GuestState.WaitingAtReception, "a second guest");
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float giveUpAt = Time.time + 80f;
            while (!condition())
            {
                Assert.Less(Time.time, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif
