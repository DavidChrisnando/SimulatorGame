using System;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// What drives through the kampung before the first star: old, repaired and loaded. Each one is as long and wide as the vehicle whose
    /// place it takes, because both are inside the same solid box, and has no more triangles.
    /// </summary>
    public static partial class VehicleShapes
    {
        private const float OldTyre = 0.29f; // Also the height of the axles.

        /// <summary>
        /// An oplet, the old village taxi: the nose of a car from the fifties and behind it a home-made body of wood with open windows, with
        /// what the passengers brought on the roof.
        /// </summary>
        public static SolidShape Oplet()
        {
            var s = new SolidShape();
            OldNose(s, Tone.GlassLight, Tone.Glass);
            const float half = 0.64f;
            float Side(float y) => half;
            s.Body(Tone.WoodLight, new[] { P(-0.5f, 0.3f), P(-0.52f, 0.87f), P(1.24f, 0.87f), P(1.27f, 0.3f) }, Side, 0.03f);
            s.Body(Tone.Inside, new[] { P(-0.5f, 0.85f), P(-0.38f, 1.32f), P(1.2f, 1.32f), P(1.23f, 0.85f) }, y => half - 0.03f, 0.02f);
            // The frame of the body is outside, in darker wood.
            foreach (float x in new[] { -0.02f, 0.4f, 0.78f, 1.14f })
            {
                float low = Math.Abs(x + 0.04f - 0.77f) < 0.4f ? 0.67f : 0.4f; // Not over the dark place around the wheel.
                s.OnBothSides(Tone.Wood, new[] { P(x, low), P(x, 1.32f), P(x + 0.09f, 1.32f), P(x + 0.09f, low) }, Side);
            }
            s.OnBothSides(Tone.Wood, new[] { P(-0.5f, 0.8f), P(-0.5f, 0.88f), P(1.24f, 0.88f), P(1.24f, 0.8f) }, Side, 0.014f);
            Windscreen(s, -0.525f, -0.4f, half);
            s.Body(Tone.Cream, new[] { P(-0.6f, 1.3f), P(-0.5f, 1.38f), P(0.2f, 1.43f), P(1.2f, 1.4f), P(1.3f, 1.3f) }, y => half + 0.02f, 0.05f);
            // A sack, a basket and a bunch of green bananas.
            Sack(s, Tone.Carton, V(0.78f, 1.4f, -0.1f), 0.32f, 0.24f, 0.2f);
            s.Rod(Tone.Bamboo, V(0.18f, 1.41f, 0.16f), V(0.18f, 1.58f, 0.16f), 0.17f, 0.22f, 7);
            s.Ball(Tone.GreenLight, V(0.18f, 1.6f, 0.16f), V(0.34f, 0.16f, 0.34f), 5, 2);
            Behind(s, 1.27f, 0.42f);
            Wheels(s, 0.77f, OldTyre, 0.57f, Side);
            return s;
        }

        /// <summary>A small old pickup with sides of planks, for the supplier in between.</summary>
        public static SolidShape OldPickup()
        {
            var s = new SolidShape();
            OldNose(s, Tone.WarungWall, Tone.WarungBase);
            const float half = 0.62f;
            s.Body(Tone.WarungWall, new[] { P(-0.5f, 0.3f), P(-0.52f, 0.87f), P(0.2f, 0.87f), P(0.2f, 0.3f) }, y => half, 0.05f);
            s.Body(Tone.Glass, new[] { P(-0.5f, 0.85f), P(-0.38f, 1.32f), P(0.14f, 1.32f), P(0.18f, 0.85f) }, y => half - 0.03f, 0.04f);
            foreach (float x in new[] { -0.12f, 0.1f }) s.OnBothSides(Tone.WarungWall, new[] { P(x, 0.85f), P(x, 1.32f), P(x + 0.07f, 1.32f), P(x + 0.07f, 0.85f) }, y => half - 0.03f);
            Windscreen(s, -0.525f, -0.4f, half);
            s.Body(Tone.WarungWall, new[] { P(-0.56f, 1.29f), P(-0.4f, 1.41f), P(0.1f, 1.42f), P(0.22f, 1.29f) }, y => half, 0.06f);
            s.OnBothSides(Tone.WarungBase, new[] { P(-0.4f, 0.36f), P(-0.34f, 0.52f), P(-0.12f, 0.44f), P(0.02f, 0.36f) }, y => half); // Rust.
            PlankBed(s, 0.24f, 1.27f, 0.5f, 0.66f, 2, 3);
            s.Box(Tone.Carton, V(0.52f, 0.6f, -0.22f), V(0.42f, 0.5f, 0.5f));
            s.Box(Tone.CartonDark, V(0.55f, 0.6f, 0.32f), V(0.4f, 0.36f, 0.44f));
            Sack(s, Tone.Bamboo, V(0.98f, 0.56f, 0f), 0.24f, 0.46f, 0.32f);
            Behind(s, 1.27f, 0.4f);
            Wheels(s, 0.77f, OldTyre, 0.57f, y => half);
            return s;
        }

        /// <summary>An old lorry with a round bonnet and high sides of planks, full of sacks for the wholesale shop.</summary>
        public static SolidShape OldTruck()
        {
            var s = new SolidShape();
            const float half = 0.66f;
            s.Box(Tone.Rubber, V(0.2f, 0.34f, 0f), V(3.1f, 0.18f, 0.8f), true);
            // The bonnet between two round mudguards.
            s.Body(Tone.HouseBase, new[] { P(-1.72f, 0.42f), P(-1.77f, 0.6f), P(-1.74f, 0.98f), P(-1.58f, 1.08f), P(-1f, 1.16f), P(-0.96f, 0.42f) }, y => 0.42f, 0.09f);
            s.Body(Tone.ShutterDark, new[] { P(-1.6f, 0.36f), P(-1.5f, 0.6f), P(-1.28f, 0.72f), P(-0.98f, 0.72f), P(-0.78f, 0.56f), P(-0.62f, 0.36f) }, y => 0.72f, 0.05f);
            Grille(s, -1.775f, 0.56f, 0.9f, 0.27f);
            Lamps(s, -1.62f, 0.76f, 0.56f, 0.1f);
            s.Bar(Tone.Steel, V(-1.82f, 0.42f, -0.7f), V(-1.82f, 0.42f, 0.7f), 0.08f, 0.13f);
            // The cab.
            s.Body(Tone.HouseBase, new[] { P(-1.02f, 0.4f), P(-1.04f, 1.16f), P(-0.34f, 1.16f), P(-0.34f, 0.4f) }, y => half, 0.05f);
            s.Body(Tone.Glass, new[] { P(-1.02f, 1.14f), P(-0.92f, 1.64f), P(-0.38f, 1.64f), P(-0.36f, 1.14f) }, y => half - 0.03f, 0.04f);
            foreach (float x in new[] { -0.62f, -0.44f }) s.OnBothSides(Tone.HouseBase, new[] { P(x, 1.14f), P(x, 1.64f), P(x + 0.08f, 1.64f), P(x + 0.08f, 1.14f) }, y => half - 0.03f);
            foreach (int side in new[] { -1, 1 }) s.Bar(Tone.HouseBase, V(-1.03f, 1.15f, side * 0.6f), V(-0.93f, 1.65f, side * 0.59f), 0.06f, 0.06f, false);
            s.Body(Tone.Cream, new[] { P(-1.12f, 1.61f), P(-0.96f, 1.74f), P(-0.44f, 1.75f), P(-0.32f, 1.61f) }, y => half, 0.07f);
            s.OnBothSides(Tone.TileDark, new[] { P(-0.96f, 0.44f), P(-0.92f, 0.62f), P(-0.7f, 0.54f), P(-0.52f, 0.44f) }, y => half); // Rust.
            // The load is higher than the sides, so it can be seen from above.
            PlankBed(s, -0.28f, 1.82f, 0.56f, 0.72f, 4, 4);
            Sack(s, Tone.Carton, V(0.1f, 1.1f, -0.33f), 0.33f, 0.3f, 0.26f);
            Sack(s, Tone.Bamboo, V(0.12f, 1.12f, 0.33f), 0.34f, 0.3f, 0.27f);
            Sack(s, Tone.CartonDark, V(1f, 1.1f, 0.3f), 0.42f, 0.3f, 0.26f);
            Sack(s, Tone.Bamboo, V(1.2f, 1.1f, -0.34f), 0.4f, 0.29f, 0.24f);
            Behind(s, 1.83f, 0.42f);
            Wheels(s, 1.12f, 0.3f, 0.64f, y => 0.7f);
            return s;
        }

        /// <summary>
        /// A motorbike of the seventies: a tank like a drop, a flat seat, one round lamp and wheels with spokes. Two baskets of vegetables hang
        /// at the back. Without wheels for the one that passes, because those turn.
        /// </summary>
        public static SolidShape OldMotorbike(bool hasWheels)
        {
            var s = new SolidShape();
            const float front = -0.62f, back = 0.6f, axle = 0.28f;
            if (hasWheels)
            {
                foreach (float x in new[] { front, back }) SpokedWheel(s, V(x, axle, 0f), axle);
            }
            // The frame, the fork and the engine that nothing hides.
            s.Rod(Tone.Steel, V(-0.38f, 0.84f, 0f), V(-0.14f, 0.3f, 0f), 0.028f, 0.028f, 4, false, false);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Chrome, V(front, axle, side * 0.07f), V(-0.42f, 0.95f, side * 0.07f), 0.024f, 0.028f, 4, false, false);
                s.Rod(Tone.Steel, V(0.05f, 0.3f, side * 0.07f), V(back, axle, side * 0.07f), 0.022f, 0.022f, 4, false, false);
                s.Rod(Tone.Chrome, V(back, axle, side * 0.09f), V(0.46f, 0.76f, side * 0.09f), 0.03f, 0.03f, 4, false, false);
            }
            s.Box(Tone.Steel, V(0f, 0.22f, 0f), V(0.36f, 0.22f, 0.22f), true);
            s.Box(Tone.Chrome, V(-0.08f, 0.42f, 0f), V(0.17f, 0.27f, 0.17f));
            s.Rod(Tone.Chrome, V(-0.08f, 0.24f, 0.13f), V(0.8f, 0.27f, 0.14f), 0.03f, 0.045f, 5);
            s.Body(Tone.RedDark, new[] { P(-0.38f, 0.8f), P(-0.32f, 0.93f), P(-0.08f, 0.95f), P(0.1f, 0.82f), P(0.06f, 0.75f), P(-0.28f, 0.72f) }, y => 0.13f, 0.05f);
            s.OnBothSides(Tone.Cream, new[] { P(-0.3f, 0.79f), P(-0.27f, 0.87f), P(-0.08f, 0.88f), P(0f, 0.8f) }, y => 0.13f);
            s.Body(Tone.Seat, new[] { P(0.04f, 0.75f), P(0.08f, 0.84f), P(0.8f, 0.85f), P(0.82f, 0.77f) }, y => 0.13f, 0.03f);
            Mudguard(s, Tone.RedDark, V(front, axle, 0f), 0.33f, 25f, 150f);
            Mudguard(s, Tone.RedDark, V(back, axle, 0f), 0.33f, 10f, 140f);
            s.Box(Tone.TailLamp, V(0.9f, 0.45f, 0f), V(0.05f, 0.09f, 0.1f));
            s.Rod(Tone.Chrome, V(-0.42f, 0.94f, 0f), V(-0.56f, 0.94f, 0f), 0.06f, 0.1f, 8, false, false);
            s.Rod(Tone.Lamp, V(-0.56f, 0.94f, 0f), V(-0.585f, 0.94f, 0f), 0.1f, 0.07f, 8);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Chrome, V(-0.4f, 0.97f, 0f), V(-0.37f, 1.07f, side * 0.2f), 0.018f, 0.018f, 4, false, false);
                s.Rod(Tone.Rubber, V(-0.37f, 1.07f, side * 0.2f), V(-0.28f, 1.07f, side * 0.35f), 0.028f, 0.028f, 5);
                // The baskets are wider at the top.
                Vector3 foot = V(0.62f, 0.4f, side * 0.21f), top = V(0.62f, 0.78f, side * 0.22f);
                s.Rod(Tone.Bamboo, foot, top, 0.12f, 0.15f, 6, false, false);
                s.Rod(Tone.BambooDark, top + V(0f, -0.06f, 0f), top, 0.157f, 0.16f, 6);
                s.Ball(side < 0 ? Tone.GreenLight : Tone.Leaf, top + V(-0.03f, 0.03f, 0f), V(0.25f, 0.2f, 0.2f), 5, 3);
                s.Ball(side < 0 ? Tone.Orange : Tone.Red, top + V(0.09f, 0.02f, 0f), V(0.13f, 0.13f, 0.13f), 4, 2);
            }
            return s;
        }

        // ----- Parts of the old ones -----

        /// <summary>The nose of a car from the fifties: a narrow round bonnet between two mudguards, on which the lamps stand.</summary>
        private static void OldNose(SolidShape s, Tone paint, Tone dark)
        {
            s.Body(paint, new[] { P(-1.18f, 0.32f), P(-1.24f, 0.5f), P(-1.2f, 0.76f), P(-1.04f, 0.86f), P(-0.48f, 0.94f), P(-0.46f, 0.32f) }, y => 0.36f, 0.09f);
            s.Body(dark, new[] { P(-1.2f, 0.28f), P(-1.12f, 0.5f), P(-0.92f, 0.64f), P(-0.62f, 0.64f), P(-0.44f, 0.52f), P(-0.3f, 0.28f) }, y => 0.65f, 0.05f);
            Grille(s, -1.245f, 0.42f, 0.7f, 0.22f);
            Lamps(s, -1.12f, 0.68f, 0.48f, 0.085f);
            s.Bar(Tone.Steel, V(-1.29f, 0.33f, -0.58f), V(-1.29f, 0.33f, 0.58f), 0.07f, 0.09f);
        }

        /// <summary>Upright bars in front of the engine. Seen from the front only.</summary>
        private static void Grille(SolidShape s, float x, float low, float high, float halfWidth)
        {
            void Front(Tone tone, float before, float from, float to) => s.Quad(tone, V(x - before, low, from), V(x - before, high, from), V(x - before, high, to), V(x - before, low, to), Vector3.left);
            Front(Tone.Rubber, 0f, -halfWidth, halfWidth);
            for (int i = 0; i < 4; i++)
            {
                float middle = halfWidth * (-0.75f + i * 0.5f);
                Front(Tone.Chrome, 0.012f, middle - 0.02f, middle + 0.02f);
            }
        }

        /// <summary>Two round lamps that stand on the mudguards by themselves.</summary>
        private static void Lamps(SolidShape s, float x, float height, float apart, float size)
        {
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Chrome, V(x + 0.16f, height, side * apart), V(x, height, side * apart), size * 0.35f, size * 1.15f, 6, false, false);
                s.Rod(Tone.Lamp, V(x, height, side * apart), V(x - 0.02f, height, side * apart), size * 1.15f, size * 0.8f, 6);
            }
        }

        /// <summary>A small upright window in two halves, over the dark body behind it.</summary>
        private static void Windscreen(SolidShape s, float low, float high, float half)
        {
            foreach (int side in new[] { -1, 1 })
            {
                float inner = side * 0.03f, outer = side * (half - 0.09f);
                s.Quad(Tone.GlassLight, V(low - 0.005f, 0.92f, inner), V(high - 0.02f, 1.28f, inner), V(high - 0.02f, 1.28f, outer), V(low - 0.005f, 0.92f, outer), V(-1f, 0.3f, 0f));
            }
        }

        /// <summary>The open back: planks with space between them, posts outside, and both ends.</summary>
        private static void PlankBed(SolidShape s, float from, float to, float floor, float half, int planks, int posts)
        {
            const float plank = 0.15f, step = 0.19f;
            s.Box(Tone.WoodDark, V((from + to) * 0.5f, floor, 0f), V(to - from, 0.05f, half * 2f));
            float top = floor + 0.05f + planks * step;
            for (int i = 0; i < planks; i++)
            {
                float low = floor + 0.08f + i * step, high = low + plank;
                Tone tone = i % 2 == 0 ? Tone.Wood : Tone.WoodLight;
                foreach (int side in new[] { -1, 1 })
                {
                    float z = side * half;
                    s.Sheet(tone, V(from, low, z), V(from, high, z), V(to, high, z), V(to, low, z));
                }
                foreach (float x in new[] { from, to }) s.Sheet(tone, V(x, low, -half), V(x, high, -half), V(x, high, half), V(x, low, half));
            }
            for (int i = 0; i < posts; i++)
            {
                float x = from + 0.04f + i * (to - from - 0.08f) / (posts - 1);
                s.OnBothSides(Tone.WoodDark, new[] { P(x - 0.035f, floor), P(x - 0.035f, top + 0.03f), P(x + 0.035f, top + 0.03f), P(x + 0.035f, floor) }, y => half);
            }
        }

        /// <summary>A full sack that lies flat, by the middle of its underside.</summary>
        private static void Sack(SolidShape s, Tone tone, Vector3 foot, float halfLength, float halfWidth, float height)
        {
            float round = Math.Min(height, halfLength) * 0.34f;
            s.Body(tone, new[] { P(foot.x - halfLength, foot.y), P(foot.x - halfLength * 0.8f, foot.y + height * 0.95f), P(foot.x + halfLength * 0.76f, foot.y + height), P(foot.x + halfLength, foot.y + height * 0.1f) }, y => halfWidth, round);
        }

        /// <summary>The bumper, two small lamps and the number plate at the back.</summary>
        private static void Behind(SolidShape s, float x, float height)
        {
            s.Bar(Tone.Steel, V(x + 0.01f, height - 0.08f, -0.5f), V(x + 0.01f, height - 0.08f, 0.5f), 0.05f, 0.07f, false);
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.TailLamp, V(x + 0.01f, height, side * 0.46f), V(0.05f, 0.1f, 0.1f));
            s.Quad(Tone.White, V(x + 0.04f, height, 0.05f), V(x + 0.04f, height + 0.1f, 0.05f), V(x + 0.04f, height + 0.1f, 0.35f), V(x + 0.04f, height, 0.35f), Vector3.right);
        }

        /// <summary>A strip that follows a wheel, from one angle to another. 0 degrees is behind it, and 90 above it.</summary>
        private static void Mudguard(SolidShape s, Tone tone, Vector3 axle, float radius, float from, float to)
        {
            const int parts = 5;
            const float half = 0.05f;
            Vector3 On(int i, float more, float z)
            {
                double way = (from + (to - from) * i / parts) * Math.PI / 180;
                return axle + V((float)Math.Cos(way) * (radius + more), (float)Math.Sin(way) * (radius + more), z);
            }
            for (int i = 0; i < parts; i++)
            {
                s.Sheet(tone, On(i, 0f, -half), On(i + 1, 0f, -half), On(i + 1, 0f, half), On(i, 0f, half));
                foreach (int side in new[] { -1, 1 }) s.Quad(tone, On(i, 0f, side * half), On(i + 1, 0f, side * half), On(i + 1, -0.035f, side * half), On(i, -0.035f, side * half), V(0f, 0f, side));
            }
        }

        /// <summary>A thin wheel with bright spokes that one can look through.</summary>
        internal static void SpokedWheel(SolidShape s, Vector3 middle, float radius)
        {
            const int parts = 12;
            const float half = 0.032f;
            float inner = radius - 0.06f;
            Vector3 On(double turn, float reach, float z) => middle + V((float)Math.Cos(turn) * reach, (float)Math.Sin(turn) * reach, z);
            for (int i = 0; i < parts; i++)
            {
                double a = Math.PI * 2 * i / parts, b = Math.PI * 2 * (i + 1) / parts;
                s.Quad(Tone.Rubber, On(a, radius, -half), On(b, radius, -half), On(b, radius, half), On(a, radius, half), On(a, 1f, 0f) + On(b, 1f, 0f) - middle - middle);
                foreach (int side in new[] { -1, 1 }) s.Quad(Tone.Rubber, On(a, radius, side * half), On(b, radius, side * half), On(b, inner, side * half), On(a, inner, side * half), V(0f, 0f, side));
            }
            for (int i = 0; i < 4; i++)
            {
                double turn = Math.PI * i / 4;
                Vector3 beside = V(-(float)Math.Sin(turn), (float)Math.Cos(turn), 0f) * 0.011f;
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 z = V(0f, 0f, side * 0.012f);
                    s.Quad(Tone.Chrome, On(turn, -inner, 0f) - beside + z, On(turn, inner, 0f) - beside + z, On(turn, inner, 0f) + beside + z, On(turn, -inner, 0f) + beside + z, z);
                }
            }
            s.Rod(Tone.Steel, middle - V(0f, 0f, 0.055f), middle + V(0f, 0f, 0.055f), 0.055f, 0.055f, 6, true);
        }
    }
}
