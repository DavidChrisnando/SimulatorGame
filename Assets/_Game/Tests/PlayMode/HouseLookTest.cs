#if UNITY_EDITOR // TestScene and the shapes only exist in the Editor.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.Tests
{
    /// <summary>The houses, vehicles, food cart and roof at the reception: all there, light enough for a phone, and in nobody's way.</summary>
    public sealed class HouseLookTest
    {
        private const float Heads = 1.9f;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheModelsAreThereAndStopPeopleWhereTheBoxesDid()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            Transform[] all = Object.FindFirstObjectByType<GeneratedRoot>().GetComponentsInChildren<Transform>(true);
            Transform Part(string name)
            {
                Transform part = all.FirstOrDefault(item => item.name == name);
                Assert.IsNotNull(part, name + " is missing. Run Build Neighbourhood.");
                return part;
            }

            var models = new[]
            {
                "House model", "Warung model", "Restaurant cart model", "Restaurant roof model", "Reception roof model",
                "Delivery truck model", "Delivery car model", "Delivery motorbike model"
            }.Concat(Enumerable.Range(1, 3).SelectMany(style => new[] { $"Parking {style} car model", $"Parking {style} motorbike 1 model", $"Parking {style} motorbike 2 model" }));
            foreach (string name in models)
            {
                Transform model = Part(name);
                Assert.AreEqual(0, model.GetComponents<Collider>().Length, name + " must not stop anyone.");
                // The game joins parts when it starts, and then they have no mesh of their own any more.
                if (model.TryGetComponent(out MeshFilter filter)) Assert.IsNotNull(filter.sharedMesh, name + " has no shape.");
                else Assert.IsTrue(model.GetComponentsInParent<Transform>(true).Any(item => item.Find("Joined House colours") != null), name + " isn't drawn.");
            }
            foreach (string name in new[] { "House door", "Parking 1 car load", "Delivery truck cab", "Delivery motorbike body", "Restaurant pot" })
            {
                Assert.IsFalse(all.Any(item => item.name == name), name + " is replaced.");
            }

            void AssertStops(string name, Vector3 middle, Vector3 size)
            {
                Transform part = Part(name);
                Assert.IsTrue(part.TryGetComponent(out BoxCollider _), name + " stops people.");
                Assert.IsFalse(part.TryGetComponent(out Renderer renderer) && renderer.enabled, name + " can't be seen.");
                Assert.Less(Vector3.Distance(part.position, middle), 0.01f, name);
                Assert.Less(Vector3.Distance(part.lossyScale, size), 0.01f, name);
            }
            AssertStops("House walls", new Vector3(13f, 1.4f, 7f), new Vector3(6f, 2.8f, 6f));
            AssertStops("Warung walls", new Vector3(-13f, 1.3f, 6.4f), new Vector3(6f, 2.6f, 3.2f));
            AssertStops("Warung counter", new Vector3(-13f, 0.5f, 4.5f), new Vector3(3.4f, 1f, 0.6f));
            AssertStops("Restaurant counter", new Vector3(4.9f, 0.475f, 13.65f), new Vector3(2.8f, 0.95f, 0.5f));

            // The roof covers the receptionist, and its posts stand in the box of the table.
            Vector3 receptionist = Part("Receptionist").position;
            var dry = Part("Reception stays dry").GetComponent<RainCover>();
            Assert.IsNotNull(dry);
            Bounds roof = Part("Reception roof cover").GetComponent<BoxCollider>().bounds;
            if (roof.size == Vector3.zero) roof = new Bounds(Part("Reception roof cover").position, new Vector3(2.5f, 0.2f, 0.9f)); // Before the first room.
            Assert.That(receptionist.x, Is.InRange(roof.min.x + 0.2f, roof.max.x - 0.2f));
            Assert.That(receptionist.z, Is.InRange(roof.min.z + 0.2f, roof.max.z - 0.2f));
            foreach (Vector3 point in HouseShapes.ReceptionRoof().Points.Where(point => point.y < Heads))
            {
                Assert.IsTrue(Mathf.Abs(point.x) < 0.92f && Mathf.Abs(point.z) < 0.4f, "A post beside the table: " + point);
            }

            // Below people's heads the houses stay behind the invisible wall at z 4.
            foreach (Vector3 point in HouseShapes.House().Points.Where(point => point.y < Heads)) Assert.Greater(point.z + 7f, 3.93f, "House at " + point);
            foreach (Vector3 point in HouseShapes.Warung().Points.Where(point => point.y < Heads)) Assert.Greater(point.z + 6f, 3.93f, "Warung at " + point);

            // What can be in the picture together, with the biggest delivery.
            var car = VehicleShapes.Car(Tone.Red, Tone.RedDark, Tone.Red);
            int motorbike = VehicleShapes.Motorbike(Tone.Red, Tone.RedDark, false).Triangles;
            int triangles = HouseShapes.House().Triangles + HouseShapes.Warung().Triangles + HouseShapes.Cart().Triangles + HouseShapes.CartRoof().Triangles +
                            HouseShapes.ReceptionRoof().Triangles + car.Triangles + 2 * motorbike + VehicleShapes.Truck().Triangles;
            Assert.LessOrEqual(triangles, 8000);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheGatesLeaveTheStreetFree()
        {
            yield return TestScene.LoadNewGame();
            foreach (string id in new[] { "Gapura west", "Gapura east" })
            {
                Assert.IsNotNull(GameObject.Find(id + " model"), id + " has no model. Run Build Neighbourhood.");
                Assert.IsEmpty(GameObject.Find(id + " model").GetComponents<Collider>());
                foreach (string part in new[] { " south post", " north post", " beam" })
                {
                    GameObject box = GameObject.Find(id + part);
                    Assert.IsNotNull(box.GetComponent<Collider>(), id + part + " stops people.");
                    Assert.IsFalse(box.GetComponent<Renderer>().enabled, id + part + " can't be seen.");
                }
            }
            SolidShape gate = HouseShapes.Gapura();
            Assert.LessOrEqual(2 * gate.Triangles, 1000);
            float truck = VehicleShapes.Truck().Points.Max(point => point.y);
            // Below the top of a truck there are only the two pillars, inside what stops people.
            foreach (Vector3 point in gate.Points.Where(point => point.y < truck + 0.3f))
            {
                Assert.IsTrue(Mathf.Abs(point.x) < 0.36f && Mathf.Abs(Mathf.Abs(point.z) - 2.9f) < 0.36f, "In the way: " + point);
            }
        }

        /// <summary>The wind reads how far to move from a place in the mesh that only our own shapes fill.</summary>
        [UnityTest]
        [Timeout(120000)]
        public IEnumerator OnlyLeavesFlagsAndClothMoveInTheWind()
        {
            yield return TestScene.LoadNewGame();
            var places = new List<Vector2>();
            List<Vector2> SwayOf(string name)
            {
                GameObject model = GameObject.Find(name);
                Assert.IsNotNull(model, name);
                var found = new List<Vector2>();
                model.GetComponent<MeshFilter>().sharedMesh.GetUVs(3, found);
                return found;
            }
            foreach (string name in new[] { "Street things model", "Gapura west model" })
            {
                List<Vector2> sways = SwayOf(name);
                Assert.IsTrue(sways.Any(sway => sway.x > 0.03f), name + " stands still. Run Build Neighbourhood.");
                Assert.IsTrue(sways.All(sway => sway.x >= 0f && sway.x < 0.1f), name + " moves too far.");
                Vector3[] points = GameObject.Find(name).GetComponent<MeshFilter>().sharedMesh.vertices;
                for (int i = 0; i < points.Length; i++)
                {
                    if (points[i].y < 0.03f) Assert.AreEqual(0f, sways[i].x, name + " slides over the ground at " + points[i]);
                }
            }
            Assert.IsEmpty(SwayOf("Street ground model"));

            // Every other model, such as Jiliani's, must not have the mark by accident.
            string[] ours = { "Street things", "Gapura", "House", "Warung", "Food cart roof", "Reception roof", "Early house", "Garden rows 1", "Garden rows 2", "Garden rows 3", "Market plants", "Market far" };
            foreach (MeshFilter filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null || !mesh.isReadable || ours.Contains(mesh.name) || mesh.name.StartsWith("Kampung") || mesh.name.StartsWith("Shadow of ") || !mesh.HasVertexAttribute(VertexAttribute.TexCoord3)) continue;
                mesh.GetUVs(3, places);
                Assert.IsFalse(places.Any(place => place.y > 1.5f), mesh.name + " would move in the wind.");
            }
        }
    }
}
#endif
