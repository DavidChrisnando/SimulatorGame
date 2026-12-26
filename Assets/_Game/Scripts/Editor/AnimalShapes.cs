using System;
using UnityEngine;
using Ring = HotelJuragan.EditorTools.LivingShape.Ring;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The animals around the hotel, all in one mesh. Homes are in metres, with x along the street and z going north. LivingThings.hlsl
    /// moves them. They are a little larger than real ones, so that a player with a phone recognises them.
    /// </summary>
    public static class AnimalShapes
    {
        // Where nobody walks: behind the bamboo fence opposite the gate, and on the grass east of Pak RT's house.
        private static readonly Vector3 HenHome = new Vector3(-0.1f, 0.02f, -4.2f);
        private static readonly Vector3 HenRoof = new Vector3(-8.3f, 0f, -4.35f); // Under the pos ronda.
        private static readonly Vector3 RoosterHome = new Vector3(18.4f, 0.02f, 12.3f); // Behind the clinic, beside the lane.
        private static readonly Vector3 RoosterRoof = new Vector3(18.5f, 0f, 13.5f); // In front of the coop.

        private static readonly Color32 Beak = LivingShape.Hex(0xE2A23C);
        private static readonly Color32 Comb = LivingShape.Hex(0xD23A34);
        private static readonly Color32 Eye = LivingShape.Hex(0x241C1A);
        private static readonly Color32 Shade = new Color32(0, 0, 0, 105);

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static Color32 Hex(int colour) => LivingShape.Hex(colour);

        public static LivingShape All()
        {
            var s = new LivingShape { Room = new Bounds(V(0f, 3f, 6f), V(62f, 12f, 46f)) };
            // The soft spots come first, so that the animals are drawn over them.
            Spot(s, LivingShape.Chicken, HenHome, 0.21f, HenRest, 0f, 0.15f, 0.22f);
            for (int i = 1; i <= 4; i++) Spot(s, LivingShape.Chick, HenHome, 0.21f, HenRest, i, 0.2f, 0.26f);
            Spot(s, LivingShape.Chicken, RoosterHome, 0.62f, RoosterRest(0f), 0f, 0.17f, 0.26f);
            Spot(s, LivingShape.Chicken, RoosterHome, 0.9f, RoosterRest(0.55f), 0f, 0.15f, 0.22f);

            Hen(s, HenHome, 0.21f, HenRest, Hex(0xB9764A), Hex(0xD9A268), Hex(0x6E4530));
            for (int i = 1; i <= 4; i++) Chick(s, i);
            Rooster(s, RoosterHome, 0.62f, RoosterRest(0f));
            Hen(s, RoosterHome, 0.9f, RoosterRest(0.55f), Hex(0xE9E0CF), Hex(0xF6F0E4), Hex(0x8C8379));

            // Two doves on the board of the warung, and swallows on the wires at both ends of the street.
            Dove(s, V(-11.35f, 3.605f, 3.9f), 0.1f);
            Dove(s, V(-11.72f, 3.605f, 3.9f), 0.55f);
            var swallows = new[] { V(18.02f, 0f, 4.07f), V(18.3f, 0f, 4.07f), V(18.86f, 0f, 4.07f), V(-18.2f, 0f, 4.07f), V(-18.52f, 0f, 4.07f) };
            for (int i = 0; i < swallows.Length; i++) Swallow(s, V(swallows[i].x, WireHeight(swallows[i].x), swallows[i].z), (i * 0.37f + 0.05f) % 1f);

            Egret(s, V(9.3f, 0f, 20.5f), 0.3f);
            // Not quite a V, as birds fly that aren't in a hurry.
            var flock = new[] { V(0f, 0f, 0f), V(0.9f, 0.1f, 0.6f), V(1f, -0.1f, -0.75f), V(1.95f, 0.15f, 1.35f), V(2.1f, 0f, -1.3f), V(3.1f, 0.2f, -1.7f), V(3.3f, -0.05f, 1.9f) };
            for (int i = 0; i < flock.Length; i++) FlockBird(s, flock[i], (i * 0.29f + 0.1f) % 1f);

            Cat(s, V(11.5f, 0.16f, 4.42f));
            Gecko(s, V(-10.62f, 1.75f, 4.785f), 0.4f);
            Dragonfly(s, V(5.4f, 1.15f, 3.35f), 0.15f, Hex(0xC9463B));
            Dragonfly(s, V(-3.9f, 0.85f, -2.95f), 0.5f, Hex(0x2F8E9E));
            Dragonfly(s, V(9.2f, 0.8f, -2.95f), 0.85f, Hex(0x3F7FC0));
            return s;
        }

        // x and y: the place under the roof. z: how far it walks.
        private static readonly Vector4 HenRest = new Vector4(HenRoof.x, HenRoof.z, 2f, 0f);

        private static Vector4 RoosterRest(float beside) => new Vector4(RoosterRoof.x, RoosterRoof.z + beside, 2.1f, 0f);

        /// <summary>The first stretch of the wire from a pole at 17.6, which is drawn in StreetShapes.</summary>
        private static float WireHeight(float x) => 4.4f - (Math.Abs(x) - 17.6f) / 3.1f * 0.135f + 0.012f;

        private static void Spot(LivingShape s, float kind, Vector3 home, float own, Vector4 rest, float chick, float halfX, float halfZ)
        {
            Start(s, kind, home, own);
            var more = new Vector4(rest.x, rest.y, rest.z, chick);
            int from = s.Points.Count;
            s.Soft(Shade, V(0f, 0f, -0.01f), halfX, halfZ);
            for (int i = from; i < s.Mores.Count; i++) s.Mores[i] = more;
        }

        private static void Start(LivingShape s, float kind, Vector3 home, float own)
        {
            s.Home = new Vector4(home.x, home.y, home.z, kind);
            s.Own = own;
            s.Sun = 255;
            s.As(LivingShape.Body);
        }

        private static Func<float, float, Color32> Plain(Color32 colour) => (along, up) => colour;

        /// <summary>Another colour from below and from above.</summary>
        private static Func<float, float, Color32> Two(Color32 below, Color32 above, float edge = 0f) => (along, up) => up > edge ? above : below;

        private static void Eyes(LivingShape s, float x, float y, float z, float size)
        {
            foreach (int side in new[] { -1, 1 })
            {
                var middle = V(side * x, y, z);
                s.Quad(Eye, middle + V(0f, size, 0f), middle + V(side * 0.002f, 0f, size), middle + V(0f, -size, 0f), middle + V(side * 0.002f, 0f, -size), V(side, 0f, 0f));
            }
        }

        // ----- Chickens -----

        private static void Hen(LivingShape s, Vector3 home, float own, Vector4 rest, Color32 body, Color32 neck, Color32 dark)
        {
            Start(s, LivingShape.Chicken, home, own);
            s.As(LivingShape.Body, rest);
            s.Round(new[] { new Ring(-0.21f, 0.35f, 0.02f, 0.045f), new Ring(-0.14f, 0.29f, 0.08f, 0.08f), new Ring(-0.02f, 0.245f, 0.115f, 0.1f), new Ring(0.09f, 0.26f, 0.095f, 0.095f), new Ring(0.15f, 0.31f, 0.05f, 0.06f) }, 8,
                (along, up) => along < 0.1f ? dark : up < -0.8f ? neck : body);
            // The tail stands up like an open fan.
            s.Quad(dark, V(-0.02f, 0.3f, -0.15f), V(-0.045f, 0.45f, -0.27f), V(0f, 0.475f, -0.235f), V(0f, 0.33f, -0.12f), V(-1f, 0f, 0f));
            s.Quad(dark, V(0.02f, 0.3f, -0.15f), V(0.045f, 0.45f, -0.27f), V(0f, 0.475f, -0.235f), V(0f, 0.33f, -0.12f), V(1f, 0f, 0f));
            FoldedWings(s, 0.108f, 0.265f, 0.05f, 0.21f, 0.085f, dark, body);
            ChickenHead(s, rest, neck, 0f, 0.8f);
            ChickenLegs(s, rest);
        }

        private static void Rooster(LivingShape s, Vector3 home, float own, Vector4 rest)
        {
            Color32 body = Hex(0x9C3F26), gold = Hex(0xE79A35), green = Hex(0x1F5147), blue = Hex(0x24435C);
            Start(s, LivingShape.Chicken, home, own);
            s.As(LivingShape.Body, rest);
            s.Round(new[] { new Ring(-0.2f, 0.37f, 0.03f, 0.05f), new Ring(-0.12f, 0.31f, 0.08f, 0.08f), new Ring(0.01f, 0.265f, 0.11f, 0.1f), new Ring(0.11f, 0.3f, 0.095f, 0.105f), new Ring(0.16f, 0.37f, 0.055f, 0.07f) }, 8,
                (along, up) => up < -0.3f ? green : along > 0.7f ? gold : body);
            // Long feathers that rise from the tail and fall in an arch.
            for (int i = 0; i < 5; i++)
            {
                float x = (i - 2) * 0.018f, far = 1f - Math.Abs(i - 2) * 0.14f;
                Color32 colour = i % 2 == 0 ? green : blue;
                Vector3 a = V(x * 0.6f, 0.36f, -0.16f), b = V(x * 1.4f, 0.36f + 0.2f * far, -0.27f), c = V(x * 2f, 0.36f + 0.17f * far, -0.27f - 0.13f * far), d = V(x * 2.2f, 0.36f + 0.02f * far, -0.27f - 0.18f * far);
                var wide = V(0.021f, 0f, 0f);
                var thick = V(0f, 0.045f, 0.03f);
                Vector3 outwards = V(x + 0.001f, 0.6f, -0.3f);
                s.Quad(colour, a - wide, b - wide, b + wide - thick, a + wide - thick, outwards);
                s.Quad(colour, b - wide, c - wide, c + wide - thick * 0.6f, b + wide - thick, outwards);
                s.Triangle(colour, c - wide, d, c + wide - thick * 0.6f, outwards);
            }
            FoldedWings(s, 0.108f, 0.285f, 0.06f, 0.2f, 0.09f, green, gold);
            ChickenHead(s, rest, gold, 0.06f, 1.7f);
            ChickenLegs(s, rest);
        }

        private static void ChickenHead(LivingShape s, Vector4 rest, Color32 neck, float higher, float comb)
        {
            s.As(LivingShape.Head, rest);
            float h = higher;
            s.Round(new[] { new Ring(0.1f, 0.29f, 0.07f, 0.055f), new Ring(0.145f, 0.37f + h * 0.6f, 0.042f, 0.045f), new Ring(0.165f, 0.43f + h, 0.042f, 0.042f), new Ring(0.2f, 0.445f + h, 0.034f, 0.034f), new Ring(0.222f, 0.44f + h, 0.012f, 0.014f) }, 7, Plain(neck));
            s.Triangle(Beak, V(-0.014f, 0.45f + h, 0.212f), V(0.014f, 0.45f + h, 0.212f), V(0f, 0.432f + h, 0.262f), Vector3.up);
            s.Triangle(Beak, V(-0.014f, 0.45f + h, 0.212f), V(0f, 0.425f + h, 0.215f), V(0f, 0.432f + h, 0.262f), V(-1f, 0f, 0f));
            s.Triangle(Beak, V(0.014f, 0.45f + h, 0.212f), V(0f, 0.425f + h, 0.215f), V(0f, 0.432f + h, 0.262f), V(1f, 0f, 0f));
            // The comb has three points. It is thick enough to see from above.
            float top = 0.47f + h;
            for (int i = 0; i < 3; i++)
            {
                float z = 0.155f + i * 0.024f, high = (i == 1 ? 0.042f : 0.032f) * comb;
                foreach (int side in new[] { -1, 1 }) s.Triangle(Comb, V(side * 0.011f, top, z - 0.017f), V(side * 0.011f, top, z + 0.017f), V(0f, top + high, z - 0.006f), V(side, 0.4f, 0f));
            }
            foreach (int side in new[] { -1, 1 }) s.Triangle(Comb, V(side * 0.012f, 0.425f + h, 0.2f), V(side * 0.012f, 0.425f + h, 0.222f), V(side * 0.01f, 0.425f + h - 0.035f * comb, 0.213f), V(side, 0f, 0f));
            Eyes(s, 0.0385f, 0.452f + h, 0.19f, 0.0085f);
        }

        private static void ChickenLegs(LivingShape s, Vector4 rest)
        {
            s.As(LivingShape.Leg, rest);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.045f;
                s.Stick(Beak, V(x, 0.19f, 0f), V(x, 0.01f, 0.005f), 0.014f, 0.009f);
                s.Triangle(Beak, V(x - 0.035f, 0.006f, 0.055f), V(x, 0.014f, -0.02f), V(x + 0.035f, 0.006f, 0.055f), Vector3.up);
            }
        }

        /// <summary>A wing that lies on the side of the body, as a soft leaf with a darker end.</summary>
        private static void FoldedWings(LivingShape s, float x, float y, float front, float length, float high, Color32 end, Color32 colour)
        {
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 a = V(side * (x - 0.018f), y + 0.02f, front), top = V(side * (x - 0.004f), y + high * 0.5f, front - length * 0.4f), low = V(side * (x + 0.008f), y - high * 0.45f, front - length * 0.35f), tip = V(side * (x - 0.035f), y + 0.035f, front - length);
                Vector3 middle = V(side * (x + 0.022f), y, front - length * 0.4f);
                s.Triangle(colour, a, middle, top, V(side, 0.6f, 0f));
                s.Triangle(colour, a, low, middle, V(side, -0.2f, 0f));
                s.Triangle(end, top, middle, tip, V(side, 0.6f, 0f));
                s.Triangle(end, middle, low, tip, V(side, -0.2f, 0f));
            }
        }

        private static void Chick(LivingShape s, int number)
        {
            Color32 yellow = Hex(number == 3 ? 0xC79A5E : 0xF6CF55), light = Hex(number == 3 ? 0xE3C08A : 0xFBE08A);
            Start(s, LivingShape.Chick, HenHome, 0.21f);
            var rest = new Vector4(HenRest.x, HenRest.y, HenRest.z, number);
            s.As(LivingShape.Body, rest);
            // Round as a ball. The shader makes it small.
            s.Round(new[] { new Ring(-0.17f, 0.29f, 0.012f, 0.02f), new Ring(-0.1f, 0.25f, 0.095f, 0.09f), new Ring(0.02f, 0.245f, 0.12f, 0.11f), new Ring(0.12f, 0.27f, 0.05f, 0.06f) }, 6, Two(light, yellow, -0.4f));
            s.As(LivingShape.Head, rest);
            s.Round(new[] { new Ring(0.03f, 0.39f, 0.03f, 0.03f), new Ring(0.07f, 0.41f, 0.085f, 0.08f), new Ring(0.14f, 0.41f, 0.075f, 0.07f), new Ring(0.185f, 0.4f, 0.02f, 0.02f) }, 6, Two(light, yellow, -0.4f));
            s.Triangle(Beak, V(-0.022f, 0.41f, 0.18f), V(0.022f, 0.41f, 0.18f), V(0f, 0.39f, 0.245f), Vector3.up);
            Eyes(s, 0.074f, 0.425f, 0.14f, 0.015f);
            s.As(LivingShape.Leg, rest);
            foreach (int side in new[] { -1, 1 }) s.Triangle(Beak, V(side * 0.045f - 0.015f, 0.17f, 0f), V(side * 0.045f + 0.015f, 0.17f, 0f), V(side * 0.045f, 0f, 0.04f), Vector3.forward);
        }

        // ----- Birds -----

        private static void Dove(LivingShape s, Vector3 home, float own)
        {
            Color32 grey = Hex(0xA9A3A6), pink = Hex(0xC9A596), dark = Hex(0x6F6A70), pale = Hex(0xD9D3D0);
            Start(s, LivingShape.Dove, home, own);
            s.Round(new[] { new Ring(-0.12f, 0.085f, 0.022f, 0.018f), new Ring(-0.05f, 0.1f, 0.055f, 0.05f), new Ring(0.03f, 0.115f, 0.066f, 0.064f), new Ring(0.085f, 0.15f, 0.045f, 0.05f), new Ring(0.095f, 0.185f, 0.028f, 0.03f) }, 7, Two(pink, grey, 0.35f));
            Tail(s, 0.09f, -0.1f, -0.25f, 0.022f, 0.04f, dark, pale);
            BirdWings(s, 0.05f, 0.135f, 0.055f, 0.13f, 0.3f, 0.11f, grey, dark);
            BirdLegs(s, 0.075f, 0.01f, 0.022f, 0.007f, Hex(0xC25B4A));
            s.As(LivingShape.Head, new Vector4(0.18f, 0.085f, 0f, 0f));
            s.Round(new[] { new Ring(0.052f, 0.205f, 0.018f, 0.018f), new Ring(0.078f, 0.215f, 0.034f, 0.034f), new Ring(0.112f, 0.213f, 0.026f, 0.026f), new Ring(0.13f, 0.208f, 0.008f, 0.008f) }, 6, Plain(grey));
            s.Triangle(Eye, V(-0.007f, 0.212f, 0.126f), V(0.007f, 0.212f, 0.126f), V(0f, 0.203f, 0.158f), Vector3.up);
            Eyes(s, 0.031f, 0.221f, 0.1f, 0.0065f);
        }

        private static void Swallow(LivingShape s, Vector3 home, float own)
        {
            Color32 blue = Hex(0x2B3A5C), white = Hex(0xF3EADB), rust = Hex(0xB4583A);
            Start(s, LivingShape.Swallow, home, own);
            // Sits upright, so its white belly is what the player sees from the street.
            s.Round(new[] { new Ring(-0.075f, 0.05f, 0.012f, 0.014f), new Ring(-0.03f, 0.075f, 0.04f, 0.04f), new Ring(0.02f, 0.11f, 0.048f, 0.05f), new Ring(0.045f, 0.15f, 0.03f, 0.03f) }, 6, Two(white, blue, 0.3f));
            // Two long points make the tail.
            foreach (int side in new[] { -1, 1 }) s.Triangle(blue, V(side * 0.002f, 0.055f, -0.065f), V(side * 0.022f, 0.06f, -0.06f), V(side * 0.04f, 0.008f, -0.2f), V(side * 0.2f, 1f, 0f));
            BirdWings(s, 0.036f, 0.115f, 0.03f, 0.09f, 0.27f, 0.075f, blue, blue);
            BirdLegs(s, 0.055f, 0.01f, 0.014f, 0.005f, Eye);
            s.As(LivingShape.Head, new Vector4(0.15f, 0.04f, 0f, 0f));
            s.Round(new[] { new Ring(0.012f, 0.168f, 0.016f, 0.016f), new Ring(0.036f, 0.175f, 0.034f, 0.032f), new Ring(0.068f, 0.17f, 0.024f, 0.022f), new Ring(0.085f, 0.166f, 0.006f, 0.006f) }, 6, Two(rust, blue, -0.2f));
            s.Triangle(Eye, V(-0.007f, 0.168f, 0.08f), V(0.007f, 0.168f, 0.08f), V(0f, 0.162f, 0.1f), Vector3.up);
        }

        private static void Egret(LivingShape s, Vector3 home, float own)
        {
            Color32 white = Hex(0xFBF8F0), shade = Hex(0xE4E2DC), black = Hex(0x35322F);
            Start(s, LivingShape.Egret, home, own);
            s.Round(new[] { new Ring(-0.28f, 0.44f, 0.015f, 0.02f), new Ring(-0.14f, 0.49f, 0.075f, 0.07f), new Ring(0.02f, 0.53f, 0.1f, 0.095f), new Ring(0.13f, 0.58f, 0.055f, 0.065f), new Ring(0.17f, 0.64f, 0.03f, 0.035f) }, 7, Two(shade, white, -0.5f));
            BirdWings(s, 0.08f, 0.56f, 0.08f, 0.26f, 0.78f, 0.24f, white, shade);
            s.As(LivingShape.Leg, new Vector4(0.45f, -0.02f, 0f, 0f));
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.035f;
                s.Stick(black, V(x, 0.47f, -0.02f), V(x, 0.24f, -0.035f), 0.012f, 0.01f);
                s.Stick(black, V(x, 0.24f, -0.035f), V(x, 0f, 0f), 0.01f, 0.008f);
                s.Triangle(black, V(x - 0.03f, 0.006f, 0.07f), V(x, 0.01f, -0.03f), V(x + 0.03f, 0.006f, 0.07f), Vector3.up);
            }
            // The neck is an S.
            s.As(LivingShape.Head, new Vector4(0.6f, 0.13f, 0f, 0f));
            s.Round(new[] { new Ring(0.13f, 0.6f, 0.045f, 0.05f), new Ring(0.2f, 0.69f, 0.026f, 0.03f), new Ring(0.17f, 0.8f, 0.022f, 0.022f), new Ring(0.175f, 0.9f, 0.024f, 0.022f) }, 6, Plain(white));
            s.Round(new[] { new Ring(0.14f, 0.92f, 0.015f, 0.018f), new Ring(0.18f, 0.93f, 0.034f, 0.034f), new Ring(0.235f, 0.92f, 0.018f, 0.018f), new Ring(0.36f, 0.895f, 0.004f, 0.004f) }, 6, (along, up) => along > 0.6f ? Beak : white);
        }

        /// <summary>Few triangles, because it is always high above the street.</summary>
        private static void FlockBird(LivingShape s, Vector3 home, float own)
        {
            Color32 dark = Hex(0xF4EEE2), light = Hex(0xCFC8C0);
            Start(s, LivingShape.Flock, home, own);
            s.Round(new[] { new Ring(-0.2f, 0f, 0.004f, 0.004f), new Ring(-0.02f, 0f, 0.05f, 0.04f), new Ring(0.17f, 0.01f, 0.004f, 0.004f) }, 5, Two(light, dark));
            BirdWings(s, 0.03f, 0.02f, 0.06f, 0.14f, 0.42f, 0.12f, dark, dark);
        }

        private static void Tail(LivingShape s, float y, float front, float back, float halfFront, float halfBack, Color32 colour, Color32 edge)
        {
            float middle = front + (back - front) * 0.8f;
            s.Quad(colour, V(-halfFront, y, front), V(-halfBack * 0.95f, y - 0.012f, middle), V(halfBack * 0.95f, y - 0.012f, middle), V(halfFront, y, front), Vector3.up);
            s.Quad(edge, V(-halfBack * 0.95f, y - 0.012f, middle), V(-halfBack, y - 0.016f, back), V(halfBack, y - 0.016f, back), V(halfBack * 0.95f, y - 0.012f, middle), Vector3.up);
        }

        /// <summary>
        /// Wings that lie along the body, with the place of each point when they are open. x and y: where they start. chord: how long
        /// they are from front to back. span: how far an open tip is from the middle.
        /// </summary>
        private static void BirdWings(LivingShape s, float x, float y, float front, float chord, float span, float folded, Color32 colour, Color32 tip)
        {
            float back = front - chord;
            foreach (int side in new[] { -1, 1 })
            {
                // Folded place, open place.
                var points = new[]
                {
                    (V(side * x * 0.8f, y + 0.012f, front), V(side * x * 0.7f, y, front)),
                    (V(side * x * 0.7f, y + 0.02f, back + chord * 0.25f), V(side * x * 0.7f, y, back)),
                    (V(side * (x + 0.012f), y - 0.01f, front - chord * 0.35f), V(side * span * 0.5f, y, front + chord * 0.12f)),
                    (V(side * (x + 0.004f), y - 0.01f, back), V(side * span * 0.45f, y, back + chord * 0.12f)),
                    (V(side * x * 0.35f, y - folded * 0.25f, back - folded), V(side * span, y, front - chord * 0.55f))
                };
                void Face(Color32 paint, int a, int b, int c)
                {
                    int From(int i) => s.Point(points[i].Item1, V(side, 0.9f, 0f), paint, points[i].Item2, default);
                    s.Join(From(a), From(b), From(c));
                }

                s.As(LivingShape.Wing);
                Face(colour, 0, 1, 2);
                Face(colour, 1, 3, 2);
                Face(tip, 2, 3, 4);
            }
        }

        private static void BirdLegs(LivingShape s, float hip, float z, float x, float half, Color32 colour)
        {
            s.As(LivingShape.Leg, new Vector4(hip, z, 0f, 0f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Triangle(colour, V(side * x - half, hip, z), V(side * x + half, hip, z), V(side * x, 0f, z + 0.01f), Vector3.forward);
                s.Triangle(colour, V(side * x - half * 1.6f, 0.003f, z + 0.03f), V(side * x + half * 1.6f, 0.003f, z + 0.03f), V(side * x, 0.003f, z - 0.015f), Vector3.up);
            }
        }

        // ----- The cat, the gecko and dragonflies -----

        /// <summary>A three-coloured cat, curled up on Pak RT's porch with its tail around it.</summary>
        private static void Cat(LivingShape s, Vector3 home)
        {
            Color32 cream = Hex(0xF4EADB), orange = Hex(0xE0924A), dark = Hex(0x544640), pink = Hex(0xDE9C93);
            Start(s, LivingShape.Cat, home, 0f);
            s.Sun = 0; // Under the roof of the porch.
            // The back is a wide curve around the middle, highest over the hips.
            const int slices = 9;
            var rings = new Ring[slices];
            for (int i = 0; i < slices; i++)
            {
                float part = i / (float)(slices - 1), turn = -2.5f + 3.4f * part;
                float thick = 0.045f + 0.075f * (float)Math.Sin(Math.PI * (0.12 + 0.76 * part));
                rings[i] = new Ring((float)Math.Cos(turn) * 0.125f - 0.02f, thick * 0.92f, thick, thick * 0.98f, (float)Math.Sin(turn) * 0.15f - 0.01f);
            }
            Curl(s, rings, 8, (along, up) => up < -0.2f ? cream : along < 0.32f ? orange : along < 0.52f ? cream : along < 0.7f ? dark : orange);
            // What is inside the curl, so no floor shows through.
            s.Round(new[] { new Ring(-0.12f, 0.04f, 0.04f, 0.03f), new Ring(-0.02f, 0.045f, 0.09f, 0.045f), new Ring(0.08f, 0.04f, 0.05f, 0.03f) }, 6, Plain(cream));

            // The head rests on the front paws, at the open side of the curl.
            s.As(LivingShape.Head);
            s.Round(new[] { new Ring(0.035f, 0.08f, 0.03f, 0.03f, 0.13f), new Ring(0.06f, 0.09f, 0.072f, 0.062f, 0.13f), new Ring(0.11f, 0.088f, 0.076f, 0.062f, 0.13f), new Ring(0.15f, 0.075f, 0.05f, 0.042f, 0.13f), new Ring(0.172f, 0.066f, 0.022f, 0.018f, 0.13f) }, 8,
                (along, up) => along > 0.7f || up < -0.4f ? cream : orange);
            s.Triangle(pink, V(0.121f, 0.078f, 0.171f), V(0.139f, 0.078f, 0.171f), V(0.13f, 0.066f, 0.177f), V(0f, 0.5f, 1f));
            // Closed eyes: two short dark lines that hang down.
            foreach (int side in new[] { -1, 1 })
            {
                float x = 0.13f + side * 0.034f;
                s.Triangle(Eye, V(x - 0.016f, 0.105f, 0.147f), V(x + 0.016f, 0.105f, 0.147f), V(x, 0.092f, 0.158f), V(0f, 1f, 1f));
            }
            foreach (int side in new[] { -1, 1 })
            {
                float x = 0.13f + side * 0.045f;
                Color32 ear = side < 0 ? dark : orange;
                // The point of the ear moves, and its foot stays.
                int From(Vector3 p, Vector3 normal, Color32 colour, bool isTip) => s.Point(p, normal, colour, new Vector4(side, 0f, isTip ? 1f : 0f, 0f), default);
                s.As(LivingShape.Wing);
                Vector3 inner = V(x - side * 0.024f, 0.142f, 0.082f), outer = V(x + side * 0.024f, 0.125f, 0.082f), behind = V(x, 0.125f, 0.055f), tip = V(x + side * 0.014f, 0.202f, 0.075f);
                s.Join(From(inner, V(0f, 0.2f, 1f), pink, false), From(outer, V(0f, 0.2f, 1f), pink, false), From(tip, V(0f, 0.2f, 1f), pink, true));
                s.Join(From(inner, V(-side, 0.3f, -1f), ear, false), From(behind, V(0f, 0.3f, -1f), ear, false), From(tip, V(0f, 0.3f, -1f), ear, true));
                s.Join(From(outer, V(side, 0.3f, -1f), ear, false), From(behind, V(0f, 0.3f, -1f), ear, false), From(tip, V(0f, 0.3f, -1f), ear, true));
            }
            s.As(LivingShape.Body);
            s.Round(new[] { new Ring(0.05f, 0.028f, 0.03f, 0.026f, 0.085f), new Ring(0.13f, 0.026f, 0.03f, 0.024f, 0.09f), new Ring(0.185f, 0.02f, 0.016f, 0.014f, 0.095f) }, 6, Plain(cream));

            // The tail lies along the front and its end can move. x and y are where it bends, z grows to the tip.
            const int tail = 6;
            var line = new Ring[tail];
            for (int i = 0; i < tail; i++)
            {
                float part = i / (float)(tail - 1), turn = -2.45f - 1.5f * part;
                float thick = 0.03f - 0.012f * part;
                line[i] = new Ring((float)Math.Cos(turn) * -0.19f - 0.03f, 0.03f, thick, thick, (float)Math.Sin(turn) * 0.2f - 0.02f);
            }
            s.As(LivingShape.Tail);
            Vector3 bends = line[2].Middle;
            Curl(s, line, 6, (along, up) => along > 0.75f ? dark : orange, part => new Vector4(bends.x, bends.z, Math.Max(0f, (part - 0.4f) / 0.6f), 0f));
        }

        /// <summary>Like Round, but the slices follow the line, so it can go around a corner.</summary>
        private static void Curl(LivingShape s, Ring[] rings, int corners, Func<float, float, Color32> paint, Func<float, Vector4> more = null)
        {
            int first = s.Points.Count;
            for (int r = 0; r < rings.Length; r++)
            {
                Vector3 axis = LivingShape.Unit(rings[Math.Min(r + 1, rings.Length - 1)].Middle - rings[Math.Max(r - 1, 0)].Middle);
                Vector3 side = LivingShape.Unit(Vector3.Cross(axis, Vector3.up));
                float part = r / (float)(rings.Length - 1);
                for (int i = 0; i < corners; i++)
                {
                    double turn = Math.PI * 2 * (i + 0.5) / corners;
                    float sin = (float)Math.Sin(turn), cos = (float)Math.Cos(turn);
                    Vector3 outwards = side * sin + Vector3.up * cos;
                    Vector3 normal = r == 0 ? outwards * 0.6f - axis : r == rings.Length - 1 ? outwards * 0.6f + axis : outwards;
                    s.Point(rings[r].Middle + side * (sin * rings[r].Wide) + Vector3.up * (cos * rings[r].High), normal, paint(part, cos), more != null ? more(part) : s.More, default);
                }
            }
            for (int r = 0; r < rings.Length - 1; r++)
            {
                for (int i = 0; i < corners; i++)
                {
                    int a = first + r * corners + i, b = first + r * corners + (i + 1) % corners;
                    s.Join(a, a + corners, b + corners);
                    s.Join(a, b + corners, b);
                }
            }
            foreach (int r in new[] { 0, rings.Length - 1 })
            {
                for (int i = 1; i < corners - 1; i++) s.Join(first + r * corners, first + r * corners + i, first + r * corners + i + 1);
            }
        }

        /// <summary>A small cicak. In the mesh it lies on the ground, and the shader puts it on the wall.</summary>
        private static void Gecko(LivingShape s, Vector3 home, float own)
        {
            Color32 skin = Hex(0x9A8468), light = Hex(0xBBA686);
            Start(s, LivingShape.Gecko, home, own);
            s.Sun = 0;
            s.Round(new[] { new Ring(-0.08f, 0.014f, 0.014f, 0.012f), new Ring(-0.02f, 0.018f, 0.028f, 0.016f), new Ring(0.05f, 0.018f, 0.022f, 0.016f), new Ring(0.075f, 0.018f, 0.018f, 0.014f), new Ring(0.105f, 0.018f, 0.026f, 0.017f), new Ring(0.145f, 0.013f, 0.006f, 0.006f) }, 6, (along, up) => (int)(along * 5f + 0.5f) % 2 == 0 ? skin : light);
            foreach (int side in new[] { -1, 1 })
            {
                foreach (float z in new[] { 0.05f, -0.05f })
                {
                    float forth = z > 0f ? 0.03f : -0.025f;
                    s.Triangle(skin, V(side * 0.015f, 0.014f, z - 0.01f), V(side * 0.015f, 0.014f, z + 0.01f), V(side * 0.062f, 0.006f, z + forth), Vector3.up);
                    s.Triangle(light, V(side * 0.055f, 0.007f, z + forth - 0.012f), V(side * 0.055f, 0.007f, z + forth + 0.012f), V(side * 0.08f, 0.005f, z + forth * 1.5f), Vector3.up);
                }
                s.Triangle(Eye, V(side * 0.015f, 0.034f, 0.11f), V(side * 0.026f, 0.026f, 0.118f), V(side * 0.026f, 0.026f, 0.102f), Vector3.up);
            }
            s.As(LivingShape.Tail);
            s.Round(new[] { new Ring(-0.2f, 0.008f, 0.003f, 0.003f), new Ring(-0.14f, 0.011f, 0.009f, 0.008f), new Ring(-0.075f, 0.014f, 0.014f, 0.012f) }, 5, Plain(skin));
        }

        private static void Dragonfly(LivingShape s, Vector3 home, float own, Color32 colour)
        {
            Color32 wing = Hex(0xE8F1F2);
            Start(s, LivingShape.Dragonfly, home, own);
            s.Round(new[] { new Ring(-0.13f, 0f, 0.005f, 0.005f), new Ring(-0.02f, 0f, 0.009f, 0.009f), new Ring(0.02f, 0.004f, 0.017f, 0.017f), new Ring(0.055f, 0f, 0.013f, 0.013f) }, 5, Plain(colour));
            s.As(LivingShape.Wing);
            foreach (int side in new[] { -1, 1 })
            {
                s.Quad(wing, V(side * 0.01f, 0.016f, 0.03f), V(side * 0.13f, 0.016f, 0.05f), V(side * 0.135f, 0.016f, 0.03f), V(side * 0.01f, 0.016f, 0.012f), Vector3.up);
                s.Quad(wing, V(side * 0.01f, 0.016f, 0f), V(side * 0.115f, 0.016f, -0.02f), V(side * 0.11f, 0.016f, -0.045f), V(side * 0.01f, 0.016f, -0.012f), Vector3.up);
            }
        }
    }
}
