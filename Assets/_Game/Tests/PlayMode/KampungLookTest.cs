#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.EditorTools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Side = HotelJuragan.EditorTools.KampungShapes.Side;

namespace HotelJuragan.Tests
{
    /// <summary>The village around the hotel: light enough for a phone, in nobody's way and never between the owner and the camera.</summary>
    public sealed class KampungLookTest
    {
        private const float Flat = 0.1f;
        private const float ClosestToPeople = 1.5f;
        private static readonly Side[] Sides = { Side.North, Side.West, Side.East, Side.South };

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void EverythingStandsOutsideTheHotelAndStaysLowNearPeople()
        {
            int triangles = KampungShapes.Windows().Triangles;
            foreach (Side side in Sides)
            {
                triangles += KampungShapes.Near(side).Triangles + KampungShapes.Far(side).Triangles;
                // Poles and cables are thin, so they may be higher.
                foreach (Vector3 point in KampungShapes.Near(side, false).Points.Concat(KampungShapes.Far(side).Points).Where(point => point.y > Flat))
                {
                    float away = KampungShapes.FromPeople(point);
                    Assert.GreaterOrEqual(away, ClosestToPeople, side + " is too close to people at " + point);
                    Assert.LessOrEqual(point.y, KampungShapes.MayBeHigh(away), side + " can hide the owner at " + point);
                }
                // Cables hang above everybody, and the poles stand behind the invisible wall beside the street.
                foreach (Vector3 point in KampungShapes.Near(side).Points.Where(point => KampungShapes.FromPeople(point) < ClosestToPeople && point.z < 4.1f)) Assert.Greater(point.y, 3.5f, "Cable at " + point);
            }
            Assert.LessOrEqual(triangles, 14200);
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
            Assert.IsEmpty(kampung.GetComponentsInChildren<Collider>(true), "Nobody gets there, and the walkable area must not change.");
            MeshRenderer[] drawn = kampung.GetComponentsInChildren<MeshRenderer>();
            Assert.LessOrEqual(drawn.Length, 9);
            Assert.LessOrEqual(drawn.Count(item => item.shadowCastingMode != ShadowCastingMode.Off), 4);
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
