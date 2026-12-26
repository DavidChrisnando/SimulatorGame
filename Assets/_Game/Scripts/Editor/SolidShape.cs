using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// A model made of simple pieces that all take their colour from one small picture, so a phone draws it in one go. HouseShapes and
    /// VehicleShapes put them together. In metres, and the front faces Z minus or, for vehicles, X minus.
    /// </summary>
    public sealed class SolidShape
    {
        private const string Folder = "Assets/_Game/Art/Placeholder";
        private const float SoftBelow = 0.62f; // Faces that meet at less than about 50 degrees look like one round surface.

        /// <summary>The order of Colours. Add new ones at the end.</summary>
        public enum Tone
        {
            Tile, TileDark, TileLight, Ridge, Eave,
            HouseWall, HouseBase, Trim, Door, DoorDark, Shutter, ShutterDark, Glass, GlassLight, PorchFloor, PorchLine,
            WarungWall, WarungBase, Wood, WoodDark, WoodLight, Inside, Bamboo, BambooDark,
            Teal, TealDark, Cream, Red, RedDark, Yellow, Orange, Green, GreenLight, Leaf, LeafDark, LeafLight, Pot, Blue, Pink, Brown,
            Rubber, Seat, Chrome, Steel, Lamp, TailLamp, White, WhiteShade, Carton, CartonDark
        }

        private static readonly Color32[] Colours =
        {
            Hex(0xBE5F3F), Hex(0xAF5437), Hex(0xCB6E4B), Hex(0x9C4830), Hex(0x6B4630),
            Hex(0xC9D9BD), Hex(0x8AA287), Hex(0xF1EBDD), Hex(0x8A5836), Hex(0x6B4229), Hex(0x3F7D5E), Hex(0x33664C), Hex(0x3C5560), Hex(0x6F93A0), Hex(0xCDB391), Hex(0xB2977A),
            Hex(0xEBC46C), Hex(0xA9744A), Hex(0x8F6140), Hex(0x65432C), Hex(0xB98256), Hex(0x6E4E36), Hex(0xCDB06C), Hex(0x9A8150),
            Hex(0x2F8E9E), Hex(0x24707E), Hex(0xF4E9D2), Hex(0xCC4F45), Hex(0xA63C36), Hex(0xEDBE4C), Hex(0xE0893E), Hex(0x59A45C), Hex(0x9CC65B), Hex(0x47803D), Hex(0x376A36), Hex(0x6B9C4B), Hex(0xBC6B47), Hex(0x3F78B5), Hex(0xE08C9A), Hex(0x7B4A2E),
            Hex(0x2B2A2F), Hex(0x3A3338), Hex(0xC4C8CB), Hex(0x8F959B), Hex(0xFFF2C4), Hex(0xB8322F), Hex(0xEFECE3), Hex(0xD6D1C5), Hex(0xC79A62), Hex(0xA87C49)
        };

        public readonly List<Vector3> Points = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<int> Tones = new List<int>();
        public readonly List<float> Sways = new List<float>();
        private readonly Chance chance;
        private Vector3 place;
        private float cos = 1f, sin;

        public SolidShape(int seed = 1) => chance = new Chance(seed);

        public int Triangles => Points.Count / 3;

        /// <summary>
        /// How far the wind moves a point of the next pieces, in metres, by its place before At turns it. It must be 0 where the piece
        /// is fixed, and one rule for everything that hangs together, or gaps open. Without a rule nothing moves.
        /// </summary>
        public Func<Vector3, float> Sway { get; set; }

        public Color32 ColourOf(int point) => Colours[Tones[point]];

        /// <summary>The next pieces are placed around this point, turned like an object in the scene.</summary>
        public SolidShape At(Vector3 position = default, float degrees = 0f)
        {
            place = position;
            cos = (float)Math.Cos(degrees * Math.PI / 180);
            sin = (float)Math.Sin(degrees * Math.PI / 180);
            return this;
        }

        private Vector3 Placed(Vector3 p) => place + Turned(p);

        private Vector3 Turned(Vector3 p) => new Vector3(p.x * cos + p.z * sin, p.y, p.z * cos - p.x * sin);

        private Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name };
            Fill(mesh);
            return mesh;
        }

        /// <summary>Puts the shape into an empty mesh.</summary>
        internal void Fill(Mesh mesh)
        {
            // Corners with the same place, light and colour are kept once, which makes the file and the work for a phone smaller.
            var known = new Dictionary<(Vector3, Vector3, int, float), int>();
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var places = new List<Vector2>();
            var sways = new List<float>();
            var corners = new int[Points.Count];
            Vector3[] soft = SoftNormals();
            for (int i = 0; i < corners.Length; i++)
            {
                var key = (Points[i], soft[i], Tones[i], Sways[i]);
                if (!known.TryGetValue(key, out corners[i]))
                {
                    known.Add(key, corners[i] = points.Count);
                    points.Add(Points[i]);
                    normals.Add(soft[i]);
                    places.Add(new Vector2((Tones[i] + 0.5f) / Colours.Length, 0.5f));
                    sways.Add(Sways[i]);
                }
            }
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, places);
            mesh.SetTriangles(corners, 0);
            WriteSway(mesh, sways);
        }

        /// <summary>Lets the light run around soft edges. Big faces count more, so they still look flat.</summary>
        public Vector3[] SoftNormals()
        {
            (int, int, int) Key(Vector3 p) => ((int)Math.Round(p.x * 2000), (int)Math.Round(p.y * 2000), (int)Math.Round(p.z * 2000));
            var around = new Dictionary<(int, int, int), List<int>>();
            for (int i = 0; i < Points.Count; i++)
            {
                if (!around.TryGetValue(Key(Points[i]), out List<int> same)) around.Add(Key(Points[i]), same = new List<int>());
                same.Add(i);
            }
            var soft = new Vector3[Points.Count];
            for (int i = 0; i < soft.Length; i++)
            {
                var sum = new Vector3(0f, 0f, 0f);
                foreach (int other in around[Key(Points[i])])
                {
                    if (Vector3.Dot(Normals[i], Normals[other]) < SoftBelow) continue;
                    int first = other / 3 * 3;
                    sum += Vector3.Cross(Points[first + 1] - Points[first], Points[first + 2] - Points[first]);
                }
                soft[i] = Unit(sum);
            }
            return soft;
        }

        /// <summary>Made once, like the street. From then on the file is used, so delete it after changing the shapes.</summary>
        public static Mesh Load(string name, Func<SolidShape> make)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
            {
                if (mesh.HasVertexAttribute(SwayPlace)) return mesh;
                SolidShape shape = make();
                AddSway(mesh, shape.Points, shape.Sways);
                return mesh;
            }
            mesh = make().ToMesh(name);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        // The same place in the mesh as in CozyWind.hlsl, with a mark that no other model has.
        internal const VertexAttribute SwayPlace = VertexAttribute.TexCoord3;
        internal const int SwayUv = 3;
        private const float SwayMark = 2f;

        /// <summary>Keeps in the mesh how far the wind moves each point. A mesh that stands still gets nothing.</summary>
        internal static void WriteSway(Mesh mesh, List<float> sways)
        {
            if (sways.Any(sway => sway > 0f)) mesh.SetUVs(SwayUv, sways.Select(sway => new Vector2(sway, SwayMark)).ToList());
        }

        /// <summary>
        /// Adds the wind to a mesh that was saved before there was any, once. Everything else in the file stays. If someone changed
        /// its shape by hand, it stays as it is and doesn't move.
        /// </summary>
        internal static void AddSway(Mesh saved, List<Vector3> points, List<float> sways)
        {
            if (!saved.isReadable || saved.HasVertexAttribute(SwayPlace) || !sways.Any(sway => sway > 0f)) return;
            (int, int, int) Key(Vector3 p) => ((int)Math.Round(p.x * 2000), (int)Math.Round(p.y * 2000), (int)Math.Round(p.z * 2000));
            var known = new Dictionary<(int, int, int), float>();
            for (int i = 0; i < points.Count; i++)
            {
                known.TryGetValue(Key(points[i]), out float most);
                known[Key(points[i])] = Math.Max(most, sways[i]);
            }
            var found = new List<float>();
            foreach (Vector3 point in saved.vertices)
            {
                if (!known.TryGetValue(Key(point), out float sway))
                {
                    Debug.Log($"{saved.name} has another shape than the code makes, so it doesn't move in the wind. Delete its file to make it again.");
                    return;
                }
                found.Add(sway);
            }
            WriteSway(saved, found);
            EditorUtility.SetDirty(saved);
            AssetDatabase.SaveAssetIfDirty(saved);
        }

        /// <summary>One pixel for each colour.</summary>
        public static Texture2D LoadColours()
        {
            string path = $"{Folder}/House picture.asset";
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (picture != null) return picture;
            picture = new Texture2D(Colours.Length, 1, TextureFormat.RGBA32, false)
            {
                name = "House picture", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            picture.SetPixels32(Colours);
            picture.Apply();
            AssetDatabase.CreateAsset(picture, path);
            return picture;
        }

        // ----- Pieces -----

        public void Triangle(Tone tone, Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
        {
            float swayA = Sway?.Invoke(a) ?? 0f, swayB = Sway?.Invoke(b) ?? 0f, swayC = Sway?.Invoke(c) ?? 0f;
            a = Placed(a);
            b = Placed(b);
            c = Placed(c);
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(normal, Turned(outwards)) < 0f)
            {
                (b, c) = (c, b);
                (swayB, swayC) = (swayC, swayB);
                normal = -normal;
            }
            normal = Unit(normal);
            Points.Add(a);
            Points.Add(b);
            Points.Add(c);
            Sways.Add(swayA);
            Sways.Add(swayB);
            Sways.Add(swayC);
            for (int i = 0; i < 3; i++)
            {
                Normals.Add(normal);
                Tones.Add((int)tone);
            }
        }

        public void Quad(Tone tone, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outwards)
        {
            Triangle(tone, a, b, c, outwards);
            Triangle(tone, a, c, d, outwards);
        }

        /// <summary>A thin sheet that can be seen from both sides.</summary>
        public void Sheet(Tone tone, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a) + Vector3.Cross(c - a, d - a);
            Quad(tone, a, b, c, d, normal);
            Quad(tone, a, b, c, d, -normal);
        }

        /// <summary>A plain box by the middle of its base, for small and hidden things. Without a bottom.</summary>
        public void Box(Tone tone, Vector3 foot, Vector3 size, bool hasBottom = false)
        {
            float x = size.x * 0.5f, z = size.z * 0.5f;
            Vector3 P(int a, int h, int c) => foot + new Vector3(a * x, h * size.y, c * z);
            Quad(tone, P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), Vector3.up);
            Quad(tone, P(-1, 0, -1), P(-1, 1, -1), P(1, 1, -1), P(1, 0, -1), Vector3.back);
            Quad(tone, P(-1, 0, 1), P(-1, 1, 1), P(1, 1, 1), P(1, 0, 1), Vector3.forward);
            Quad(tone, P(-1, 0, -1), P(-1, 1, -1), P(-1, 1, 1), P(-1, 0, 1), Vector3.left);
            Quad(tone, P(1, 0, -1), P(1, 1, -1), P(1, 1, 1), P(1, 0, 1), Vector3.right);
            if (hasBottom) Quad(tone, P(-1, 0, -1), P(-1, 0, 1), P(1, 0, 1), P(1, 0, -1), Vector3.down);
        }

        /// <summary>Only the front of a flat part, such as a panel in a door. By the middle of its lower edge, facing Z minus.</summary>
        public void Panel(Tone tone, Vector3 foot, float width, float height)
        {
            Vector3 side = Vector3.right * (width * 0.5f), up = Vector3.up * height;
            Quad(tone, foot - side, foot - side + up, foot + side + up, foot + side, Vector3.back);
        }

        /// <summary>A box with soft edges, by the middle of its base. Its bottom edge is sharp and open.</summary>
        public void Soft(Tone tone, Vector3 foot, Vector3 size, float edge)
        {
            float x = size.x * 0.5f, z = size.z * 0.5f;
            Vector3[] Ring(float height, float smaller)
            {
                float a = x - smaller, c = z - smaller, cut = edge * 0.7f;
                return new[]
                {
                    foot + new Vector3(-a + cut, height, -c), foot + new Vector3(a - cut, height, -c), foot + new Vector3(a, height, -c + cut), foot + new Vector3(a, height, c - cut),
                    foot + new Vector3(a - cut, height, c), foot + new Vector3(-a + cut, height, c), foot + new Vector3(-a, height, c - cut), foot + new Vector3(-a, height, -c + cut)
                };
            }
            Vector3[] low = Ring(0f, 0f), high = Ring(size.y - edge, 0f), top = Ring(size.y, edge);
            Skin(tone, low, high, foot);
            Skin(tone, high, top, foot);
            for (int i = 1; i < 7; i++) Triangle(tone, top[0], top[i], top[i + 1], Vector3.up);
        }

        /// <summary>The surface between two rings around the same middle.</summary>
        private void Skin(Tone tone, Vector3[] from, Vector3[] to, Vector3 middle)
        {
            for (int i = 0; i < from.Length; i++)
            {
                int next = (i + 1) % from.Length;
                Vector3 outwards = (from[i] + from[next] + to[i] + to[next]) * 0.25f - middle;
                outwards.y = Math.Max(0f, to[i].y - from[i].y) * 0.001f + outwards.y * 0.001f;
                Quad(tone, from[i], to[i], to[next], from[next], outwards);
            }
        }

        /// <summary>A round bar, wheel, tin or cone between any two points.</summary>
        public void Rod(Tone tone, Vector3 from, Vector3 to, float fromRadius, float toRadius, int corners, bool hasStart = false, bool hasEnd = true)
        {
            Vector3 along = Unit(to - from);
            Vector3 side = Unit(Vector3.Cross(along, Math.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up)), other = Vector3.Cross(along, side);
            for (int i = 0; i < corners; i++)
            {
                double a = 2 * Math.PI * i / corners, b = 2 * Math.PI * (i + 1) / corners;
                Vector3 first = side * (float)Math.Cos(a) + other * (float)Math.Sin(a), second = side * (float)Math.Cos(b) + other * (float)Math.Sin(b);
                Quad(tone, from + first * fromRadius, to + first * toRadius, to + second * toRadius, from + second * fromRadius, first + second);
                if (hasEnd) Triangle(tone, to, to + first * toRadius, to + second * toRadius, along);
                if (hasStart) Triangle(tone, from, from + first * fromRadius, from + second * fromRadius, -along);
            }
        }

        /// <summary>A square bar between two points. Its width is level.</summary>
        public void Bar(Tone tone, Vector3 from, Vector3 to, float width, float height, bool hasEnds = true)
        {
            Vector3 along = Unit(to - from);
            Vector3 side = Unit(Vector3.Cross(along, Math.Abs(along.y) > 0.9f ? Vector3.forward : Vector3.up)) * (width * 0.5f), up = Unit(Vector3.Cross(side, along)) * (height * 0.5f);
            Quad(tone, from - side + up, from + side + up, to + side + up, to - side + up, up);
            Quad(tone, from - side - up, from + side - up, to + side - up, to - side - up, -up);
            Quad(tone, from + side - up, from + side + up, to + side + up, to + side - up, side);
            Quad(tone, from - side - up, from - side + up, to - side + up, to - side - up, -side);
            if (!hasEnds) return;
            Quad(tone, from - side - up, from - side + up, from + side + up, from + side - up, -along);
            Quad(tone, to - side - up, to - side + up, to + side + up, to + side - up, along);
        }

        /// <summary>A ball with flat rows, stretched to this size. It has no hidden point at the bottom.</summary>
        public void Ball(Tone tone, Vector3 middle, Vector3 size, int corners = 8, int rows = 4)
        {
            Vector3 On(int row, int corner)
            {
                double down = Math.PI * row / rows, way = 2 * Math.PI * (corner + row * 0.5) / corners;
                return new Vector3((float)(Math.Sin(down) * Math.Cos(way)) * size.x, (float)Math.Cos(down) * size.y, (float)(Math.Sin(down) * Math.Sin(way)) * size.z) * 0.5f;
            }
            for (int row = 0; row < rows; row++)
            {
                for (int i = 0; i < corners; i++)
                {
                    Vector3 a = On(row, i), b = On(row, i + 1), c = On(row + 1, i), d = On(row + 1, i + 1);
                    if (row > 0) Triangle(tone, middle + a, middle + b, middle + c, a + b + c);
                    if (row < rows - 1) Triangle(tone, middle + b, middle + c, middle + d, b + c + d);
                }
            }
        }

        /// <summary>
        /// A body cut out along its side view, such as a car's: the outline has x along the car and y up, and goes around once. The half
        /// width may change with the height, and the edges at both sides are soft.
        /// </summary>
        public void Body(Tone tone, Vector2[] outline, Func<float, float> halfWidth, float edge)
        {
            var middle = new Vector2(outline.Average(p => p.x), outline.Average(p => p.y));
            Vector3 On(int i, int side, bool isInner)
            {
                Vector2 p = outline[i % outline.Length];
                float x = p.x - middle.x, y = p.y - middle.y, length = (float)Math.Sqrt(x * x + y * y);
                float part = isInner ? 1f - edge * 1.2f / length : 1f;
                return new Vector3(middle.x + x * part, middle.y + y * part, side * (halfWidth(p.y) - (isInner ? 0f : edge)));
            }
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 p = outline[i], q = outline[(i + 1) % outline.Length];
                var outwards = new Vector3((p.x + q.x) * 0.5f - middle.x, (p.y + q.y) * 0.5f - middle.y, 0f);
                Quad(tone, On(i, -1, false), On(i, 1, false), On(i + 1, 1, false), On(i + 1, -1, false), outwards);
                foreach (int side in new[] { -1, 1 })
                {
                    Quad(tone, On(i, side, false), On(i, side, true), On(i + 1, side, true), On(i + 1, side, false), outwards * 0.3f + new Vector3(0f, 0f, side));
                    if (i > 0 && i < outline.Length - 1) Triangle(tone, On(0, side, true), On(i, side, true), On(i + 1, side, true), new Vector3(0f, 0f, side));
                }
            }
        }

        /// <summary>A flat picture on both sides of a Body, such as a window or the dark place around a wheel.</summary>
        public void OnBothSides(Tone tone, Vector2[] outline, Func<float, float> halfWidth, float over = 0.008f)
        {
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 On(Vector2 p) => new Vector3(p.x, p.y, side * (halfWidth(p.y) + over));
                for (int i = 1; i < outline.Length - 1; i++) Triangle(tone, On(outline[0]), On(outline[i]), On(outline[i + 1]), new Vector3(0f, 0f, side));
            }
        }

        /// <summary>
        /// One slope of a tiled roof: rows of tiles that lie over each other, in three close colours. Its lower edge goes from a to b, and
        /// its upper edge from c (above a) to d (above b).
        /// </summary>
        public void Tiles(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int rows, float tile)
        {
            const float thick = 0.055f;
            Vector3 up = Unit(Vector3.Cross(d - a, b - a) + Vector3.Cross(d - c, b - a));
            if (up.y < 0f) up = -up;
            Vector3 down = Unit((a - c) + (b - d));
            for (int row = 0; row < rows; row++)
            {
                float low = row / (float)rows, high = (row + 1f) / rows;
                Vector3 west = Vector3.Lerp(a, c, low), east = Vector3.Lerp(b, d, low), nextWest = Vector3.Lerp(a, c, high), nextEast = Vector3.Lerp(b, d, high);
                float length = (float)Math.Sqrt(Math.Max((east - west).sqrMagnitude, (nextEast - nextWest).sqrMagnitude));
                int count = Math.Max(1, (int)Math.Round(length / tile));
                Tone Pick()
                {
                    float pick = chance.Next();
                    return pick < 0.66f ? Tone.Tile : pick < 0.85f ? Tone.TileDark : Tone.TileLight;
                }
                // Neighbours with the same colour are one piece.
                int from = 0;
                Tone tone = Pick();
                for (int i = 1; i <= count; i++)
                {
                    Tone next = Pick();
                    if (i < count && next == tone) continue;
                    float p = from / (float)count, q = i / (float)count;
                    Vector3 lowWest = Vector3.Lerp(west, east, p) + up * thick, lowEast = Vector3.Lerp(west, east, q) + up * thick;
                    Quad(tone, lowWest, lowEast, Vector3.Lerp(nextWest, nextEast, q), Vector3.Lerp(nextWest, nextEast, p), up);
                    from = i;
                    tone = next;
                }
                Vector3 under = row == 0 ? up * -0.05f : new Vector3(0f, 0f, 0f);
                Quad(Tone.Ridge, west + under, west + up * thick, east + up * thick, east + under, down);
            }
            Quad(Tone.Eave, a - up * 0.05f, b - up * 0.05f, d - up * 0.05f, c - up * 0.05f, -up);
        }

        /// <summary>A clay pot with a round plant, or one with long leaves.</summary>
        public void PottedPlant(Vector3 foot, float size, Tone pot, bool hasLongLeaves, Tone flower = Tone.Leaf)
        {
            Rod(pot, foot, foot + Vector3.up * size * 0.42f, size * 0.2f, size * 0.28f, 7);
            Vector3 top = foot + Vector3.up * size * 0.42f;
            if (hasLongLeaves)
            {
                Sway = p => 0.07f * Distance(p, top);
                for (int i = 0; i < 7; i++)
                {
                    double way = i * 2.4 + 0.3;
                    var side = new Vector3((float)Math.Cos(way), 0f, (float)Math.Sin(way));
                    Vector3 across = new Vector3(-side.z, 0f, side.x) * size * 0.09f;
                    Vector3 middle = top + side * size * (0.16f + i * 0.02f) + Vector3.up * size * (0.62f - i * 0.05f), tip = top + side * size * (0.36f + i * 0.03f) + Vector3.up * size * (0.7f - i * 0.09f);
                    Tone leaf = i % 3 == 0 ? Tone.LeafLight : i % 3 == 1 ? Tone.Leaf : Tone.LeafDark;
                    Sheet(leaf, top, middle + across, tip, middle - across);
                }
                Sway = null;
                return;
            }
            Sway = p => 0.05f * Math.Max(0f, p.y - top.y);
            Ball(Tone.Leaf, top + Vector3.up * size * 0.28f, new Vector3(size * 0.78f, size * 0.66f, size * 0.78f), 7);
            for (int i = 0; i < (flower == Tone.Leaf ? 0 : 5); i++)
            {
                double way = i * 1.257 + 0.5;
                Ball(flower, top + new Vector3((float)Math.Cos(way) * size * 0.27f, size * (0.42f + i % 2 * 0.1f), (float)Math.Sin(way) * size * 0.27f), Vector3.one * size * 0.19f, 4, 2);
            }
            Sway = null;
        }

        public static float Distance(Vector3 a, Vector3 b) => (float)Math.Sqrt((a - b).sqrMagnitude);

        public static Vector3 Unit(Vector3 way) => way * (float)(1.0 / Math.Sqrt(way.sqrMagnitude)); // Vector3.normalized gives nothing for tiny ones.

        private static Color32 Hex(int colour) => new Color32((byte)(colour >> 16), (byte)(colour >> 8), (byte)colour, 255);

        /// <summary>Looks random, but gives the same model on every computer.</summary>
        private sealed class Chance
        {
            private uint state;

            public Chance(int seed) => state = (uint)seed * 2654435761u + 1u;

            /// <summary>From 0 to 1.</summary>
            public float Next()
            {
                unchecked
                {
                    state = state * 1664525u + 1013904223u;
                    return (state >> 8) / 16777216f;
                }
            }
        }
    }
}
