using System.Collections.Generic;
using System.IO;
using System.Linq;
using HotelJuragan.Gameplay;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Simple shapes that make the shadows of detailed models. The models themselves are only read, never changed.
    public static partial class NeighbourhoodGenerator
    {
        private const string ShadowList = MaterialFolder + "/Simple shadows.asset";
        private const int PersonShadow = 700; // Triangles. The people have 2,900 to 5,000.
        private const float ShadowMoves = 0.03f; // Metres. One dot of the shadow picture on a phone is larger than this.
        private const float SmallestPiece = 0.08f; // Buttons, eyes and buckles are smaller.

        // Models that stand in the open and have many round edges, with the triangles of their shadow.
        private static readonly Dictionary<string, int> PropShadows = new Dictionary<string, int> { { BathroomFile, 600 }, { "Prop_TerracePot_01", 180 } };

        /// <summary>The list with a shadow for everybody who is ever outside. Guests in their rooms have no shadow at all.</summary>
        private static SimpleShadows PeopleShadows()
        {
            SimpleShadows list = LoadShadows();
            foreach (string path in AssetDatabase.FindAssets("t:Model", new[] { CharacterFolder }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(path => path))
            {
                string file = Path.GetFileNameWithoutExtension(path);
                if (file.EndsWith("_Room") || file.EndsWith("_Sleep")) continue;
                MeshFilter body = CharacterFile(file);
                if (body != null) SimpleShadow(list, body.sharedMesh, PersonShadow);
            }
            return list;
        }

        /// <summary>The shadow of a pot or the bathroom, or null for a model that makes its own.</summary>
        private static Mesh PropShadow(string file, Mesh model) =>
            PropShadows.TryGetValue(file, out int triangles) ? SimpleShadow(LoadShadows(), model, triangles) : null;

        private static SimpleShadows LoadShadows()
        {
            var list = AssetDatabase.LoadAssetAtPath<SimpleShadows>(ShadowList);
            if (list != null) return list;
            EnsureFolder(MaterialFolder);
            list = ScriptableObject.CreateInstance<SimpleShadows>();
            AssetDatabase.CreateAsset(list, ShadowList);
            return list;
        }

        /// <summary>Made once for each model, and again when Jiliani exports it with another number of points.</summary>
        private static Mesh SimpleShadow(SimpleShadows list, Mesh model, int triangles)
        {
            int index = list.Pairs.FindIndex(pair => pair.model == model);
            SimpleShadows.Pair known = index >= 0 ? list.Pairs[index] : default;
            if (known.shadow != null && known.points == model.vertexCount) return known.shadow;

            SimplerShape simple = Simplify(model, triangles);
            Mesh shadow = known.shadow != null ? known.shadow : new Mesh();
            shadow.Clear();
            shadow.name = "Shadow of " + model.name; // Not "Character_...", because BuildWalk looks for people by that name.
            shadow.SetVertices(simple.Points);
            shadow.SetTriangles(simple.Corners, 0);
            shadow.RecalculateNormals(); // The shader pulls a shadow a little away from its own surface.
            shadow.RecalculateBounds();
            if (known.shadow == null) AssetDatabase.AddObjectToAsset(shadow, list);

            var made = new SimpleShadows.Pair { model = model, shadow = shadow, points = model.vertexCount };
            if (index >= 0) list.Pairs[index] = made;
            else list.Pairs.Add(made);
            EditorUtility.SetDirty(shadow);
            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssetIfDirty(list);
            return shadow;
        }

        internal static SimplerShape Simplify(Mesh model, int triangles)
        {
            // Models aren't readable for the game, which saves memory. This way the Editor can read them anyway.
            using (Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(model))
            {
                Mesh.MeshData data = all[0];
                using (var points = new NativeArray<Vector3>(data.vertexCount, Allocator.TempJob))
                {
                    data.GetVertices(points);
                    var corners = new List<int>();
                    for (int part = 0; part < data.subMeshCount; part++)
                    {
                        using (var indices = new NativeArray<int>(data.GetSubMesh(part).indexCount, Allocator.TempJob))
                        {
                            data.GetIndices(indices, part);
                            corners.AddRange(indices.ToArray());
                        }
                    }
                    return SimplerShape.Of(points.ToArray(), corners, triangles, ShadowMoves, SmallestPiece);
                }
            }
        }
    }
}
