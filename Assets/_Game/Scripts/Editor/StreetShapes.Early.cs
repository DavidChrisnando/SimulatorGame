using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The street before the first star: a village road of trodden earth, with what is left of an old layer of tar. With the first star
    /// the village has it repaired, and Ground is there. The verge, the gutter and the bridges are the same in both.
    /// </summary>
    public static partial class StreetShapes
    {
        private const float Grown = 0.035f; // Over the tracks.
        private const float Apart = 0.005f;

        /// <summary>It covers all of the asphalt, so that can be left out of the picture.</summary>
        public static Shape EarlyGround()
        {
            var shape = new Shape();
            var chance = new Chance(12);
            Ribbon(shape, Tone.Earth, OnAsphalt, -30f, 30f, 1.2f, x => -2.76f + chance.Around(0.16f), x => 2.5f);
            // Two tracks where the wheels go. They wander, as on the earth beyond the gateways.
            foreach (float middle in new[] { -1.45f, 1.05f })
            {
                float Bend(float x) => middle + 0.13f * Sin(x * 0.37f + middle);
                Ribbon(shape, Tone.Dust, Patched, -30f, 30f, 2f, x => Bend(x) - 0.42f + chance.Around(0.12f), x => Bend(x) + 0.42f + chance.Around(0.12f));
            }
            // The old tar only holds in some places. It is grey with dust, and crumbs of it lie around.
            foreach (Vector4 tar in new[]
            {
                new Vector4(-24.5f, 0.1f, 1.3f, 0.75f), new Vector4(-13.8f, -0.5f, 1.5f, 0.6f), new Vector4(-6.6f, 0.5f, 1f, 0.55f), new Vector4(3.4f, -0.5f, 1.35f, 0.65f),
                new Vector4(11.6f, 0.4f, 1.2f, 0.6f), new Vector4(21.8f, -0.3f, 1.4f, 0.75f)
            })
            {
                Broken(shape, Tone.Joint, tar.x, tar.y, tar.z, tar.w, 14, chance);
                for (int i = 0; i < 3; i++)
                {
                    float side = i % 2 == 0 ? 1f : -1f;
                    Broken(shape, Tone.Joint, tar.x + side * (tar.z + 0.35f + chance.Around(0.15f)), tar.y + chance.Around(0.45f), 0.16f + chance.Next() * 0.16f, 0.11f + chance.Next() * 0.08f, 5, chance);
                }
            }
            // Grass between the tracks, where no wheel comes.
            foreach (float x in new[] { -27.9f, -20.4f, -17.6f, -10.3f, -3.6f, -0.9f, 6.9f, 8.6f, 15.4f, 18.3f, 25.6f, 28.4f })
            {
                Broken(shape, Tone.Grass, x + chance.Around(0.3f), -0.2f + chance.Around(0.12f), 0.4f + chance.Next() * 0.4f, 0.12f + chance.Next() * 0.07f, 14, chance);
                Broken(shape, Tone.GrassLight, x + 1.15f + chance.Around(0.15f), -0.15f + chance.Around(0.15f), 0.17f, 0.09f, 8, chance);
            }
            // Pebbles.
            for (float x = -28.7f; x < 29f; x += 2.9f)
            {
                float z = chance.Next() < 0.5f ? 0.2f + chance.Around(0.25f) : -2.2f + chance.Around(0.15f);
                Blob(shape, Tone.ConcreteOld, Grown + Apart, x + chance.Around(1.2f), z, 0.055f, 0.045f, 5, chance);
            }
            Beside(shape, chance);
            return shape;
        }

        /// <summary>A flat piece with a ragged edge, so every second corner lies further in.</summary>
        private static void Broken(Shape shape, Tone tone, float x, float z, float halfWidth, float halfDepth, int corners, Chance chance)
        {
            var edge = new Vector3[corners];
            for (int i = 0; i < corners; i++)
            {
                float way = 6.2832f * (i + chance.Around(0.25f)) / corners, reach = (i % 2 == 0 ? 1.05f : 0.8f) + chance.Around(0.13f);
                edge[i] = new Vector3(x + Cos(way) * halfWidth * reach, Grown, z + Sin(way) * halfDepth * reach);
            }
            for (int i = 0; i < corners; i++) Triangle(shape, tone, new Vector3(x, Grown, z), edge[i], edge[(i + 1) % corners], Vector3.up);
        }
    }
}
