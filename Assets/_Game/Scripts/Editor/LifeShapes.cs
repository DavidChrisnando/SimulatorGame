using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The meshes of the small life around the hotel. Every point stays where it is here: the shaders in Art/Lighting move it.
    /// All homes are in metres, with x along the street and z going north.
    /// </summary>
    public static class LifeShapes
    {
        private const string Folder = "Assets/_Game/Art/Lighting";

        // The same as in SmallLife.hlsl.
        private const float Petal = 0f;
        private const float Butterfly = 1f;
        private const float Sparrow = 2f;
        private const float Shadow = 3f;

        private static readonly Color32 Brown = Hex(0x9A6B45);
        private static readonly Color32 DarkBrown = Hex(0x5F4230);
        private static readonly Color32 Cream = Hex(0xEADCC2);
        private static readonly Color32 Beak = Hex(0x3A322E);
        private static readonly Color32 SoftSpot = new Color32(0, 0, 0, 105);

        /// <summary>Triangles with the numbers that the shaders need for each point.</summary>
        public sealed class Shape
        {
            public readonly List<Vector3> Points = new List<Vector3>();
            public readonly List<Vector3> Normals = new List<Vector3>();
            public readonly List<Color32> Colours = new List<Color32>();
            public readonly List<Vector4> Homes = new List<Vector4>();
            public readonly List<Vector4> Owns = new List<Vector4>();
            /// <summary>Everywhere the shader may move something. Unity leaves the mesh out only while all of this is out of the picture.</summary>
            public Bounds Room;

            public int Triangles => Points.Count / 3;

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(Points);
                if (Normals.Count > 0) mesh.SetNormals(Normals);
                if (Colours.Count > 0) mesh.SetColors(Colours);
                mesh.SetUVs(0, Homes);
                mesh.SetUVs(1, Owns);
                mesh.SetTriangles(Enumerable.Range(0, Points.Count).ToArray(), 0);
                mesh.bounds = Room;
                return mesh;
            }
        }

        /// <summary>Made once. From then on the file is used, so delete it after changing the shapes.</summary>
        public static Mesh Load(string name, Func<Shape> make)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            mesh = make().ToMesh(name);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>Over the plants across the street, at the jasmine, and on the grass beside the plot and behind it.</summary>
        public static Shape Fireflies()
        {
            var shape = new Shape { Room = new Bounds(new Vector3(0f, 1.5f, 6f), new Vector3(44f, 5f, 34f)) };
            var homes = new[]
            {
                new Vector3(-17.6f, 1f, -4.4f), new Vector3(-14.3f, 0.9f, -4.2f), new Vector3(-11.2f, 0.7f, -3.7f), new Vector3(-6f, 0.7f, -3.7f),
                new Vector3(-4.4f, 1.1f, -4.3f), new Vector3(-2.7f, 0.6f, -3.6f), new Vector3(-0.8f, 0.6f, -3.9f), new Vector3(1.5f, 0.9f, -5.4f),
                new Vector3(3.1f, 0.9f, -4.2f), new Vector3(4.9f, 1.1f, -4.3f), new Vector3(6.6f, 0.7f, -3.6f), new Vector3(10.4f, 0.7f, -3.9f),
                new Vector3(14.4f, 1f, -4.3f), new Vector3(17.4f, 1f, -4.2f),
                new Vector3(8.2f, 0.8f, 14.8f), new Vector3(10.2f, 0.9f, 13f), new Vector3(9.4f, 0.8f, 17f), new Vector3(6.6f, 1f, 16.6f),
                new Vector3(4.4f, 1.2f, 18.3f), new Vector3(2.4f, 1f, 16.4f), new Vector3(0.4f, 1.5f, 17.8f), new Vector3(-3.4f, 1.8f, 20.6f),
                new Vector3(-6.1f, 1.6f, 18.4f), new Vector3(-10.6f, 1.8f, 20.2f), new Vector3(-15.6f, 0.9f, 11f), new Vector3(-16.8f, 1f, 14.4f),
                new Vector3(8.6f, 0.9f, 15.8f), new Vector3(7.7f, 1f, 18.4f), new Vector3(5.2f, 1.3f, 19.8f), new Vector3(-17f, 0.8f, 7.6f),
                // A few at the jasmine along the hotel's fence, where the player sees them most.
                new Vector3(-6.3f, 0.95f, 3.75f), new Vector3(-2.6f, 0.95f, 3.75f), new Vector3(3.7f, 0.95f, 3.75f), new Vector3(6f, 0.95f, 3.75f)
            };
            for (int i = 0; i < homes.Length; i++)
            {
                float own = Spread(i, homes.Length);
                Square(shape, homes[i], new Vector4(own, 0.32f + 0.2f * Mix(own), 0.45f + 0.3f * Mix(own + 0.5f), 0f));
            }
            return shape;
        }

        /// <summary>The puffs over one pot. The object itself stands on the pot.</summary>
        public static Shape Steam()
        {
            var shape = new Shape { Room = new Bounds(new Vector3(0f, 0.45f, -0.1f), new Vector3(1f, 1.4f, 1.1f)) };
            const int puffs = 5;
            for (int i = 0; i < puffs; i++) Square(shape, Vector3.zero, new Vector4((float)i / puffs, 0f, 0f, 0f));
            return shape;
        }

        /// <summary>Petals, butterflies and sparrows. The soft spots come first, so that the birds are drawn over them.</summary>
        public static Shape Daytime()
        {
            var shape = new Shape { Room = new Bounds(new Vector3(0f, 2f, 0f), new Vector3(44f, 6f, 20f)) };
            // Places in the group. SmallLife.cs decides where the group is.
            var sparrows = new[] { new Vector3(-0.34f, 0f, 0.05f), new Vector3(0.08f, 0f, -0.06f), new Vector3(0.44f, 0f, 0.08f) };
            for (int i = 0; i < sparrows.Length; i++) SoftSpotUnder(shape, sparrows[i], i * 0.5f);
            for (int i = 0; i < sparrows.Length; i++) AddSparrow(shape, sparrows[i], i * 0.5f);

            // Two at the flowers across the street and one at the pots along the hotel's fence.
            AddButterfly(shape, new Vector3(-4.6f, 0.62f, -3.05f), 0.1f, Hex(0xF7F3E6), Hex(0xE3B25A));
            AddButterfly(shape, new Vector3(4.6f, 0.62f, -3.05f), 0.45f, Hex(0x5B9BD5), Hex(0x2F5F9E));
            AddButterfly(shape, new Vector3(3.9f, 1.02f, 3.55f), 0.8f, Hex(0xF2A046), Hex(0x8C4A24));

            // White and pink, never brown like the leaves that the owner has to sweep. They fall outside the yard.
            var falls = new[]
            {
                new Vector3(-16f, 1.9f, -3.6f), new Vector3(-10.5f, 1.8f, -3.4f), new Vector3(-6f, 1.9f, -3.5f), new Vector3(-1.5f, 1.8f, -3.3f),
                new Vector3(3f, 1.9f, -3.5f), new Vector3(7.5f, 1.8f, -3.4f), new Vector3(13f, 1.9f, -3.5f),
                new Vector3(-8.5f, 2f, 3f), new Vector3(-3.5f, 1.9f, 3f), new Vector3(2.5f, 2f, 3f), new Vector3(8f, 1.9f, 3f)
            };
            for (int i = 0; i < falls.Length; i++) AddPetal(shape, falls[i], Spread(i, falls.Length), i % 3 == 1 ? Hex(0xF3A9BC) : Hex(0xFBF1DF));
            return shape;
        }

        private static void AddPetal(Shape shape, Vector3 home, float own, Color32 colour)
        {
            Vector4 place = At(home, Petal);
            var numbers = new Vector4(own, 0f, 0f, 0f);
            Vector3 back = new Vector3(0f, 0f, -0.065f), front = new Vector3(0f, 0f, 0.065f), left = new Vector3(-0.038f, 0f, 0.012f), right = new Vector3(0.038f, 0f, 0.012f);
            Triangle(shape, place, numbers, colour, back, left, front, Vector3.up);
            Triangle(shape, place, numbers, colour, back, front, right, Vector3.up);
        }

        private static void AddButterfly(Shape shape, Vector3 home, float own, Color32 front, Color32 back)
        {
            Vector4 place = At(home, Butterfly);
            for (int side = -1; side <= 1; side += 2)
            {
                var numbers = new Vector4(own, side, 0f, 0f);
                Vector3 P(float x, float z) => new Vector3(side * x, 0f, z);
                Triangle(shape, place, numbers, front, P(0f, 0.03f), P(0.12f, 0.1f), P(0.135f, 0.015f), Vector3.up);
                Triangle(shape, place, numbers, front, P(0f, 0.03f), P(0.135f, 0.015f), P(0f, -0.02f), Vector3.up);
                Triangle(shape, place, numbers, back, P(0f, -0.005f), P(0.095f, -0.02f), P(0.07f, -0.095f), Vector3.up);
            }
            var body = new Vector4(own, 0f, 0f, 0f);
            Triangle(shape, place, body, Beak, new Vector3(-0.012f, 0.008f, 0.05f), new Vector3(0.012f, 0.008f, 0.05f), new Vector3(0f, 0.008f, -0.06f), Vector3.up);
        }

        private static void AddSparrow(Shape shape, Vector3 home, float own)
        {
            Vector4 place = At(home, Sparrow);
            var body = new Vector4(own, 0f, 0f, 0f);

            // The body: rings of six corners from the tail to the neck. x: how far to the front, y: its height, z: its radius.
            var rings = new[] { new Vector3(-0.1f, 0.075f, 0.012f), new Vector3(-0.045f, 0.075f, 0.05f), new Vector3(0.025f, 0.085f, 0.06f), new Vector3(0.075f, 0.115f, 0.03f) };
            Solid(shape, place, body, rings, normal => normal.y > 0.2f ? Brown : Cream);
            var head = new[] { new Vector3(0.03f, 0.145f, 0.02f), new Vector3(0.05f, 0.148f, 0.043f), new Vector3(0.088f, 0.146f, 0.038f), new Vector3(0.108f, 0.14f, 0.012f) };
            Solid(shape, place, body, head, normal => normal.y > 0.25f ? DarkBrown : Cream);

            Vector3 tip = new Vector3(0f, 0.132f, 0.142f), top = new Vector3(0f, 0.15f, 0.1f), left = new Vector3(-0.014f, 0.134f, 0.1f), right = new Vector3(0.014f, 0.134f, 0.1f);
            Triangle(shape, place, body, Beak, top, right, tip, new Vector3(1f, 1f, 0f));
            Triangle(shape, place, body, Beak, top, left, tip, new Vector3(-1f, 1f, 0f));
            // The tail points up a little, as a sparrow holds it.
            Vector3 root = new Vector3(0f, 0.08f, -0.08f), end = new Vector3(0f, 0.115f, -0.185f), wide = new Vector3(0.024f, 0f, 0f);
            Triangle(shape, place, body, DarkBrown, root - wide * 0.6f, end - wide, end + wide, Vector3.up);
            Triangle(shape, place, body, DarkBrown, root - wide * 0.6f, end + wide, root + wide * 0.6f, Vector3.up);

            for (int side = -1; side <= 1; side += 2)
            {
                // Only the tip opens in the air. On the ground the wing lies along the body.
                Vector3 front = new Vector3(side * 0.05f, 0.115f, 0.05f), back = new Vector3(side * 0.045f, 0.1f, -0.045f), folded = new Vector3(side * 0.04f, 0.09f, -0.125f);
                Vector3 low = new Vector3(side * 0.063f, 0.075f, -0.01f);
                var up = new Vector3(side, 0.8f, 0f);
                Point(shape, place, body, DarkBrown, front, up);
                Point(shape, place, body, DarkBrown, low, up);
                Point(shape, place, new Vector4(own, side, 0f, 0f), DarkBrown, folded, up);
                Point(shape, place, body, DarkBrown, front, up);
                Point(shape, place, new Vector4(own, side, 0f, 0f), DarkBrown, folded, up);
                Point(shape, place, body, DarkBrown, back, up);
                float x = side * 0.02f;
                Triangle(shape, place, body, Beak, new Vector3(x - 0.004f, 0.04f, 0.01f), new Vector3(x + 0.004f, 0.04f, 0.01f), new Vector3(x, 0f, 0.025f), Vector3.forward);
            }
        }

        private static void SoftSpotUnder(Shape shape, Vector3 home, float own)
        {
            Vector4 place = At(home, Shadow);
            foreach (Vector2 corner in SquareCorners)
            {
                Point(shape, place, new Vector4(own, 0f, corner.x, corner.y), SoftSpot, new Vector3(corner.x * 0.095f, 0f, corner.y * 0.15f - 0.01f), Vector3.up);
            }
        }

        /// <summary>Rings of six corners along z, closed at both ends.</summary>
        private static void Solid(Shape shape, Vector4 place, Vector4 numbers, Vector3[] rings, Func<Vector3, Color32> paint)
        {
            const int corners = 6;
            Vector3 Corner(int ring, int corner)
            {
                double turn = Math.PI * 2 * corner / corners;
                return new Vector3((float)Math.Sin(turn) * rings[ring].z, rings[ring].y + (float)Math.Cos(turn) * rings[ring].z, rings[ring].x);
            }

            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
            {
                Vector3 normal = Normal(a, b, c, outwards);
                Triangle(shape, place, numbers, paint(normal), a, b, c, outwards);
            }

            for (int ring = 0; ring < rings.Length - 1; ring++)
            {
                Vector3 middle = new Vector3(0f, (rings[ring].y + rings[ring + 1].y) * 0.5f, (rings[ring].x + rings[ring + 1].x) * 0.5f);
                for (int i = 0; i < corners; i++)
                {
                    Vector3 a = Corner(ring, i), b = Corner(ring + 1, i), c = Corner(ring + 1, i + 1), d = Corner(ring, i + 1);
                    Vector3 outwards = (a + b + c + d) * 0.25f - middle;
                    Face(a, b, c, outwards);
                    Face(a, c, d, outwards);
                }
            }
        }

        private static readonly Vector2[] SquareCorners =
        {
            new Vector2(-1f, -1f), new Vector2(-1f, 1f), new Vector2(1f, 1f), new Vector2(-1f, -1f), new Vector2(1f, 1f), new Vector2(1f, -1f)
        };

        /// <summary>A soft dot. All its corners are at one place, and the shader moves them apart, so it always faces the camera.</summary>
        private static void Square(Shape shape, Vector3 middle, Vector4 numbers)
        {
            foreach (Vector2 corner in SquareCorners)
            {
                shape.Points.Add(middle);
                shape.Homes.Add(corner);
                shape.Owns.Add(numbers);
            }
        }

        private static void Triangle(Shape shape, Vector4 home, Vector4 numbers, Color32 colour, Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
        {
            Vector3 normal = Normal(a, b, c, outwards);
            Point(shape, home, numbers, colour, a, normal);
            Point(shape, home, numbers, colour, b, normal);
            Point(shape, home, numbers, colour, c, normal);
        }

        private static void Point(Shape shape, Vector4 home, Vector4 numbers, Color32 colour, Vector3 point, Vector3 normal)
        {
            shape.Points.Add(point);
            shape.Normals.Add(normal.normalized);
            shape.Colours.Add(colour);
            shape.Homes.Add(home);
            shape.Owns.Add(numbers);
        }

        private static Vector3 Normal(Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a) * 10000f; // These triangles are so small that Unity would call the result zero.
            normal = normal.normalized;
            return Vector3.Dot(normal, outwards) < 0f ? -normal : normal;
        }

        private static Vector4 At(Vector3 home, float kind) => new Vector4(home.x, home.y, home.z, kind);

        /// <summary>Different numbers from 0 to 1, evenly spread, but not in the order of the list.</summary>
        private static float Spread(int i, int count) => Mix((i + 0.5f) / count);

        private static float Mix(float value)
        {
            float mixed = value * 7.618034f;
            return mixed - (float)Math.Floor(mixed);
        }

        private static Color32 Hex(int colour) => new Color32((byte)(colour >> 16), (byte)(colour >> 8), (byte)colour, 255);
    }
}
