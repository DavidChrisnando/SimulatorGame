#if UNITY_EDITOR // TestScene and the generator only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The camera skips what is inside closed rooms, and nobody ever sees an empty room because of it.</summary>
    public sealed class ClosedRoomsTest
    {
        private ClosedRooms closed;
        private HideWhenBlocking[] shells;
        private int framesChecked;
        private string mistake;

        [TearDown]
        public void TearDown()
        {
            Canvas.willRenderCanvases -= CheckFrame;
            TestScene.CleanUp();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheInsideIsOnlyDrawnWhileSomeoneCanLookIn()
        {
            yield return StartWithOneRoom();
            OwnerController owner = Object.FindFirstObjectByType<HotelDirector>().Owner;
            var camera = Object.FindFirstObjectByType<FollowCamera>();
            var row = GameObject.Find("Terrace").GetComponent<RoomRow>();
            Canvas.willRenderCanvases += CheckFrame; // After every LateUpdate, just before the picture is made.

            yield return Stand(owner, 0f, -3f);
            Assert.IsFalse(closed.ShowsInside, "From the street every room is closed.");

            yield return Stand(owner, -4f, 9.8f);
            Assert.IsTrue(row.IsOpen);
            Assert.IsTrue(closed.ShowsInside, "On the terrace the fronts are open.");

            // Around the room in small steps, with the camera on every side.
            for (int turn = 0; turn < 4; turn++)
            {
                for (float z = -3f; z < 10f; z += 1f) yield return Stand(owner, -4f, z, 2);
                camera.Rotate(90f);
            }
            yield return Stand(owner, 0f, -3f);
            Assert.IsFalse(closed.ShowsInside, "Back in the street.");
            Assert.Greater(framesChecked, 50);
            Assert.IsNull(mistake);

            GameObject.Find("Kamar 1 walls").GetComponent<HideWhenBlocking>().SetOpenedUp(true);
            yield return null;
            yield return null;
            Assert.IsTrue(closed.ShowsInside, "One wall is enough to look in.");
            GameObject.Find("Kamar 1 walls").GetComponent<HideWhenBlocking>().SetOpenedUp(false);
            yield return null;
            yield return null;
            Assert.IsFalse(closed.ShowsInside);
            closed.enabled = false;
            Assert.IsTrue(closed.ShowsInside, "Switched off, the camera draws everything.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator OnlyWhatNobodySeesFromOutsideIsOnTheLayer()
        {
            yield return StartWithOneRoom();
            Assert.AreEqual("Room inside", LayerMask.LayerToName(ClosedRooms.Layer));
            Transform[] all = Object.FindFirstObjectByType<GeneratedRoot>().GetComponentsInChildren<Transform>(true);
            int LayerOf(string name)
            {
                Transform part = all.FirstOrDefault(item => item.name == name);
                Assert.IsNotNull(part, name + " is missing. Run Build Neighbourhood.");
                return part.gameObject.layer;
            }

            foreach (string room in new[] { "Kamar 1 ", "Kamar 8 " })
            {
                foreach (string part in new[] { "guest sitting model", "guest model", "sleeper model", "newspaper", "bed model", "old mattress model", "premium bed model", "armchair model", "chair model", "bathroom tiles", "AC body", "place 1 desk top" })
                {
                    Assert.AreEqual(ClosedRooms.Layer, LayerOf(room + part), room + part);
                }
                foreach (string part in new[] { "wall west", "wall back", "back window model", "front west", "door model", "roof model", "sandals model", "window curtain 1", "AC machine body", "water tank body", "floor", "marker" })
                {
                    Assert.AreEqual(0, LayerOf(room + part), room + part);
                }
            }

            foreach (Transform item in all.Where(item => item.gameObject.layer == ClosedRooms.Layer))
            {
                Assert.IsNotNull(item.GetComponentInParent<RoomView>(true), item.name + " isn't in a room.");
                Assert.IsNull(item.GetComponentInParent<HideWhenBlocking>(true), item.name + " belongs to the walls or the front.");
                Assert.IsFalse(item.TryGetComponent(out Canvas _), item.name + " is a sign.");
            }
        }

        [Test]
        public void BuildingAgainGivesTheLayerOnceAndKeepsWhatWasChangedByHand()
        {
            var root = new GameObject("Closed rooms test").AddComponent<GeneratedRoot>();
            try
            {
                SceneBuilder Build()
                {
                    var builder = new SceneBuilder(root);
                    Transform room = builder.Group("Room", null, new Vector3(5f, 3f, 0f));
                    Transform inside = builder.Group("Inside", room);
                    builder.Indoors(inside, room, new Vector3(3.8f, 2.5f, 3.8f));
                    Transform walls = builder.Group("Walls", inside);
                    SceneBuilder.Need<HideWhenBlocking>(walls.gameObject);
                    Vector3 size = Vector3.one * 0.5f;
                    builder.Box("Picture", walls, Vector3.zero, size, null);
                    foreach (string id in new[] { "Bed", "Chair", "Table", "Lamp" }) builder.Box(id, inside, Vector3.zero, size, null);
                    builder.Box("Pot", inside, new Vector3(0f, 0f, -2.3f), size, null);
                    return builder;
                }
                Transform Part(string id) => root.GetComponentsInChildren<Transform>(true).Single(item => item.name == id);

                Build();
                foreach (string id in new[] { "Bed", "Chair", "Table", "Lamp" }) Part(id).gameObject.layer = 0; // Like a scene from before.
                var byHand = new Vector3(1f, 0.25f, 1f);
                Part("Chair").localPosition = byHand;
                Part("Table").localPosition = new Vector3(0f, 0.25f, -3f); // Carried outside.
                Part("Lamp").gameObject.layer = 4;

                string said = Said(() => Build().Report());
                StringAssert.Contains("Created 0, updated 1,", said);
                StringAssert.Contains("layer of 2 things", said);
                Assert.AreEqual(ClosedRooms.Layer, Part("Bed").gameObject.layer);
                Assert.AreEqual(ClosedRooms.Layer, Part("Chair").gameObject.layer, "Moved by hand, but still inside.");
                Assert.AreEqual(byHand, Part("Chair").localPosition);
                Assert.AreEqual(0, Part("Table").gameObject.layer, "Anyone can see it there.");
                Assert.AreEqual(4, Part("Lamp").gameObject.layer, "Chosen by hand.");
                Assert.AreEqual(0, Part("Picture").gameObject.layer, "Hides with the walls.");
                Assert.AreEqual(0, Part("Pot").gameObject.layer, "In front of the door.");

                StringAssert.Contains("Created 0, updated 0,", Said(() => Build().Report()));
            }
            finally
            {
                Object.DestroyImmediate(root.gameObject);
            }
        }

        /// <summary>What it writes to the Console. Unlike LogAssert, a failure then shows the real words.</summary>
        private static string Said(System.Action act)
        {
            string all = "";
            void Listen(string words, string stack, LogType type) => all += words + "\n";
            Application.logMessageReceived += Listen;
            try
            {
                act();
            }
            finally
            {
                Application.logMessageReceived -= Listen;
            }
            return all;
        }

        private void CheckFrame()
        {
            if (closed == null) return;
            framesChecked++;
            HideWhenBlocking open = shells.FirstOrDefault(shell => shell.IsHidden);
            if (open != null == closed.ShowsInside || mistake != null) return;
            mistake = open != null ? open.name + " is hidden, but the room looks empty." : "Every room is closed, but the inside is drawn.";
        }

        private static IEnumerator Stand(OwnerController owner, float x, float z, int frames = 30)
        {
            owner.MoveTo(new Vector3(x, 0.05f, z), Quaternion.identity);
            for (int i = 0; i < frames; i++) yield return null;
        }

        private IEnumerator StartWithOneRoom()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
            game.FinishBuilding(game.Rooms[0]);
            yield return null;
            framesChecked = 0;
            mistake = null;
            closed = Object.FindFirstObjectByType<ClosedRooms>();
            Assert.IsNotNull(closed, "Run Build Neighbourhood, which puts it on the camera.");
            shells = Object.FindObjectsByType<RoomView>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .SelectMany(room => room.GetComponentsInChildren<HideWhenBlocking>(true)).ToArray();
        }
    }
}
#endif
