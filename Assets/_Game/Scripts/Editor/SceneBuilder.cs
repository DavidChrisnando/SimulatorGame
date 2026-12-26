using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Creates and updates generated objects by ID, following the generator rules in
    /// docs/ARCHITECTURE.md. Objects that were changed, unmarked or deleted by hand are left alone.
    /// </summary>
    public sealed class SceneBuilder
    {
        private readonly GeneratedRoot root;
        private readonly Dictionary<string, Generated> existing = new Dictionary<string, Generated>();
        private readonly List<string> created = new List<string>();
        private readonly List<string> updated = new List<string>();
        private readonly List<string> keptByHand = new List<string>();
        private readonly List<string> skipped = new List<string>();
        private readonly List<string> missing = new List<string>();
        private readonly List<(Transform part, Transform room, Vector3 size)> indoors = new List<(Transform, Transform, Vector3)>();
        private int newLayers;

        public SceneBuilder(GeneratedRoot root)
        {
            this.root = root;
            Undo.RegisterFullObjectHierarchyUndo(root.gameObject, "Build hotel");
            foreach (Generated marker in root.GetComponentsInChildren<Generated>(true))
            {
                if (existing.ContainsKey(marker.Id))
                {
                    // Copying a generated object by hand also copies its marker.
                    Debug.LogWarning($"Two objects share the generated ID '{marker.Id}'. Remove the Generated component from your copy.", marker);
                    continue;
                }
                existing.Add(marker.Id, marker);
            }
        }

        /// <summary>
        /// Finds or creates one object. Returns null if someone deleted or unmarked it by hand.
        /// </summary>
        /// <param name="create">Makes a new object. Settings made here are never changed again.</param>
        /// <param name="place">Sets position, size and material. Runs again unless they were changed by hand.</param>
        public GameObject Ensure(string id, Transform parent, Func<GameObject> create, Action<GameObject> place)
        {
            if (existing.TryGetValue(id, out Generated marker))
            {
                UpdateExisting(marker, place);
                return marker.gameObject;
            }
            if (root.WasCreated(id))
            {
                skipped.Add(id);
                return null;
            }

            GameObject made = create();
            made.name = id;
            made.transform.SetParent(parent != null ? parent : root.transform, false);
            place(made);
            marker = made.AddComponent<Generated>();
            marker.Record(id, FingerprintOf(made));
            Undo.RegisterCreatedObjectUndo(made, "Build hotel");

            existing.Add(id, marker);
            root.Remember(id);
            created.Add(id);
            return made;
        }

        /// <summary>An object with this ID, or null if it was deleted.</summary>
        public GameObject Find(string id) => existing.TryGetValue(id, out Generated marker) ? marker.gameObject : null;

        private void UpdateExisting(Generated marker, Action<GameObject> place)
        {
            string before = FingerprintOf(marker.gameObject);
            if (before != marker.Fingerprint)
            {
                keptByHand.Add(marker.Id);
                return;
            }
            place(marker.gameObject);
            string after = FingerprintOf(marker.gameObject);
            if (after == before) return;
            marker.Record(marker.Id, after);
            updated.Add(marker.Id);
        }

        /// <summary>
        /// Deletes an object an older version made and the game no longer needs, with everything inside it. It stays if any of that
        /// was changed or added by hand.
        /// </summary>
        public void Retire(string id)
        {
            if (!existing.TryGetValue(id, out Generated marker)) return;
            Transform[] parts = marker.GetComponentsInChildren<Transform>(true);
            bool isChanged = parts.Any(part => !part.TryGetComponent(out Generated made) || FingerprintOf(part.gameObject) != made.Fingerprint);
            if (isChanged)
            {
                keptByHand.Add(id);
                return;
            }
            foreach (Transform part in parts) existing.Remove(part.GetComponent<Generated>().Id);
            Undo.DestroyObjectImmediate(marker.gameObject);
            updated.Add(id + " (removed)");
        }

        /// <summary>An empty object that groups others or marks a position.</summary>
        public Transform Group(string id, Transform parent = null, Vector3 position = default, float turn = 0f)
        {
            GameObject made = Ensure(id, parent, () => new GameObject(), item => Place(item, position, turn));
            return made != null ? made.transform : null;
        }

        /// <summary>
        /// Shapes and models made after this inside the part have no shadow while they are inside the room. Its roof and walls
        /// keep the sun out and still cast their own shadow while they are hidden, so nobody can see the difference.
        /// They also get the layer of ClosedRooms, which the camera skips while every room is closed.
        /// </summary>
        /// <param name="part">Only what is in this group. It must never show without the roof and walls.</param>
        /// <param name="size">The room up to the middle of its walls. The room's own position is the middle of its floor.</param>
        public void Indoors(Transform part, Transform room, Vector3 size)
        {
            if (part != null && room != null) indoors.Add((part, room, size));
        }

        private bool IsIndoors(GameObject item)
        {
            foreach ((Transform part, Transform room, Vector3 size) in indoors)
            {
                if (item.transform.IsChildOf(part) && IsInside(item, room, size)) return true;
            }
            return false;
        }

        /// <summary>
        /// Only the layer, so an object that was changed by hand gets it too and keeps everything else. A layer chosen by hand stays.
        /// </summary>
        private GameObject WithLayer(GameObject item)
        {
            if (item == null || (item.layer != 0 && item.layer != ClosedRooms.Layer)) return item;
            // What is on the walls and the front hides together with them, so it stays with them.
            bool isInside = IsIndoors(item) && item.GetComponentInParent<HideWhenBlocking>(true) == null;
            int layer = isInside ? ClosedRooms.Layer : 0;
            if (item.layer == layer) return item;
            item.layer = layer;
            EditorUtility.SetDirty(item);
            newLayers++;
            return item;
        }

        /// <summary>Worked out from the mesh, because a renderer only knows its place for certain while it is switched on.</summary>
        private static bool IsInside(GameObject item, Transform room, Vector3 size)
        {
            Mesh mesh = item.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
            if (mesh == null) return false;
            Matrix4x4 toRoom = room.worldToLocalMatrix * item.transform.localToWorldMatrix;
            for (int corner = 0; corner < 8; corner++)
            {
                var side = new Vector3((corner & 1) * 2 - 1, (corner & 2) - 1, (corner & 4) / 2 - 1);
                Vector3 place = toRoom.MultiplyPoint3x4(mesh.bounds.center + Vector3.Scale(mesh.bounds.extents, side));
                // Not checked below the floor, because the sleeping guest only gets the height of the bed in the game.
                if (Mathf.Abs(place.x) > size.x * 0.5f || Mathf.Abs(place.z) > size.z * 0.5f || place.y > size.y) return false;
            }
            return true;
        }

        /// <summary>A basic shape. Without "solid" it has no collider, so nothing bumps into it.</summary>
        public GameObject Shape(string id, Transform parent, PrimitiveType type, Vector3 position, Vector3 size,
            Material material, bool solid = true, Vector3 rotation = default)
        {
            return WithLayer(Ensure(id, parent,
                () =>
                {
                    GameObject shape = GameObject.CreatePrimitive(type);
                    if (!solid) Object.DestroyImmediate(shape.GetComponent<Collider>());
                    return shape;
                },
                item =>
                {
                    item.transform.localPosition = position;
                    item.transform.localRotation = Quaternion.Euler(rotation);
                    item.transform.localScale = size;
                    if (type == PrimitiveType.Sphere) SmallBall.Fit(item.GetComponent<MeshFilter>(), size);
                    var renderer = item.GetComponent<Renderer>();
                    renderer.sharedMaterial = material;
                    renderer.shadowCastingMode = HasVisibleShadow(size) && !IsIndoors(item) ? ShadowCastingMode.On : ShadowCastingMode.Off;
                }));
        }

        /// <summary>A box whose position is the middle of its bottom, which is easier to place on a floor.</summary>
        public GameObject Box(string id, Transform parent, Vector3 bottomCentre, Vector3 size, Material material, bool solid = true)
        {
            return Shape(id, parent, PrimitiveType.Cube, bottomCentre + Vector3.up * (size.y * 0.5f), size, material, solid);
        }

        /// <summary>A finished model from an FBX file, without a collider.</summary>
        public GameObject Model(string id, Transform parent, Vector3 position, Mesh mesh, Material[] materials, bool hasShadow = true)
        {
            return WithLayer(Ensure(id, parent,
                () => new GameObject(id, typeof(MeshFilter), typeof(MeshRenderer)),
                item =>
                {
                    Place(item, position);
                    item.GetComponent<MeshFilter>().sharedMesh = mesh;
                    var renderer = item.GetComponent<MeshRenderer>();
                    renderer.sharedMaterials = materials;
                    renderer.shadowCastingMode = hasShadow && !IsIndoors(item) ? ShadowCastingMode.On : ShadowCastingMode.Off;
                }));
        }

        /// <summary>
        /// A phone draws everything that casts a shadow twice. Nobody misses the shadow of a tile on the ground, a thin bar or a flower.
        /// </summary>
        private static bool HasVisibleShadow(Vector3 size)
        {
            const float flat = 0.04f;
            const float thin = 0.09f;
            const float small = 0.25f;
            float longest = Mathf.Max(size.x, size.y, size.z);
            float shortest = Mathf.Min(size.x, size.y, size.z);
            float middle = size.x + size.y + size.z - longest - shortest;
            return size.y > flat && middle >= thin && longest >= small;
        }

        public static void Place(GameObject item, Vector3 position, float turn = 0f)
        {
            item.transform.localPosition = position;
            item.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
        }

        /// <summary>Adds the component if it is not there yet. Returns null for an object that was skipped.</summary>
        public static T Need<T>(GameObject target) where T : Component
        {
            if (target == null) return null;
            T component = target.GetComponent<T>();
            return component != null ? component : Undo.AddComponent<T>(target);
        }

        /// <summary>
        /// Fills an empty reference in the Inspector. A reference that is already set stays as it is.
        /// A list that got longer, for example because of a new room, only gets the new ones at the end.
        /// </summary>
        public void Connect(Component owner, string field, params Object[] values)
        {
            if (owner == null) return;
            var serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(field);
            string label = $"{owner.GetType().Name}.{field}";
            if (property == null)
            {
                missing.Add(label + " (no such field)");
                return;
            }

            if (property.isArray)
            {
                int filled = property.arraySize;
                if (filled >= values.Length) return;
                property.arraySize = values.Length;
                for (int i = filled; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
            else
            {
                if (property.objectReferenceValue != null) return;
                property.objectReferenceValue = values[0];
                if (property.objectReferenceValue == null) missing.Add(label);
            }
            serialized.ApplyModifiedProperties();
        }

        /// <summary>Like Connect, but also changes a field that is already filled. Only for things that nobody chooses by hand.</summary>
        public void Replace(Component owner, string field, Object value)
        {
            if (owner == null || value == null) return;
            var serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                missing.Add($"{owner.GetType().Name}.{field} (no such field)");
                return;
            }
            if (property.objectReferenceValue == value) return;
            property.objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
        }

        /// <summary>Sets a number in the Inspector, but only while it is still 0.</summary>
        public void SetNumber(Component owner, string field, int value)
        {
            if (owner == null) return;
            var serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                missing.Add($"{owner.GetType().Name}.{field} (no such field)");
                return;
            }
            if (property.intValue != 0) return;
            property.intValue = value;
            serialized.ApplyModifiedProperties();
        }

        /// <summary>
        /// Lists which parts the game may join into one mesh when it starts. A part is left out if a script knows it, because that
        /// script may hide, move or colour it, and so is everything directly inside the exceptions.
        /// </summary>
        public void ListJoinedParts(params Transform[] exceptions)
        {
            JoinedParts joined = Need<JoinedParts>(root.gameObject);
            HashSet<Transform> known = KnownToScripts();
            var sets = new Dictionary<Transform, List<MeshRenderer>>();
            foreach (MeshRenderer part in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                Transform owner = part.transform;
                if (known.Contains(owner) || !JoinedParts.IsPlain(owner)) continue;
                do owner = owner.parent;
                while (owner != root.transform && !known.Contains(owner) && JoinedParts.IsPlain(owner));
                if (exceptions.Contains(owner)) continue;
                if (!sets.TryGetValue(owner, out List<MeshRenderer> parts)) sets.Add(owner, parts = new List<MeshRenderer>());
                parts.Add(part);
            }

            var before = joined.Sets.Select(set => (set.owner, set.parts)).ToList();
            var after = sets.Where(set => set.Value.Count > 1).ToList();
            if (before.Count == after.Count && !before.Where((set, i) => set.owner != after[i].Key || !set.parts.SequenceEqual(after[i].Value)).Any()) return;
            Undo.RecordObject(joined, "Build hotel");
            joined.Sets.Clear();
            joined.Sets.AddRange(after.Select(set => new JoinedParts.Set { owner = set.Key, parts = set.Value.ToArray() }));
            EditorUtility.SetDirty(joined);
            updated.Add($"list of joined parts ({after.Sum(set => set.Value.Count)} in {after.Count} sets)");
        }

        /// <summary>Every object in the scene that a script has a reference to, or to something on it.</summary>
        private HashSet<Transform> KnownToScripts()
        {
            var known = new HashSet<Transform>();
            foreach (GameObject top in root.gameObject.scene.GetRootGameObjects())
            {
                foreach (MonoBehaviour script in top.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (script == null || script is Generated || script is GeneratedRoot || script is JoinedParts) continue;
                    SerializedProperty property = new SerializedObject(script).GetIterator();
                    while (property.Next(true))
                    {
                        if (property.propertyType != SerializedPropertyType.ObjectReference || property.name == "m_GameObject") continue;
                        if (property.objectReferenceValue is GameObject item) known.Add(item.transform);
                        else if (property.objectReferenceValue is Component component) known.Add(component.transform);
                    }
                }
            }
            return known;
        }

        /// <summary>Writes what happened to the Console. Returns false if something the game needs is missing.</summary>
        public bool Report()
        {
            if (newLayers > 0) updated.Add($"layer of {newLayers} things inside rooms");
            Debug.Log($"Hotel built. Created {created.Count}, updated {updated.Count}, " +
                      $"kept your changes on {keptByHand.Count}, skipped {skipped.Count} deleted or unmarked." +
                      Lines("Created", created) + Lines("Updated", updated) +
                      Lines("Kept your changes", keptByHand) + Lines("Skipped", skipped));
            if (missing.Count == 0) return true;
            Debug.LogError("The hotel is missing connections, so the game may not work:" + Lines("Missing", missing));
            return false;
        }

        private static string Lines(string title, List<string> ids)
        {
            return ids.Count == 0 ? "" : $"\n{title}: {string.Join(", ", ids)}";
        }

        /// <summary>A short text describing position, size, material, shadow and words, used to notice changes made by hand.</summary>
        private static string FingerprintOf(GameObject item)
        {
            // Unity itself controls the size of a canvas, so its values mean nothing here.
            if (item.GetComponent<Canvas>() != null) return "canvas";

            string text;
            if (item.transform is RectTransform rect)
            {
                text = Numbers(rect.anchorMin.x, rect.anchorMin.y, rect.anchorMax.x, rect.anchorMax.y,
                    rect.pivot.x, rect.pivot.y, rect.anchoredPosition.x, rect.anchoredPosition.y,
                    rect.sizeDelta.x, rect.sizeDelta.y);
            }
            else
            {
                Vector3 position = item.transform.localPosition;
                Quaternion rotation = item.transform.localRotation;
                Vector3 scale = item.transform.localScale;
                text = Numbers(position.x, position.y, position.z, rotation.x, rotation.y, rotation.z, rotation.w,
                    scale.x, scale.y, scale.z);
            }

            var renderer = item.GetComponent<Renderer>();
            if (renderer != null)
            {
                text += AssetDatabase.GetAssetPath(renderer.sharedMaterial);
                // Only models have more than one material, so everything else keeps its fingerprint too.
                foreach (Material extra in renderer.sharedMaterials.Skip(1)) text += "|" + AssetDatabase.GetAssetPath(extra);
                // Only this case is written down, so objects from before keep their fingerprint.
                if (renderer.shadowCastingMode == ShadowCastingMode.Off) text += "|no shadow";
                // The same for these, so Unity's round ball stays if someone puts it back by hand.
                if (item.TryGetComponent(out MeshFilter filter) && SmallBall.IsOne(filter.sharedMesh)) text += "|" + filter.sharedMesh.name;
            }
            var words = item.GetComponent<Text>();
            if (words != null) text += $"{words.text}|{words.fontSize}|{ColorUtility.ToHtmlStringRGBA(words.color)}";
            return text;
        }

        private static string Numbers(params float[] values)
        {
            string text = "";
            // Whole thousandths, so tiny rounding differences and "-0" never look like a change.
            foreach (float value in values) text += Mathf.RoundToInt(value * 1000f) + " ";
            return text;
        }
    }
}
