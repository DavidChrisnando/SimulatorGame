#if UNITY_EDITOR // The generator only exists in the Editor.
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Tests
{
    /// <summary>Building the neighbourhood again keeps what someone placed, moved or deleted by hand.</summary>
    public sealed class HandEditsTest
    {
        private GeneratedRoot root;

        [SetUp]
        public void SetUp() => root = new GameObject("Hand edits test").AddComponent<GeneratedRoot>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(root.gameObject);

        private void Build(float x)
        {
            var builder = new SceneBuilder(root);
            Transform yard = builder.Group("Yard");
            builder.Group("Plant", yard, new Vector3(x, 0f, 0f));
            builder.Group("Chair", yard, new Vector3(x, 0f, 1f));
            builder.Group("Lamp", yard, new Vector3(x, 0f, 2f));
        }

        [Test]
        public void ObjectsChangedByHandStayAsTheyAre()
        {
            Build(1f);
            Transform yard = root.transform.Find("Yard");
            yard.Find("Plant").localPosition = new Vector3(5f, 0f, 5f);
            Object.DestroyImmediate(yard.Find("Lamp").gameObject);
            var statue = new GameObject("Statue placed by hand").transform;
            statue.SetParent(yard, false);
            statue.localPosition = new Vector3(3f, 0f, 3f);

            Build(2f);
            Assert.AreEqual(new Vector3(5f, 0f, 5f), yard.Find("Plant").localPosition, "Moved by hand.");
            Assert.AreEqual(new Vector3(2f, 0f, 1f), yard.Find("Chair").localPosition, "Never touched, so it follows the new version.");
            Assert.IsNull(yard.Find("Lamp"), "Deleted by hand.");
            Assert.IsTrue(statue != null && statue.parent == yard);
            Assert.AreEqual(new Vector3(3f, 0f, 3f), statue.localPosition);
            Assert.AreEqual(3, yard.childCount);
        }

        [Test]
        public void SmallThingsHaveNoShadowUnlessSomeoneWantsOne()
        {
            void BuildBoxes(float x)
            {
                var builder = new SceneBuilder(root);
                builder.Box("Wall", null, new Vector3(x, 0f, 0f), new Vector3(3f, 2f, 0.1f), null);
                builder.Box("Bar", null, new Vector3(x, 0f, 1f), new Vector3(3f, 0.06f, 0.06f), null);
                builder.Box("Tile", null, new Vector3(x, 0f, 2f), new Vector3(3f, 0.04f, 3f), null);
            }
            Renderer Part(string id) => root.transform.Find(id).GetComponent<Renderer>();

            BuildBoxes(1f);
            Assert.AreEqual(ShadowCastingMode.On, Part("Wall").shadowCastingMode);
            Assert.AreEqual(ShadowCastingMode.Off, Part("Bar").shadowCastingMode);
            Assert.AreEqual(ShadowCastingMode.Off, Part("Tile").shadowCastingMode);

            Part("Bar").shadowCastingMode = ShadowCastingMode.On; // By hand.
            BuildBoxes(2f);
            Assert.AreEqual(ShadowCastingMode.On, Part("Bar").shadowCastingMode);
            Assert.AreEqual(1f, Part("Bar").transform.localPosition.x);
            Assert.AreEqual(2f, Part("Tile").transform.localPosition.x);
        }

        [Test]
        public void WhatBlocksTheCameraDisappearsWithItsSmallParts()
        {
            var builder = new SceneBuilder(root);
            Transform roof = builder.Group("Roof");
            Renderer big = builder.Box("Big", roof, Vector3.zero, Vector3.one, null).GetComponent<Renderer>();
            Renderer bar = builder.Box("Bar", roof, Vector3.zero, new Vector3(1f, 0.06f, 0.06f), null).GetComponent<Renderer>();
            var hides = roof.gameObject.AddComponent<HideWhenBlocking>();
            hides.SetBlocksCamera(true);
            Assert.AreEqual(ShadowCastingMode.ShadowsOnly, big.shadowCastingMode);
            Assert.IsFalse(bar.enabled);
            hides.SetBlocksCamera(false);
            Assert.AreEqual(ShadowCastingMode.On, big.shadowCastingMode);
            Assert.IsTrue(bar.enabled);
            Assert.AreEqual(ShadowCastingMode.Off, bar.shadowCastingMode);
        }

        [Test]
        public void ThingsInsideARoomHaveNoShadow()
        {
            var builder = new SceneBuilder(root);
            Transform room = builder.Group("Room", null, new Vector3(5f, 3f, 0f));
            Transform inside = builder.Group("Inside", room);
            builder.Indoors(inside, room, new Vector3(3.8f, 2.5f, 3.8f));
            ShadowCastingMode Shadow(string id, Transform parent, Vector3 position) =>
                builder.Box(id, parent, position, new Vector3(0.5f, 0.5f, 0.5f), null).GetComponent<Renderer>().shadowCastingMode;

            Assert.AreEqual(ShadowCastingMode.Off, Shadow("Chair", inside, Vector3.zero));
            Assert.AreEqual(ShadowCastingMode.On, Shadow("In the wall", inside, new Vector3(1.8f, 0f, 0f)));
            Assert.AreEqual(ShadowCastingMode.On, Shadow("On the roof", inside, new Vector3(0f, 2.4f, 0f)));
            Assert.AreEqual(ShadowCastingMode.On, Shadow("Another group", room, Vector3.zero));
        }

        [Test]
        public void SmallBallsAreSimplerAndTheOnesChosenByHandStay()
        {
            Mesh Ball(string id, float size)
            {
                GameObject ball = new SceneBuilder(root).Shape(id, null, PrimitiveType.Sphere, Vector3.zero, Vector3.one * size, null, false);
                return ball.GetComponent<MeshFilter>().sharedMesh;
            }
            int Triangles(Mesh mesh) => mesh.triangles.Length / 3;

            Assert.AreEqual(80, Triangles(Ball("Flower", 0.1f)));
            Assert.AreEqual(196, Triangles(Ball("Lamp", 0.4f)));
            Mesh round = Ball("Bush", 1f);
            Assert.AreEqual(768, Triangles(round));
            foreach (Mesh mesh in new[] { Ball("Flower", 0.1f), Ball("Lamp", 0.4f) })
            {
                Assert.IsTrue(mesh.isReadable, "Or the parts can't be joined.");
                Assert.AreEqual(1f, mesh.bounds.size.y, 0.001f);
                Vector3[] points = mesh.vertices;
                int[] corners = mesh.triangles;
                for (int i = 0; i < corners.Length; i += 3)
                {
                    Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                    Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c), 0f, "Every triangle faces outwards.");
                }
            }

            root.transform.Find("Lamp").GetComponent<MeshFilter>().sharedMesh = round; // By hand.
            Assert.AreEqual(round, Ball("Lamp", 0.4f));
        }
    }
}
#endif
