using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// A mesh for the shader Living Things: triangles with the numbers that say which animal and which part of it each point is.
    /// AnimalShapes and TrafficShapes fill it. The numbers mean the same as in LivingThings.hlsl. The front of an animal is Z plus.
    /// </summary>
    public sealed class LivingShape
    {
        public const float Dove = 1f, Swallow = 2f, Egret = 3f, Flock = 4f, Chicken = 5f, Chick = 6f, Cat = 7f, Gecko = 8f, Dragonfly = 9f, Vehicle = 10f;

        public const float Body = 0f, Head = 1f, Wing = 2f, Leg = 3f, Tail = 4f, Spot = 5f, Wheel = 6f, Lamp = 7f, Glow = 8f;

        private const string Folder = "Assets/_Game/Art/Lighting";

        public readonly List<Vector3> Points = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<Color32> Colours = new List<Color32>();
        public readonly List<Vector4> Homes = new List<Vector4>();
        public readonly List<Vector4> Owns = new List<Vector4>();
        public readonly List<Vector4> Mores = new List<Vector4>();
        public readonly List<int> Corners = new List<int>();
        /// <summary>Everywhere the shader may move something. Unity leaves the mesh out only while all of this is out of the picture.</summary>
        public Bounds Room;

        // These stay the same for all pieces until they are changed.
        public Vector4 Home;
        public float Own;
        public float Part;
        public Vector2 Pull;
        public Vector4 More;
        /// <summary>How much of the sun it gets, from 0 to 255. 0 is for something under a roof.</summary>
        public byte Sun = 255;

        public int Triangles => Corners.Count / 3;

        /// <summary>The next pieces are this part of the same animal.</summary>
        public LivingShape As(float part, Vector4 more = default, Vector2 pull = default)
        {
            Part = part;
            More = more;
            Pull = pull;
            return this;
        }

        public int Point(Vector3 point, Vector3 normal, Color32 colour, Vector4 more, Vector2 pull)
        {
            Points.Add(point);
            Normals.Add(Unit(normal));
            Colours.Add(new Color32(colour.r, colour.g, colour.b, colour.a == 255 ? Sun : colour.a));
            Homes.Add(Home);
            Owns.Add(new Vector4(Own, Part, pull.x, pull.y));
            Mores.Add(more);
            return Points.Count - 1;
        }

        public int Point(Vector3 point, Vector3 normal, Color32 colour) => Point(point, normal, colour, More, Pull);

        public void Triangle(Color32 colour, Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
        {
            Vector3 normal = Vector3.Cross((b - a) * 100f, (c - a) * 100f); // Tiny triangles would give nothing.
            if (Vector3.Dot(normal, outwards) < 0f) normal = normal * -1f;
            Join(Point(a, normal, colour), Point(b, normal, colour), Point(c, normal, colour));
        }

        public void Quad(Color32 colour, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outwards)
        {
            Triangle(colour, a, b, c, outwards);
            Triangle(colour, a, c, d, outwards);
        }

        public void Join(int a, int b, int c)
        {
            Corners.Add(a);
            Corners.Add(b);
            Corners.Add(c);
        }

        /// <summary>One slice through a round body. Its middle is on the line from the tail to the head.</summary>
        public struct Ring
        {
            public Vector3 Middle;
            public float Wide;
            public float High;

            public Ring(float z, float y, float wide, float high, float x = 0f)
            {
                Middle = new Vector3(x, y, z);
                Wide = wide;
                High = high;
            }
        }

        /// <summary>
        /// A smooth body through these slices, from back to front. The slices stand upright, so it must not bend more than about
        /// 60 degrees. paint gets how far along it is, from 0 to 1, and where a point is from below (-1) to above (1).
        /// </summary>
        public void Round(Ring[] rings, int corners, Func<float, float, Color32> paint, Func<float, Vector4> more = null)
        {
            int first = Points.Count;
            for (int r = 0; r < rings.Length; r++)
            {
                Ring before = rings[Math.Max(r - 1, 0)], after = rings[Math.Min(r + 1, rings.Length - 1)];
                Vector3 axis = Unit(after.Middle - before.Middle);
                float length = (float)Math.Sqrt((after.Middle - before.Middle).sqrMagnitude);
                for (int i = 0; i < corners; i++)
                {
                    double turn = Math.PI * 2 * (i + 0.5) / corners;
                    float sin = (float)Math.Sin(turn), cos = (float)Math.Cos(turn);
                    Vector3 point = rings[r].Middle + new Vector3(sin * rings[r].Wide, cos * rings[r].High, 0f);
                    // Outwards, and leaning to the end where the body gets thinner.
                    Vector3 outwards = Unit(new Vector3(sin / Math.Max(rings[r].Wide, 0.004f), cos / Math.Max(rings[r].High, 0.004f), 0f));
                    float thinner = Math.Abs(sin) * (before.Wide - after.Wide) + Math.Abs(cos) * (before.High - after.High);
                    Vector3 normal = outwards - axis * Vector3.Dot(outwards, axis) + axis * (thinner / Math.Max(length, 0.001f));
                    if (r == 0) normal = normal * 0.5f - axis;
                    if (r == rings.Length - 1) normal = normal * 0.5f + axis;
                    float part = r / (float)(rings.Length - 1);
                    Point(point, normal, paint(part, cos), more != null ? more(part) : More, Pull);
                }
            }
            for (int r = 0; r < rings.Length - 1; r++)
            {
                for (int i = 0; i < corners; i++)
                {
                    int a = first + r * corners + i, b = first + r * corners + (i + 1) % corners;
                    Join(a, a + corners, b + corners);
                    Join(a, b + corners, b);
                }
            }
            // The ends are closed, unless they are only a tip.
            foreach (int r in new[] { 0, rings.Length - 1 })
            {
                if (rings[r].Wide < 0.006f) continue;
                for (int i = 1; i < corners - 1; i++) Join(first + r * corners, first + r * corners + i, first + r * corners + i + 1);
            }
        }

        /// <summary>A small thing between two points, such as a leg: three sides and no ends.</summary>
        public void Stick(Color32 colour, Vector3 from, Vector3 to, float fromRadius, float toRadius)
        {
            Vector3 along = Unit(to - from);
            Vector3 side = Unit(Vector3.Cross(along, Math.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up)), other = Vector3.Cross(along, side);
            int first = Points.Count;
            for (int i = 0; i < 3; i++)
            {
                double turn = Math.PI * 2 * i / 3;
                Vector3 outwards = side * (float)Math.Cos(turn) + other * (float)Math.Sin(turn);
                Point(from + outwards * fromRadius, outwards, colour);
                Point(to + outwards * toRadius, outwards, colour);
            }
            for (int i = 0; i < 3; i++)
            {
                int a = first + i * 2, b = first + (i + 1) % 3 * 2;
                Join(a, a + 1, b + 1);
                Join(a, b + 1, b);
            }
        }

        /// <summary>A flat patch that is strong in the middle and ends softly: a shadow or the light of a lamp on the ground.</summary>
        public void Soft(Color32 colour, Vector3 middle, float halfX, float halfZ, bool isGlow = false)
        {
            As(isGlow ? Glow : Spot);
            var corners = new int[4];
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -1f : 1f, z = i % 2 == 0 ? -1f : 1f;
                corners[i] = Point(middle + new Vector3(x * halfX, 0f, z * halfZ), Vector3.up, colour, default, new Vector2(x, z));
            }
            Join(corners[0], corners[1], corners[3]);
            Join(corners[0], corners[3], corners[2]);
        }

        /// <summary>Made once. From then on the file is used, so delete it after changing the shapes.</summary>
        public static Mesh Load(string name, Func<LivingShape> make)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            mesh = make().ToMesh(name);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(Points);
            mesh.SetNormals(Normals);
            mesh.SetColors(Colours);
            mesh.SetUVs(0, Homes);
            mesh.SetUVs(1, Owns);
            mesh.SetUVs(2, Mores);
            mesh.SetTriangles(Corners, 0);
            mesh.bounds = Room;
            return mesh;
        }

        public static Color32 Hex(int colour) => new Color32((byte)(colour >> 16), (byte)(colour >> 8), (byte)colour, 255);

        public static Vector3 Unit(Vector3 way)
        {
            double length = Math.Sqrt(way.sqrMagnitude);
            return length < 1e-9 ? Vector3.up : way * (float)(1.0 / length);
        }
    }
}
