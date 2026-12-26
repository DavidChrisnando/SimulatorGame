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
    /// Parts that have a simpler shape for their shadow, such as pots and round leaves, get it at the same time.
    /// </summary>
    [DefaultExecutionOrder(-1000)] // Before anything looks for the renderers it has to hide or paint.
    [DisallowMultipleComponent]
    public sealed class JoinedParts : MonoBehaviour
    {
        private const int MostPointsWithSmallNumbers = 65535;
        private const string JoinedShadows = "Joined shadows of ";

        /// <summary>Things that always appear and move together with one object.</summary>
        [Serializable]
        public sealed class Set
        {
            public Transform owner;
            public MeshRenderer[] parts;
        }

        [Tooltip("Switch this off to draw every part on its own, for example to compare the speed.")]
        [SerializeField] private bool join = true;
        [Tooltip("Simpler shapes for the shadows of some parts. May stay empty.")]
        [SerializeField] private LighterShapes shadows;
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
            // Some models can't be read, so they can't be joined. Their shadows can.
            var single = new Dictionary<(Material, bool, int), List<MeshRenderer>>();
            foreach (MeshRenderer part in set.parts)
            {
                if (!IsUsual(part, set.owner)) continue;
                if (CanRead(part.GetComponent<MeshFilter>().sharedMesh)) Add(groups, (part.sharedMaterial, part.shadowCastingMode, part.receiveShadows, part.gameObject.layer), part);
                else if (SimpleShadow(part) != null) Add(single, (part.sharedMaterial, part.receiveShadows, part.gameObject.layer), part);
            }
            foreach (List<MeshRenderer> same in single.Values) JoinShadows(set.owner, same);
            foreach (List<MeshRenderer> same in groups.Values)
            {
                Transform shadow = JoinShadows(set.owner, same);
                if (same.Count > 1) Join(set.owner, same);
                if (shadow != null) shadow.SetAsLastSibling(); // NightLamps looks at the first of its lamps, to know whether it is hidden.
            }
        }

        private static void Add<T>(Dictionary<T, List<MeshRenderer>> groups, T look, MeshRenderer part)
        {
            if (!groups.TryGetValue(look, out List<MeshRenderer> same)) groups.Add(look, same = new List<MeshRenderer>());
            same.Add(part);
        }

        /// <summary>Someone may have changed the scene after the list was made, so anything unusual is left alone.</summary>
        private static bool IsUsual(MeshRenderer part, Transform owner)
        {
            if (part == null || !part.enabled || part.sharedMaterials.Length != 1 || part.sharedMaterial == null) return false;
            var filter = part.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) return false;
            // A mirrored part would turn inside out, and a flat one can't be turned back into the space of its owner.
            if (part.transform.localToWorldMatrix.determinant <= 0f || owner.localToWorldMatrix.determinant <= 0f) return false;
            Transform item = part.transform;
            for (; item != null && item != owner; item = item.parent)
            {
                if (!item.gameObject.activeSelf || !IsPlain(item)) return false;
            }
            return item == owner;
        }

        /// <summary>The mesh of an imported model can only be read if its import settings allow it.</summary>
        private static bool CanRead(Mesh mesh) => mesh.isReadable && mesh.subMeshCount == 1;

        /// <summary>The simpler shape for the shadow of this part, or null.</summary>
        private Mesh SimpleShadow(MeshRenderer part)
        {
            if (shadows == null || part.shadowCastingMode != ShadowCastingMode.On) return null;
            Mesh simple = shadows.For(part.GetComponent<MeshFilter>().sharedMesh);
            return simple != null && CanRead(simple) ? simple : null;
        }

        /// <summary>
        /// If any of these has a simpler shape for its shadow, all of them get one shadow together and make none themselves. So there
        /// is still one thing to draw for the picture and one for the shadow. Returns the shadow, or null.
        /// </summary>
        private Transform JoinShadows(Transform owner, List<MeshRenderer> parts)
        {
            Mesh[] shapes = parts.ConvertAll(SimpleShadow).ToArray();
            if (Array.TrueForAll(shapes, shape => shape == null)) return null;
            for (int i = 0; i < shapes.Length; i++)
            {
                if (shapes[i] == null) shapes[i] = parts[i].GetComponent<MeshFilter>().sharedMesh;
            }
            MeshRenderer shadow = Draw(owner, parts, shapes, JoinedShadows);
            shadow.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            foreach (MeshRenderer part in parts) part.shadowCastingMode = ShadowCastingMode.Off;
            return shadow.transform;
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
            Draw(owner, parts, parts.ConvertAll(part => part.GetComponent<MeshFilter>().sharedMesh).ToArray(),
                parts[0].shadowCastingMode == ShadowCastingMode.ShadowsOnly ? JoinedShadows : "Joined ");
            foreach (MeshRenderer part in parts)
            {
                // At once, because other scripts look for renderers later in this frame.
                DestroyImmediate(part.GetComponent<MeshFilter>());
                DestroyImmediate(part);
            }
        }

        /// <summary>One new object with these shapes in the places of the parts. It looks like the first part.</summary>
        private MeshRenderer Draw(Transform owner, List<MeshRenderer> parts, Mesh[] shapes, string name)
        {
            Matrix4x4 toOwner = owner.worldToLocalMatrix;
            var pieces = new CombineInstance[parts.Count];
            int points = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                points += shapes[i].vertexCount;
                pieces[i] = new CombineInstance { mesh = shapes[i], transform = toOwner * parts[i].transform.localToWorldMatrix };
            }

            MeshRenderer first = parts[0];
            var mesh = new Mesh { name = name + first.sharedMaterial.name };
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
            return renderer;
        }
    }
}
