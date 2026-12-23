#if UNITY_EDITOR // The generator only exists in the Editor.
using HotelJuragan.EditorTools;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;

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
    }
}
#endif
