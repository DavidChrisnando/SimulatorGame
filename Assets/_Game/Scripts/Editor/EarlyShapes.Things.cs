using System.Linq;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    // The owner's own things and those of the neighbours before the first star. Except for the house, each shape goes closely around the
    // usual thing and covers it, so nothing has to hide and everything stays solid where it was.
    public static partial class EarlyShapes
    {
        /// <summary>The house of Pak RT with the same walls and roof, but whitewashed below, woven bamboo above, and wood without paint.</summary>
        public static SolidShape House()
        {
            SolidShape s = HouseShapes.House();
            Vector3 gable = V(1.75f, 3.1f, -3.45f); // A round window with glass is there.
            for (int i = s.Points.Count - 3; i >= 0; i -= 3)
            {
                var tone = (Tone)s.Tones[i];
                bool isRound = Enumerable.Range(i, 3).All(point => (s.Points[point] - gable).sqrMagnitude < 0.05f);
                bool isShine = tone == Tone.GlassLight && s.Points[i].y < 2.1f && !IsDoor(s.Points[i]);
                if (isRound || isShine || tone == Tone.ShutterDark || tone == Tone.Red || tone == Tone.RedDark) Remove(s, i);
                else for (int point = i; point < i + 3; point++) s.Tones[point] = (int)Older(tone);
            }
            // A stool instead of the plastic chair, and palm leaves on the bird cage.
            s.Box(Tone.WoodLight, V(-0.5f, 0.5f, -2.5f), V(0.46f, 0.06f, 0.36f));
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.WoodDark, V(-0.5f + side * 0.17f, 0.16f, -2.5f), V(0.05f, 0.34f, 0.3f));
            s.Rod(Tone.BambooDark, V(-2f, 2.2f, -2.86f), V(-2f, 2.36f, -2.86f), 0.2f, 0.03f, 6, false, false);

            // Laths hold the woven walls: upright ones, and one that lies across them below the roof.
            void Wall(Vector3 middle, float degrees, params float[] upright)
            {
                s.At(middle, degrees);
                foreach (float x in upright) s.Panel(Tone.Wood, V(x, 0.42f, 0f), 0.07f, 2.3f);
            }
            Wall(V(1.75f, 0f, -2.93f), 0f, -1.2f, 1.2f);
            Wall(V(-3.01f, 0f, 0f), 90f, 2.1f, 0.55f, -0.75f, -2.85f);
            Wall(V(3.01f, 0f, 0f), 270f, -2.1f, -0.6f, 1.3f, 2.85f);
            s.At();
            s.Panel(Tone.Wood, V(1.75f, 2.3f, -2.935f), 2.5f, 0.07f);
            // Darker strips between lighter ones show the weaving below the window.
            for (int row = 0; row < 4; row++)
            {
                for (int i = 0; i < 5; i++) s.Panel(Tone.Carton, V(0.73f + i * 0.46f + row % 2 * 0.2f, 0.47f + row * 0.115f, -2.925f), 0.24f, 0.1f);
            }
            return s;
        }

        private static bool IsDoor(Vector3 point) => point.x > -1.8f && point.x < -0.6f;

        private static void Remove(SolidShape s, int first)
        {
            s.Points.RemoveRange(first, 3);
            s.Normals.RemoveRange(first, 3);
            s.Tones.RemoveRange(first, 3);
            s.Sways.RemoveRange(first, 3);
        }

        private static Tone Older(Tone tone)
        {
            switch (tone)
            {
                case Tone.HouseWall: return Tone.Bamboo;
                case Tone.HouseBase: return Tone.WhiteShade;
                case Tone.Trim: return Tone.Wood;
                case Tone.Shutter: return Tone.HouseBase; // Paint that the sun has made pale.
                case Tone.Glass: case Tone.GlassLight: return Tone.Seat; // Dark and open, without glass.
                case Tone.PorchFloor: return Tone.CartonDark;
                case Tone.PorchLine: return Tone.WoodDark;
                case Tone.Cream: case Tone.Teal: return Tone.Pot;
                case Tone.Tile: return Tone.TileDark;
                case Tone.TileLight: return Tone.Tile;
                case Tone.TileDark: return Tone.Ridge;
                default: return tone;
            }
        }

        /// <summary>Bu Sri's sign as three painted planks on bamboo, and a clay jar in the place of the gas bottle. The letters stay in front of it.</summary>
        public static SolidShape WarungThings()
        {
            const float front = -2.151f;
            var s = new SolidShape();
            var ends = new[] { (-2.27f, 2.22f), (-2.22f, 2.28f), (-2.25f, 2.24f) };
            for (int i = 0; i < ends.Length; i++)
            {
                (float west, float east) = ends[i];
                s.Box(i == 1 ? Tone.Teal : Tone.TealDark, V((west + east) * 0.5f, 2.79f + i * 0.275f, -2.1f), V(east - west, 0.27f, 0.096f), i == 0);
            }
            void Bare(params (float x, float y)[] spot) => s.Triangle(Tone.WoodLight, V(spot[0].x, spot[0].y, front), V(spot[1].x, spot[1].y, front), V(spot[2].x, spot[2].y, front), Vector3.back);
            Bare((-2.27f, 2.79f), (-1.75f, 2.79f), (-2.27f, 2.93f));
            Bare((-1.1f, 3.61f), (-0.5f, 3.61f), (-0.85f, 3.56f));
            Bare((0.6f, 2.79f), (1.3f, 2.79f), (1f, 2.84f));
            Bare((2.24f, 3.61f), (1.8f, 3.61f), (2.24f, 3.48f));
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 2.02f;
                s.Rod(Tone.Bamboo, V(x, 2.6f, -2.02f), V(x, 3.78f, -2.02f), 0.055f, 0.05f, 4);
            }
            ClayJar(s, V(2.76f, 0f, -1.5f), 0.235f, 0.5f);
            return s;
        }

        /// <summary>A round clay jar (gentong) with a wooden lid.</summary>
        private static void ClayJar(SolidShape s, Vector3 foot, float radius, float height)
        {
            s.Rod(Tone.Pot, foot, foot + V(0f, height * 0.45f, 0f), radius * 0.8f, radius, 8, false, false);
            s.Rod(Tone.Pot, foot + V(0f, height * 0.45f, 0f), foot + V(0f, height * 0.92f, 0f), radius, radius * 0.72f, 8, false, false);
            s.Rod(Tone.WoodLight, foot + V(0f, height * 0.92f, 0f), foot + V(0f, height + 0.05f, 0f), radius * 0.85f, radius * 0.85f, 8);
        }

        /// <summary>A rack of bamboo with woven mats around the shelf, and a woven basket around the plastic one.</summary>
        public static SolidShape Rack()
        {
            var s = new SolidShape();
            foreach (int side in new[] { -1, 1 })
            {
                float x = -0.55f + side * 0.4f;
                s.Box(Tone.CartonDark, V(x, 0.02f, 0f), V(0.076f, 1.29f, 0.466f));
                foreach (int row in new[] { -1, 1 }) s.Rod(Tone.Bamboo, V(x, 0f, row * 0.215f), V(x, row < 0 ? 1.37f : 1.42f, row * 0.215f), 0.054f, 0.05f, 5);
            }
            for (int i = 0; i < 3; i++)
            {
                float y = 0.1f + i * 0.58f;
                s.Box(Tone.Carton, V(-0.55f, y - 0.004f, 0f), V(0.79f, 0.06f, 0.466f));
                s.Rod(Tone.BambooDark, V(-0.97f, y + 0.025f, -0.235f), V(-0.13f, y + 0.025f, -0.235f), 0.034f, 0.034f, 5, false, false);
            }
            // Light and dark rows of weaving, wider at the top.
            Vector3 basket = V(0.95f, 0f, -0.05f);
            for (int i = 0; i < 3; i++)
            {
                s.Rod(i % 2 == 0 ? Tone.CartonDark : Tone.Bamboo, basket + V(0f, i * 0.13f, 0f), basket + V(0f, i * 0.13f + 0.13f, 0f), 0.272f + i * 0.01f, 0.282f + i * 0.01f, 8, false, false);
            }
            s.Rod(Tone.WoodDark, basket + V(0f, 0.385f, 0f), basket + V(0f, 0.425f, 0f), 0.322f, 0.31f, 8);
            return s;
        }

        /// <summary>Water comes out of a bamboo pipe into a wooden trough, with half a coconut shell to scoop it. The usual tap is inside.</summary>
        public static SolidShape Spout()
        {
            var s = new SolidShape();
            s.Rod(Tone.Bamboo, V(-0.07f, 0f, 0f), V(-0.07f, 1.04f, 0f), 0.122f, 0.118f, 6, false, false);
            Hollow(s, V(-0.07f, 1.02f, 0f), 0.117f, 6);
            s.Rod(Tone.BambooDark, V(-0.07f, 0.6f, 0f), V(-0.07f, 0.64f, 0f), 0.128f, 0.128f, 6, false, false);
            // The pipe covers the metal one, and water falls from its end.
            s.Rod(Tone.Bamboo, V(0f, 0.86f, 0f), V(0.21f, 0.81f, 0f), 0.056f, 0.052f, 6);
            s.Ball(Tone.Brown, V(0.05f, 0.92f, 0f), V(0.15f, 0.11f, 0.15f), 6, 3);
            s.Bar(Tone.WoodLight, V(0.05f, 0.91f, 0.03f), V(0.03f, 0.95f, 0.27f), 0.025f, 0.025f, false);
            // The trough: four boards and the water.
            const float half = 0.225f, west = -0.06f, east = 0.35f;
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.Wood, V((west + east) * 0.5f, 0f, side * half), V(east - west, 0.2f, 0.035f));
            foreach (float x in new[] { west, east }) s.Box(Tone.WoodDark, V(x, 0f, 0f), V(0.035f, 0.22f, 0.5f));
            s.Quad(Tone.GlassLight, V(west, 0.15f, -half), V(west, 0.15f, half), V(east, 0.15f, half), V(east, 0.15f, -half), Vector3.up);
            return s;
        }

        /// <summary>The dark inside of something round that is open at the top.</summary>
        private static void Hollow(SolidShape s, Vector3 middle, float radius, int corners) => s.Rod(Tone.Inside, middle - V(0f, 0.01f, 0f), middle, radius, 0f, corners, false, false);

        /// <summary>Around Sari's things: a wooden bucket with a hoop, and a broom of palm ribs (sapu lidi) that is tied with a rope.</summary>
        public static SolidShape Cleaning()
        {
            var s = new SolidShape();
            Vector3 bucket = V(0.6f, 0f, 0f);
            s.Rod(Tone.WoodLight, bucket, bucket + V(0f, 0.385f, 0f), 0.212f, 0.232f, 8, false, false);
            Hollow(s, bucket + V(0f, 0.376f, 0f), 0.231f, 8);
            s.Rod(Tone.Brown, bucket + V(0f, 0.2f, 0f), bucket + V(0f, 0.25f, 0f), 0.231f, 0.234f, 8, false, false);
            // The ribs spread towards the ground, in a dark and a light layer.
            Vector3 broom = V(0.62f, 0f, 0.5f);
            Vector3 On(float x, float y, float z) => broom + V(x, y, z);
            foreach (int side in new[] { -1, 1 })
            {
                float z = side * 0.07f;
                s.Quad(Tone.CartonDark, On(-0.24f, 0f, z), On(-0.18f, 0.25f, z), On(0.18f, 0.25f, z), On(0.24f, 0f, z), V(0f, 0f, side));
                s.Quad(Tone.CartonDark, On(-0.18f, 0.25f, z), On(-0.03f, 0.42f, z * 0.6f), On(0.09f, 0.42f, z * 0.6f), On(0.18f, 0.25f, z), V(0f, 0.3f, side));
                float x = side * 0.18f;
                s.Quad(Tone.CartonDark, On(side * 0.24f, 0f, -0.07f), On(x, 0.25f, -0.07f), On(x, 0.25f, 0.07f), On(side * 0.24f, 0f, 0.07f), V(side, 0f, 0f));
                s.Quad(Tone.CartonDark, On(x, 0.25f, -0.07f), On(0.03f + side * 0.06f, 0.42f, -0.042f), On(0.03f + side * 0.06f, 0.42f, 0.042f), On(x, 0.25f, 0.07f), V(side, 0.6f, 0f));
            }
            for (int i = 0; i < 4; i++) s.Triangle(Tone.Bamboo, On(-0.2f + i * 0.125f, 0.01f, -0.075f), On(-0.15f + i * 0.125f, 0.01f, -0.075f), On(-0.03f + i * 0.03f, 0.4f, -0.05f), Vector3.back);
            s.Box(Tone.Brown, On(0.03f, 0.39f, 0f), V(0.15f, 0.06f, 0.11f));
            return s;
        }

        /// <summary>Wood around the grey poles of the village, and a hat of enamel over each street lamp. The glass below it and its light stay.</summary>
        public static SolidShape PolesAndLamps()
        {
            var s = new SolidShape();
            foreach (Vector3 foot in KampungShapes.PoleFeet)
            {
                s.Rod(Tone.Wood, foot, foot + V(0f, 4.6f, 0f), 0.165f, 0.12f, 5, false, false);
            }
            foreach (Vector3 light in KampungShapes.StreetLamps)
            {
                s.Rod(Tone.TealDark, light + V(0f, -0.02f, 0f), light + V(0f, 0.4f, 0f), 0.46f, 0f, 8, false, false); // Its tip needs no end.
            }
            return s;
        }
    }
}
