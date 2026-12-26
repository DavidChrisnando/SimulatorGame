using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The small things of the street, made as two meshes that take their colours from one picture, so that a phone draws them in
    /// very few goes: everything flat, and everything that stands. They are placeholders until Jiliani makes models.
    /// All places are in metres, with x along the street and z going north.
    /// </summary>
    public static class StreetShapes
    {
        private const string Folder = "Assets/_Game/Art/Placeholder";

        /// <summary>The order of Colours.</summary>
        private enum Tone
        {
            AsphaltEdge, AsphaltWorn, AsphaltNew, AsphaltOld, Crack, Dust, DustDark, Moss, Channel, Concrete, ConcreteOld, Joint,
            Grass, GrassDark, GrassLight, Earth,
            Leaf, LeafDark, LeafLight, Banana, BananaLight, Stem, Bamboo, BambooDark, Wood, WoodDark, Roof, Mat,
            White, Red, Yellow, Blue, Teal, Orange, Pole, Wire, Metal
        }

        private static readonly Color32[] Colours =
        {
            Hex(0x55555A), Hex(0x605F63), Hex(0x515157), Hex(0x656467), Hex(0x454549), Hex(0x8E8069), Hex(0x8B8272), Hex(0x868A70),
            Hex(0x4A4A40), Hex(0xAAA59A), Hex(0x958F84), Hex(0x6E695F),
            Hex(0x6E8753), Hex(0x67804F), Hex(0x80965F), Hex(0x8C7355),
            Hex(0x407338), Hex(0x335E33), Hex(0x5E8C45), Hex(0x548A48), Hex(0x86A84C), Hex(0x6F7D45), Hex(0xC2A766), Hex(0x8F7A49),
            Hex(0x8A5E3C), Hex(0x63422B), Hex(0xB5573A), Hex(0xB98553),
            Hex(0xE8E4DA), Hex(0xBE4A45), Hex(0xE0B84A), Hex(0x2F7FB8), Hex(0x3F7D5E), Hex(0xD98A3D), Hex(0x7A736A), Hex(0x34333A), Hex(0x8C9199)
        };

        /// <summary>Triangles that don't share points, so every face is flat.</summary>
        public sealed class Shape
        {
            public readonly List<Vector3> Points = new List<Vector3>();
            public readonly List<Vector3> Normals = new List<Vector3>();
            public readonly List<int> Tones = new List<int>();
            public readonly List<float> Sways = new List<float>();

            /// <summary>How far the wind moves a point of the next pieces, in metres. 0 where they are fixed. The same as in SolidShape.</summary>
            public Func<Vector3, float> Sway { get; set; }

            public int Triangles => Points.Count / 3;

            public Color32 ColourOf(int point) => Colours[Tones[point]];

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(Points);
                mesh.SetNormals(Normals);
                mesh.SetUVs(0, Tones.Select(tone => new Vector2((tone + 0.5f) / Colours.Length, 0.5f)).ToList());
                mesh.SetTriangles(Enumerable.Range(0, Points.Count).ToArray(), 0);
                SolidShape.WriteSway(mesh, Sways);
                return mesh;
            }
        }

        /// <summary>Made once, like the paving. From then on the file is used, so delete it after changing the shapes.</summary>
        public static Mesh Load(string name, Func<Shape> make)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
            {
                Shape shape = make();
                SolidShape.AddSway(mesh, shape.Points, shape.Sways); // For a street that was saved before there was wind.
                return mesh;
            }
            mesh = make().ToMesh(name);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>One pixel for each colour.</summary>
        public static Texture2D LoadColours()
        {
            string path = $"{Folder}/Street picture.asset";
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (picture != null) return picture;
            picture = new Texture2D(Colours.Length, 1, TextureFormat.RGBA32, false)
            {
                name = "Street picture", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            picture.SetPixels32(Colours);
            picture.Apply();
            AssetDatabase.CreateAsset(picture, path);
            return picture;
        }

        // Heights of the flat layers. Under them: the ground at 0, the asphalt box at 2 cm and the verge box at 3 cm.
        // Over them: the patch of light at the gate at 6 cm. Two layers that overlap are at least 5 mm apart, or they flicker.
        private const float OnEarth = 0.012f;
        private const float OnAsphalt = 0.025f;
        private const float Patched = 0.03f; // Also the dust that lies over the south edge of the street.
        private const float Cracked = 0.035f; // Also what lies on the verge.
        private const float GutterLip = 0.04f;
        private const float Slab = 0.045f;
        private const float SlabJoint = 0.05f;

        /// <summary>Bridges over the gutter: in front of the gate, the warung, the parking place, the house of Pak RT, the pink house and the workshop.</summary>
        private static readonly Vector2[] Bridges =
        {
            new Vector2(-29.5f, -27.7f), new Vector2(-19.4f, -18.6f), new Vector2(-13.2f, -11.2f), new Vector2(-1.7f, 1.7f), new Vector2(7.4f, 9.3f),
            new Vector2(11.2f, 12.4f), new Vector2(18.6f, 19.4f), new Vector2(26.4f, 28.8f)
        };

        /// <summary>Everything flat: a worn street, the gutter beside it, and ground that isn't one plain green.</summary>
        public static Shape Ground()
        {
            var shape = new Shape();
            var chance = new Chance(7);

            // Softer, darker edges of the asphalt, and two worn tracks of wheels. All with uneven sides.
            Ribbon(shape, Tone.AsphaltEdge, OnAsphalt, -30f, 30f, 1.5f, x => -2.5f, x => -1.95f + chance.Around(0.1f));
            Ribbon(shape, Tone.AsphaltEdge, OnAsphalt, -30f, 30f, 1.5f, x => 2.05f + chance.Around(0.09f), x => 2.5f);
            foreach (float middle in new[] { -0.95f, 1.15f })
            {
                Ribbon(shape, Tone.AsphaltWorn, OnAsphalt, -30f, 30f, 2f, x => middle - 0.24f + chance.Around(0.07f), x => middle + 0.24f + chance.Around(0.07f));
            }

            // Repairs: newer tar and older, faded places.
            var repairs = new[]
            {
                new Vector4(-22f, 0.4f, 2f, 1f), new Vector4(-14.5f, -1.3f, 1.6f, 0.8f), new Vector4(-8.2f, 1.2f, 1.1f, 0.9f),
                new Vector4(-4.3f, -1.55f, 1.9f, 0.7f), new Vector4(3.9f, 0.55f, 1.3f, 1.1f), new Vector4(9.6f, -1.2f, 2.2f, 0.9f),
                new Vector4(16f, 1f, 1.4f, 0.8f), new Vector4(24f, -0.5f, 1.8f, 1.2f)
            };
            for (int i = 0; i < repairs.Length; i++)
            {
                Vector4 r = repairs[i];
                Tone tar = i % 3 == 1 ? Tone.AsphaltOld : Tone.AsphaltNew;
                // Cut roughly square, as a repair is.
                float west = r.x - r.z * 0.5f, east = r.x + r.z * 0.5f, south = r.y - r.w * 0.5f, north = r.y + r.w * 0.5f;
                Quad(shape, tar, new Vector3(west + chance.Around(0.12f), Patched, south + chance.Around(0.1f)), new Vector3(west + chance.Around(0.12f), Patched, north + chance.Around(0.1f)),
                    new Vector3(east + chance.Around(0.12f), Patched, north + chance.Around(0.1f)), new Vector3(east + chance.Around(0.12f), Patched, south + chance.Around(0.1f)), Vector3.up);
            }
            // Thin cracks, mostly from the edges.
            foreach (Vector3 start in new[] { new Vector3(-11f, 0f, -2.3f), new Vector3(-1.9f, 0f, 1.9f), new Vector3(6.2f, 0f, -2.3f), new Vector3(13.3f, 0f, 1.9f), new Vector3(-18f, 0f, 1.6f) })
            {
                Vector3 from = new Vector3(start.x, Cracked, start.z);
                float north = start.z < 0f ? 1f : -1f;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 to = from + new Vector3(chance.Around(0.45f), 0f, north * (0.25f + chance.Next() * 0.2f));
                    Line(shape, Tone.Crack, from, to, 0.028f - i * 0.005f);
                    from = to;
                }
            }

            // Dust and earth washed over the south edge.
            Ribbon(shape, Tone.Dust, Patched, -30f, 30f, 0.8f, x => -2.72f + chance.Around(0.09f), x => -2.38f + chance.Around(0.1f));

            // The verge: a little earth and moss along the fences.
            for (float x = -29f; x < 29f; x += 2.6f)
            {
                Blob(shape, chance.Next() < 0.5f ? Tone.DustDark : Tone.Moss, Cracked, x + chance.Around(0.5f), 3.82f + chance.Around(0.05f),
                    0.45f + chance.Next() * 0.55f, 0.09f + chance.Next() * 0.08f, 7, chance);
            }

            // The open gutter (selokan), with a concrete lip on both sides.
            Flat(shape, Tone.Channel, Cracked, -30f, 30f, 2.63f, 2.85f);
            for (float x = -30f; x < 30f; x += 1.5f)
            {
                Flat(shape, chance.Next() < 0.7f ? Tone.Concrete : Tone.ConcreteOld, GutterLip, x + 0.012f, x + 1.488f, 2.52f, 2.63f);
                Flat(shape, chance.Next() < 0.7f ? Tone.Concrete : Tone.ConcreteOld, GutterLip, x + 0.012f, x + 1.488f, 2.85f, 2.96f);
            }
            foreach (Vector2 bridge in Bridges)
            {
                int slabs = Math.Max(2, (int)Math.Round((bridge.y - bridge.x) / 0.45f));
                float width = (bridge.y - bridge.x) / slabs;
                Flat(shape, Tone.Joint, Slab, bridge.x, bridge.y, 2.5f, 2.99f);
                for (int i = 0; i < slabs; i++)
                {
                    Flat(shape, i % 3 == 1 ? Tone.ConcreteOld : Tone.Concrete, SlabJoint, bridge.x + i * width + 0.015f, bridge.x + (i + 1) * width - 0.015f, 2.52f, 2.97f);
                }
            }

            // Bare earth where people sit and walk, and stepping stones to the pos ronda.
            Blob(shape, Tone.Earth, OnEarth, -8.2f, -4.3f, 1.7f, 1.05f, 11, chance);
            Blob(shape, Tone.Earth, OnEarth, 12.2f, -3.9f, 1.15f, 0.6f, 9, chance);
            for (int i = 0; i < 3; i++) Blob(shape, Tone.ConcreteOld, SlabJoint - 0.02f, -8.2f + chance.Around(0.1f), -2.85f - i * 0.36f, 0.2f, 0.14f, 6, chance);
            return shape;
        }

        /// <summary>
        /// Everything that stands. Across the street it stays low, because the camera looks over it, and it stays behind the
        /// invisible wall at z -2.5. North of the street only grass stands where people walk.
        /// </summary>
        public static Shape Things()
        {
            var shape = new Shape();
            var chance = new Chance(21);

            // A low bamboo fence with open places, the widest in front of the gate.
            foreach (Vector2 part in new[] { new Vector2(-28f, -20.5f), new Vector2(-17.5f, -11.2f), new Vector2(-6.8f, -2.6f), new Vector2(2.8f, 7.2f), new Vector2(10.8f, 17.2f), new Vector2(20.5f, 28f) })
            {
                BambooFence(shape, chance, part.x, part.y, -3.35f);
            }

            // From here to the tins, everything green bends more the higher it is.
            shape.Sway = p => Math.Min(0.16f * Math.Max(0f, p.y - 0.03f), 0.045f);
            // Hedges of different sizes and greens, instead of eight equal balls.
            var hedges = new[] { -27f, -23.5f, -19.6f, -17.9f, -14.2f, -11.6f, -6.2f, -2.9f, 3.1f, 6.7f, 11.4f, 16.6f, 19.4f, 23f, 27.5f };
            foreach (float x in hedges)
            {
                int parts = 2 + (int)(chance.Next() * 2.5f);
                for (int i = 0; i < parts; i++)
                {
                    float size = 0.55f - i * 0.09f + chance.Next() * 0.2f;
                    var middle = new Vector3(x + i * 0.34f - parts * 0.17f + chance.Around(0.1f), size * 0.27f, -3.75f + chance.Around(0.16f));
                    Ball(shape, Greens(chance), middle, new Vector3(size, size * 0.75f, size * 0.9f), chance.Next() * 6f, i == 0);
                }
            }
            // A looser row further away, seen when the camera is far.
            for (float x = -28f; x < 28f; x += 3.4f)
            {
                float size = 0.7f + chance.Next() * 0.5f;
                Ball(shape, chance.Next() < 0.6f ? Tone.LeafDark : Tone.Leaf, new Vector3(x + chance.Around(0.9f), size * 0.25f, -6.4f + chance.Around(0.7f)), new Vector3(size, size * 0.7f, size * 0.85f), chance.Next() * 6f, false);
            }

            // Tufts of grass along the street, and flowers along the fence.
            for (float x = -29f; x < 29f; x += 0.9f)
            {
                Tuft(shape, chance, x + chance.Around(0.35f), -2.93f + chance.Around(0.16f), 0.13f + chance.Next() * 0.11f);
                if (chance.Next() < 0.4f) Tuft(shape, chance, x + chance.Around(0.4f), -3.15f + chance.Around(0.06f), 0.15f + chance.Next() * 0.11f);
            }
            var beds = new[] { -15.2f, -12.4f, -5.3f, -3.6f, 4.1f, 13.2f, 15.6f, 22f };
            for (int bed = 0; bed < beds.Length; bed++)
            {
                Tone flower = bed % 3 == 0 ? Tone.Yellow : bed % 3 == 1 ? Tone.Red : Tone.White;
                for (int i = 0; i < 4; i++)
                {
                    float x = beds[bed] + i * 0.22f + chance.Around(0.08f), z = -3.08f + chance.Around(0.08f);
                    Tuft(shape, chance, x, z, 0.11f);
                    Ball(shape, flower, new Vector3(x + chance.Around(0.04f), 0.14f + chance.Next() * 0.06f, z), Vector3.one * 0.09f, 0f, false);
                }
            }
            // Low grass at the edges of the north verge and at the ends, never higher than a shoe.
            foreach (float x in new[] { -26f, -24.3f, -22f, -20.2f, -17.6f, -15.8f, -9.8f, -8.1f, -5.9f, -3.2f, 2.9f, 5.2f, 10.1f, 13.6f, 15.4f, 17.9f, 21f, 24.6f })
            {
                Tuft(shape, chance, x, 3.03f, 0.07f, 0.03f); // The verge is 3 cm high.
                Tuft(shape, chance, x + 0.17f, 3.08f, 0.055f, 0.03f);
            }

            shape.Sway = null;

            // Plants in old paint tins.
            var tins = new[]
            {
                new Vector3(-5.6f, 0f, -3.02f), new Vector3(-5.2f, 0f, -3.1f), new Vector3(-2.45f, 0f, -3.05f), new Vector3(2.55f, 0f, -3.02f),
                new Vector3(2.95f, 0f, -3.12f), new Vector3(5.6f, 0f, -3.03f), new Vector3(6f, 0f, -2.98f), new Vector3(-11f, 0f, -3.1f)
            };
            var paint = new[] { Tone.Blue, Tone.White, Tone.Yellow, Tone.Red, Tone.Teal };
            for (int i = 0; i < tins.Length; i++)
            {
                float size = 0.22f + chance.Next() * 0.06f;
                Tube(shape, paint[i % paint.Length], tins[i], tins[i] + Vector3.up * size, size * 0.5f, size * 0.52f, 8);
                shape.Sway = p => 0.09f * Math.Max(0f, p.y - size);
                Ball(shape, Greens(chance), tins[i] + Vector3.up * (size + 0.09f), new Vector3(0.3f, 0.26f, 0.3f), chance.Next() * 6f, false);
                shape.Sway = null;
            }

            foreach (Vector3 plant in new[] { new Vector3(-14.8f, 0f, -4.5f), new Vector3(-13.9f, 0f, -4.9f), new Vector3(-4.6f, 0f, -4.35f), new Vector3(4.7f, 0f, -4.4f), new Vector3(5.5f, 0f, -4.9f), new Vector3(14.6f, 0f, -4.5f), new Vector3(-23f, 0f, -4.7f), new Vector3(24f, 0f, -4.6f), new Vector3(1.4f, 0f, -6.2f) })
            {
                BananaPlant(shape, chance, plant, 0.55f + chance.Next() * 0.25f);
            }
            foreach (Vector3 tree in new[] { new Vector3(-17.3f, 0f, -4.6f), new Vector3(3.2f, 0f, -4.8f), new Vector3(17.6f, 0f, -4.3f) })
            {
                Papaya(shape, chance, tree, 1.15f);
            }

            PosRonda(shape, new Vector3(-8.2f, 0f, -4.4f));
            Bench(shape, new Vector3(12.2f, 0f, -3.9f));

            // Small banners (umbul-umbul) on bamboo poles, left from the last celebration.
            var cloth = new[] { Tone.Red, Tone.Yellow, Tone.Teal };
            for (int i = 0; i < cloth.Length; i++)
            {
                Banner(shape, cloth[i], new Vector3(7.7f + i * 0.85f, 0f, -3.65f), 1.55f - i % 2 * 0.12f);
            }

            // Electricity poles beyond the walls of the street, with wires that stay away from the hotel.
            var west = new Vector3(-17.6f, 0f, 4.35f);
            var east = new Vector3(17.6f, 0f, 4.35f);
            foreach (Vector3 pole in new[] { west, east })
            {
                Tube(shape, Tone.Pole, pole, pole + Vector3.up * 4.6f, 0.11f, 0.08f, 8);
                Box(shape, Tone.WoodDark, pole + new Vector3(0f, 4.35f, 0f), new Vector3(0.09f, 0.09f, 0.7f));
            }
            foreach (float side in new[] { -0.28f, 0.28f })
            {
                Wire(shape, west + new Vector3(0f, 4.4f, side), new Vector3(-30f, 4.4f, 4.35f + side), 0.18f);
                Wire(shape, east + new Vector3(0f, 4.4f, side), new Vector3(30f, 4.4f, 4.35f + side), 0.18f);
            }
            Wire(shape, west + Vector3.up * 4.3f, new Vector3(-16.2f, 2.82f, 4.3f), 0.08f); // To the warung.
            Wire(shape, east + Vector3.up * 4.3f, new Vector3(16.3f, 3.05f, 4.4f), 0.08f); // To the house of Pak RT.
            // A street lamp on the east pole.
            Line(shape, Tone.Pole, east + new Vector3(0f, 3.5f, 0f), east + new Vector3(0f, 3.75f, -0.7f), 0.06f);
            Box(shape, Tone.Metal, east + new Vector3(0f, 3.66f, -0.78f), new Vector3(0.3f, 0.12f, 0.36f));
            Box(shape, Tone.Yellow, east + new Vector3(0f, 3.6f, -0.78f), new Vector3(0.22f, 0.07f, 0.28f));
            return shape;
        }

        private static void BambooFence(Shape shape, Chance chance, float west, float east, float z)
        {
            int gaps = Math.Max(1, (int)Math.Round((east - west) / 0.55f));
            for (int i = 0; i <= gaps; i++)
            {
                var foot = new Vector3(west + (east - west) * i / gaps, 0f, z);
                Tube(shape, i % 4 == 0 ? Tone.BambooDark : Tone.Bamboo, foot, foot + new Vector3(chance.Around(0.02f), 0.5f + chance.Around(0.04f), 0f), 0.045f, 0.038f, 4);
            }
            foreach (float height in new[] { 0.19f, 0.37f })
            {
                Box(shape, Tone.BambooDark, new Vector3((west + east) * 0.5f, height, z - 0.045f), new Vector3(east - west, 0.055f, 0.04f));
            }
        }

        private static Tone Greens(Chance chance)
        {
            float pick = chance.Next();
            return pick < 0.45f ? Tone.Leaf : pick < 0.75f ? Tone.LeafDark : Tone.LeafLight;
        }

        private static void Tuft(Shape shape, Chance chance, float x, float z, float height, float ground = 0f)
        {
            Tone tone = chance.Next() < 0.6f ? Tone.LeafLight : Tone.Leaf;
            float turn = chance.Next() * 6.28f;
            for (int i = 0; i < 3; i++)
            {
                float way = turn + i * 2.09f;
                var side = new Vector3(Cos(way), 0f, Sin(way));
                var foot = new Vector3(x, ground, z) + side * 0.035f;
                Vector3 tip = foot + side * height * 0.45f + Vector3.up * height * (i == 0 ? 1f : 0.75f);
                Vector3 across = new Vector3(-side.z, 0f, side.x) * 0.038f;
                Both(shape, tone, foot - across, foot + across, tip);
            }
        }

        private static void BananaPlant(Shape shape, Chance chance, Vector3 foot, float trunk)
        {
            Tube(shape, Tone.Stem, foot, foot + Vector3.up * trunk, 0.11f, 0.07f, 6);
            Vector3 start = foot + Vector3.up * (trunk - 0.05f);
            shape.Sway = p => 0.07f * SolidShape.Distance(p, start);
            float turn = chance.Next() * 6.28f;
            for (int i = 0; i < 6; i++)
            {
                float way = turn + i * 2.4f + chance.Around(0.2f);
                var out0 = new Vector3(Cos(way), 0f, Sin(way));
                // The first leaves stand up, and the later ones hang out wide.
                float reach = 0.35f + i * 0.1f + chance.Next() * 0.1f;
                float rise = 0.75f - i * 0.09f;
                Vector3 middle = start + out0 * reach * 0.55f + Vector3.up * rise;
                Vector3 end = start + out0 * reach * 1.25f + Vector3.up * (rise - 0.2f - i * 0.03f);
                Leaf(shape, i < 2 ? Tone.BananaLight : Tone.Banana, start, middle, end, 0.15f + chance.Next() * 0.05f);
            }
            shape.Sway = null;
        }

        private static void Papaya(Shape shape, Chance chance, Vector3 foot, float height)
        {
            Tube(shape, Tone.BambooDark, foot, foot + Vector3.up * height, 0.07f, 0.045f, 6);
            Vector3 top = foot + Vector3.up * height;
            shape.Sway = p => 0.08f * SolidShape.Distance(p, top);
            for (int i = 0; i < 7; i++)
            {
                float way = i * 0.9f + chance.Around(0.2f);
                var out0 = new Vector3(Cos(way), 0f, Sin(way));
                Vector3 end = top + out0 * 0.55f + Vector3.up * (0.04f + chance.Next() * 0.22f);
                Line(shape, Tone.Stem, top, top + out0 * 0.3f + Vector3.up * 0.18f, 0.025f);
                Leaf(shape, i % 2 == 0 ? Tone.Leaf : Tone.LeafLight, top + out0 * 0.2f + Vector3.up * 0.13f, top + out0 * 0.4f + Vector3.up * 0.24f, end, 0.17f);
            }
            shape.Sway = null;
            for (int i = 0; i < 3; i++)
            {
                float way = i * 2.1f + 0.4f;
                Ball(shape, i == 0 ? Tone.Orange : Tone.LeafLight, top + new Vector3(Cos(way) * 0.09f, -0.12f - i * 0.03f, Sin(way) * 0.09f), new Vector3(0.12f, 0.17f, 0.12f), way, false);
            }
        }

        /// <summary>The small watch post of a kampung: a floor to sit on, four posts and a roof of tiles.</summary>
        private static void PosRonda(Shape shape, Vector3 at)
        {
            Box(shape, Tone.Wood, at + new Vector3(0f, 0.42f, 0f), new Vector3(1.6f, 0.1f, 1.1f));
            Box(shape, Tone.Mat, at + new Vector3(-0.2f, 0.475f, -0.05f), new Vector3(0.95f, 0.02f, 0.75f));
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2) Box(shape, Tone.WoodDark, at + new Vector3(x * 0.73f, 0.66f, z * 0.48f), new Vector3(0.09f, 1.32f, 0.09f));
                Box(shape, Tone.WoodDark, at + new Vector3(x * 0.73f, 0.72f, 0f), new Vector3(0.06f, 0.06f, 0.96f));
            }
            Box(shape, Tone.WoodDark, at + new Vector3(0f, 0.72f, -0.48f), new Vector3(1.46f, 0.06f, 0.06f)); // The back, away from the street.
            // Two slopes of tiles, with the ridge along the street.
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 ridgeWest = at + new Vector3(-0.95f, 1.58f, 0f), ridgeEast = at + new Vector3(0.95f, 1.58f, 0f);
                Vector3 edgeWest = at + new Vector3(-0.95f, 1.26f, side * 0.68f), edgeEast = at + new Vector3(0.95f, 1.26f, side * 0.68f);
                Quad(shape, Tone.Roof, ridgeWest, ridgeEast, edgeEast, edgeWest, new Vector3(0f, 1f, side * 0.39f));
                Quad(shape, Tone.WoodDark, ridgeWest, ridgeEast, edgeEast, edgeWest, new Vector3(0f, -1f, -side * 0.39f));
            }
            Box(shape, Tone.WoodDark, at + new Vector3(0f, 1.6f, 0f), new Vector3(1.96f, 0.07f, 0.1f));
            // The wooden drum (kentongan) that warns the neighbours.
            Tube(shape, Tone.Bamboo, at + new Vector3(0.92f, 0.65f, 0.45f), at + new Vector3(0.92f, 1.18f, 0.45f), 0.08f, 0.08f, 8);
        }

        private static void Bench(Shape shape, Vector3 at)
        {
            foreach (float z in new[] { -0.12f, 0.08f }) Box(shape, Tone.Bamboo, at + new Vector3(0f, 0.36f, z), new Vector3(1.5f, 0.05f, 0.17f));
            Box(shape, Tone.Bamboo, at + new Vector3(0f, 0.62f, -0.24f), new Vector3(1.5f, 0.13f, 0.04f));
            foreach (float x in new[] { -0.65f, 0.65f })
            {
                Box(shape, Tone.BambooDark, at + new Vector3(x, 0.17f, -0.02f), new Vector3(0.07f, 0.34f, 0.34f));
                Box(shape, Tone.BambooDark, at + new Vector3(x, 0.52f, -0.24f), new Vector3(0.05f, 0.34f, 0.05f));
            }
        }

        private static void Banner(Shape shape, Tone cloth, Vector3 foot, float height)
        {
            Vector3 top = foot + new Vector3(0.05f, height, 0f);
            Tube(shape, Tone.Bamboo, foot, top, 0.028f, 0.018f, 4);
            // A narrow cloth that is widest near the top and ends in a point, turned a little to the street.
            Vector3 high = top + new Vector3(0.01f, -0.05f, 0f), wide = top + new Vector3(0.3f, -0.3f, -0.04f), low = foot + new Vector3(0.02f, 0.42f, 0f);
            Vector3 inner = foot + new Vector3(0.21f, height * 0.5f, -0.02f);
            shape.Sway = p => 0.17f * Math.Max(0f, p.x - foot.x - 0.06f);
            Both(shape, cloth, high, wide, inner);
            Both(shape, cloth, high, inner, low);
            shape.Sway = null;
        }

        private static void Wire(Shape shape, Vector3 from, Vector3 to, float sag)
        {
            Vector3 before = from;
            for (int i = 1; i <= 4; i++)
            {
                float part = i / 4f;
                Vector3 next = Vector3.Lerp(from, to, part) + Vector3.down * (4f * sag * part * (1f - part));
                Line(shape, Tone.Wire, before, next, 0.022f);
                before = next;
            }
        }

        // ----- Simple pieces -----

        private static void Triangle(Shape shape, Tone tone, Vector3 a, Vector3 b, Vector3 c, Vector3 outwards)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(normal, outwards) < 0f)
            {
                (b, c) = (c, b);
                normal = -normal;
            }
            // Not Vector3.normalized, which gives nothing for very small triangles.
            normal *= (float)(1.0 / Math.Sqrt(normal.sqrMagnitude));
            shape.Points.Add(a);
            shape.Points.Add(b);
            shape.Points.Add(c);
            foreach (Vector3 point in new[] { a, b, c }) shape.Sways.Add(shape.Sway?.Invoke(point) ?? 0f);
            for (int i = 0; i < 3; i++)
            {
                shape.Normals.Add(normal);
                shape.Tones.Add((int)tone);
            }
        }

        private static void Quad(Shape shape, Tone tone, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outwards)
        {
            Triangle(shape, tone, a, b, c, outwards);
            Triangle(shape, tone, a, c, d, outwards);
        }

        /// <summary>A thin sheet that can be seen from both sides. Its upper side gets the light.</summary>
        private static void Both(Shape shape, Tone tone, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.y < 0f) normal = -normal;
            Triangle(shape, tone, a, b, c, normal);
            Triangle(shape, tone, a, b, c, -normal);
        }

        private static void Leaf(Shape shape, Tone tone, Vector3 start, Vector3 middle, Vector3 end, float halfWidth)
        {
            Vector3 along = end - start;
            var across = new Vector3(-along.z, 0f, along.x);
            across *= halfWidth / (float)Math.Sqrt(across.sqrMagnitude);
            Both(shape, tone, start, middle + across, middle);
            Both(shape, tone, start, middle, middle - across);
            Both(shape, tone, middle + across, end, middle);
            Both(shape, tone, middle, end, middle - across);
        }

        private static void Flat(Shape shape, Tone tone, float height, float west, float east, float south, float north)
        {
            Quad(shape, tone, new Vector3(west, height, south), new Vector3(west, height, north),
                new Vector3(east, height, north), new Vector3(east, height, south), Vector3.up);
        }

        /// <summary>A flat strip along the street whose sides aren't straight.</summary>
        private static void Ribbon(Shape shape, Tone tone, float height, float west, float east, float step, Func<float, float> south, Func<float, float> north)
        {
            var from = new Vector2(south(west), north(west));
            for (float x = west; x < east - 0.01f; x += step)
            {
                float next = Math.Min(x + step, east);
                var to = new Vector2(south(next), north(next));
                Quad(shape, tone, new Vector3(x, height, from.x), new Vector3(x, height, from.y),
                    new Vector3(next, height, to.y), new Vector3(next, height, to.x), Vector3.up);
                from = to;
            }
        }

        /// <summary>A flat, uneven round patch.</summary>
        private static void Blob(Shape shape, Tone tone, float height, float x, float z, float halfWidth, float halfDepth, int corners, Chance chance)
        {
            var edge = new Vector3[corners];
            for (int i = 0; i < corners; i++)
            {
                float way = 6.2832f * i / corners;
                float reach = 0.8f + chance.Next() * 0.35f;
                edge[i] = new Vector3(x + Cos(way) * halfWidth * reach, height, z + Sin(way) * halfDepth * reach);
            }
            var middle = new Vector3(x, height, z);
            for (int i = 0; i < corners; i++) Triangle(shape, tone, middle, edge[i], edge[(i + 1) % corners], Vector3.up);
        }

        /// <summary>A thin square bar between two points. Flat on the ground it is only its top.</summary>
        private static void Line(Shape shape, Tone tone, Vector3 from, Vector3 to, float width)
        {
            Vector3 along = to - from;
            var side = new Vector3(-along.z, 0f, along.x);
            if (side.sqrMagnitude < 1e-8f) side = Vector3.right;
            side *= width * 0.5f / (float)Math.Sqrt(side.sqrMagnitude);
            if (Math.Abs(from.y - Cracked) < 0.001f && Math.Abs(to.y - Cracked) < 0.001f)
            {
                Quad(shape, tone, from - side, from + side, to + side, to - side, Vector3.up);
                return;
            }
            Vector3 up = Vector3.Cross(along, side);
            up *= width * 0.5f / (float)Math.Sqrt(up.sqrMagnitude);
            if (up.y < 0f) up = -up;
            Quad(shape, tone, from - side + up, from + side + up, to + side + up, to - side + up, up);
            Quad(shape, tone, from - side - up, from + side - up, to + side - up, to - side - up, -up);
            Quad(shape, tone, from + side - up, from + side + up, to + side + up, to + side - up, side);
            Quad(shape, tone, from - side - up, from - side + up, to - side + up, to - side - up, -side);
        }

        /// <summary>A box by its middle. Without a bottom, which nobody sees from above.</summary>
        private static void Box(Shape shape, Tone tone, Vector3 middle, Vector3 size)
        {
            Vector3 h = size * 0.5f;
            Vector3 P(int x, int y, int z) => middle + new Vector3(x * h.x, y * h.y, z * h.z);
            Quad(shape, tone, P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), Vector3.up);
            Quad(shape, tone, P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), Vector3.back);
            Quad(shape, tone, P(-1, -1, 1), P(-1, 1, 1), P(1, 1, 1), P(1, -1, 1), Vector3.forward);
            Quad(shape, tone, P(-1, -1, -1), P(-1, 1, -1), P(-1, 1, 1), P(-1, -1, 1), Vector3.left);
            Quad(shape, tone, P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), Vector3.right);
        }

        /// <summary>A post or a tin with a lid: a round shape that may get thinner, from one point to another above it.</summary>
        private static void Tube(Shape shape, Tone tone, Vector3 from, Vector3 to, float fromRadius, float toRadius, int corners)
        {
            for (int i = 0; i < corners; i++)
            {
                float a = 6.2832f * i / corners, b = 6.2832f * (i + 1) / corners;
                Vector3 first = new Vector3(Cos(a), 0f, Sin(a)), second = new Vector3(Cos(b), 0f, Sin(b));
                Quad(shape, tone, from + first * fromRadius, to + first * toRadius, to + second * toRadius, from + second * fromRadius, first + second);
                Triangle(shape, tone, to, to + first * toRadius, to + second * toRadius, Vector3.up);
            }
        }

        /// <summary>A ball of 20 flat faces, or of 80 for the bigger ones that are meant to look rounder.</summary>
        private static void Ball(Shape shape, Tone tone, Vector3 middle, Vector3 size, float turn, bool isFine = true)
        {
            const float g = 1.618034f;
            Vector3[] corners =
            {
                new Vector3(-1f, g, 0f), new Vector3(1f, g, 0f), new Vector3(-1f, -g, 0f), new Vector3(1f, -g, 0f),
                new Vector3(0f, -1f, g), new Vector3(0f, 1f, g), new Vector3(0f, -1f, -g), new Vector3(0f, 1f, -g),
                new Vector3(g, 0f, -1f), new Vector3(g, 0f, 1f), new Vector3(-g, 0f, -1f), new Vector3(-g, 0f, 1f)
            };
            int[] faces =
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1
            };
            float cos = Cos(turn), sin = Sin(turn);

            Vector3 Place(Vector3 way)
            {
                way *= (float)(0.5 / Math.Sqrt(way.sqrMagnitude));
                var turned = new Vector3(way.x * cos - way.z * sin, way.y, way.x * sin + way.z * cos);
                return middle + Vector3.Scale(turned, size);
            }

            void Face(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 p = Place(a), q = Place(b), r = Place(c);
                Vector3 outwards = (p + q + r) / 3f - middle;
                if (p.y < 0.001f && q.y < 0.001f && r.y < 0.001f) return; // Under the ground.
                Triangle(shape, tone, p, q, r, outwards);
            }

            for (int i = 0; i < faces.Length; i += 3)
            {
                Vector3 a = corners[faces[i]], b = corners[faces[i + 1]], c = corners[faces[i + 2]];
                if (!isFine)
                {
                    Face(a, b, c);
                    continue;
                }
                Vector3 ab = (a + b) * 0.5f, bc = (b + c) * 0.5f, ca = (c + a) * 0.5f;
                Face(a, ab, ca);
                Face(ab, b, bc);
                Face(ca, bc, c);
                Face(ab, bc, ca);
            }
        }

        private static float Cos(float angle) => (float)Math.Cos(angle);

        private static float Sin(float angle) => (float)Math.Sin(angle);

        private static Color32 Hex(int colour) => new Color32((byte)(colour >> 16), (byte)(colour >> 8), (byte)colour, 255);

        /// <summary>Looks random, but gives the same street on every computer.</summary>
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

            /// <summary>From minus this to plus this.</summary>
            public float Around(float most) => (Next() * 2f - 1f) * most;
        }
    }
}
