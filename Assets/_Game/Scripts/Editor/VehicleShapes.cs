using System;
using System.Linq;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The small van, the box truck and the motorbike, with no brand. The front points to X minus, and they stand on the ground around
    /// their own middle, as long and wide as the boxes they replaced. They are placeholders until Jiliani makes models.
    /// </summary>
    public static partial class VehicleShapes
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 P(float x, float y) => new Vector2(x, y);

        /// <summary>A small round family car, 2.5 metres long.</summary>
        public static SolidShape Car(Tone body, Tone dark, Tone roof)
        {
            var s = new SolidShape();
            float Low(float y) => 0.65f - Math.Max(0f, y - 0.6f) * 0.12f;
            float High(float y) => 0.6f - (y - 0.85f) * 0.24f;
            s.Body(body, new[] { P(-1.2f, 0.26f), P(-1.27f, 0.42f), P(-1.24f, 0.64f), P(-1.1f, 0.78f), P(-0.62f, 0.87f), P(1.08f, 0.9f), P(1.23f, 0.8f), P(1.27f, 0.45f), P(1.2f, 0.26f) }, Low, 0.07f);
            // The upper part, with one big window all around and a roof on it.
            s.Body(Tone.Glass, new[] { P(-0.78f, 0.84f), P(-0.36f, 1.33f), P(1f, 1.35f), P(1.17f, 0.86f) }, High, 0.05f);
            s.Body(roof, new[] { P(-0.42f, 1.3f), P(-0.34f, 1.39f), P(-0.1f, 1.46f), P(0.78f, 1.46f), P(1f, 1.4f), P(1.05f, 1.3f) }, y => 0.52f, 0.06f);
            // Posts between the windows.
            foreach (float x in new[] { 0.2f, 0.86f }) s.OnBothSides(body, new[] { P(x, 0.86f), P(x, 1.32f), P(x + 0.12f, 1.32f), P(x + 0.14f, 0.86f) }, High);
            foreach (int side in new[] { -1, 1 }) s.Bar(body, V(-0.79f, 0.85f, side * 0.56f), V(-0.38f, 1.34f, side * 0.45f), 0.07f, 0.06f);
            // Shine on the window at the front.
            s.Quad(Tone.GlassLight, V(-0.75f, 0.92f, -0.18f), V(-0.75f, 0.92f, -0.02f), V(-0.45f, 1.27f, 0.2f), V(-0.45f, 1.27f, 0.04f), V(-1f, 0.6f, 0f));

            Front(s, -1.27f, 0.58f, 0.42f, 0.1f);
            s.Bar(Tone.Steel, V(-1.27f, 0.32f, -0.55f), V(-1.27f, 0.32f, 0.55f), 0.1f, 0.12f);
            s.Bar(Tone.Steel, V(1.27f, 0.32f, -0.55f), V(1.27f, 0.32f, 0.55f), 0.1f, 0.12f);
            s.Box(Tone.White, V(-1.33f, 0.28f, 0f), V(0.02f, 0.1f, 0.32f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Box(Tone.TailLamp, V(1.24f, 0.5f, side * 0.47f), V(0.09f, 0.2f, 0.14f));
                s.Box(dark, V(-0.6f, 0.9f, side * 0.68f), V(0.1f, 0.13f, 0.16f));
                s.Bar(Tone.Chrome, V(0.02f, 0.76f, side * 0.65f), V(0.16f, 0.76f, side * 0.65f), 0.04f, 0.03f);
                s.Bar(dark, V(-0.75f, 0.34f, side * 0.635f), V(0.75f, 0.34f, side * 0.635f), 0.05f, 0.08f);
            }
            Wheels(s, 0.77f, 0.29f, 0.57f, Low);
            return s;
        }

        /// <summary>A small box truck for the wholesale shop, 3.6 metres long.</summary>
        public static SolidShape Truck()
        {
            var s = new SolidShape();
            float Cab(float y) => 0.7f - Math.Max(0f, y - 0.95f) * 0.12f;
            s.Box(Tone.Steel, V(0.2f, 0.36f, 0f), V(3.1f, 0.16f, 0.9f), true);
            s.Body(Tone.Teal, new[] { P(-1.76f, 0.36f), P(-1.81f, 0.55f), P(-1.8f, 0.95f), P(-1.6f, 1.58f), P(-1.5f, 1.68f), P(-1.36f, 1.72f), P(-0.8f, 1.72f), P(-0.72f, 1.62f), P(-0.72f, 0.36f) }, Cab, 0.06f);
            // Windows, with a shine at the front.
            s.Quad(Tone.Glass, V(-1.815f, 1f, -0.58f), V(-1.815f, 1f, 0.58f), V(-1.635f, 1.54f, 0.52f), V(-1.635f, 1.54f, -0.52f), V(-1f, 0.3f, 0f));
            s.Quad(Tone.GlassLight, V(-1.81f, 1.05f, -0.4f), V(-1.81f, 1.05f, -0.2f), V(-1.66f, 1.49f, 0.06f), V(-1.66f, 1.49f, -0.14f), V(-1f, 0.3f, 0f));
            s.OnBothSides(Tone.Glass, new[] { P(-1.6f, 1.02f), P(-1.46f, 1.52f), P(-0.98f, 1.52f), P(-0.98f, 1.02f) }, Cab);
            s.OnBothSides(Tone.Cream, new[] { P(-1.7f, 0.72f), P(-1.7f, 0.84f), P(-0.78f, 0.84f), P(-0.78f, 0.72f) }, Cab);
            s.Box(Tone.Cream, V(-1.81f, 0.72f, 0f), V(0.02f, 0.12f, 1.2f));
            Front(s, -1.81f, 0.6f, 0.5f, 0.1f);
            s.Bar(Tone.Steel, V(-1.8f, 0.38f, -0.68f), V(-1.8f, 0.38f, 0.68f), 0.12f, 0.16f);
            s.Box(Tone.White, V(-1.87f, 0.32f, 0f), V(0.02f, 0.11f, 0.36f));

            // The box: light panels between ribs, a stripe, and two doors at the back.
            s.Soft(Tone.Cream, V(0.58f, 0.52f, 0f), V(2.44f, 1.43f, 1.48f), 0.06f);
            s.Box(Tone.Yellow, V(0.58f, 0.72f, 0f), V(2.46f, 0.24f, 1.5f));
            s.Box(Tone.Orange, V(0.58f, 0.52f, 0f), V(2.48f, 0.1f, 1.52f), true);
            foreach (int side in new[] { -1, 1 })
            {
                for (int i = 0; i < 5; i++) s.Box(Tone.WhiteShade, V(-0.5f + i * 0.54f, 0.96f, side * 0.745f), V(0.05f, 0.9f, 0.03f));
                s.Box(Tone.WhiteShade, V(1.805f, 0.96f, side * 0.36f), V(0.03f, 0.86f, 0.6f));
                s.Box(Tone.Steel, V(1.83f, 0.98f, side * 0.07f), V(0.03f, 0.8f, 0.035f));
                s.Box(Tone.TailLamp, V(1.8f, 0.36f, side * 0.56f), V(0.08f, 0.12f, 0.18f));
                s.Box(Tone.Rubber, V(1.5f, 0.2f, side * 0.58f), V(0.04f, 0.32f, 0.26f), true);
                // Mirrors on arms.
                s.Bar(Tone.Rubber, V(-1.62f, 1.2f, side * 0.64f), V(-1.72f, 1.25f, side * 0.82f), 0.03f, 0.03f);
                s.Box(Tone.Rubber, V(-1.73f, 1.1f, side * 0.84f), V(0.06f, 0.26f, 0.13f), true);
            }
            Wheels(s, 1.12f, 0.3f, 0.64f, y => 0.7f);
            return s;
        }

        /// <summary>
        /// A small motorbike to step through (bebek), with a round shield, a long seat and two mirrors. The courier's has a box on the back.
        /// </summary>
        public static SolidShape Motorbike(Tone body, Tone dark, bool hasBox)
        {
            var s = new SolidShape();
            foreach (float x in new[] { -0.62f, 0.6f })
            {
                s.Rod(Tone.Rubber, V(x, 0.28f, -0.055f), V(x, 0.28f, 0.055f), 0.28f, 0.28f, 12, true);
                foreach (int side in new[] { -1, 1 })
                {
                    s.Rod(Tone.Chrome, V(x, 0.28f, side * 0.05f), V(x, 0.28f, side * 0.062f), 0.19f, 0.17f, 8);
                }
            }
            // Mudguards, the fork and the engine.
            s.Body(body, new[] { P(-0.93f, 0.42f), P(-0.86f, 0.58f), P(-0.66f, 0.66f), P(-0.44f, 0.6f), P(-0.36f, 0.46f), P(-0.62f, 0.52f) }, y => 0.09f, 0.025f);
            foreach (int side in new[] { -1, 1 }) s.Rod(Tone.Steel, V(-0.62f, 0.28f, side * 0.1f), V(-0.42f, 0.86f, side * 0.08f), 0.03f, 0.035f, 5, false, false);
            s.Box(Tone.Steel, V(0.02f, 0.2f, 0f), V(0.42f, 0.24f, 0.24f), true);

            // The shield in front of the knees, the low middle, and the back with the seat.
            s.Body(body, new[] { P(-0.46f, 0.98f), P(-0.34f, 1.0f), P(-0.18f, 0.44f), P(-0.02f, 0.38f), P(-0.02f, 0.28f), P(-0.26f, 0.28f), P(-0.42f, 0.62f) }, y => y > 0.5f && y < 0.95f ? 0.23f : 0.17f, 0.04f);
            s.Body(body, new[] { P(-0.06f, 0.34f), P(-0.02f, 0.62f), P(0.3f, 0.7f), P(0.86f, 0.78f), P(0.98f, 0.72f), P(0.72f, 0.52f), P(0.36f, 0.38f) }, y => 0.15f, 0.04f);
            s.OnBothSides(dark, new[] { P(0.14f, 0.44f), P(0.18f, 0.56f), P(0.76f, 0.7f), P(0.68f, 0.56f), P(0.4f, 0.44f) }, y => 0.15f);
            s.Body(Tone.Seat, new[] { P(-0.04f, 0.64f), P(0f, 0.73f), P(0.3f, 0.77f), P(0.66f, 0.86f), P(0.8f, 0.82f), P(0.78f, 0.76f), P(0.3f, 0.69f) }, y => 0.15f, 0.035f);
            s.Bar(Tone.Steel, V(0.72f, 0.88f, -0.13f), V(0.98f, 0.9f, -0.13f), 0.03f, 0.03f, false);
            s.Bar(Tone.Steel, V(0.72f, 0.88f, 0.13f), V(0.98f, 0.9f, 0.13f), 0.03f, 0.03f, false);
            s.Box(Tone.TailLamp, V(0.98f, 0.66f, 0f), V(0.08f, 0.1f, 0.16f));
            s.Box(Tone.White, V(1f, 0.52f, 0f), V(0.02f, 0.12f, 0.2f));
            // The exhaust, low at one side.
            s.Rod(Tone.Chrome, V(0.12f, 0.2f, 0.16f), V(0.88f, 0.33f, 0.17f), 0.035f, 0.055f, 6);

            // The head with the lamp, the handlebar and the mirrors.
            s.Soft(body, V(-0.42f, 0.92f, 0f), V(0.24f, 0.18f, 0.3f), 0.06f);
            s.Rod(Tone.Chrome, V(-0.52f, 1f, 0f), V(-0.57f, 1f, 0f), 0.095f, 0.09f, 8);
            s.Rod(Tone.Lamp, V(-0.57f, 1f, 0f), V(-0.585f, 1f, 0f), 0.07f, 0.06f, 8);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Steel, V(-0.4f, 1.03f, side * 0.1f), V(-0.32f, 1.07f, side * 0.24f), 0.022f, 0.022f, 4, false, false);
                s.Rod(Tone.Rubber, V(-0.33f, 1.065f, side * 0.22f), V(-0.28f, 1.07f, side * 0.35f), 0.032f, 0.032f, 5);
                s.Rod(Tone.Rubber, V(-0.33f, 1.07f, side * 0.21f), V(-0.35f, 1.25f, side * 0.27f), 0.014f, 0.014f, 3, false, false);
                s.Rod(Tone.Rubber, V(-0.37f, 1.29f, side * 0.29f), V(-0.335f, 1.29f, side * 0.29f), 0.055f, 0.075f, 6, true, false);
                s.Rod(Tone.GlassLight, V(-0.34f, 1.29f, side * 0.29f), V(-0.334f, 1.29f, side * 0.29f), 0.075f, 0.075f, 6);
            }
            if (!hasBox) return s;
            s.Soft(Tone.Carton, V(0.64f, 0.88f, 0f), V(0.5f, 0.44f, 0.5f), 0.03f);
            s.Box(Tone.CartonDark, V(0.64f, 0.88f, 0f), V(0.09f, 0.447f, 0.51f));
            s.Bar(Tone.Red, V(0.38f, 1.1f, 0f), V(0.9f, 1.1f, 0f), 0.512f, 0.04f);
            return s;
        }

        private static void Front(SolidShape s, float x, float height, float apart, float size)
        {
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Chrome, V(x + 0.05f, height, side * apart), V(x - 0.02f, height, side * apart), size * 1.25f, size * 1.15f, 8);
                s.Rod(Tone.Lamp, V(x - 0.02f, height, side * apart), V(x - 0.035f, height, side * apart), size, size * 0.85f, 8);
            }
            for (int i = 0; i < 2; i++) s.Bar(Tone.Rubber, V(x - 0.005f, height - 0.04f + i * 0.08f, -apart * 0.6f), V(x - 0.005f, height - 0.04f + i * 0.08f, apart * 0.6f), 0.03f, 0.04f, false);
        }

        /// <summary>Four wheels, and the dark place around each one.</summary>
        private static void Wheels(SolidShape s, float x, float radius, float z, Func<float, float> halfWidth)
        {
            foreach (int end in new[] { -1, 1 })
            {
                Vector2[] arch = Enumerable.Range(0, 7).Select(i => P(end * x + (float)Math.Cos(Math.PI * i / 6) * radius * 1.22f, radius + (float)Math.Sin(Math.PI * i / 6) * radius * 1.22f)).ToArray();
                s.OnBothSides(Tone.Rubber, arch, halfWidth);
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 middle = V(end * x, radius, 0f);
                    s.Rod(Tone.Rubber, middle + V(0f, 0f, side * (z - 0.12f)), middle + V(0f, 0f, side * (z + 0.07f)), radius, radius * 0.95f, 12);
                    s.Rod(Tone.Chrome, middle + V(0f, 0f, side * (z + 0.07f)), middle + V(0f, 0f, side * (z + 0.095f)), radius * 0.62f, radius * 0.54f, 8);
                }
            }
        }
    }
}
