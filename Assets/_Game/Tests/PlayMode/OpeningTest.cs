#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>Plays the game in the real scene: walks to each place and uses the action button and answers.</summary>
    public sealed class OpeningTest
    {
        private const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";

        private OwnerController owner;
        private OwnerInteractor interactor;
        private ChoicePanel panel;
        private HotelGame game;

        private IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            owner = UnityEngine.Object.FindFirstObjectByType<OwnerController>();
            interactor = owner.GetComponent<OwnerInteractor>();
            panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
            yield return null;
        }

        [UnityTest]
        public IEnumerator BuyThePlotBuildTheRoomAndOpen()
        {
            yield return Load();

            yield return WalkTo(new Vector3(1.5f, 0f, 2f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen, "Pak RT should start talking.");
            Assert.IsFalse(owner.ControlsEnabled);
            panel.Choose(1); // Ask about paying in instalments.
            panel.Choose(0); // See the offer.
            panel.Choose(0); // Buy.
            Assert.IsTrue(game.OwnsPlot);
            Assert.IsFalse(panel.IsOpen);
            Assert.IsTrue(owner.ControlsEnabled);

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.AreEqual(RoomState.Building, game.Rooms[0].State);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            Assert.IsNotNull(GameObject.Find("Kamar 1 finished"));
            Assert.IsNull(GameObject.Find("Plot rubbish"));

            owner.TouchMove = Vector2.up;
            yield return new WaitForSeconds(1f);
            Assert.Less(owner.transform.position.z, 11f, "The door should stop the owner.");

            yield return WalkTo(new Vector3(0f, 0f, 5f));
            yield return Press();
            Assert.IsTrue(game.IsOpen);
            Assert.AreEqual(50000, game.Wallet.Balance);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestPaysStaysAndLeavesAndTheRoomIsCleaned()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game.BuyPlot();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.5f, 0f, 7.8f));
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the guest to reach the table");
            yield return Press();
            panel.Choose(0); // Any answer.
            panel.Choose(0); // Kamar 1.
            Assert.AreEqual(RoomState.Reserved, game.Rooms[0].State);
            panel.Choose(0); // Tagih.
            Assert.AreEqual(125000, game.Wallet.Balance);

            Time.timeScale = 4f;
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Dirty, 40f, "the guest to leave the room");
            yield return WaitFor(() => game.Guests.Count == 0, 50f, "the guest to leave the street");
            Time.timeScale = 1f;

            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            interactor.PressButton();
            yield return new WaitForSeconds(1f);
            interactor.ReleaseButton();
            yield return null;
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State, "Letting go early should not clean the room.");
            interactor.PressButton();
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 5f, "the room to be cleaned");
            interactor.ReleaseButton();

            Assert.AreEqual(125000, game.Wallet.Balance);
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "a second guest");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            yield return null;
        }

        private IEnumerator Press()
        {
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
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
