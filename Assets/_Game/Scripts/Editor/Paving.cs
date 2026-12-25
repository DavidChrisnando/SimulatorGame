using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Flat stones for the ground, made as one mesh so that a phone draws them in one go. They are laid from one pattern for the
    /// whole plot, so two areas next to each other fit together.
    /// </summary>
    public static class Paving
    {
        public const float StoneLength = 0.4f; // Along the street.
        public const float RowDepth = 0.4f; // The south and north sides of every area must be a whole number of these.

        private const float Joint = 0.018f; // Half of the gap between two stones.
        private const float Top = 0.03f; // Above the soil, which ends at 2 cm, and below the carpet, which ends at 3.5 cm.
        private const float JointTop = 0.025f;
        private const string Folder = "Assets/_Game/Art/Placeholder";

        // Jiliani's grey (Semen) and two tones close to it. The last one is for the joints.
        private static readonly Color32[] Colours =
        {
            new Color32(0xBD, 0xB7, 0xAB, 255), new Color32(0xB0, 0xAA, 0x9E, 255), new Color32(0xC6, 0xC0, 0xB3, 255), new Color32(0xA0, 0x98, 0x89, 255)
        };

        private static int JointColour => Colours.Length - 1;

        /// <summary>Made once, like the colours. From then on the file is used, so delete it after changing the areas.</summary>
        public static Mesh Load(string name, params Rect[] areas)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            mesh = Make(areas);
            mesh.name = name;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>One pixel for each colour.</summary>
        public static Texture2D LoadColours()
        {
            string path = $"{Folder}/Paving colours.asset";
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (picture != null) return picture;
            picture = new Texture2D(Colours.Length, 1, TextureFormat.RGBA32, false)
            {
                name = "Paving colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            picture.SetPixels32(Colours);
            picture.Apply();
            AssetDatabase.CreateAsset(picture, path);
            return picture;
        }

        /// <param name="areas">Seen from above: x runs along the street and y goes north. They may overlap.</param>
        public static Mesh Make(params Rect[] areas)
        {
            var points = new List<Vector3>();
            var places = new List<Vector2>();
            var triangles = new List<int>();
            int firstRow = Mathf.RoundToInt(areas.Min(area => area.yMin) / RowDepth);
            int lastRow = Mathf.RoundToInt(areas.Max(area => area.yMax) / RowDepth);
            for (int row = firstRow; row < lastRow; row++)
            {
                float south = row * RowDepth;
                foreach (Vector2 piece in PiecesOf(areas, south + RowDepth * 0.5f))
                {
                    Add(piece.x, piece.y, south, south + RowDepth, JointTop, JointColour);
                    float shift = row % 2 == 0 ? 0f : StoneLength * 0.5f; // Every other row starts half a stone further.
                    for (int stone = Mathf.FloorToInt((piece.x - shift) / StoneLength); stone * StoneLength + shift < piece.y; stone++)
                    {
                        float west = Mathf.Max(stone * StoneLength + shift, piece.x) + Joint;
                        float east = Mathf.Min((stone + 1) * StoneLength + shift, piece.y) - Joint;
                        if (east - west > Joint) Add(west, east, south + Joint, south + RowDepth - Joint, Top, ToneOf(stone, row));
                    }
                }
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetNormals(Enumerable.Repeat(Vector3.up, points.Count).ToList());
            mesh.SetUVs(0, places);
            mesh.SetTriangles(triangles, 0);
            return mesh;

            void Add(float west, float east, float south, float north, float height, int colour)
            {
                int first = points.Count;
                points.Add(new Vector3(west, height, south));
                points.Add(new Vector3(west, height, north));
                points.Add(new Vector3(east, height, north));
                points.Add(new Vector3(east, height, south));
                for (int i = 0; i < 4; i++) places.Add(new Vector2((colour + 0.5f) / Colours.Length, 0.5f));
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        }

        /// <summary>Where one row is paved, from west to east. Areas that touch become one piece.</summary>
        private static List<Vector2> PiecesOf(Rect[] areas, float z)
        {
            var pieces = new List<Vector2>();
            foreach (Rect area in areas.Where(area => area.yMin < z && area.yMax > z).OrderBy(area => area.xMin))
            {
                int last = pieces.Count - 1;
                if (last >= 0 && area.xMin <= pieces[last].y + 0.001f) pieces[last] = new Vector2(pieces[last].x, Mathf.Max(pieces[last].y, area.xMax));
                else pieces.Add(new Vector2(area.xMin, area.xMax));
            }
            return pieces;
        }

        /// <summary>Looks random, but the same stone always gets the same tone.</summary>
        private static int ToneOf(int stone, int row)
        {
            unchecked
            {
                uint mix = (uint)(stone * 374761393 + row * 668265263);
                mix = (mix ^ (mix >> 13)) * 1274126177u;
                return (int)((mix ^ (mix >> 16)) % (uint)JointColour);
            }
        }
    }
}
