using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HotelJuragan.Gameplay;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Lighter shapes of Jiliani's people, made from her finished models. The models themselves are only read, never changed.
    public static partial class NeighbourhoodGenerator
    {
        private const string ShadowList = "Simple shadows";
        private const string SeenList = "Seen sides";
        private const int PersonShadow = 700; // Triangles. The people have 2,900 to 5,000.
        private const float ShadowMoves = 0.03f; // Metres. One dot of the shadow picture on a phone is larger than this.
        private const float SmallestPiece = 0.08f; // Buttons, eyes and buckles are smaller.

        /// <summary>The list with a shadow for everybody who is ever outside. Guests in their rooms have no shadow at all.</summary>
        private static LighterShapes PeopleShadows()
        {
            LighterShapes list = LoadList(ShadowList);
            foreach (string path in AssetDatabase.FindAssets("t:Model", new[] { CharacterFolder }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(path => path))
            {
                string file = Path.GetFileNameWithoutExtension(path);
                if (file.EndsWith("_Room") || file.EndsWith("_Sleep") || CharacterFile(file) == null) continue;
                Mesh body = BodyMesh(file);
                Lighter(list, body, mesh => "Shadow of " + mesh.name, ShadowOf); // Not "Character_...", because BuildWalk looks for people by that name.
            }
            return list;
        }

        /// <summary>
        /// The mesh of a person. Those who sit or sleep keep their pose and never tilt, so theirs leaves out what is never seen: a third
        /// of the triangles, inside the clothes and underneath. Everything that stays is exactly the same, with the same name.
        /// </summary>
        private static Mesh BodyMesh(string file)
        {
            Mesh model = CharacterFile(file).sharedMesh;
            if (!file.EndsWith("_Sit") && !file.EndsWith("_Sleep")) return model;
            LighterShapes list = LoadList(SeenList);
            return list.Use ? Lighter(list, model, mesh => mesh.name, SeenPartOf) : model;
        }

        private static LighterShapes LoadList(string name)
        {
            string path = $"{MaterialFolder}/{name}.asset";
            var list = AssetDatabase.LoadAssetAtPath<LighterShapes>(path);
            if (list != null) return list;
            EnsureFolder(MaterialFolder);
            list = ScriptableObject.CreateInstance<LighterShapes>();
            AssetDatabase.CreateAsset(list, path);
            return list;
        }

        /// <summary>Made once for each model, and again when Jiliani exports it with another number of points.</summary>
        private static Mesh Lighter(LighterShapes list, Mesh model, Func<Mesh, string> name, Action<Mesh, Mesh> fill)
        {
            int index = list.Pairs.FindIndex(pair => pair.model == model);
            LighterShapes.Pair known = index >= 0 ? list.Pairs[index] : default;
            if (known.lighter != null && known.points == model.vertexCount) return known.lighter;

            Mesh lighter = known.lighter != null ? known.lighter : new Mesh();
            lighter.Clear();
            fill(model, lighter);
            lighter.name = name(model);
            if (known.lighter == null) AssetDatabase.AddObjectToAsset(lighter, list);

            var made = new LighterShapes.Pair { model = model, lighter = lighter, points = model.vertexCount };
            if (index >= 0) list.Pairs[index] = made;
            else list.Pairs.Add(made);
            EditorUtility.SetDirty(lighter);
            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssetIfDirty(list);
            return lighter;
        }

        internal static void ShadowOf(Mesh model, Mesh shadow)
        {
            // Models aren't readable for the game, which saves memory. This way the Editor can read them anyway.
            using (Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(model))
            {
                SimplerShape simple = SimplerShape.Of(Read<Vector3>(all[0], (data, to) => data.GetVertices(to)), Corners(all[0]).SelectMany(part => part).ToList(),
                    PersonShadow, ShadowMoves, SmallestPiece);
                shadow.SetVertices(simple.Points);
                shadow.SetTriangles(simple.Corners, 0);
                shadow.RecalculateNormals(); // The shader pulls a shadow a little away from its own surface.
                shadow.RecalculateBounds();
            }
        }

        internal static void SeenPartOf(Mesh model, Mesh seenPart)
        {
            using (Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(model))
            {
                Mesh.MeshData data = all[0];
                Vector3[] points = Read<Vector3>(data, (from, to) => from.GetVertices(to));
                Vector3[] normals = Read<Vector3>(data, (from, to) => from.GetNormals(to));
                Vector2[] places = Read<Vector2>(data, (from, to) => from.GetUVs(0, to));
                List<int[]> parts = Corners(data);
                bool[] seen = SeenSides.Of(points, parts.SelectMany(part => part).ToArray());

                // Only the points that are still used, in the same order.
                var kept = new List<int[]>();
                int first = 0;
                foreach (int[] part in parts)
                {
                    int start = first;
                    kept.Add(part.Where((_, i) => seen[start + i / 3]).ToArray());
                    first += part.Length / 3;
                }
                int[] used = kept.SelectMany(part => part).Distinct().OrderBy(point => point).ToArray();
                var newPlace = new int[points.Length];
                for (int i = 0; i < used.Length; i++) newPlace[used[i]] = i;

                seenPart.SetVertices(used.Select(point => points[point]).ToArray());
                seenPart.SetNormals(used.Select(point => normals[point]).ToArray());
                seenPart.SetUVs(0, used.Select(point => places[point]).ToArray());
                seenPart.subMeshCount = kept.Count;
                for (int part = 0; part < kept.Count; part++) seenPart.SetTriangles(kept[part].Select(point => newPlace[point]).ToArray(), part);
                seenPart.bounds = model.bounds; // So it comes into the picture at the same moment as before.
            }
        }

        private static T[] Read<T>(Mesh.MeshData data, Action<Mesh.MeshData, NativeArray<T>> read) where T : struct
        {
            using (var list = new NativeArray<T>(data.vertexCount, Allocator.TempJob))
            {
                read(data, list);
                return list.ToArray();
            }
        }

        /// <summary>The triangles, one list for each material.</summary>
        private static List<int[]> Corners(Mesh.MeshData data)
        {
            var parts = new List<int[]>();
            for (int part = 0; part < data.subMeshCount; part++)
            {
                using (var list = new NativeArray<int>(data.GetSubMesh(part).indexCount, Allocator.TempJob))
                {
                    data.GetIndices(list, part);
                    parts.Add(list.ToArray());
                }
            }
            return parts;
        }
    }
}
