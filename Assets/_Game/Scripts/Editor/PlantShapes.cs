using System;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The trees and plants of the kampung around the hotel. Every plant is put into a bigger shape with others, so a phone draws a
    /// whole side of the village in one go. "foot" is where it stands, and the number makes each one look a little different.
    /// </summary>
    public static class PlantShapes
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Looks random, but is the same on every computer. From low to high.</summary>
        internal static float Vary(int number, float low, float high)
        {
            unchecked
            {
                uint state = (uint)number * 2654435761u + 1013904223u;
                state ^= state >> 15;
                state *= 2246822519u;
                state ^= state >> 13;
                return low + (high - low) * ((state >> 8) / 16777216f);
            }
        }

        private static Vector3 Way(double angle) => V((float)Math.Cos(angle), 0f, (float)Math.Sin(angle));

        /// <summary>A mango or rambutan tree: a short trunk and a wide, round crown. "height" is up to its top.</summary>
        public static void RoundTree(SolidShape s, Vector3 foot, float height, int number, Tone fruit = Tone.Leaf)
        {
            s.At();
            s.Sway = p => 0.018f * Math.Max(0f, p.y - 1f);
            float wide = height * Vary(number, 0.8f, 0.95f), turn = Vary(number + 7, 0f, 6.28f);
            Vector3 fork = foot + V(0f, height * 0.36f, 0f);
            s.Rod(Tone.Brown, foot, fork, height * 0.055f, height * 0.04f, 5, false, false);
            for (int i = 0; i < 2; i++)
            {
                Vector3 to = foot + Way(turn + i * 3.14) * wide * 0.25f;
                float size = wide * Vary(number + i * 3 + 1, 0.62f, 0.74f);
                Vector3 middle = to + V(0f, height * (0.52f + i * 0.045f), 0f);
                s.Rod(Tone.Brown, fork - V(0f, 0.1f, 0f), middle, height * 0.03f, height * 0.018f, 3, false, false);
                s.Ball(i == 1 ? Tone.Leaf : Tone.LeafDark, middle, V(size, size * 0.74f, size), 7, 4);
            }
            s.Ball(Tone.Leaf, foot + V(0f, height * 0.76f, 0f), V(wide * 0.66f, height * 0.48f, wide * 0.66f), 8, 4);
            s.Ball(Tone.LeafLight, foot + Way(turn + 1) * wide * 0.13f + V(0f, height * 0.86f, 0f), V(wide * 0.4f, height * 0.26f, wide * 0.4f), 6, 3);
            for (int i = 0; i < (fruit == Tone.Leaf ? 0 : 5); i++)
            {
                Vector3 at = foot + Way(turn + i * 1.257) * wide * 0.44f + V(0f, height * (0.46f + i % 3 * 0.1f), 0f);
                s.Ball(fruit, at, V(0.26f, 0.32f, 0.26f), 4, 2);
            }
            s.Sway = null;
        }

        /// <summary>A coconut palm with a bent trunk.</summary>
        public static void Palm(SolidShape s, Vector3 foot, float height, int number)
        {
            s.At();
            s.Sway = p => 0.012f * Math.Max(0f, p.y - 1f) + (p.y > height * 0.55f ? 0.03f * Beside(p, foot) : 0f);
            Vector3 lean = Way(Vary(number, 0f, 6.28f)) * height * 0.13f;
            Vector3 low = foot + V(0f, height * 0.34f, 0f) + lean * 0.25f, high = foot + V(0f, height * 0.68f, 0f) + lean * 0.6f, top = foot + V(0f, height, 0f) + lean;
            s.Rod(Tone.WoodLight, foot, low, 0.24f, 0.17f, 5, false, false);
            s.Rod(Tone.WoodLight, low, high, 0.17f, 0.14f, 5, false, false);
            s.Rod(Tone.WoodLight, high, top, 0.14f, 0.12f, 5, false, false);
            for (int i = 0; i < 3; i++) s.Ball(i % 2 == 0 ? Tone.Green : Tone.Orange, top + Way(i * 2.1 + number) * 0.2f - V(0f, 0.2f, 0f), V(0.36f, 0.4f, 0.36f), 5, 2);
            for (int i = 0; i < 9; i++)
            {
                double way = i * 2.4 + number;
                Vector3 out0 = Way(way), across = V(-out0.z, 0f, out0.x);
                float rise = 0.75f - i * 0.12f, reach = 1.15f + i % 3 * 0.12f;
                Vector3 bend = top + out0 * reach + V(0f, rise, 0f), tip = top + out0 * reach * 1.95f + V(0f, rise - 0.75f, 0f);
                Tone leaf = i < 3 ? Tone.LeafLight : i % 2 == 0 ? Tone.Leaf : Tone.LeafDark;
                foreach (int side in new[] { -1, 1 })
                {
                    // Each half hangs down a little from the rib in the middle, so the leaf isn't flat.
                    Vector3 edge = across * side * 0.36f - V(0f, 0.2f, 0f);
                    s.Sheet(leaf, top, bend, bend + edge, top + out0 * 0.3f + edge * 0.35f);
                    s.Triangle(leaf, bend, bend + edge, tip, Vector3.up);
                    s.Triangle(leaf, bend, bend + edge, tip, Vector3.down);
                }
            }
            s.Sway = null;
        }

        private static float Beside(Vector3 a, Vector3 b) => (float)Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));

        /// <summary>Two or three banana plants from one root.</summary>
        public static void Bananas(SolidShape s, Vector3 foot, float size, int number, int plants = 2)
        {
            s.At();
            for (int plant = 0; plant < plants; plant++)
            {
                Vector3 at = foot + Way(plant * 2.1 + number) * 0.5f * size;
                float trunk = size * (1.25f - plant * 0.3f);
                Vector3 top = at + V(0f, trunk, 0f);
                s.Rod(Tone.GreenLight, at, top, 0.15f * size, 0.09f * size, 5, false, false);
                s.Sway = p => 0.06f * SolidShape.Distance(p, top);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 side = Way(i * 2.4 + number + plant), across = V(-side.z, 0f, side.x) * (0.24f * size);
                    float reach = size * (0.42f + i * 0.07f), rise = size * (0.95f - i * 0.12f);
                    Vector3 middle = top + side * reach + V(0f, rise, 0f), tip = top + side * reach * 2f + V(0f, rise - size * 0.4f, 0f);
                    Tone leaf = i % 3 == 0 ? Tone.GreenLight : i % 3 == 1 ? Tone.Green : Tone.LeafLight;
                    s.Sheet(leaf, top - V(0f, 0.05f, 0f), middle + across, tip, middle - across);
                }
                s.Sway = null;
            }
        }

        /// <summary>A thick group of bamboo that leans over.</summary>
        public static void Bamboo(SolidShape s, Vector3 foot, float height, int number)
        {
            s.At();
            s.Sway = p => 0.022f * Math.Max(0f, p.y - 0.4f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 way = Way(i * 2.4 + number);
                float tall = height * Vary(number + i, 0.72f, 0.95f);
                Vector3 from = foot + way * (0.15f + i * 0.05f), bend = from + way * 0.12f * height * 0.5f + V(0f, tall * 0.6f, 0f), to = bend + way * height * 0.15f + V(0f, tall * 0.4f, 0f);
                Tone cane = i % 3 == 0 ? Tone.BambooDark : i % 3 == 1 ? Tone.GreenLight : Tone.Bamboo;
                s.Rod(cane, from, bend, 0.085f, 0.065f, 4, false, false);
                s.Rod(cane, bend, to, 0.065f, 0.03f, 3, false, false);
                if (i % 3 == 2) continue; // Only a cane.
                s.Ball(i % 2 == 0 ? Tone.LeafLight : Tone.Leaf, to - way * 0.1f, V(1.5f, 0.9f, 1.5f) * (height * 0.24f), 6, 3);
            }
            s.Sway = null;
        }

        /// <summary>A frangipani (kamboja) with white flowers.</summary>
        public static void Frangipani(SolidShape s, Vector3 foot, float height, int number)
        {
            s.At();
            s.Sway = p => 0.016f * Math.Max(0f, p.y - 0.7f);
            Vector3 fork = foot + V(0f, height * 0.34f, 0f);
            s.Rod(Tone.WhiteShade, foot, fork, 0.13f, 0.1f, 6, false, false);
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Way(i * 1.571 + number);
                Vector3 to = fork + way * height * 0.34f + V(0f, height * (0.36f + i % 2 * 0.1f), 0f);
                s.Rod(Tone.WhiteShade, fork, to, 0.08f, 0.045f, 3, false, false);
                s.Ball(i % 2 == 0 ? Tone.Leaf : Tone.LeafLight, to + V(0f, 0.08f, 0f), V(height * 0.42f, height * 0.26f, height * 0.42f), 5, 3);
                for (int j = 0; j < 2; j++) s.Ball(j == 1 ? Tone.Pink : Tone.White, to + Way(i + j * 2.1) * height * 0.13f + V(0f, height * 0.12f + 0.08f, 0f), V(0.26f, 0.17f, 0.26f), 4, 2);
            }
            s.Sway = null;
        }

        /// <summary>A row of round bushes. With a colour, some of them flower.</summary>
        public static void Hedge(SolidShape s, Vector3 from, Vector3 to, float size, int number, Tone flower = Tone.Leaf)
        {
            s.At();
            s.Sway = p => 0.05f * Math.Max(0f, p.y - 0.15f);
            int count = Math.Max(1, (int)Math.Round(SolidShape.Distance(from, to) / size));
            for (int i = 0; i <= count; i++)
            {
                float own = size * Vary(number + i, 1.05f, 1.4f);
                Vector3 at = Vector3.Lerp(from, to, i / (float)count) + V(0f, own * 0.3f, 0f);
                Tone leaf = (i + number) % 3 == 0 ? Tone.LeafDark : (i + number) % 3 == 1 ? Tone.Leaf : Tone.LeafLight;
                s.Ball(leaf, at, V(own, own * 0.86f, own), 5, 3);
                if (flower == Tone.Leaf || i % 2 == 1) continue;
                for (int j = 0; j < 2; j++) s.Ball(flower, at + Way(j * 2.1 + i) * own * 0.3f + V(0f, own * 0.3f, 0f), V(0.17f, 0.15f, 0.17f), 4, 2);
            }
            s.Sway = null;
        }

        /// <summary>Three broad blades of grass, seen from every side.</summary>
        public static void Grass(SolidShape s, Vector3 foot, float height, int number, Tone tone = Tone.LeafLight)
        {
            s.At();
            s.Sway = p => 0.16f * Math.Max(0f, p.y - foot.y);
            for (int i = 0; i < 3; i++)
            {
                Vector3 side = Way(i * 2.094 + number), across = V(-side.z, 0f, side.x) * height * 0.24f;
                Vector3 from = foot + side * height * 0.12f, tip = foot + side * height * 0.55f + V(0f, height * Vary(number + i, 0.75f, 1.05f), 0f);
                s.Triangle(tone, from - across, from + across, tip, side + Vector3.up);
                s.Triangle(tone, from - across, from + across, tip, -side - Vector3.up);
            }
            s.Sway = null;
        }

        /// <summary>A low bed of flowers.</summary>
        public static void Flowers(SolidShape s, Vector3 middle, float width, int count, Tone tone, int number)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 at = middle + V(Vary(number + i, -0.5f, 0.5f) * width, 0f, Vary(number + i + 50, -0.3f, 0.3f));
                Grass(s, at, 0.28f, number + i, Tone.Leaf);
                s.Sway = p => 0.16f * Math.Max(0f, p.y - 0.02f);
                s.Ball(i % 4 == 3 ? Tone.White : tone, at + V(0f, 0.3f, 0f), V(0.2f, 0.15f, 0.2f), 5, 2);
                s.Sway = null;
            }
        }

        /// <summary>The crown of a tree far away, down to the ground.</summary>
        public static void FarTree(SolidShape s, Vector3 foot, float width, float height, int number)
        {
            s.At();
            Tone tone = number % 4 == 0 ? Tone.Leaf : number % 4 == 2 ? Tone.Shutter : Tone.LeafDark;
            // Rows in degrees from the top. The last one is at the ground, and nobody sees what a ball would have below it.
            double[] rows = { 0, 45, 90, 136 };
            const int corners = 6;
            Vector3 On(int row, int corner)
            {
                double down = rows[row] * Math.PI / 180, way = 2 * Math.PI * (corner + row * 0.5) / corners;
                return V((float)(Math.Sin(down) * Math.Cos(way)) * width * 0.5f, (float)Math.Cos(down) * height * 0.58f, (float)(Math.Sin(down) * Math.Sin(way)) * width * 0.425f);
            }
            Vector3 middle = foot + V(0f, height * 0.42f, 0f);
            for (int row = 0; row < rows.Length - 1; row++)
            {
                for (int i = 0; i < corners; i++)
                {
                    Vector3 a = On(row, i), b = On(row, i + 1), c = On(row + 1, i), d = On(row + 1, i + 1);
                    if (row > 0) s.Triangle(tone, middle + a, middle + b, middle + c, a + b + c);
                    s.Triangle(tone, middle + b, middle + c, middle + d, b + c + d);
                }
            }
        }
    }
}
