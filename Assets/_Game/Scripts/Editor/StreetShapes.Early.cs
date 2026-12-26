using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The street before the first star: a village road of trodden earth, with what is left of an old layer of tar. With the first star
    /// the village has it repaired, and Ground is there. The verge, the gutter and the bridges are the same in both.
    /// </summary>
    public static partial class StreetShapes
    {
        private const float Grown = 0.035f; // Over the tracks and the tar.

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
            // The old tar, which only holds in some places.
            foreach (Vector4 tar in new[]
            {
                new Vector4(-24.5f, 0.3f, 1.9f, 1.2f), new Vector4(-13.8f, -0.5f, 2.2f, 1f), new Vector4(-5.2f, 0.4f, 1.5f, 0.9f), new Vector4(3.4f, -0.6f, 2f, 1.1f),
                new Vector4(11.6f, 0.4f, 1.7f, 1f), new Vector4(21.8f, -0.3f, 2.1f, 1.2f)
            })
            {
                Blob(shape, Tone.AsphaltOld, Cracked, tar.x, tar.y, tar.z, tar.w, 10, chance);
            }
            Beside(shape, chance);
            return shape;
        }
    }
}
