using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.EditorTools
{
    // Lighter shadows of things that never move. A phone draws everything with a shadow twice, and the shadow needs no colours,
    // window frames or flowers. The models themselves are only read, never changed.
    public static partial class NeighbourhoodGenerator
    {
        private const string VillageList = "Village shadows";
        private const string ThingList = "Thing shadows";

        // How far a shadow may differ from its model, in metres. One dot of the shadow picture on a phone is about 5 cm.
        private const float NearShadow = 0.02f; // The owner stands beside it.
        private const float LowShadow = 0.03f; // Thin and low things along the street.
        private const float FarShadow = 0.05f; // Houses and trees.
        private const float SunDots = 0.02f; // Metres. How exactly it looks for what the sun reaches.

        /// <summary>Jiliani's models that stand around in the yard, and how far their shadow may differ.</summary>
        private static readonly (string file, float exact)[] YardShadows =
        {
            ("Prop_TerracePot_01", 0.01f), ("Prop_BroadLeafPlant_01", 0.01f), ("Furniture_Etalase_01", NearShadow), ("Furniture_Etalase_02", NearShadow), (BathroomFile, NearShadow)
        };

        /// <summary>Like SolidModel, for something that always stands in the same way.</summary>
        private static GameObject StandingModel(SceneBuilder b, string id, Transform parent, Mesh mesh, float exact)
        {
            return parent == null ? null : Standing(b, id, parent, mesh, new[] { HouseColours() }, exact);
        }

        /// <summary>
        /// A model without a shadow, and beside it a simple shape that is only a shadow. Both are in the same group, so they come and go
        /// together, and HideWhenBlocking keeps the shadow. Not for vehicles that drive or change their look. A mesh that is used more
        /// than once must always be turned in the same way, because its shadow leaves out what the sun never reaches.
        /// </summary>
        private static GameObject Standing(SceneBuilder b, string id, Transform parent, Mesh mesh, Material[] materials, float exact)
        {
            LighterShapes list = LoadList(VillageList);
            Quaternion toModel = parent != null ? Quaternion.Inverse(parent.rotation) : Quaternion.identity;
            Mesh simple = !list.Use ? mesh : Lighter(list, mesh, model => "Shadow of " + model.name,
                (model, shadow) => SimpleShadow(model, shadow, exact, DayLight.Directions().Select(way => toModel * -way).ToArray()));
            GameObject shade = b.Model(id + " shadow", parent, Vector3.zero, simple, materials);
            if (shade != null) shade.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            return b.Model(id, parent, Vector3.zero, mesh, materials, shade == null); // Whoever deletes the simple one gets the usual one back.
        }

        /// <summary>The list for JoinedParts. These things can stand turned in any way, so their shadows have every side.</summary>
        private static LighterShapes ThingShadows()
        {
            LighterShapes list = LoadList(ThingList);
            foreach ((string file, float exact) in YardShadows)
            {
                GameObject model = RoomModel(file);
                if (model == null) continue;
                Lighter(list, model.GetComponentInChildren<MeshFilter>().sharedMesh, mesh => "Shadow of " + mesh.name, (mesh, shadow) => SimpleShadow(mesh, shadow, exact, null));
            }
            Mesh ball = SmallBall.Small;
            if (list.Pairs.All(pair => pair.model != ball))
            {
                list.Pairs.Add(new LighterShapes.Pair { model = ball, lighter = SmallBall.Tiny, points = ball.vertexCount });
                EditorUtility.SetDirty(list);
                AssetDatabase.SaveAssetIfDirty(list);
            }
            return list;
        }

        /// <summary>
        /// A much simpler shape that stays inside the model or very close to it, so it never darkens the model itself. Plants keep their
        /// wind. With directions towards the sun, it also leaves out what none of them reaches: a shadow doesn't need the back of a house.
        /// </summary>
        internal static void SimpleShadow(Mesh model, Mesh shadow, float exact, IReadOnlyList<Vector3> towardsSun)
        {
            Vector3[] points;
            int[] corners;
            Vector2[] sways = null;
            using (Mesh.MeshDataArray all = MeshUtility.AcquireReadOnlyMeshData(model))
            {
                points = Read<Vector3>(all[0], (data, to) => data.GetVertices(to));
                corners = Corners(all[0]).SelectMany(part => part).ToArray();
                if (all[0].HasVertexAttribute(SolidShape.SwayPlace)) sways = Read<Vector2>(all[0], (data, to) => data.GetUVs(SolidShape.SwayUv, to));
            }
            ShadowShape(points, corners, sways, exact, towardsSun).Fill(shadow);
        }

        /// <summary>The same with only sums.</summary>
        internal static SolidShape ShadowShape(Vector3[] points, int[] corners, Vector2[] sways, float exact, IReadOnlyList<Vector3> towardsSun)
        {
            // Pieces shorter than this, such as grass and flowers, are left out: 14 cm for a pot and 30 cm for a house.
            SimplerShape simple = SimplerShape.Of(points, corners, 0, exact, 0.1f + exact * 4f);
            bool[] isLit = towardsSun != null ? SeenSides.From(towardsSun, simple.Points, simple.Corners, SunDots) : null;
            var shape = new SolidShape();
            if (sways != null) shape.Sway = p => sways[Nearest(p)].x;
            for (int i = 0; i < simple.Corners.Count; i += 3)
            {
                if (isLit != null && !isLit[i / 3]) continue;
                Vector3 a = simple.Points[simple.Corners[i]], b = simple.Points[simple.Corners[i + 1]], c = simple.Points[simple.Corners[i + 2]];
                shape.Triangle(SolidShape.Tone.Tile, a, b, c, Vector3.Cross(b - a, c - a)); // Nobody sees its colour.
            }
            return shape;

            int Nearest(Vector3 place)
            {
                int nearest = 0;
                for (int i = 1; i < points.Length; i++)
                {
                    if ((points[i] - place).sqrMagnitude < (points[nearest] - place).sqrMagnitude) nearest = i;
                }
                return nearest;
            }
        }
    }
}
