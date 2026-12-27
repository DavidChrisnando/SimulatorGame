#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System;
using System.Collections;
using System.Linq;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Building = HotelJuragan.EditorTools.KampungShapes.Building;
using Side = HotelJuragan.EditorTools.KampungShapes.Side;

namespace HotelJuragan.Tests
{
    /// <summary>The village around the hotel: light enough for a phone, in nobody's way and never between the owner and the camera.</summary>
    public sealed class KampungLookTest
    {
        private const float Flat = 0.1f;
        private const float ClosestToPeople = 1.5f;
        private const float ClosestToPath = 0.3f;
        private const float Grass = 0.5f;
        private static readonly Side[] Sides = { Side.North, Side.West, Side.East, Side.South };

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void EverythingStandsOutsideTheHotelAndStaysLowNearPeople()
        {
            int triangles = KampungShapes.Windows().Triangles;
            foreach (Building building in (Building[])Enum.GetValues(typeof(Building)))
            {
                SolidShape model = KampungShapes.Model(building);
                triangles += model.Triangles + KampungShapes.WindowsOf(building).Triangles;
                Bounds box = KampungShapes.BoxOf(building);
                box.Expand(0.3f); // A roof tile may stick out a little.
                foreach (Vector3 point in model.Points.Where(point => point.y > Flat))
                {
                    Assert.IsTrue(box.Contains(point), $"The camera doesn't notice {building} at {point}");
                    Assert.GreaterOrEqual(KampungShapes.FromPeople(point), ClosestToPath, building + " is too close to people at " + point);
                }
            }
            foreach (Side side in Sides)
            {
                triangles += KampungShapes.Near(side).Triangles + KampungShapes.Far(side).Triangles;
                // Poles and cables are thin, so they may be higher.
                foreach (Vector3 point in KampungShapes.Near(side, false).Points.Concat(KampungShapes.Far(side).Points).Where(point => point.y > Flat))
                {
                    float away = KampungShapes.FromPeople(point), path = KampungShapes.FromPath(point);
                    if (path < ClosestToPath && point.y < Grass) continue; // The owner walks through it.
                    Assert.GreaterOrEqual(away, path <= away ? ClosestToPath : ClosestToPeople, side + " is too close to people at " + point);
                    Assert.LessOrEqual(point.y, KampungShapes.MayBeHigh(away), side + " can hide the owner at " + point);
                }
                // Cables hang above everybody, and the poles stand behind the invisible wall beside the street.
                foreach (Vector3 point in KampungShapes.Near(side).Points.Where(point => KampungShapes.FromPeople(point) < ClosestToPeople && point.z < 4.1f)) Assert.Greater(point.y, 3.5f, "Cable at " + point);
            }
            Assert.LessOrEqual(triangles, 14500);

            SolidShape plants = KampungShapes.MarketNear(), far = KampungShapes.MarketFar();
            Assert.LessOrEqual(plants.Triangles + far.Triangles, 2500, "The surroundings of the market.");
            foreach (Vector3 point in plants.Points.Concat(far.Points).Where(point => point.y > Flat))
            {
                float away = KampungShapes.FromPeople(point);
                Assert.GreaterOrEqual(away, ClosestToPeople, "The market has something close to people at " + point);
                Assert.LessOrEqual(point.y, KampungShapes.MayBeHigh(away), "The market can hide the owner at " + point);
            }
            Assert.GreaterOrEqual(KampungShapes.WirePerches.Length, 8);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheSidesAreDrawnApartAndStopNobody()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            GameObject kampung = GameObject.Find("Kampung");
            Assert.IsNotNull(kampung, "The kampung is missing. Run Build Neighbourhood.");
            MeshRenderer[] drawn = kampung.GetComponentsInChildren<MeshRenderer>().Where(item => item.transform.parent == kampung.transform).ToArray();
            // Two for each side, the windows, and the old poles that stand there until the first star.
            Assert.LessOrEqual(drawn.Count(item => item.shadowCastingMode != ShadowCastingMode.ShadowsOnly), 10);
            Assert.LessOrEqual(drawn.Count(item => item.shadowCastingMode != ShadowCastingMode.Off), 4);
            foreach (Building building in (Building[])Enum.GetValues(typeof(Building)))
            {
                GameObject house = GameObject.Find("Kampung house " + building);
                Assert.IsNotNull(house.GetComponent<HideWhenBlocking>(), building + " can hide.");
                Assert.AreEqual(1, house.GetComponentsInChildren<Collider>().Length, building + " has one box for the camera.");
            }
            foreach (Side side in Sides)
            {
                string name = "Kampung " + side.ToString().ToLowerInvariant();
                Assert.IsTrue(drawn.Any(item => item.name == name + " model"), name + " is drawn on its own.");
                Assert.IsTrue(drawn.Any(item => item.name == name + " far model"), name + " far is drawn on its own.");
            }
        }
    }
}
#endif
