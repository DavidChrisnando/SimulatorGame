#if UNITY_EDITOR // The files are only looked up in the Editor.
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.Tests
{
    /// <summary>The models arrive in Unity with the right size, the right way around and with one material, so a phone draws each of them once.</summary>
    public sealed class RoomModelsTest
    {
        [TestCase("Furniture_BedFrame_01", -0.75f, 0f, -1.05f, 0.75f, 0.35f, 1.05f)]
        [TestCase("Furniture_Mattress_Old", -0.7f, -0.027f, -1f, 0.7f, 0.205f, 1f)]
        [TestCase("Furniture_Mattress_New", -0.78f, 0f, -1.05f, 0.78f, 0.492f, 1.05f)]
        [TestCase("Prop_Fan_01", -0.376f, 0f, -0.24f, 0.376f, 1.476f, 0.24f)]
        [TestCase("Prop_Fan_Blades_01", -0.302f, -0.224f, -0.046f, 0.302f, 0.31f, 0.046f)]
        // The mess is different on every side, so it also shows a model that is mirrored or turned.
        [TestCase("Prop_Mess_01", -1.493f, 0.014f, -1.274f, 1.097f, 0.814f, 1.078f)]
        [TestCase("Room_Door", -0.5f, 0f, -0.08f, 0.5f, 2.1f, 0.03f)]
        [TestCase("Room_Roof", -1.98f, 2.5f, -2.6f, 1.98f, 2.65f, 2f)]
        [TestCase("Room_Vents_Dark", -0.48f, 2.18f, -1.965f, 0.48f, 2.42f, -1.945f)]
        [TestCase("Room_Vents_Blocks", -0.498f, 2.18f, -1.982f, 0.498f, 2.42f, -1.952f)]
        [TestCase("Room_Skirting", -1.85f, 0.05f, -1.92f, 1.85f, 0.15f, 1.88f)]
        [TestCase("Room_Window_01", -0.725f, 0f, -0.11f, 0.725f, 1.02f, 0.015f)]
        [TestCase("Furniture_Chair_Plastic_01", -0.269f, -0.002f, -0.276f, 0.309f, 0.89f, 0.287f)]
        [TestCase("Prop_Sandals_01", -0.164f, 0f, -0.151f, 0.202f, 0.05f, 0.151f)]
        [TestCase("Room_Modern_Floor", -1.943f, 0.04f, -1.94f, 1.943f, 0.074f, 1.94f)]
        [TestCase("Room_Modern_Wall", -1.83f, 0.05f, 1.73f, 1.79f, 1.72f, 1.865f)]
        [TestCase("Furniture_Bed_Modern", -0.8f, -0.35f, -1.08f, 1.22f, 0.66f, 1.105f)]
        [TestCase("Furniture_Armchair_01", -0.357f, 0f, -0.38f, 0.357f, 0.838f, 0.371f)]
        [TestCase("Prop_Plant_Modern", -0.329f, 0f, -0.359f, 0.329f, 0.987f, 0.359f)]
        public void ModelHasItsSizeDirectionAndOneMaterial(string file, float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
        {
            Check($"Rooms/{file}", new Vector3(minX, minY, minZ), new Vector3(maxX, maxY, maxZ));
        }

        // The owners look along Z plus: the bun and the knot of the head cloth are behind them, at Z minus.
        [TestCase("Character_Owner_01", -0.435f, 1.643f, 0.276f)]
        [TestCase("Character_Owner_02", -0.347f, 1.659f, 0.277f)]
        public void OwnerStandsOnTheGroundAndLooksForward(string file, float back, float height, float front)
        {
            float half = file == "Character_Owner_01" ? 0.407f : 0.41f;
            Check($"Characters/{file}", new Vector3(-half, 0f, back), new Vector3(half, height, front));
        }

        // His backpack is behind him.
        [Test]
        public void MasBagusLooksForwardWithHisBackpackBehindHim() =>
            Check("Characters/Character_Guest_01", new Vector3(-0.427f, 0f, -0.425f), new Vector3(0.427f, 1.727f, 0.293f));

        private static void Check(string file, Vector3 min, Vector3 max)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Game/Art/{file}.fbx");
            Assert.IsNotNull(model, "The file is missing, or it is only a Git LFS pointer.");
            var filter = model.GetComponentInChildren<MeshFilter>();
            Assert.AreEqual(Vector3.one, filter.transform.lossyScale);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, filter.transform.rotation), 0.1f);
            Assert.AreEqual(1, filter.sharedMesh.subMeshCount);
            Assert.AreEqual(1, filter.GetComponent<MeshRenderer>().sharedMaterials.Length);
            Bounds bounds = filter.sharedMesh.bounds;
            Assert.Less(Vector3.Distance(min, bounds.min), 0.01f, $"Smallest corner {bounds.min}");
            Assert.Less(Vector3.Distance(max, bounds.max), 0.01f, $"Largest corner {bounds.max}");
        }
    }
}
#endif
