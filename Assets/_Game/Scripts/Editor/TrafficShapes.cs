using System;
using System.Collections.Generic;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// What passes along the street, each with its rider in one mesh: two motorbikes, a car, a becak and a food cart. The bodies come
    /// from VehicleShapes where there is one. The front points to X minus. The shader Living Things turns the wheels and moves the legs.
    /// </summary>
    public static partial class TrafficShapes
    {
        private const float OverRoad = 0.05f; // Above the patches of the street.
        private static readonly Color32 Shade = new Color32(0, 0, 0, 175);
        private static readonly Color32 Shine = new Color32(255, 205, 130, 90);

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 P(float x, float y) => new Vector2(x, y);

        public static LivingShape Motorbike() => WithRider(Tone.Teal, Tone.TealDark, Tone.Red, Tone.Yellow, Tone.Blue);

        public static LivingShape Scooter() => WithRider(Tone.Cream, Tone.Pink, Tone.White, Tone.Pink, Tone.Brown);

        private static LivingShape Start(float half)
        {
            var s = new LivingShape { Room = new Bounds(V(-1f, 1.2f, 0f), V(half * 2f + 4f, 2.8f, 3f)) };
            s.Home = new Vector4(0f, 0f, 0f, LivingShape.Vehicle);
            return s;
        }

        // ----- Vehicles -----

        private static LivingShape WithRider(Tone body, Tone dark, Tone helmet, Tone shirt, Tone trousers)
        {
            LivingShape s = Start(1f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.15f, 0.42f);
            Add(s, VehicleShapes.Motorbike(body, dark, false));
            foreach (float x in new[] { -0.62f, 0.6f }) Spokes(s, V(x, 0.28f, 0f), 0.28f, 0.064f, 0.17f, Tone.Steel);

            var rider = new SolidShape();
            Torso(rider, V(0.32f, 0.78f, 0f), V(0.16f, 1.26f, 0f), shirt);
            foreach (int side in new[] { -1, 1 })
            {
                Limb(rider, shirt, Tone.Carton, V(0.17f, 1.19f, side * 0.17f), V(-0.04f, 1f, side * 0.29f), V(-0.29f, 1.1f, side * 0.28f), 0.062f);
                Limb(rider, trousers, trousers, V(0.3f, 0.84f, side * 0.1f), V(-0.1f, 0.78f, side * 0.2f), V(0.04f, 0.33f, side * 0.2f), 0.085f);
                rider.Soft(Tone.Rubber, V(-0.01f, 0.25f, side * 0.2f), V(0.24f, 0.09f, 0.1f), 0.02f);
            }
            // A round helmet with a clear shield in front of the face.
            rider.Ball(Tone.Carton, V(0.08f, 1.46f, 0f), V(0.27f, 0.28f, 0.27f), 8, 4);
            rider.Ball(helmet, V(0.12f, 1.52f, 0f), V(0.37f, 0.34f, 0.37f), 9, 5);
            rider.Box(Tone.Glass, V(-0.065f, 1.42f, 0f), V(0.03f, 0.12f, 0.25f), true);
            rider.Bar(dark, V(0.12f, 1.52f, -0.187f), V(0.12f, 1.52f, 0.187f), 0.09f, 0.05f);
            Add(s, rider);
            HeadLight(s, -1f, 0f, 1.9f, 0.85f);
            return s;
        }

        public static LivingShape Car()
        {
            LivingShape s = Start(1.3f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.6f, 0.92f);
            Add(s, VehicleShapes.Car(Tone.Yellow, Tone.Orange, Tone.Cream));
            foreach (float x in new[] { -0.77f, 0.77f }) Spokes(s, V(x, 0.29f, 0f), 0.29f, 0.668f, 0.16f, Tone.Steel);
            HeadLight(s, -1.3f, 0f, 2.3f, 1.25f);
            return s;
        }

        /// <summary>A becak: one passenger in front between two wheels, and the driver on the saddle behind.</summary>
        public static LivingShape Becak()
        {
            LivingShape s = Start(1.35f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.5f, 0.75f);
            const float radius = 0.34f;
            foreach (Vector3 wheel in new[] { V(-0.42f, radius, -0.6f), V(-0.42f, radius, 0.6f), V(1.02f, radius, 0f) }) WireWheel(s, wheel, radius);

            var body = new SolidShape();
            // The tub: high at the back, low in front, where the feet stand.
            float Side(float y) => 0.47f + (y - 0.4f) * 0.08f;
            body.Body(Tone.Teal, new[] { P(-1.12f, 0.3f), P(-1.2f, 0.46f), P(-0.86f, 0.5f), P(-0.62f, 0.72f), P(-0.1f, 0.78f), P(0.02f, 0.62f), P(-0.02f, 0.34f), P(-0.3f, 0.26f) }, Side, 0.04f);
            body.OnBothSides(Tone.Yellow, new[] { P(-0.88f, 0.4f), P(-0.58f, 0.6f), P(-0.14f, 0.66f), P(-0.12f, 0.42f) }, Side);
            body.OnBothSides(Tone.Red, new[] { P(-0.66f, 0.44f), P(-0.4f, 0.58f), P(-0.24f, 0.46f) }, Side, 0.016f);
            body.Soft(Tone.Red, V(-0.36f, 0.68f, 0f), V(0.5f, 0.12f, 0.8f), 0.04f);
            body.Soft(Tone.Red, V(-0.1f, 0.7f, 0f), V(0.12f, 0.5f, 0.82f), 0.04f);
            // The hood is like a low arch, with a fringe in front.
            body.Body(Tone.TealDark, new[] { P(-0.95f, 1.52f), P(-0.9f, 1.6f), P(-0.5f, 1.72f), P(-0.05f, 1.68f), P(0.1f, 1.5f), P(-0.05f, 1.6f), P(-0.5f, 1.65f) }, y => 0.52f, 0.02f);
            for (int i = 0; i < 6; i++) body.Box(i % 2 == 0 ? Tone.Yellow : Tone.Cream, V(-0.94f, 1.42f, -0.43f + i * 0.172f), V(0.02f, 0.13f, 0.165f), true);
            foreach (int side in new[] { -1, 1 })
            {
                body.Rod(Tone.Chrome, V(-0.1f, 0.74f, side * 0.45f), V(0.06f, 1.55f, side * 0.48f), 0.018f, 0.018f, 5, false, false);
                body.Rod(Tone.Chrome, V(-0.6f, 0.7f, side * 0.46f), V(-0.88f, 1.55f, side * 0.48f), 0.018f, 0.018f, 5, false, false);
                body.Rod(Tone.Steel, V(-0.42f, radius, side * 0.44f), V(-0.42f, radius, side * 0.64f), 0.03f, 0.03f, 5);
                body.Bar(Tone.Yellow, V(-0.76f, 0.72f, side * 0.6f), V(-0.08f, 0.72f, side * 0.6f), 0.13f, 0.03f); // Over the wheel.
                body.Rod(Tone.Steel, V(0.55f, radius, side * 0.05f), V(1.02f, radius, side * 0.07f), 0.02f, 0.02f, 4, false, false);
                body.Rod(Tone.Steel, V(0.8f, 0.86f, side * 0.03f), V(1.02f, radius, side * 0.07f), 0.018f, 0.018f, 4, false, false);
            }
            // The frame, the saddle, and the bar that the driver holds.
            body.Rod(Tone.Red, V(-0.05f, 0.45f, 0f), V(0.55f, radius, 0f), 0.028f, 0.028f, 5, false, false);
            body.Rod(Tone.Red, V(0.55f, radius, 0f), V(0.82f, 0.9f, 0f), 0.028f, 0.028f, 5, false, false);
            body.Rod(Tone.Red, V(0f, 0.7f, 0f), V(0.8f, 0.8f, 0f), 0.028f, 0.028f, 5, false, false);
            body.Soft(Tone.Seat, V(0.82f, 0.9f, 0f), V(0.3f, 0.08f, 0.22f), 0.03f);
            body.Rod(Tone.Chrome, V(0.13f, 1.12f, -0.42f), V(0.13f, 1.12f, 0.42f), 0.022f, 0.022f, 5, true);

            Passenger(body, V(-0.38f, 0.8f, 0f));
            Driver(body, V(0.82f, 0.98f, 0f), V(0.7f, 1.46f, 0f), Tone.White, 0.13f, 1.14f, 0.34f);
            Add(s, body);
            foreach (int side in new[] { -1, 1 })
            {
                // The pedals are at 0.55. One turn for every two metres.
                MovingLeg(s, V(0.8f, 1f, side * 0.1f), V(0.42f, 0.78f, side * 0.13f), V(0.55f, radius + 0.04f, side * 0.12f), Tone.Blue, Tone.Carton, side < 0 ? 0f : 1f, new Vector4(0.32f, 0.13f, 0f, 0f));
            }
            HeadLight(s, -1.15f, 0f, 1f, 0.6f);
            return s;
        }

        /// <summary>A food cart on two wheels, with a glass case, a big pot and a striped roof. The seller walks behind it and pushes.</summary>
        public static LivingShape FoodCart()
        {
            LivingShape s = Start(1.55f);
            s.Soft(Shade, V(-0.35f, OverRoad, 0f), 1.05f, 0.75f);
            s.Soft(Shade, V(1.2f, OverRoad, 0f), 0.38f, 0.36f);
            const float radius = 0.36f;
            foreach (int side in new[] { -1, 1 }) WireWheel(s, V(-0.3f, radius, side * 0.5f), radius);

            var cart = new SolidShape();
            cart.Soft(Tone.Cream, V(-0.35f, 0.42f, 0f), V(1.4f, 0.56f, 0.8f), 0.03f);
            cart.Box(Tone.Teal, V(-0.35f, 0.42f, 0f), V(1.43f, 0.14f, 0.83f));
            cart.Box(Tone.WoodLight, V(-0.35f, 0.97f, 0f), V(1.5f, 0.05f, 0.9f), true);
            for (int i = 0; i < 4; i++)
            {
                foreach (int side in new[] { -1, 1 }) cart.Box(i % 2 == 0 ? Tone.Orange : Tone.Red, V(-0.8f + i * 0.3f, 0.62f, side * 0.402f), V(0.22f, 0.22f, 0.015f), true);
            }
            foreach (int side in new[] { -1, 1 })
            {
                cart.Bar(Tone.Wood, V(0.3f, 0.86f, side * 0.34f), V(0.98f, 0.96f, side * 0.34f), 0.05f, 0.05f);
                cart.Rod(Tone.Wood, V(0.2f, 0.45f, side * 0.3f), V(0.24f, 0.12f, side * 0.3f), 0.03f, 0.025f, 4, false, false); // It stands on these.
            }
            cart.Rod(Tone.Wood, V(0.96f, 0.96f, -0.38f), V(0.96f, 0.96f, 0.38f), 0.028f, 0.028f, 5, true);

            // The glass case in front: noodles, greens and meatballs on two shelves.
            cart.Box(Tone.GlassLight, V(-0.72f, 1.02f, 0f), V(0.6f, 0.5f, 0.7f));
            foreach (float y in new[] { 1.02f, 1.26f, 1.5f }) cart.Box(Tone.Wood, V(-0.72f, y, 0f), V(0.66f, 0.035f, 0.76f), true);
            foreach (int side in new[] { -1, 1 })
            {
                foreach (int end in new[] { -1, 1 }) cart.Box(Tone.Wood, V(-0.72f + end * 0.31f, 1.02f, side * 0.36f), V(0.035f, 0.5f, 0.035f));
                for (int i = 0; i < 4; i++)
                {
                    cart.Ball(i % 2 == 0 ? Tone.Yellow : Tone.GreenLight, V(-0.93f + i * 0.14f, 1.12f, side * 0.352f), V(0.13f, 0.12f, 0.05f), 5, 3);
                    cart.Ball(i % 2 == 0 ? Tone.Brown : Tone.Carton, V(-0.93f + i * 0.14f, 1.35f, side * 0.352f), V(0.12f, 0.1f, 0.05f), 5, 3);
                }
            }
            // The pot with its lid, a stack of bowls and a bottle.
            cart.Rod(Tone.Chrome, V(-0.08f, 1.02f, -0.12f), V(-0.08f, 1.3f, -0.12f), 0.2f, 0.21f, 10, false, false);
            cart.Rod(Tone.Steel, V(-0.08f, 1.3f, -0.12f), V(-0.08f, 1.36f, -0.12f), 0.22f, 0.07f, 10);
            for (int i = 0; i < 3; i++) cart.Rod(i % 2 == 0 ? Tone.White : Tone.Blue, V(0.2f, 1.02f + i * 0.05f, 0.2f), V(0.2f, 1.07f + i * 0.05f, 0.2f), 0.055f, 0.095f, 7);
            cart.Rod(Tone.Red, V(0f, 1.02f, 0.27f), V(0f, 1.2f, 0.27f), 0.035f, 0.02f, 5);

            // The striped roof on four posts, and a lamp under it.
            foreach (int side in new[] { -1, 1 })
            {
                foreach (float x in new[] { -1f, 0.3f }) cart.Rod(Tone.Wood, V(x, 1f, side * 0.38f), V(x, 1.93f, side * 0.4f), 0.022f, 0.022f, 4, false, false);
                const int stripes = 6;
                for (int i = 0; i < stripes; i++)
                {
                    Tone tone = i % 2 == 0 ? Tone.Red : Tone.Cream;
                    float a = -1.13f + i * 0.26f, b = a + 0.26f;
                    cart.Quad(tone, V(a, 2.1f, 0f), V(b, 2.1f, 0f), V(b, 1.9f, side * 0.56f), V(a, 1.9f, side * 0.56f), V(0f, 1f, side * 0.4f));
                    cart.Quad(tone, V(a, 1.9f, side * 0.56f), V(b, 1.9f, side * 0.56f), V(b - 0.02f, 1.8f, side * 0.565f), V(a + 0.02f, 1.8f, side * 0.565f), V(0f, 0f, side));
                }
            }
            foreach (int end in new[] { -1, 1 }) cart.Triangle(Tone.Red, V(-0.35f + end * 0.78f, 1.9f, -0.56f), V(-0.35f + end * 0.78f, 1.9f, 0.56f), V(-0.35f + end * 0.78f, 2.1f, 0f), V(end, 0f, 0f));
            cart.Ball(Tone.Lamp, V(0.1f, 1.74f, 0.3f), V(0.13f, 0.15f, 0.13f), 7, 4);

            Driver(cart, V(1.24f, 0.86f, 0f), V(1.18f, 1.36f, 0f), Tone.Green, 0.96f, 0.98f, 0.28f, true);
            Add(s, cart);
            foreach (int side in new[] { -1, 1 })
            {
                MovingLeg(s, V(1.24f, 0.88f, side * 0.1f), V(1.22f, 0.5f, side * 0.1f), V(1.24f, 0.08f, side * 0.1f), Tone.Brown, Tone.Brown, side < 0 ? 0f : 1f, new Vector4(0.16f, 0.24f, 1f, 0f));
            }
            s.Soft(Shine, V(-0.2f, OverRoad + 0.012f, 0f), 1.9f, 1.5f, true);
            return s;
        }

        // ----- People -----

        private static void Torso(SolidShape s, Vector3 hip, Vector3 neck, Tone shirt)
        {
            Vector3 middle = Vector3.Lerp(hip, neck, 0.55f);
            s.Rod(shirt, hip, middle, 0.16f, 0.185f, 8, true, false);
            s.Rod(shirt, middle, neck, 0.185f, 0.1f, 8);
        }

        private static void Limb(SolidShape s, Tone upper, Tone lower, Vector3 from, Vector3 bend, Vector3 to, float radius)
        {
            s.Rod(upper, from, bend, radius, radius * 0.9f, 6);
            s.Rod(lower, bend, to, radius * 0.88f, radius * 0.75f, 6);
        }

        private static void Passenger(SolidShape s, Vector3 seat)
        {
            Torso(s, seat, seat + V(0.02f, 0.4f, 0f), Tone.Yellow);
            s.Ball(Tone.Carton, seat + V(-0.03f, 0.55f, 0f), V(0.28f, 0.29f, 0.27f), 8, 4);
            // A headscarf that leaves the face open.
            s.Ball(Tone.Pink, seat + V(0.03f, 0.57f, 0f), V(0.33f, 0.35f, 0.34f), 8, 4);
            s.Rod(Tone.Pink, seat + V(0.02f, 0.3f, 0f), seat + V(0.03f, 0.5f, 0f), 0.2f, 0.12f, 8, false, false);
            Eyes(s, seat + V(-0.168f, 0.56f, 0f));
            foreach (int side in new[] { -1, 1 })
            {
                Limb(s, Tone.Pink, Tone.Pink, seat + V(0.02f, 0.04f, side * 0.1f), seat + V(-0.34f, 0.03f, side * 0.11f), seat + V(-0.44f, -0.32f, side * 0.11f), 0.08f);
                Limb(s, Tone.Yellow, Tone.Carton, seat + V(0.02f, 0.33f, side * 0.17f), seat + V(-0.06f, 0.14f, side * 0.24f), seat + V(-0.24f, 0.1f, side * 0.08f), 0.055f);
            }
        }

        /// <summary>Someone without legs, which move apart from the body. Both hands are on the bar.</summary>
        private static void Driver(SolidShape s, Vector3 hip, Vector3 neck, Tone shirt, float barX, float barY, float barZ, bool hasHat = false)
        {
            Torso(s, hip, neck, shirt);
            Vector3 head = neck + V(-0.05f, 0.19f, 0f);
            s.Ball(Tone.Carton, head, V(0.3f, 0.31f, 0.29f), 8, 4);
            Eyes(s, head + V(-0.149f, 0.01f, 0f));
            s.Ball(Tone.Rubber, head + V(0.025f, 0.045f, 0f), V(0.32f, 0.28f, 0.31f), 8, 4);
            if (hasHat) s.Rod(Tone.Bamboo, head + V(0f, 0.08f, 0f), head + V(0f, 0.25f, 0f), 0.34f, 0.015f, 10, true, false); // A farmer's hat.
            else
            {
                s.Ball(Tone.Red, head + V(0.02f, 0.085f, 0f), V(0.33f, 0.24f, 0.32f), 8, 4);
                s.Soft(Tone.RedDark, head + V(-0.17f, 0.06f, 0f), V(0.17f, 0.035f, 0.24f), 0.012f); // The peak of his cap.
            }
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 shoulder = neck + V(0.01f, -0.09f, side * 0.17f), hand = V(barX, barY, side * barZ);
                Limb(s, shirt, Tone.Carton, shoulder, Vector3.Lerp(shoulder, hand, 0.5f) + V(0.05f, -0.07f, side * 0.05f), hand, 0.058f);
            }
        }

        private static void Eyes(SolidShape s, Vector3 middle)
        {
            foreach (int side in new[] { -1, 1 }) s.Ball(Tone.Rubber, middle + V(0.008f, 0f, side * 0.06f), V(0.02f, 0.05f, 0.032f), 4, 2);
        }

        /// <summary>A leg whose foot goes round or walks. beside: 0 or 1, because the legs take turns.</summary>
        private static void MovingLeg(LivingShape s, Vector3 hip, Vector3 knee, Vector3 foot, Tone upper, Tone lower, float beside, Vector4 step)
        {
            s.Own = beside;
            Vector3 above = knee - hip, below = foot - knee;
            float Part(Vector3 p, Vector3 from, Vector3 way) => Math.Max(0f, Math.Min(1f, Vector3.Dot(p - from, way) / way.sqrMagnitude));
            var thigh = new SolidShape();
            thigh.Rod(upper, hip, knee, 0.085f, 0.07f, 6);
            Add(s, thigh, LivingShape.Leg, step, p => new Vector2(Part(p, hip, above), 0f));
            var shin = new SolidShape();
            shin.Rod(lower, knee, foot, 0.066f, 0.05f, 6);
            Add(s, shin, LivingShape.Leg, step, p => new Vector2(1f - Part(p, knee, below), Part(p, knee, below)));
            var shoe = new SolidShape();
            shoe.Soft(Tone.Rubber, foot + V(-0.04f, -0.05f, 0f), V(0.22f, 0.08f, 0.1f), 0.02f);
            Add(s, shoe, LivingShape.Leg, step, p => new Vector2(0f, 1f));
            s.Own = 0f;
        }

        // ----- Wheels and lamps -----

        /// <summary>Bright bars on both sides of a wheel that VehicleShapes made, so that it is seen turning.</summary>
        private static void Spokes(LivingShape s, Vector3 middle, float radius, float outside, float length, Tone tone)
        {
            var spokes = new SolidShape();
            for (int i = 0; i < 5; i++)
            {
                double turn = Math.PI * 2 * i / 5;
                Vector3 way = V((float)Math.Cos(turn), (float)Math.Sin(turn), 0f), beside = V(-way.y, way.x, 0f) * 0.022f;
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 z = V(0f, 0f, side * outside);
                    spokes.Quad(tone, way * 0.03f - beside + z, way * length - beside + z, way * length + beside + z, way * 0.03f + beside + z, z);
                }
            }
            AddWheel(s, spokes, middle, radius);
        }

        /// <summary>A thin wheel that one can look through, as on a bicycle.</summary>
        private static void WireWheel(LivingShape s, Vector3 middle, float radius)
        {
            var wheel = new SolidShape();
            const int parts = 12;
            const float half = 0.028f;
            float inner = radius - 0.055f;
            for (int i = 0; i < parts; i++)
            {
                double a = Math.PI * 2 * i / parts, b = Math.PI * 2 * (i + 1) / parts;
                Vector3 from = V((float)Math.Cos(a), (float)Math.Sin(a), 0f), to = V((float)Math.Cos(b), (float)Math.Sin(b), 0f), z = V(0f, 0f, half);
                wheel.Quad(Tone.Rubber, from * radius - z, to * radius - z, to * radius + z, from * radius + z, from + to);
                foreach (int side in new[] { -1, 1 }) wheel.Quad(Tone.Rubber, from * radius + z * side, to * radius + z * side, to * inner + z * side, from * inner + z * side, z * side);
            }
            for (int i = 0; i < 4; i++)
            {
                double turn = Math.PI * i / 4;
                Vector3 way = V((float)Math.Cos(turn), (float)Math.Sin(turn), 0f) * inner;
                wheel.Bar(Tone.Chrome, way * -1f, way, 0.02f, 0.02f, false);
            }
            wheel.Rod(Tone.Steel, V(0f, 0f, -0.05f), V(0f, 0f, 0.05f), 0.045f, 0.045f, 6, true);
            AddWheel(s, wheel, middle, radius);
        }

        private static void AddWheel(LivingShape s, SolidShape wheel, Vector3 middle, float radius)
        {
            s.Home = new Vector4(middle.x, middle.y, middle.z, LivingShape.Vehicle);
            Add(s, wheel, LivingShape.Wheel, new Vector4(radius, 0f, 0f, 0f));
            s.Home = new Vector4(0f, 0f, 0f, LivingShape.Vehicle);
        }

        /// <summary>Soft light on the road, only while the lamps are on.</summary>
        private static void HeadLight(LivingShape s, float front, float z, float length, float halfWidth)
        {
            s.Soft(Shine, V(front - length * 0.75f, OverRoad + 0.012f, z), length, halfWidth, true);
        }

        /// <summary>Puts a shape into the mesh with its soft edges. Corners with the same numbers are kept once.</summary>
        private static void Add(LivingShape s, SolidShape from, float part = LivingShape.Body, Vector4 more = default, Func<Vector3, Vector2> pull = null)
        {
            Vector3[] normals = from.SoftNormals();
            var known = new Dictionary<(Vector3, Vector3, int), int>();
            var corners = new int[from.Points.Count];
            for (int i = 0; i < corners.Length; i++)
            {
                var tone = (Tone)from.Tones[i];
                var key = (from.Points[i], normals[i], from.Tones[i]);
                if (!known.TryGetValue(key, out corners[i]))
                {
                    s.As(part == LivingShape.Body && (tone == Tone.Lamp || tone == Tone.TailLamp) ? LivingShape.Lamp : part, more);
                    known.Add(key, corners[i] = s.Point(from.Points[i], normals[i], from.ColourOf(i), more, pull != null ? pull(from.Points[i]) : default));
                }
            }
            for (int i = 0; i < corners.Length; i += 3) s.Join(corners[i], corners[i + 1], corners[i + 2]);
        }
    }
}
