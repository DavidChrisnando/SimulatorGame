using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// How Penginapan Melati looks before its first star: a painted board on bamboo, a plank table under palm leaves with an oil lamp, and
    /// a tub with a washboard. Everything here stands around the boxes that stop people, which stay the same in both looks.
    /// </summary>
    public static partial class EarlyShapes
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Old palm leaves, in an order that repeats too late to notice.
        private static readonly Tone[] Leaves = { Tone.BambooDark, Tone.CartonDark, Tone.BambooDark, Tone.BambooDark, Tone.CartonDark, Tone.BambooDark, Tone.CartonDark, Tone.CartonDark, Tone.BambooDark };

        /// <summary>
        /// The sign at the gate. The poles go around the wooden posts, and the player's own board stays: this only shows that it is made
        /// of three planks and painted by hand. Everything on its front stays behind the letters, which are 6 cm before the middle.
        /// </summary>
        public static SolidShape Sign()
        {
            const float front = -0.044f;
            var s = new SolidShape();
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 1.65f;
                s.Rod(Tone.Bamboo, V(x, 0f, 0f), V(x, 2.36f, 0f), 0.112f, 0.106f, 8);
                foreach (float knot in new[] { 0.62f, 1.3f }) s.Rod(Tone.BambooDark, V(x, knot, 0f), V(x, knot + 0.035f, 0f), 0.118f, 0.118f, 8, false, false);
                s.Rod(Tone.CartonDark, V(x, 2.18f, 0f), V(x, 2.27f, 0f), 0.124f, 0.124f, 8, false, false); // A rope.
                s.Rod(Tone.BambooDark, V(x - side * 0.08f, 1.72f, 0f), V(x - side * 0.62f, 2.4f, 0f), 0.035f, 0.035f, 5, false, false);
            }
            // Where the paint came off, mostly along the edges.
            void Bare(params (float x, float y)[] spot) => s.Triangle(Tone.WoodLight, V(spot[0].x, spot[0].y, front), V(spot[1].x, spot[1].y, front), V(spot[2].x, spot[2].y, front), Vector3.back);
            Bare((-1.8f, 2.4f), (-1.42f, 2.4f), (-1.8f, 2.49f));
            Bare((-1.8f, 2.95f), (-1.73f, 3.03f), (-1.8f, 3.14f));
            Bare((-0.75f, 3.2f), (-0.32f, 3.2f), (-0.6f, 3.15f));
            Bare((0.4f, 2.4f), (0.95f, 2.4f), (0.72f, 2.445f));
            Bare((1.8f, 2.4f), (1.8f, 2.62f), (1.7f, 2.47f));
            Bare((1.8f, 3.2f), (1.36f, 3.2f), (1.8f, 3.11f));
            // The planks don't end at the same place. The gold frame of level 2 hides that later.
            var ends = new[] { (-1.88f, 1.83f), (-1.83f, 1.88f), (-1.86f, 1.85f) };
            for (int i = 0; i < ends.Length; i++)
            {
                (float west, float east) = ends[i];
                s.Box(Tone.Wood, V((west + east) * 0.5f, 2.41f + i * 0.267f, 0f), V(east - west, 0.24f, 0.06f));
                if (i > 0) s.Panel(Tone.WoodDark, V(0f, 2.393f + i * 0.267f, front), 3.6f, 0.014f);
            }
            return s;
        }

        /// <summary>A table of planks in the place of the closed desk, and the brass of an oil lamp around the bulb that is there already.</summary>
        public static SolidShape Table()
        {
            var s = new SolidShape();
            for (int i = 0; i < 3; i++)
            {
                s.Box(i == 1 ? Tone.WoodLight : Tone.Wood, V(i == 1 ? 0.015f : -0.01f, 0.85f, -0.232f + i * 0.232f), V(i == 1 ? 1.76f : 1.78f, 0.05f, 0.222f));
            }
            foreach (int side in new[] { -1, 1 })
            {
                foreach (int row in new[] { -1, 1 }) s.Box(Tone.WoodDark, V(side * 0.78f, 0f, row * 0.27f), V(0.09f, 0.85f, 0.09f));
                s.Box(Tone.WoodDark, V(side * 0.78f, 0.24f, 0f), V(0.05f, 0.06f, 0.46f));
            }
            s.Box(Tone.Wood, V(0f, 0.72f, -0.29f), V(1.5f, 0.12f, 0.03f), true);
            s.Box(Tone.WoodDark, V(0f, 0.24f, 0f), V(1.52f, 0.05f, 0.05f), true);
            OilLamp(s, V(0.7f, 0.9f, 0.15f));
            return s;
        }

        /// <summary>The glass is the bulb of the reception, 12 cm above the foot, so it lights up and goes out like before.</summary>
        private static void OilLamp(SolidShape s, Vector3 foot)
        {
            s.Rod(Tone.CartonDark, foot, foot + V(0f, 0.045f, 0f), 0.085f, 0.075f, 7);
            s.Rod(Tone.WoodDark, foot + V(0f, 0.19f, 0f), foot + V(0f, 0.235f, 0f), 0.05f, 0.03f, 6);
            foreach (int side in new[] { -1, 1 })
            {
                s.Bar(Tone.WoodDark, foot + V(side * 0.085f, 0.02f, 0f), foot + V(side * 0.085f, 0.2f, 0f), 0.012f, 0.012f, false);
                s.Bar(Tone.WoodDark, foot + V(side * 0.085f, 0.2f, 0f), foot + V(0f, 0.3f, 0f), 0.012f, 0.012f, false);
            }
        }

        /// <summary>A small roof of palm leaves on two bamboo poles, which covers the same ground as the striped one.</summary>
        public static SolidShape PalmRoof()
        {
            const float half = 1.25f, ridge = 3.02f, ridgeAt = 0.8f, eave = 2.6f, eaveAway = 0.56f;
            var s = new SolidShape();
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.85f;
                s.Rod(Tone.Bamboo, V(x, 0f, 0.29f), V(x, 2.68f, 0.33f), 0.045f, 0.04f, 6, false, false);
                s.Rod(Tone.BambooDark, V(x, 1.25f, 0.305f), V(x, 1.29f, 0.305f), 0.052f, 0.052f, 6, false, false);
                s.Rod(Tone.Bamboo, V(x, 2.6f, 0.3f), V(x, 2.58f, 1.3f), 0.035f, 0.035f, 5, false);
                s.Rod(Tone.Bamboo, V(x, 1.95f, 0.32f), V(x, 2.56f, 0.95f), 0.03f, 0.03f, 5, false, false);
            }
            int leaf = 0;
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 On(float x, float down, float above) => V(x, ridge + (eave - ridge) * down + above, ridgeAt + side * eaveAway * down);
                Vector3 up = V(0f, eaveAway, side * (ridge - eave));
                s.Quad(Tone.WoodDark, On(-half, 0f, 0f), On(half, 0f, 0f), On(half, 1f, 0f), On(-half, 1f, 0f), -up);
                // Rows that lie over each other from the bottom up. The leaves hang down in tips of different lengths. The street sees the front.
                int rows = side < 0 ? 3 : 2, bundles = side < 0 ? 12 : 8;
                float wide = (2f * half + 0.08f) / bundles;
                for (int row = rows - 1; row >= 0; row--)
                {
                    float top = row / (float)rows, above = 0.03f + (rows - row) * 0.02f;
                    float End(int k) => (row + 1f) / rows + 0.02f + (k * 5 + row * 4 + k * k % 3) % 7 * 0.024f;
                    for (int i = 0; i < bundles; i++, leaf++)
                    {
                        float west = -half - 0.04f + i * wide, east = west + wide;
                        s.Quad(Leaves[leaf % Leaves.Length], On(west, top, above + 0.012f), On(east, top, above + 0.012f), On(east, End(i + 1), above), On(west, End(i), above), up);
                        // The dark side of the tips, which shows how thick the leaves lie.
                        if (row < rows - 1 && side > 0) continue;
                        s.Quad(row == rows - 1 ? Tone.WoodDark : Tone.Wood, On(west, End(i), above), On(east, End(i + 1), above), On(east, End(i + 1) + 0.02f, above - 0.035f), On(west, End(i) + 0.02f, above - 0.035f), V(0f, 0.2f, side));
                    }
                }
                // Both ends, so nobody looks through the leaves from the side.
                foreach (int end in new[] { -1, 1 }) s.Quad(Tone.Brown, On(end * half, 0f, 0f), On(end * (half + 0.04f), 0f, 0.09f), On(end * (half + 0.04f), 1.05f, 0.05f), On(end * half, 1f, 0f), V(end, 0f, 0f));
            }
            s.Rod(Tone.CartonDark, V(-half - 0.07f, ridge + 0.085f, ridgeAt), V(half + 0.07f, ridge + 0.085f, ridgeAt), 0.06f, 0.06f, 6, true);
            return s;
        }

        /// <summary>The bathroom before the first star, under two old sheets of zinc with stones on them, so the wind doesn't take them.</summary>
        public static SolidShape BathroomRoof()
        {
            const int waves = 22;
            const float reach = HouseShapes.RoofReach, front = HouseShapes.RoofFront, eave = HouseShapes.RoofEave, ridge = HouseShapes.RoofRidge;
            var s = new SolidShape();
            HouseShapes.BathroomFrame(s, Tone.WoodDark, Tone.WoodLight);
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 On(float x, float down, float above) => V(x, Mathf.Lerp(ridge, eave, down) + above, side * front * down);
                Vector3 up = V(0f, front, side * (ridge - eave));
                for (int i = 0; i < waves; i++)
                {
                    // Up and down in turn. Three waves are rusty.
                    float west = -reach + i * 2f * reach / waves, east = west + 2f * reach / waves;
                    float low = i % 2 == 0 ? 0f : 0.035f, high = 0.035f - low;
                    Tone tone = i == 5 || i == 6 || i == 15 ? Tone.CartonDark : i % 2 == 0 ? Tone.Steel : Tone.Chrome;
                    s.Quad(tone, On(west, 0f, low), On(east, 0f, high), On(east, 1f, high), On(west, 1f, low), up);
                }
                s.Quad(Tone.WoodDark, On(-reach, 0f, -0.02f), On(reach, 0f, -0.02f), On(reach, 1f, -0.02f), On(-reach, 1f, -0.02f), -up);
            }
            s.Rod(Tone.Steel, V(-reach, ridge + 0.03f, 0f), V(reach, ridge + 0.03f, 0f), 0.06f, 0.06f, 6, true);
            foreach (Vector2 stone in new[] { new Vector2(-0.95f, 0.62f), new Vector2(0.25f, 0.5f), new Vector2(1.05f, 0.7f) })
            {
                s.Soft(Tone.WhiteShade, V(stone.x, Mathf.Lerp(ridge, eave, stone.y) - 0.01f, -front * stone.y), V(0.24f, 0.13f, 0.2f), 0.03f);
            }
            return s;
        }

        /// <summary>
        /// Where the washing machine stands later: a zinc tub with a washboard, below a plank that keeps the towels at the same height, and
        /// a bucket. The middle is the same as that of the shelf.
        /// </summary>
        public static SolidShape Wash()
        {
            var s = new SolidShape();
            s.Box(Tone.WoodLight, V(0.3f, 0.81f, 0.01f), V(0.62f, 0.04f, 0.4f));
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.Wood, V(0.3f + side * 0.27f, 0f, 0.17f), V(0.06f, 0.81f, 0.08f));
            Tub(s, V(0.3f, 0f, -0.12f), 0.2f, 0.27f, 0.3f, Tone.Steel, Tone.Chrome, 10);
            // The washboard leans on the plank.
            Vector3 foot = V(0.42f, 0.2f, -0.12f), head = V(0.42f, 0.79f, 0.1f);
            s.Bar(Tone.Wood, foot, head, 0.24f, 0.035f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 at = Vector3.Lerp(foot, head, 0.36f + i * 0.13f) + V(0f, 0.012f, -0.022f);
                s.Bar(Tone.WoodLight, at + V(-0.09f, 0f, 0f), at + V(0.09f, 0f, 0f), 0.02f, 0.02f, false);
            }
            Tub(s, V(0.67f, 0f, -0.4f), 0.085f, 0.115f, 0.22f, Tone.Teal, Tone.TealDark, 8);
            return s;
        }

        /// <summary>Round, open at the top, with water a little below its edge.</summary>
        private static void Tub(SolidShape s, Vector3 foot, float low, float high, float height, Tone tone, Tone rim, int corners)
        {
            Vector3 up = Vector3.up * height;
            s.Rod(tone, foot, foot + up, low, high, corners, false, false);
            Vector3 On(int i, float radius, float y) => foot + V((float)System.Math.Cos(2 * System.Math.PI * i / corners) * radius, y, (float)System.Math.Sin(2 * System.Math.PI * i / corners) * radius);
            for (int i = 0; i < corners; i++)
            {
                s.Quad(rim, On(i, high, height), On(i + 1, high, height), On(i + 1, high - 0.025f, height), On(i, high - 0.025f, height), Vector3.up);
                s.Quad(tone, On(i, high - 0.025f, height), On(i + 1, high - 0.025f, height), On(i + 1, high - 0.04f, height - 0.07f), On(i, high - 0.04f, height - 0.07f), foot - On(i, 1f, 0f));
                s.Triangle(Tone.GlassLight, foot + Vector3.up * (height - 0.06f), On(i, high - 0.03f, height - 0.06f), On(i + 1, high - 0.03f, height - 0.06f), Vector3.up);
            }
        }

        /// <summary>The washing in the tub. It lies in the X-Y plane and Z is up, because Spin turns things around their own Z.</summary>
        public static SolidShape Suds()
        {
            var s = new SolidShape();
            s.Ball(Tone.Cream, V(-0.05f, 0.05f, 0f), V(0.2f, 0.15f, 0.12f), 6, 3);
            s.Ball(Tone.Teal, V(0.06f, -0.08f, 0f), V(0.17f, 0.13f, 0.09f), 5, 3);
            foreach (Vector3 foam in new[] { V(0.13f, 0.06f, 0.01f), V(-0.12f, -0.09f, 0.01f), V(0.04f, 0.15f, 0f) }) s.Ball(Tone.White, foam, V(0.11f, 0.11f, 0.07f), 5, 2);
            return s;
        }
    }
}
