#if UNITY_EDITOR // The generator and TestScene only work in the Editor.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>People need fewer triangles than their models have. Whether it looks the same has to be looked at.</summary>
    public sealed class LighterShapesTest
    {
        private const string Folder = "Assets/_Game/Art/Placeholder/";

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [Test]
        public void ASimplerShapeHasFewerTrianglesInTheSamePlace()
        {
            Mesh ball = Primitive(PrimitiveType.Sphere);
            SimplerShape simple = SimplerShape.Of(ball.vertices, ball.triangles, 200, 0.05f, 0f);
            Assert.LessOrEqual(simple.Corners.Count / 3, 200);
            Assert.Greater(simple.Corners.Count / 3, 50);
            Assert.IsTrue(simple.Corners.All(corner => corner >= 0 && corner < simple.Points.Count));
            foreach (Vector3 point in simple.Points) Assert.AreEqual(0.5f, point.magnitude, 0.06f);
        }

        [Test]
        public void OnlyWhatTheCameraNeverSeesIsLeftOut()
        {
            Mesh box = Primitive(PrimitiveType.Cube);
            Vector3[] points = box.vertices, normals = box.normals;
            int[] corners = box.triangles;
            // The same box again, but smaller and inside the first one.
            var all = points.Concat(points.Select(point => point * 0.5f)).ToArray();
            bool[] seen = SeenSides.Of(all, corners.Concat(corners.Select(corner => corner + points.Length)).ToArray());
            Assert.AreEqual(24, seen.Length);
            for (int i = 0; i < 12; i++)
            {
                Assert.AreEqual(normals[corners[i * 3]].y > -0.5f, seen[i], "Everything but the underside.");
                Assert.IsFalse(seen[i + 12], "Inside the box.");
            }
        }

        [Test]
        public void TheListCanBeSwitchedOff()
        {
            var list = ScriptableObject.CreateInstance<LighterShapes>();
            Mesh model = Primitive(PrimitiveType.Sphere), lighter = Primitive(PrimitiveType.Cube);
            list.Pairs.Add(new LighterShapes.Pair { model = model, lighter = lighter, points = model.vertexCount });
            Assert.AreEqual(lighter, list.For(model));
            Assert.IsNull(list.For(lighter), "Not in the list.");
            Assert.IsNull(list.For(null));
            var serialized = new SerializedObject(list);
            serialized.FindProperty("use").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Assert.IsNull(list.For(model));
            Object.DestroyImmediate(list);
        }

        [Test]
        public void EveryPersonInTheListsIsLighterAndAsLarge()
        {
            foreach (string file in new[] { "Simple shadows", "Seen sides" })
            {
                var list = AssetDatabase.LoadAssetAtPath<LighterShapes>(Folder + file + ".asset");
                Assert.IsNotNull(list, file + ": run Build Neighbourhood first.");
                Assert.Greater(list.Pairs.Count, 3, file);
                foreach (LighterShapes.Pair pair in list.Pairs)
                {
                    Assert.IsTrue(pair.model != null && pair.lighter != null, file);
                    Assert.AreEqual(pair.model.vertexCount, pair.points, pair.model.name);
                    bool isShadow = file == "Simple shadows";
                    Assert.Less(Triangles(pair.lighter), isShadow ? 800 : Triangles(pair.model) * 3 / 4 + 1, pair.model.name);
                    if (!isShadow) Assert.AreEqual(pair.model.name, pair.lighter.name, "Other scripts know a pose by this name.");
                    Vector3 less = pair.model.bounds.size - pair.lighter.bounds.size;
                    Assert.Less(Mathf.Max(Mathf.Abs(less.x), Mathf.Abs(less.y), Mathf.Abs(less.z)), 0.09f, pair.model.name);
                }
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheShadowOfAPersonFollowsThem()
        {
            yield return TestScene.LoadNewGame();
            WalkMotion motion = WalkMotion.Of(Object.FindFirstObjectByType<HotelDirector>().Owner);
            var body = motion.GetComponent<MeshRenderer>();
            Transform found = body.transform.Find("Shadow");
            Assert.IsNotNull(found, "Build Neighbourhood gives everybody the list.");
            var shadow = found.GetComponent<MeshRenderer>();
            Assert.AreEqual(ShadowCastingMode.Off, body.shadowCastingMode, "Otherwise there are two shadows.");
            Assert.AreEqual(ShadowCastingMode.ShadowsOnly, shadow.shadowCastingMode);
            Assert.Less(Triangles(found.GetComponent<MeshFilter>().sharedMesh), 800);
            Assert.AreEqual(Vector3.zero, found.localPosition);

            body.forceRenderingOff = true; // For example, on another floor.
            yield return null;
            Assert.IsTrue(shadow.forceRenderingOff);
            body.forceRenderingOff = false;
            body.enabled = false;
            yield return null;
            Assert.IsFalse(shadow.forceRenderingOff);
            Assert.IsFalse(shadow.enabled);
            body.enabled = true;
            yield return null;
            Assert.IsTrue(shadow.enabled);

            motion.Play(PersonMove.Sleep);
            float giveUpAt = Time.realtimeSinceStartup + 30f;
            while (motion.Visible != PersonMove.Sleep)
            {
                Assert.Less(Time.realtimeSinceStartup, giveUpAt);
                yield return null;
            }
            Assert.AreEqual(body.localBounds, shadow.localBounds, "Someone who lies is longer, and so is the shadow.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator NobodyWithASimpleShadowIsHiddenLikeAWall()
        {
            yield return TestScene.LoadNewGame();
            // HideWhenBlocking keeps the shadow of what it hides, but it would take away the simple shadow of a person.
            foreach (WalkMotion motion in Object.FindObjectsByType<WalkMotion>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Assert.IsNull(motion.GetComponentInParent<HideWhenBlocking>(true), motion.name);
            }
            foreach (MeshRenderer dish in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(item => item.name.StartsWith("Breakfast portion ") || item.name.StartsWith("Breakfast big portion ")))
            {
                Assert.AreEqual(ShadowCastingMode.Off, dish.shadowCastingMode, dish.name);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheReportCountsWhatIsInThePicture()
        {
            yield return TestScene.LoadNewGame();
            yield return null;
            Camera camera = Camera.main;
            var things = new List<TriangleReport.Line>();
            List<TriangleReport.Line> groups = TriangleReport.Count(camera, things);
            CollectionAssert.AreEqual(TriangleReport.Groups, groups.Select(group => group.Name));
            Assert.AreEqual(groups.Sum(group => group.Total), things.Sum(thing => thing.Total));
            Assert.Greater(People(groups), 0);
            Assert.Greater(groups.First(group => group.Name == "Yard").Total, 0);

            var body = WalkMotion.Of(Object.FindFirstObjectByType<HotelDirector>().Owner).GetComponent<MeshRenderer>();
            body.forceRenderingOff = true;
            Assert.AreEqual(People(groups) - Triangles(body.GetComponent<MeshFilter>().sharedMesh), People(TriangleReport.Count(camera)), "Without the owner.");
            body.forceRenderingOff = false;
            string text = TriangleReport.Text(camera);
            foreach (string group in TriangleReport.Groups) StringAssert.Contains(group, text);
        }

        private static long People(List<TriangleReport.Line> groups) => groups.First(group => group.Name == "People outside").Picture;

        private static long Triangles(Mesh mesh)
        {
            long corners = 0;
            for (int part = 0; part < mesh.subMeshCount; part++) corners += mesh.GetIndexCount(part);
            return corners / 3;
        }

        private static Mesh Primitive(PrimitiveType type)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            Mesh mesh = item.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(item);
            return mesh;
        }
    }
}
#endif
