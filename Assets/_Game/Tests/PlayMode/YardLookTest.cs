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
    /// <summary>The paving and the plants of the yard, which grow with the hotel and leave everybody room to walk.</summary>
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
        public IEnumerator TheYardGrowsWithTheHotelAndEverybodyCanStillWalk()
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
            AssertYard(true, false, false, false, "with Kamar 1");

            yield return OpenWithStars(1);
            AssertYard(false, true, true, false, "with one star");
            AssertEverybodyCanWalk(3);

            yield return OpenWithStars(2);
            AssertYard(false, true, true, true, "with two stars");
            AssertEverybodyCanWalk(8);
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

        /// <summary>Closes the game and continues it with this many stars.</summary>
        private static IEnumerator OpenWithStars(int stars)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.stars = stars;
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
