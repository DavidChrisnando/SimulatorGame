using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// What passes before the first star in the place of the motorbike, the second motorbike and the car. The becak and the food cart are
    /// old enough. The numbers for the shader are in the mesh, so its wheels and pedals turn by themselves.
    /// </summary>
    public static partial class TrafficShapes
    {
        /// <summary>An old motorbike on its way to the market, with a rider who wears half a helmet.</summary>
        public static LivingShape OldMotorbike()
        {
            LivingShape s = Start(1f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.15f, 0.42f);
            Add(s, VehicleShapes.OldMotorbike(false));
            foreach (float x in new[] { -0.62f, 0.6f }) TurningWheel(s, V(x, 0.28f, 0f), 0.28f);

            var rider = new SolidShape();
            Vector3 neck = V(0.18f, 1.26f, 0f), head = neck + V(-0.06f, 0.2f, 0f);
            Torso(rider, V(0.32f, 0.8f, 0f), neck, Tone.HouseWall);
            foreach (int side in new[] { -1, 1 })
            {
                Limb(rider, Tone.HouseWall, Tone.Carton, V(0.18f, 1.19f, side * 0.17f), V(-0.04f, 1f, side * 0.29f), V(-0.31f, 1.1f, side * 0.28f), 0.06f);
                Limb(rider, Tone.Brown, Tone.Brown, V(0.3f, 0.86f, side * 0.1f), V(-0.12f, 0.8f, side * 0.2f), V(0f, 0.33f, side * 0.19f), 0.085f);
                rider.Soft(Tone.Rubber, V(-0.04f, 0.25f, side * 0.19f), V(0.22f, 0.08f, 0.09f), 0.02f);
            }
            rider.Ball(Tone.Carton, head, V(0.29f, 0.3f, 0.28f), 8, 4);
            Eyes(rider, head + V(-0.143f, 0f, 0f));
            rider.Rod(Tone.Rubber, head + V(0.02f, 0.02f, 0f), head + V(0.02f, 0.1f, 0f), 0.165f, 0.165f, 8, false, false);
            rider.Rod(Tone.Yellow, head + V(0.02f, 0.1f, 0f), head + V(0.02f, 0.2f, 0f), 0.17f, 0.09f, 8);
            Add(s, rider);
            HeadLight(s, -1f, 0f, 1.4f, 0.65f); // Weaker than a new one.
            return s;
        }

        /// <summary>Someone who comes from the fields on a bicycle, with grass for the goats.</summary>
        public static LivingShape LoadedBicycle()
        {
            LivingShape s = Start(1f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.1f, 0.4f);
            const float radius = 0.33f, front = -0.58f, back = 0.58f;
            foreach (float x in new[] { front, back }) TurningWheel(s, V(x, radius, 0f), radius);

            var body = new SolidShape();
            Vector3 pedals = V(0.02f, 0.32f, 0f), head = V(-0.4f, 0.9f, 0f), saddle = V(0.2f, 0.86f, 0f), axle = V(back, radius, 0f);
            void Tube(Vector3 from, Vector3 to) => body.Rod(Tone.LeafDark, from, to, 0.022f, 0.022f, 4, false, false);
            Tube(head + V(0.02f, -0.08f, 0f), V(0.15f, 0.76f, 0f));
            Tube(head + V(0.04f, -0.16f, 0f), pedals);
            Tube(pedals, saddle);
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 beside = V(0f, 0f, side * 0.05f);
                Tube(V(front, radius, 0f) + beside, head + V(0.02f, -0.12f, 0f) + beside * 0.5f);
                Tube(axle + beside, V(0.16f, 0.74f, 0f) + beside * 0.5f);
                Tube(axle + beside, pedals + beside * 0.5f);
                // The handlebar comes back to the rider.
                body.Rod(Tone.Chrome, V(-0.38f, 1.02f, 0f), V(-0.34f, 1.05f, side * 0.24f), 0.016f, 0.016f, 4, false, false);
                body.Rod(Tone.Rubber, V(-0.34f, 1.05f, side * 0.24f), V(-0.19f, 1.02f, side * 0.27f), 0.024f, 0.024f, 4);
            }
            body.Rod(Tone.Chrome, head + V(0.03f, -0.15f, 0f), V(-0.38f, 1.03f, 0f), 0.022f, 0.022f, 4, false, false);
            body.Soft(Tone.Brown, saddle, V(0.28f, 0.07f, 0.18f), 0.025f);
            body.Rod(Tone.Lamp, V(-0.45f, 0.9f, 0f), V(-0.51f, 0.9f, 0f), 0.05f, 0.05f, 6);
            // A bundle of grass that a rope holds in its middle, on a rack over the back wheel.
            body.Box(Tone.Steel, V(0.62f, 0.7f, 0f), V(0.5f, 0.03f, 0.2f), true);
            foreach (int side in new[] { -1, 1 })
            {
                body.Rod(Tone.LeafLight, V(0.64f, 0.92f, 0f), V(0.65f, 0.92f, side * 0.33f), 0.14f, 0.25f, 7, false, false);
                body.Rod(Tone.GreenLight, V(0.65f, 0.92f, side * 0.33f), V(0.65f, 0.92f, side * 0.35f), 0.25f, 0.14f, 7);
            }
            body.Rod(Tone.CartonDark, V(0.64f, 0.92f, -0.04f), V(0.64f, 0.92f, 0.04f), 0.17f, 0.17f, 7, false, false);
            Driver(body, V(0.2f, 0.96f, 0f), V(0.06f, 1.4f, 0f), Tone.Red, -0.22f, 1.04f, 0.26f, true);
            Add(s, body);

            // One turn of the pedals for almost four metres.
            const float turn = 0.6f, crank = 0.12f;
            var cranks = new SolidShape();
            cranks.Rod(Tone.Steel, V(0f, 0f, -0.04f), V(0f, 0f, -0.05f), 0.08f, 0.08f, 7);
            cranks.Bar(Tone.Steel, V(0f, 0f, -0.07f), V(crank, 0f, -0.07f), 0.025f, 0.025f, false);
            cranks.Bar(Tone.Steel, V(0f, 0f, 0.07f), V(-crank, 0f, 0.07f), 0.025f, 0.025f, false);
            AddWheel(s, cranks, pedals, turn);
            foreach (int side in new[] { -1, 1 })
            {
                MovingLeg(s, V(0.18f, 0.94f, side * 0.09f), V(-0.12f, 0.68f, side * 0.13f), pedals + V(0f, 0.05f, side * 0.12f), Tone.Blue, Tone.Carton, side < 0 ? 0f : 1f, new Vector4(turn, crank, 0f, 0f));
            }
            HeadLight(s, -0.95f, 0f, 0.8f, 0.4f);
            return s;
        }

        public static LivingShape Oplet()
        {
            LivingShape s = Start(1.3f);
            s.Soft(Shade, V(0f, OverRoad, 0f), 1.6f, 0.92f);
            Add(s, VehicleShapes.Oplet());
            foreach (float x in new[] { -0.77f, 0.77f }) Spokes(s, V(x, 0.29f, 0f), 0.29f, 0.668f, 0.16f, Tone.Steel);
            HeadLight(s, -1.3f, 0f, 1.7f, 1f);
            return s;
        }

        private static void TurningWheel(LivingShape s, Vector3 middle, float radius)
        {
            var wheel = new SolidShape();
            VehicleShapes.SpokedWheel(wheel, Vector3.zero, radius);
            AddWheel(s, wheel, middle, radius);
        }
    }
}
