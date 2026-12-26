#if UNITY_EDITOR // TestScene and the street's shapes only exist in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.EditorTools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The small things of the street, which leave everybody room to walk and don't flicker.</summary>
    public sealed class StreetLookTest
    {
        private const float Shoe = 0.11f; // Nothing higher stands where people walk.
        private const float OverHeads = 2.2f; // The lamp and the wires hang above everybody.
        private const float Apart = 0.005f; // Flat layers closer than this flicker.

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void FlatThingsKeepTheirDistanceInHeight([Values(false, true)] bool isEarly)
        {
            StreetShapes.Shape shape = isEarly ? StreetShapes.EarlyGround() : StreetShapes.Ground();
            for (int i = 0; i < shape.Points.Count; i += 3)
            {
                Vector3 a = shape.Points[i], b = shape.Points[i + 1], c = shape.Points[i + 2];
                Vector3 middle = (a + b + c) / 3f;
                Assert.AreEqual(a.y, b.y, 0.0001f, "Flat at " + middle);
                Assert.AreEqual(a.y, c.y, 0.0001f, "Flat at " + middle);
                Assert.Greater(Vector3.Cross(b - a, c - a).y, 0f, "Seen from above at " + middle);
                // Over the ground at 0, the asphalt at 2 cm or the verge at 3 cm, and under the light at the gate at 6 cm.
                float below = middle.z > 2.5f && middle.z < 4f ? 0.03f : Mathf.Abs(middle.z) <= 2.5f ? 0.02f : 0f;
                Assert.That(a.y, Is.InRange(below + Apart - 0.0001f, 0.06f - Apart), "Height at " + middle);
            }

            // Two triangles of different colours that lie over each other are never at almost the same height.
            int count = shape.Triangles;
            var corners = Enumerable.Range(0, count).Select(i => Enumerable.Range(0, 3)
                .Select(n => new Vector2(shape.Points[i * 3 + n].x, shape.Points[i * 3 + n].z)).ToArray()).ToArray();
            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (shape.Tones[i * 3] == shape.Tones[j * 3] || Mathf.Abs(shape.Points[i * 3].y - shape.Points[j * 3].y) >= Apart - 0.0001f) continue;
                    Assert.IsFalse(Overlap(corners[i], corners[j]), "Two layers at the same height at " + corners[i][0] + " and " + corners[j][0]);
                }
            }
        }

        [Test]
        public void TheEarlyStreetCoversTheAsphaltAndIsLight()
        {
            // The asphalt isn't drawn while this is there, so a hole would show the grass under the hotel's street.
            StreetShapes.Shape early = StreetShapes.EarlyGround();
            Assert.LessOrEqual(early.Triangles, StreetShapes.Ground().Triangles + 300);
            for (float x = -29.9f; x < 30f; x += 0.7f)
            {
                for (float z = -2.45f; z < 2.5f; z += 0.35f)
                {
                    var spot = new Vector2(x, z);
                    bool isCovered = Enumerable.Range(0, early.Triangles).Any(i => Contains(early.Points[i * 3], early.Points[i * 3 + 1], early.Points[i * 3 + 2], spot));
                    Assert.IsTrue(isCovered, "A hole at " + spot);
                }
            }
        }

        private static bool Contains(Vector3 a, Vector3 b, Vector3 c, Vector2 spot)
        {
            float Side(Vector3 p, Vector3 q) => (q.x - p.x) * (spot.y - p.z) - (q.z - p.z) * (spot.x - p.x);
            float first = Side(a, b), second = Side(b, c), third = Side(c, a);
            return first <= 0f && second <= 0f && third <= 0f || first >= 0f && second >= 0f && third >= 0f;
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator EverythingInTheStreetIsOffTheWalkingRoutes()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            foreach (string name in new[] { "Street ground model", "Street things model" })
            {
                GameObject item = GameObject.Find(name);
                Assert.IsNotNull(item, name + " is missing. Run Build Neighbourhood.");
                Assert.AreEqual(Vector3.zero, item.transform.position, name);
                Assert.IsNull(item.GetComponent<Collider>(), name + " must not stop anyone.");
            }
            Assert.IsNull(GameObject.Find("Bush 1"));

            // The owner and the guests can be anywhere between the invisible walls of the street.
            float south = GameObject.Find("Edge south").GetComponent<Collider>().bounds.max.z;
            StreetShapes.Shape things = StreetShapes.Things();
            foreach (Vector3 point in things.Points)
            {
                if (point.z < south - 0.02f) Assert.Less(point.y, 1.75f, "Nothing tall south of the street: " + point);
                else if (point.y > Shoe && point.y < OverHeads) Assert.IsTrue(point.z > 4.1f && Mathf.Abs(point.x) > 16f, "Where people walk or the hotel stands: " + point);
            }
            Assert.LessOrEqual(things.Triangles + StreetShapes.Ground().Triangles, 8000);
        }

        /// <summary>True if two triangles seen from above share more than an edge.</summary>
        private static bool Overlap(Vector2[] first, Vector2[] second)
        {
            foreach (Vector2[] triangle in new[] { first, second })
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 edge = triangle[(i + 1) % 3] - triangle[i];
                    Vector2 across = new Vector2(-edge.y, edge.x).normalized;
                    if (across == Vector2.zero) continue;
                    float firstMin = first.Min(p => Vector2.Dot(p, across)), firstMax = first.Max(p => Vector2.Dot(p, across));
                    float secondMin = second.Min(p => Vector2.Dot(p, across)), secondMax = second.Max(p => Vector2.Dot(p, across));
                    if (firstMax <= secondMin + 0.002f || secondMax <= firstMin + 0.002f) return false;
                }
            }
            return true;
        }
    }
}
#endif
