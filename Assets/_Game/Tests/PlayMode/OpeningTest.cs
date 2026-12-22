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
    /// <summary>Plays the opening in the real scene: walks to each place and uses the action button and answers.</summary>
    public sealed class OpeningTest
    {
        private const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";

        private OwnerController owner;
        private OwnerInteractor interactor;
        private ChoicePanel panel;
        private HotelGame game;

        [UnityTest]
        public IEnumerator BuyThePlotBuildTheRoomAndOpen()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            owner = UnityEngine.Object.FindFirstObjectByType<OwnerController>();
            interactor = owner.GetComponent<OwnerInteractor>();
            panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
            yield return null;

            yield return WalkTo(new Vector3(1.5f, 0f, 2f));
            interactor.TryAct();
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
            interactor.TryAct();
            Assert.AreEqual(RoomState.Building, game.Rooms[0].State);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            Assert.IsNotNull(GameObject.Find("Kamar 1 finished"));
            Assert.IsNull(GameObject.Find("Plot rubbish"));

            owner.TouchMove = Vector2.up;
            yield return new WaitForSeconds(1f);
            Assert.Less(owner.transform.position.z, 11f, "The door should stop the owner.");

            yield return WalkTo(new Vector3(0f, 0f, 5f));
            interactor.TryAct();
            Assert.IsTrue(game.IsOpen);
            Assert.AreEqual(50000, game.Wallet.Balance);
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
