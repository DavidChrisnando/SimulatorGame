#if UNITY_EDITOR // The files are only looked up in the Editor.
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.Tests
{
    /// <summary>The models of the rooms arrive in Unity with the right size, the right way around and with all their colours.</summary>
    public sealed class RoomModelsTest
    {
        [TestCase("Furniture_BedFrame_01", 2, -0.75f, 0f, -1.05f, 0.75f, 0.35f, 1.05f)]
        [TestCase("Furniture_Mattress_Old", 3, -0.7f, -0.027f, -1f, 0.7f, 0.205f, 1f)]
        [TestCase("Furniture_Mattress_New", 2, -0.78f, 0f, -1.05f, 0.78f, 0.492f, 1.05f)]
        [TestCase("Prop_Fan_01", 2, -0.376f, 0f, -0.24f, 0.376f, 1.476f, 0.24f)]
        [TestCase("Prop_Fan_Blades_01", 1, -0.302f, -0.224f, -0.046f, 0.302f, 0.31f, 0.046f)]
        // The mess is different on every side, so it also shows a model that is mirrored or turned.
        [TestCase("Prop_Mess_01", 3, -1.493f, 0.014f, -1.274f, 1.097f, 0.814f, 1.078f)]
        public void ModelHasItsSizeDirectionAndColours(string file, int colours, float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Game/Art/Rooms/{file}.fbx");
            Assert.IsNotNull(model, "The file is missing, or it is only a Git LFS pointer.");
            var filter = model.GetComponentInChildren<MeshFilter>();
            Assert.AreEqual(Vector3.one, filter.transform.lossyScale);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, filter.transform.rotation), 0.1f);
            Assert.AreEqual(colours, filter.sharedMesh.subMeshCount);
            Assert.AreEqual(colours, filter.GetComponent<MeshRenderer>().sharedMaterials.Length);
            Bounds bounds = filter.sharedMesh.bounds;
            Assert.Less(Vector3.Distance(new Vector3(minX, minY, minZ), bounds.min), 0.01f, $"Smallest corner {bounds.min}");
            Assert.Less(Vector3.Distance(new Vector3(maxX, maxY, maxZ), bounds.max), 0.01f, $"Largest corner {bounds.max}");
        }
    }
}
#endif
