#if UNITY_EDITOR // TestScene and the paving only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The paving and the plants of the yard, which the player chooses and which leave everybody room to walk.</summary>
    public sealed class YardLookTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void StonesLieFlatInsideTheirAreasAndFaceUp()
        {
            Mesh mesh = Paving.Make(Rect.MinMaxRect(-1f, 0f, 1f, 1.2f), Rect.MinMaxRect(1f, 0.4f, 2f, 0.8f));
            Vector3[] points = mesh.vertices;
            int[] corners = mesh.triangles;
            Assert.Greater(corners.Length, 0);
            float stones = 0f;
            for (int i = 0; i < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                Vector3 up = Vector3.Cross(b - a, c - a);
                Assert.Greater(up.y, 0f, "Seen from above.");
                Assert.AreEqual(0f, new Vector2(up.x, up.z).magnitude, 0.0001f);
                if (a.y > 0.027f) stones += up.y * 0.5f;
            }
            foreach (Vector3 point in points)
            {
                bool isInside = point.z > -0.001f && point.z < 1.201f && point.x > -1.001f && point.x < 1.001f;
                bool isInSecond = point.z > 0.399f && point.z < 0.801f && point.x > 0.999f && point.x < 2.001f;
                Assert.IsTrue(isInside || isInSecond, "Outside at " + point);
                Assert.That(point.y, Is.InRange(0.021f, 0.034f), "Between the soil and the carpet.");
            }
            Assert.That(stones, Is.InRange(2.8f * 0.75f, 2.8f * 0.9f), "Mostly stones, with narrow joints.");
            Object.DestroyImmediate(mesh);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheYardFollowsTheChoiceAndEverybodyCanStillWalk()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            AssertYard(false, false, false, false, "on the bare land");

            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.AddTestMoney(12000000);
            game.TidyLand();
            foreach (Room room in game.Rooms.Take(2))
            {
                if (room.Number == 2) game.OpenBusiness(); // Kamar 2 is for sale from then on.
                while (!room.IsBuilt)
                {
                    Assert.IsTrue(game.StartBuilding(room));
                    game.FinishBuilding(room);
                }
            }
            yield return null;
            AssertYard(false, false, false, false, "with Kamar 1");

            yield return OpenWithOneStar(false);
            AssertYard(false, false, false, false, "with one star, before the player chooses");
            Assert.IsNull(GameObject.Find("Kamar 1 porch lantern"));
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            Assert.IsTrue(game.Decorate(DecorSlot.Yard, 1));
            AssertYard(true, false, false, false, "with the path");
            Assert.IsTrue(game.Decorate(DecorSlot.Yard, 2) && game.Decorate(DecorSlot.Pots, 1));
            AssertYard(false, true, true, false, "with stone everywhere and three pots");
            yield return null;
            AssertEverybodyCanWalk(3);
            Assert.IsTrue(game.Decorate(DecorSlot.Pots, 2));
            AssertYard(false, true, true, true, "with eight pots");
            yield return null;
            AssertEverybodyCanWalk(9); // Eight pots and the banana plant in the corner.
            foreach (string plant in new[] { "Yard flowers 1", "Yard flowers 2", "Yard banana 1" }) Assert.IsNotNull(GameObject.Find(plant), plant);
            Assert.AreEqual(game.HasBreakfastDisplay, GameObject.Find("Yard banana 2") != null, "This one stands beside the breakfast display.");
            Assert.IsTrue(game.Decorate(DecorSlot.Doorway, 1));
            foreach (string item in new[] { "porch lantern", "terrace pot", "door mat" }) Assert.IsNotNull(GameObject.Find("Kamar 1 " + item));
            Assert.IsTrue(game.Decorate(DecorSlot.Yard, 0) && game.Decorate(DecorSlot.Pots, 0) && game.Decorate(DecorSlot.Doorway, 0));
            AssertYard(false, false, false, false, "after everything is taken away");
            Assert.IsNull(GameObject.Find("Kamar 1 door mat"));

            yield return OpenWithOneStar(true);
            AssertYard(false, true, true, false, "in an older save, where it came by itself");
        }

        private static void AssertYard(bool path, bool paving, bool first, bool more, string when)
        {
            // Find only sees what is switched on.
            Assert.AreEqual(path, GameObject.Find("Yard path") != null, "The path " + when);
            Assert.AreEqual(paving, GameObject.Find("Yard paving") != null, "The paving " + when);
            Assert.AreEqual(first, GameObject.Find("Yard plants 1") != null, "The first plants " + when);
            Assert.AreEqual(more, GameObject.Find("Yard plants 2") != null, "The other plants " + when);
        }

        private static void AssertEverybodyCanWalk(int expected)
        {
            Vector3[] pots = Object.FindFirstObjectByType<YardView>().GetComponentsInChildren<BoxCollider>().Select(body => body.transform.position).ToArray();
            Assert.AreEqual(expected, pots.Length);
            foreach (Vector3 pot in pots)
            {
                Assert.IsFalse(NavMesh.SamplePosition(new Vector3(pot.x, 0f, pot.z), out _, 0.2f, NavMesh.AllAreas), "People walk around the pot at " + pot);
            }

            var way = new NavMeshPath();
            Vector3 table = GameObject.Find("Point table").transform.position;
            foreach (string name in new[] { "Point door 1", "Point door 2", "Point toilet", "Point yard 1", "Point yard 2", "Point Sari waiting", "Point Sari room 1", "Point Sari room 2", "Point Sari leaves 1", "Point Sari leaves 2", "Point Sari leaves 3", "Point arrival" })
            {
                Vector3 place = GameObject.Find(name).transform.position;
                NavMesh.CalculatePath(table, place, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, "Nothing blocks the way to " + name);
                foreach (Vector3 pot in pots)
                {
                    Assert.Greater(Vector2.Distance(new Vector2(pot.x, pot.z), new Vector2(place.x, place.z)), 0.7f, name + " is too close to a pot.");
                }
            }
        }

        /// <summary>Closes the game and continues it with a star, if asked like a save from before the player could choose.</summary>
        private static IEnumerator OpenWithOneStar(bool isOlder)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.stars = 1;
            if (isOlder) save.decor.Clear();
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
            yield return null; // By now the walkable area knows the pots.
        }
    }
}
#endif
