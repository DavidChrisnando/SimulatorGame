#if UNITY_EDITOR // The generator only exists in the Editor.
using System.Linq;
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Tests
{
    /// <summary>Joining parts makes the game faster and must never change what the player sees.</summary>
    public sealed class JoinedPartsTest
    {
        private GeneratedRoot root;
        private Material wood;
        private Material cloth;

        [SetUp]
        public void SetUp()
        {
            var holder = new GameObject("Joined parts test");
            holder.SetActive(false); // The parts are joined when it is switched on, like at the start of the game.
            root = holder.AddComponent<GeneratedRoot>();
            wood = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            cloth = new Material(wood);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root.gameObject);
            Object.DestroyImmediate(wood);
            Object.DestroyImmediate(cloth);
        }

        private SceneBuilder BuildBed()
        {
            var builder = new SceneBuilder(root);
            Transform bed = builder.Group("Bed", null, new Vector3(3f, 1f, 2f), 90f);
            Transform frame = builder.Group("Frame", bed, new Vector3(0f, 0.2f, 0f), 30f);
            for (int i = 0; i < 4; i++) builder.Box("Post " + i, frame, new Vector3(i % 2, 0f, i / 2), new Vector3(0.3f, 1f, 0.3f), wood);
            builder.Box("Sheet", bed, new Vector3(0.5f, 1f, 0.5f), new Vector3(1f, 0.2f, 1f), cloth);
            return builder;
        }

        private Renderer[] Drawn() => root.GetComponentsInChildren<Renderer>(true);

        private static Bounds BoundsOf(Renderer[] items)
        {
            Bounds all = items[0].bounds;
            foreach (Renderer item in items) all.Encapsulate(item.bounds);
            return all;
        }

        [Test]
        public void PartsWithOneMaterialBecomeOneAndStayInTheirPlace()
        {
            SceneBuilder builder = BuildBed();
            builder.ListJoinedParts();
            Bounds before = BoundsOf(Drawn().Where(item => item.sharedMaterial == wood).ToArray());
            root.gameObject.SetActive(true);

            Assert.AreEqual(2, Drawn().Length, "The posts are one thing now, and the sheet was alone.");
            Renderer posts = Drawn().Single(item => item.sharedMaterial == wood);
            // A box around turned boxes can be a little larger than one around their corners.
            Assert.Less(Vector3.Distance(before.center, posts.bounds.center), 0.01f);
            Assert.Less(posts.bounds.size.magnitude, before.size.magnitude + 0.3f);
            Assert.AreEqual(5, root.GetComponentsInChildren<Collider>().Length, "Everything stays solid.");
        }

        [Test]
        public void PartsThatAScriptUsesAndPartsHiddenByHandStayOnTheirOwn()
        {
            SceneBuilder builder = BuildBed();
            // Shown with the second star, so a script knows it.
            builder.Connect(builder.Find("Frame").AddComponent<StarLooks>(), "looks", builder.Find("Post 3"));
            builder.Box("Post 4", builder.Find("Frame").transform, new Vector3(2f, 0f, 0f), new Vector3(0.3f, 1f, 0.3f), wood);
            builder.Box("Post 5", builder.Find("Frame").transform, new Vector3(2f, 0f, 1f), new Vector3(0.3f, 1f, 0.3f), wood);
            var spin = builder.Find("Post 0").AddComponent<Spin>();
            builder.ListJoinedParts();
            builder.Find("Post 1").SetActive(false);
            root.gameObject.SetActive(true);

            Assert.IsNotNull(spin.GetComponent<Renderer>());
            Assert.IsNotNull(builder.Find("Post 1").GetComponent<Renderer>());
            Assert.IsNull(builder.Find("Post 2").GetComponent<Renderer>());
            Assert.IsNotNull(builder.Find("Post 3").GetComponent<Renderer>());
            Assert.IsNull(builder.Find("Post 4").GetComponent<Renderer>());
            Assert.AreEqual(5, Drawn().Length, "Three posts on their own, the other three together, and the sheet.");
        }

        [Test]
        public void JoinedPartsStillHideForTheCamera()
        {
            SceneBuilder builder = BuildBed();
            var hides = builder.Find("Bed").AddComponent<HideWhenBlocking>();
            builder.ListJoinedParts();
            root.gameObject.SetActive(true);
            hides.SetBlocksCamera(true);
            Assert.IsTrue(Drawn().All(item => item.shadowCastingMode == ShadowCastingMode.ShadowsOnly));
            hides.SetBlocksCamera(false);
            Assert.IsTrue(Drawn().All(item => item.enabled && item.shadowCastingMode == ShadowCastingMode.On));
        }

        [Test]
        public void PartsWithASimplerShadowGetOneTogether()
        {
            SceneBuilder builder = BuildBed();
            Transform bed = builder.Find("Bed").transform;
            for (int i = 0; i < 3; i++) builder.Shape("Bulb " + i, bed, PrimitiveType.Sphere, new Vector3(i, 2f, 0f), Vector3.one * 0.3f, cloth);
            foreach (string id in new[] { "Bulb 0", "Bulb 1", "Bulb 2" }) builder.Find(id).GetComponent<MeshFilter>().sharedMesh = SmallBall.Small;
            var list = ScriptableObject.CreateInstance<LighterShapes>();
            list.Pairs.Add(new LighterShapes.Pair { model = SmallBall.Small, lighter = SmallBall.Tiny, points = SmallBall.Small.vertexCount });
            builder.ListJoinedParts();
            builder.Connect(root.GetComponent<JoinedParts>(), "shadows", list);
            root.gameObject.SetActive(true);

            // The sheet has the same material as the bulbs, so it belongs to them. The posts have no simpler shape.
            Renderer[] cloths = Drawn().Where(item => item.sharedMaterial == cloth).ToArray();
            Assert.AreEqual(2, cloths.Length);
            Assert.AreEqual(ShadowCastingMode.Off, cloths[0].shadowCastingMode, "The visible one comes first, because NightLamps looks at it.");
            Assert.AreEqual(ShadowCastingMode.ShadowsOnly, cloths[1].shadowCastingMode);
            Mesh visible = cloths[0].GetComponent<MeshFilter>().sharedMesh, shadow = cloths[1].GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual((SmallBall.Small.GetIndexCount(0) - SmallBall.Tiny.GetIndexCount(0)) * 3, visible.GetIndexCount(0) - shadow.GetIndexCount(0));
            Assert.Less(Vector3.Distance(cloths[0].bounds.center, cloths[1].bounds.center), 0.02f);
            Assert.AreEqual(ShadowCastingMode.On, Drawn().Single(item => item.sharedMaterial == wood).shadowCastingMode);
            Object.DestroyImmediate(list);
        }
    }
}
#endif
