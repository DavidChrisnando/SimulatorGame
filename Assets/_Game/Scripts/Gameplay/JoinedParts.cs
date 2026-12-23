using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A phone needs time for every separate thing it draws. When the game starts, this joins the parts that always appear,
    /// move and hide together and have the same material, such as the four posts of a bed. In the Editor they stay separate,
    /// so everyone can change or replace them. Build Neighbourhood fills the list. Colliders stay where they are.
    /// </summary>
    [DefaultExecutionOrder(-1000)] // Before anything looks for the renderers it has to hide or paint.
    [DisallowMultipleComponent]
    public sealed class JoinedParts : MonoBehaviour
    {
        private const int MostPointsWithSmallNumbers = 65535;

        /// <summary>Things that always appear and move together with one object.</summary>
        [Serializable]
        public sealed class Set
        {
            public Transform owner;
            public MeshRenderer[] parts;
        }

        [Tooltip("Switch this off to draw every part on its own, for example to compare the speed.")]
        [SerializeField] private bool join = true;
        [SerializeField] private List<Set> sets = new List<Set>();

        private static readonly List<Component> Components = new List<Component>();
        private readonly List<Mesh> made = new List<Mesh>();

        public List<Set> Sets => sets;

        private void Awake()
        {
            if (!join) return;
            foreach (Set set in sets)
            {
                if (set.owner != null) Join(set);
            }
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in made) Destroy(mesh); // Unity doesn't do this for meshes made by a script.
        }

        private void Join(Set set)
        {
            var groups = new Dictionary<(Material, ShadowCastingMode, bool, int), List<MeshRenderer>>();
            foreach (MeshRenderer part in set.parts)
            {
                if (!CanJoin(part, set.owner)) continue;
                var look = (part.sharedMaterial, part.shadowCastingMode, part.receiveShadows, part.gameObject.layer);
                if (!groups.TryGetValue(look, out List<MeshRenderer> same)) groups.Add(look, same = new List<MeshRenderer>());
                same.Add(part);
            }
            foreach (List<MeshRenderer> same in groups.Values)
            {
                if (same.Count > 1) Join(set.owner, same);
            }
        }

        /// <summary>Someone may have changed the scene after the list was made, so anything unusual is left alone.</summary>
        private static bool CanJoin(MeshRenderer part, Transform owner)
        {
            if (part == null || !part.enabled || part.sharedMaterials.Length != 1 || part.sharedMaterial == null) return false;
            var filter = part.GetComponent<MeshFilter>();
            // The mesh of an imported model can only be read if its import settings allow it.
            if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable || filter.sharedMesh.subMeshCount != 1) return false;
            // A mirrored part would turn inside out, and a flat one can't be turned back into the space of its owner.
            if (part.transform.localToWorldMatrix.determinant <= 0f || owner.localToWorldMatrix.determinant <= 0f) return false;
            Transform item = part.transform;
            for (; item != null && item != owner; item = item.parent)
            {
                if (!item.gameObject.activeSelf || !IsPlain(item)) return false;
            }
            return item == owner;
        }

        /// <summary>True if nothing on this object can move, hide or change it.</summary>
        public static bool IsPlain(Transform item)
        {
            item.GetComponents(Components);
            foreach (Component component in Components)
            {
                if (!(component is Transform || component is MeshFilter || component is MeshRenderer || component is Collider || component is Generated)) return false;
            }
            return true;
        }

        private void Join(Transform owner, List<MeshRenderer> parts)
        {
            Matrix4x4 toOwner = owner.worldToLocalMatrix;
            var pieces = new CombineInstance[parts.Count];
            int points = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                Mesh piece = parts[i].GetComponent<MeshFilter>().sharedMesh;
                points += piece.vertexCount;
                pieces[i] = new CombineInstance { mesh = piece, transform = toOwner * parts[i].transform.localToWorldMatrix };
            }

            MeshRenderer first = parts[0];
            var mesh = new Mesh { name = "Joined " + first.sharedMaterial.name };
            if (points > MostPointsWithSmallNumbers) mesh.indexFormat = IndexFormat.UInt32;
            mesh.CombineMeshes(pieces);
            mesh.UploadMeshData(true); // Keeps it only where it is drawn from, which saves memory.
            made.Add(mesh);

            var joined = new GameObject(mesh.name) { layer = first.gameObject.layer };
            joined.transform.SetParent(owner, false);
            joined.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = joined.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = first.sharedMaterial;
            renderer.shadowCastingMode = first.shadowCastingMode;
            renderer.receiveShadows = first.receiveShadows;

            foreach (MeshRenderer part in parts)
            {
                // At once, because other scripts look for renderers later in this frame.
                DestroyImmediate(part.GetComponent<MeshFilter>());
                DestroyImmediate(part);
            }
        }
    }
}
