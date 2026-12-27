using System;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Pak RT's house, the warung, the food cart and the small roof at the reception. They are placeholders until Jiliani makes models.
    /// Every shape stands on the ground around its own middle, and its front faces Z minus.
    /// </summary>
    public static class HouseShapes
    {
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>
        /// The house of a neighbour: a tiled roof with a small gable to the street, a porch at the west side and a room at the east side.
        /// It fills the same 6 by 6 metres as the invisible box that stops people.
        /// </summary>
        public static SolidShape House()
        {
            var s = new SolidShape(5);
            const float eave = 2.72f, ridge = 4.3f, reach = 3.4f, front = -2.2f;

            // Walls: the house, and the room that comes forward.
            s.Box(Tone.HouseWall, V(0f, 0f, 0.4f), V(6f, 2.8f, 5.2f));
            s.Box(Tone.HouseWall, V(1.75f, 0f, -2.51f), V(2.5f, 2.8f, 0.82f));
            s.Soft(Tone.HouseBase, V(0f, 0f, 0.4f), V(6.08f, 0.42f, 5.28f), 0.03f);
            s.Soft(Tone.HouseBase, V(1.75f, 0f, -2.51f), V(2.58f, 0.42f, 0.86f), 0.03f);
            foreach (int side in new[] { -1, 1 })
            {
                s.Triangle(Tone.HouseWall, V(side * 3f, 2.75f, -3.1f), V(side * 3f, 2.75f, 3.1f), V(side * 3f, ridge - 0.1f, 0f), V(side, 0f, 0f));
                s.Bar(Tone.Trim, V(side * 3.02f, 2.78f, -3.05f), V(side * 3.02f, 2.78f, 3.05f), 0.08f, 0.12f);
                s.Bar(Tone.Trim, V(side * 3.02f, 2.8f, 0f), V(side * 3.02f, ridge - 0.25f, 0f), 0.08f, 0.1f);
            }

            // The big roof, with boards along its ends.
            s.Tiles(V(-reach, eave, -reach), V(reach, eave, -reach), V(-reach, ridge, 0f), V(reach, ridge, 0f), 6, 0.5f);
            s.Tiles(V(reach, eave, reach), V(-reach, eave, reach), V(reach, ridge, 0f), V(-reach, ridge, 0f), 6, 0.5f);
            s.Rod(Tone.Ridge, V(-3.45f, ridge + 0.03f, 0f), V(3.45f, ridge + 0.03f, 0f), 0.12f, 0.12f, 8, true);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) s.Bar(Tone.Trim, V(x * 3.4f, eave - 0.02f, z * 3.43f), V(x * 3.4f, ridge, 0f), 0.07f, 0.16f);
            }

            // The small gable over the room. Its two slopes end where they meet the big roof.
            const float middle = 1.75f, half = 1.62f, top = 3.78f, start = -3.46f;
            float end = -reach + (top - eave) * reach / (ridge - eave);
            s.Tiles(V(middle - half, eave, start), V(middle - half, eave, -reach + 0.02f), V(middle, top, start), V(middle, top, end), 5, 0.5f);
            s.Tiles(V(middle + half, eave, -reach + 0.02f), V(middle + half, eave, start), V(middle, top, end), V(middle, top, start), 5, 0.5f);
            s.Rod(Tone.Ridge, V(middle, top + 0.03f, start - 0.05f), V(middle, top + 0.03f, end + 0.1f), 0.1f, 0.1f, 8, true);
            s.Triangle(Tone.HouseWall, V(middle - half, eave - 0.06f, start + 0.02f), V(middle + half, eave - 0.06f, start + 0.02f), V(middle, top, start + 0.02f), Vector3.back);
            foreach (int side in new[] { -1, 1 }) s.Bar(Tone.Trim, V(middle + side * half, eave - 0.03f, start), V(middle, top - 0.01f, start), 0.07f, 0.16f);
            s.Rod(Tone.Trim, V(middle, 3.1f, start + 0.02f), V(middle, 3.1f, start - 0.03f), 0.2f, 0.2f, 8);
            s.Rod(Tone.Glass, V(middle, 3.1f, start - 0.03f), V(middle, 3.1f, start - 0.035f), 0.13f, 0.13f, 8);
            s.Bar(Tone.Trim, V(middle - half + 0.1f, eave - 0.04f, start), V(middle + half - 0.1f, eave - 0.04f, start), 0.06f, 0.1f, false);

            // The porch: a tiled floor, two posts with a rail, a door, a window and a chair.
            s.Box(Tone.PorchFloor, V(-1.24f, 0f, -2.6f), V(3.5f, 0.16f, 0.8f));
            s.Box(Tone.PorchLine, V(-1.24f, 0f, -2.99f), V(3.52f, 0.1f, 0.06f));
            foreach (float x in new[] { -2.88f, -0.35f })
            {
                s.Soft(Tone.HouseBase, V(x, 0f, -2.86f), V(0.3f, 0.75f, 0.3f), 0.04f);
                s.Rod(Tone.Trim, V(x, 0.72f, -2.86f), V(x, 2.72f, -2.86f), 0.085f, 0.075f, 8, false, false);
            }
            s.Bar(Tone.Trim, V(-3f, 2.62f, -2.86f), V(0.5f, 2.62f, -2.86f), 0.12f, 0.2f);
            s.Bar(Tone.Trim, V(-2.74f, 0.62f, -2.86f), V(-1.95f, 0.62f, -2.86f), 0.09f, 0.07f);
            for (int i = 0; i < 4; i++) s.Rod(Tone.Trim, V(-2.6f + i * 0.2f, 0.16f, -2.86f), V(-2.6f + i * 0.2f, 0.6f, -2.86f), 0.03f, 0.03f, 5, false, false);
            Door(s.At(V(-1.2f, 0.16f, front)), 0.92f, 1.98f);
            Window(s.At(V(-2.35f, 1.02f, front)), 0.6f, 0.95f, false);
            s.At();
            PlasticChair(s, V(-0.5f, 0.16f, -2.5f));
            BirdCage(s, V(-2f, 1.86f, -2.86f));

            // Windows with shutters at the street and at both sides, and one at the back.
            Window(s.At(V(1.75f, 0.98f, -2.92f)), 1.1f, 1.05f, true);
            Window(s.At(V(-3f, 0.98f, -0.6f), 90f), 0.9f, 1f, true);
            Window(s.At(V(-3f, 0.98f, 1.7f), 90f), 0.9f, 1f, true);
            Window(s.At(V(3f, 0.98f, 0.4f), 270f), 0.9f, 1f, true);
            Window(s.At(V(0.9f, 0.98f, 3f), 180f), 0.9f, 1f, true);
            Door(s.At(V(-1.3f, 0.02f, 3f), 180f), 0.86f, 1.95f);
            s.At();

            // Plants on the edge of the porch and in front of the room, within the house's own place.
            s.PottedPlant(V(-2.62f, 0.16f, -2.62f), 0.6f, Tone.Pot, true);
            s.PottedPlant(V(0.18f, 0.16f, -2.82f), 0.5f, Tone.Cream, false, Tone.Pink);
            s.PottedPlant(V(-3.22f, 0f, -2.2f), 0.62f, Tone.Pot, false);
            s.PottedPlant(V(-3.25f, 0f, -1.6f), 0.5f, Tone.Teal, true);
            s.PottedPlant(V(-3.22f, 0f, 0.6f), 0.55f, Tone.Pot, false, Tone.Yellow);
            return s;
        }

        /// <summary>
        /// Bu Sri's warung: a counter before an opening, shelves with jars and strings of sachets, a tiled roof with a striped edge, a
        /// bench, a gas bottle and a tin of crackers. Her sign, pot and lamp are separate objects.
        /// </summary>
        public static SolidShape Warung()
        {
            var s = new SolidShape(9);
            const float eave = 2.66f, ridge = 3.95f, reach = 2.2f, side0 = 3.3f;

            // Walls around an opening of 3.5 metres, with a shallow shop behind it.
            s.Box(Tone.WarungWall, V(0f, 0f, 0.75f), V(6f, 2.72f, 2.5f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Box(Tone.WarungWall, V(side * 2.375f, 0f, -0.85f), V(1.25f, 2.72f, 0.7f));
                s.Triangle(Tone.WarungWall, V(side * 3f, 2.66f, -2f), V(side * 3f, 2.66f, 2f), V(side * 3f, ridge - 0.08f, 0f), V(side, 0f, 0f));
                s.Triangle(Tone.Eave, V(side * 2.99f, 2.66f, -2f), V(side * 2.99f, 2.66f, 2f), V(side * 2.99f, ridge - 0.08f, 0f), V(-side, 0f, 0f));
                // Boards along the lower part.
                s.Box(Tone.WarungBase, V(side * 2.4f, 0f, -0.83f), V(1.28f, 0.85f, 0.8f));
                s.Box(Tone.WarungBase, V(side * 2.95f, 0f, 0.8f), V(0.16f, 0.85f, 2.44f));
                s.Bar(Tone.WoodDark, V(side * 3.04f, 0.87f, -1.24f), V(side * 3.04f, 0.87f, 2.02f), 0.07f, 0.07f);
                s.Bar(Tone.WoodDark, V(side * 1.75f, 0.87f, -1.24f), V(side * 3.04f, 0.87f, -1.24f), 0.07f, 0.07f);
                s.Box(Tone.WoodDark, V(side * 1.76f, 0f, -1.22f), V(0.12f, 2.66f, 0.12f));
                // Posts that carry the front of the roof.
                s.Rod(Tone.Bamboo, V(side * 3.08f, 0f, -1.95f), V(side * 3.08f, 2.66f, -1.95f), 0.06f, 0.055f, 7, false, false);
            }
            s.Box(Tone.Inside, V(0f, 0.9f, -0.5f), V(3.5f, 1.8f, 0.02f));
            s.Bar(Tone.WoodDark, V(-1.8f, 2.5f, -1.22f), V(1.8f, 2.5f, -1.22f), 0.12f, 0.16f);

            s.Tiles(V(-side0, eave, -reach), V(side0, eave, -reach), V(-side0, ridge, 0f), V(side0, ridge, 0f), 5, 0.5f);
            s.Tiles(V(side0, eave, reach), V(-side0, eave, reach), V(side0, ridge, 0f), V(-side0, ridge, 0f), 5, 0.5f);
            s.Rod(Tone.Ridge, V(-side0 - 0.05f, ridge + 0.03f, 0f), V(side0 + 0.05f, ridge + 0.03f, 0f), 0.12f, 0.12f, 8, true);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) s.Bar(Tone.WoodDark, V(x * side0, eave - 0.02f, z * 2.23f), V(x * side0, ridge, 0f), 0.07f, 0.16f);
            }
            Valance(s, -side0, side0, 2.63f, -2.24f, 14, Tone.Green, Tone.Cream);
            // Two short feet for the sign.
            foreach (float x in new[] { -1.7f, 1.7f }) s.Bar(Tone.WoodDark, V(x, 2.6f, -2.02f), V(x, 3.5f, -2.02f), 0.09f, 0.07f);

            // The counter, with a cloth of plastic on top and boards in front.
            s.Box(Tone.Wood, V(0f, 0f, -1.5f), V(3.36f, 0.94f, 0.56f));
            for (int i = 0; i < 6; i++) s.Panel(i % 2 == 0 ? Tone.WoodLight : Tone.WarungBase, V(-1.4f + i * 0.56f, 0.08f, -1.79f), 0.5f, 0.76f);
            s.Soft(Tone.Cream, V(0f, 0.93f, -1.5f), V(3.5f, 0.08f, 0.7f), 0.03f);

            // On the counter: jars with coloured lids, the blue tin for crackers and bananas. The pot stands at x 0.95.
            var sweets = new[] { Tone.Orange, Tone.Pink, Tone.GreenLight, Tone.Yellow };
            for (int i = 0; i < sweets.Length; i++) Jar(s, V(-0.62f + i * 0.31f, 1f, -1.5f + i % 2 * 0.1f), sweets[i], i % 2 == 0 ? Tone.Red : Tone.Teal);
            s.Soft(Tone.Blue, V(-1.38f, 1f, -1.48f), V(0.36f, 0.42f, 0.36f), 0.05f);
            s.Box(Tone.White, V(-1.38f, 1.08f, -1.67f), V(0.24f, 0.22f, 0.02f));
            s.Rod(Tone.Chrome, V(-1.38f, 1.42f, -1.48f), V(-1.38f, 1.46f, -1.48f), 0.12f, 0.12f, 8);
            Bananas(s, V(1.48f, 1f, -1.52f));

            // Two shelves with goods, in colours that can be seen from far.
            var goods = new[] { Tone.Red, Tone.Yellow, Tone.Blue, Tone.Green, Tone.Orange, Tone.Cream, Tone.Teal, Tone.Pink };
            for (int row = 0; row < 2; row++)
            {
                s.Box(Tone.WoodLight, V(0f, 1.12f + row * 0.55f, -0.66f), V(3.4f, 0.05f, 0.3f));
                for (int i = 0; i < 9; i++)
                {
                    float height = 0.26f + (i * 7 + row * 3) % 4 * 0.04f;
                    s.Panel(goods[(i * 3 + row * 5) % goods.Length], V(-1.48f + i * 0.37f, 1.17f + row * 0.55f, -0.77f), 0.29f, height);
                }
            }
            // Strings of sachets that hang from the roof at both sides of the opening.
            s.Sway = p => 0.04f * Math.Max(0f, 2.3f - p.y);
            var strings = new[] { Tone.Red, Tone.Yellow, Tone.Blue, Tone.Green, Tone.Orange, Tone.Teal };
            for (int i = 0; i < strings.Length; i++)
            {
                float x = i < 3 ? -1.72f + i * 0.2f : 1.32f + (i - 3) * 0.2f;
                for (int j = 0; j < 4; j++)
                {
                    float y = 2.3f - j * 0.2f;
                    s.Sheet(j % 2 == 0 ? strings[i] : Tone.Cream, V(x - 0.08f, y, -1.92f), V(x + 0.08f, y, -1.92f), V(x + 0.08f, y - 0.18f, -1.95f), V(x - 0.08f, y - 0.18f, -1.95f));
                }
            }

            s.Sway = null;

            // Before the west wall: a bench, a gas bottle and a bottle of water. A window and a back door at the other sides.
            s.Soft(Tone.WoodLight, V(-2.42f, 0.4f, -1.6f), V(1.1f, 0.07f, 0.34f), 0.02f);
            foreach (float x in new[] { -2.85f, -1.99f }) s.Box(Tone.WoodDark, V(x, 0f, -1.6f), V(0.08f, 0.4f, 0.28f));
            s.Rod(Tone.Green, V(2.76f, 0f, -1.5f), V(2.76f, 0.34f, -1.5f), 0.17f, 0.17f, 8, false, false);
            s.Rod(Tone.Green, V(2.76f, 0.34f, -1.5f), V(2.76f, 0.43f, -1.5f), 0.17f, 0.09f, 8);
            s.Rod(Tone.Chrome, V(2.76f, 0.43f, -1.5f), V(2.76f, 0.52f, -1.5f), 0.08f, 0.08f, 8);
            Window(s.At(V(3f, 1.05f, 0.5f), 270f), 0.8f, 0.9f, true);
            Window(s.At(V(-3f, 1.05f, 0.5f), 90f), 0.8f, 0.9f, true);
            Door(s.At(V(1.4f, 0.02f, 2f), 180f), 0.86f, 1.95f);
            s.At();
            return s;
        }

        /// <summary>
        /// The counter, wheels and case of the food cart (gerobak). It covers the invisible box of the counter, and the pot stands under
        /// its steam. The striped roof is separate, because it hides when the owner is behind it.
        /// </summary>
        public static SolidShape Cart()
        {
            var s = new SolidShape(3);
            // The body: painted boards in a frame.
            s.Soft(Tone.Teal, V(0f, 0.22f, -0.35f), V(2.76f, 0.72f, 0.48f), 0.04f);
            for (int i = 0; i < 4; i++) s.Panel(Tone.Cream, V(-1.02f + i * 0.68f, 0.44f, -0.598f), 0.56f, 0.38f);
            s.Box(Tone.WoodDark, V(0f, 0.18f, -0.35f), V(2.8f, 0.1f, 0.52f), true);
            s.Soft(Tone.WoodLight, V(0f, 0.92f, -0.35f), V(2.92f, 0.08f, 0.64f), 0.025f);
            foreach (float x in new[] { -1.3f, 1.3f }) s.Box(Tone.WoodDark, V(x, 0f, -0.2f), V(0.08f, 0.2f, 0.08f));

            // Two big wheels with spokes, and a bar to push it.
            foreach (float x in new[] { -0.78f, 0.78f })
            {
                Vector3 hub = V(x, 0.31f, -0.63f);
                s.Rod(Tone.Rubber, V(x, 0.31f, -0.58f), hub, 0.31f, 0.31f, 12);
                s.Rod(Tone.Yellow, hub, V(x, 0.31f, -0.645f), 0.25f, 0.25f, 10);
                for (int i = 0; i < 3; i++)
                {
                    double way = i * Math.PI / 3;
                    Vector3 spoke = V((float)Math.Cos(way) * 0.23f, (float)Math.Sin(way) * 0.23f, -0.02f);
                    s.Bar(Tone.Red, hub - spoke + V(0f, 0f, -0.04f), hub + spoke, 0.035f, 0.035f, false);
                }
                s.Rod(Tone.Red, hub, V(x, 0.31f, -0.68f), 0.07f, 0.06f, 8);
            }
            foreach (float z in new[] { -0.5f, -0.2f }) s.Bar(Tone.WoodDark, V(1.38f, 0.82f, z), V(1.72f, 0.88f, z), 0.05f, 0.05f);
            s.Rod(Tone.WoodDark, V(1.72f, 0.88f, -0.56f), V(1.72f, 0.88f, -0.14f), 0.035f, 0.035f, 6, true);

            // Posts for the roof.
            foreach (float x in new[] { -1.4f, 1.4f })
            {
                foreach (float z in new[] { -0.55f, 0.5f }) s.Box(Tone.Wood, V(x, z < 0f ? 0.95f : 0f, z), V(0.075f, z < 0f ? 1.42f : 2.37f, 0.075f));
                s.Bar(Tone.Wood, V(x, 0.9f, -0.55f), V(x, 0.9f, 0.5f), 0.06f, 0.06f);
            }

            // The pot, with a rim, two ears and a lid that stands open against it.
            s.Rod(Tone.Chrome, V(-0.95f, 1f, -0.35f), V(-0.95f, 1.25f, -0.35f), 0.2f, 0.215f, 10, false, false);
            s.Rod(Tone.Steel, V(-0.95f, 1.24f, -0.35f), V(-0.95f, 1.27f, -0.35f), 0.235f, 0.235f, 10);
            s.Rod(Tone.Orange, V(-0.95f, 1.27f, -0.35f), V(-0.95f, 1.275f, -0.35f), 0.19f, 0.19f, 10);
            s.Bar(Tone.Steel, V(-1.24f, 1.18f, -0.35f), V(-0.66f, 1.18f, -0.35f), 0.08f, 0.035f);

            // The case: a wooden frame with two shelves. Glass would cost a phone too much, so it is open.
            const float west = -0.42f, east = 1.3f;
            foreach (float x in new[] { west, east })
            {
                foreach (float z in new[] { -0.58f, -0.12f }) s.Box(Tone.Trim, V(x, 1f, z), V(0.05f, 0.62f, 0.05f));
                s.Bar(Tone.Trim, V(x, 1.6f, -0.6f), V(x, 1.6f, -0.1f), 0.06f, 0.05f);
            }
            s.Bar(Tone.Trim, V(west, 1.6f, -0.58f), V(east, 1.6f, -0.58f), 0.05f, 0.06f);
            s.Bar(Tone.Trim, V(west, 1.6f, -0.12f), V(east, 1.6f, -0.12f), 0.05f, 0.06f);
            s.Box(Tone.GlassLight, V((west + east) * 0.5f, 1f, -0.13f), V(east - west, 0.58f, 0.02f));
            s.Box(Tone.Cream, V((west + east) * 0.5f, 1.3f, -0.24f), V(east - west, 0.025f, 0.22f), true);
            var food = new[] { Tone.Yellow, Tone.Brown, Tone.Green, Tone.Orange };
            for (int i = 0; i < food.Length; i++)
            {
                float x = -0.2f + i * 0.42f;
                s.Rod(Tone.White, V(x, 1f, -0.44f), V(x, 1.035f, -0.44f), 0.11f, 0.165f, 8);
                s.Ball(food[i], V(x, 1.06f, -0.44f), V(0.24f, 0.15f, 0.24f), 6, 3);
                s.Box(food[(i + 2) % food.Length], V(x, 1.325f, -0.24f), V(0.28f, 0.09f, 0.16f));
            }
            // Bottles beside the pot.
            foreach (float x in new[] { -0.62f, -0.52f })
            {
                Tone sauce = x < -0.6f ? Tone.Red : Tone.Brown;
                s.Rod(sauce, V(x, 1f, -0.5f), V(x, 1.17f, -0.5f), 0.042f, 0.04f, 6, false, false);
                s.Rod(Tone.Cream, V(x, 1.17f, -0.5f), V(x, 1.24f, -0.5f), 0.04f, 0.012f, 6, false, false);
            }
            return s;
        }

        /// <summary>The striped cloth over the cart, with a soft bend and a wavy edge. The board stands in front of it.</summary>
        public static SolidShape CartRoof()
        {
            var s = new SolidShape();
            Awning(s, -1.68f, 1.68f, 8, Tone.Red, Tone.White, new[] { V(0f, 2.33f, -0.75f), V(0f, 2.52f, -0.42f), V(0f, 2.62f, 0f), V(0f, 2.52f, 0.42f), V(0f, 2.33f, 0.75f) });
            Valance(s, -1.68f, 1.68f, 2.36f, -0.77f, 12, Tone.Red, Tone.White, 0.14f);
            Valance(s, -1.68f, 1.68f, 2.36f, 0.77f, 12, Tone.Red, Tone.White, 0.14f);
            s.Bar(Tone.Wood, V(-1.62f, 2.33f, -0.55f), V(1.62f, 2.33f, -0.55f), 0.06f, 0.06f);
            s.Bar(Tone.Wood, V(-1.62f, 2.33f, 0.5f), V(1.62f, 2.33f, 0.5f), 0.06f, 0.06f);
            return s;
        }

        /// <summary>
        /// A small striped roof on two bamboo posts behind the reception table. Its front edge is so high and so far north that the usual
        /// camera sees the receptionist, the arrow of the goal and the wall with keys below or before it. The posts stand inside the
        /// table's own box and block nobody.
        /// </summary>
        public static SolidShape ReceptionRoof()
        {
            var s = new SolidShape();
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.85f;
                s.Rod(Tone.Bamboo, V(x, 0f, 0.29f), V(x, 2.72f, 0.33f), 0.045f, 0.04f, 6, false, false);
                s.Rod(Tone.BambooDark, V(x, 1.25f, 0.305f), V(x, 1.31f, 0.305f), 0.055f, 0.055f, 6, true);
                s.Rod(Tone.Bamboo, V(x, 2.76f, 0.34f), V(x, 2.56f, 1.25f), 0.035f, 0.035f, 5, false, false);
                s.Rod(Tone.Bamboo, V(x, 2.05f, 0.32f), V(x, 2.62f, 0.95f), 0.03f, 0.03f, 5, false, false);
            }
            s.Rod(Tone.Bamboo, V(-1.2f, 2.76f, 0.38f), V(1.2f, 2.76f, 0.38f), 0.035f, 0.035f, 5, true);
            s.Rod(Tone.Bamboo, V(-1.2f, 2.57f, 1.22f), V(1.2f, 2.57f, 1.22f), 0.035f, 0.035f, 5, true);
            Awning(s, -1.25f, 1.25f, 6, Tone.Teal, Tone.Cream, new[] { V(0f, 2.8f, 0.33f), V(0f, 2.77f, 0.65f), V(0f, 2.7f, 0.98f), V(0f, 2.6f, 1.3f) });
            Valance(s, -1.25f, 1.25f, 2.81f, 0.32f, 10, Tone.Teal, Tone.Cream, 0.13f);
            return s;
        }

        /// <summary>
        /// The roof of the shared bathroom, which stands on its walls and on a post at the low corner. Its front slope looks at the usual
        /// camera. It is separate from the walls, because it lifts off while the owner is there. The door is in the east (X plus).
        /// </summary>
        public static SolidShape BathroomRoof()
        {
            var s = new SolidShape(9);
            BathroomFrame(s, Tone.Wood, Tone.Cream);
            s.Tiles(V(-RoofReach, RoofEave, -RoofFront), V(RoofReach, RoofEave, -RoofFront), V(-RoofReach, RoofRidge, 0f), V(RoofReach, RoofRidge, 0f), 5, 0.36f);
            s.Tiles(V(RoofReach, RoofEave, RoofFront), V(-RoofReach, RoofEave, RoofFront), V(RoofReach, RoofRidge, 0f), V(-RoofReach, RoofRidge, 0f), 5, 0.36f);
            s.Rod(Tone.Ridge, V(-RoofReach - 0.04f, RoofRidge + 0.04f, 0f), V(RoofReach + 0.04f, RoofRidge + 0.04f, 0f), 0.085f, 0.085f, 8, true);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) s.Bar(Tone.Wood, V(x * RoofReach, RoofEave - 0.02f, z * (RoofFront + 0.02f)), V(x * RoofReach, RoofRidge, 0f), 0.06f, 0.13f);
            }
            return s;
        }

        // Half the length and half the depth of the bathroom's roof, and its heights. The narrow tiled edge of the model fits below it.
        internal const float RoofReach = 1.48f, RoofFront = 1.62f, RoofEave = 2.06f, RoofRidge = 2.92f;

        /// <summary>What carries the roof: a post where both walls are low, beams on top of the walls, and boards in the two gables.</summary>
        internal static void BathroomFrame(SolidShape s, Tone wood, Tone board)
        {
            const float side = 1.2f, wall = 1.3f, top = 1.96f;
            float under = RoofEave + (RoofRidge - RoofEave) * (RoofFront - wall) / RoofFront - 0.06f; // Of the roof above the walls.
            s.Box(wood, V(side, 0.8f, -wall), V(0.11f, top - 0.8f, 0.11f));
            foreach (int z in new[] { -1, 1 }) s.Bar(wood, V(-side - 0.1f, 2.05f, z * wall), V(side + 0.1f, 2.05f, z * wall), 0.1f, 0.16f);
            foreach (int x in new[] { -1, 1 })
            {
                s.Bar(wood, V(x * side, 2.09f, -wall), V(x * side, 2.09f, wall), 0.1f, 0.12f);
                // Both sides of each gable show, the inner one through the open front.
                foreach (int way in new[] { -1, 1 })
                {
                    float at = x * side + way * 0.03f;
                    s.Triangle(board, V(at, under - 0.1f, -wall), V(at, under - 0.1f, wall), V(at, RoofRidge - 0.08f, 0f), V(way, 0f, 0f));
                }
            }
        }

        /// <summary>
        /// The gateway at each end of the street: two pillars of brick in steps, like a candi bentar, each with a small tiled top and a
        /// flag, and a light arch with red and white pennants. People and vehicles pass between the pillars, so everything there hangs above 2.4 metres.
        /// The street goes through it along X.
        /// </summary>
        public static SolidShape Gapura()
        {
            var s = new SolidShape();
            foreach (int side in new[] { -1, 1 })
            {
                s.At(V(0f, 0f, side * 2.9f));
                s.Soft(Tone.Cream, V(0f, 0f, 0f), V(0.7f, 0.42f, 0.7f), 0.06f);
                s.Soft(Tone.Ridge, V(0f, 0.4f, 0f), V(0.58f, 1.6f, 0.58f), 0.05f);
                s.Box(Tone.Cream, V(0f, 1.94f, 0f), V(0.7f, 0.13f, 0.7f), true);
                s.Soft(Tone.Ridge, V(0f, 2.07f, 0f), V(0.48f, 0.84f, 0.48f), 0.05f);
                s.Box(Tone.Cream, V(0f, 2.86f, 0f), V(0.64f, 0.12f, 0.64f), true);
                s.Box(Tone.Ridge, V(0f, 2.98f, 0f), V(0.38f, 0.32f, 0.38f));
                // A few bricks in other colours, at the sides that the camera sees.
                s.Panel(Tone.TileDark, V(-0.12f, 0.72f, -0.294f), 0.2f, 0.09f);
                s.Panel(Tone.Tile, V(0.1f, 1.12f, -0.294f), 0.2f, 0.09f);
                s.Panel(Tone.TileDark, V(-0.06f, 1.56f, -0.294f), 0.2f, 0.09f);
                // The roof has four corners, so it is a round piece that is turned by half a corner.
                s.At(V(0f, 0f, side * 2.9f), 45f);
                s.Rod(Tone.Ridge, V(0f, 3.26f, 0f), V(0f, 3.34f, 0f), 0.5f, 0.52f, 4, true, false);
                s.Rod(Tone.Tile, V(0f, 3.34f, 0f), V(0f, 3.72f, 0f), 0.52f, 0.07f, 4);
                s.At(V(0f, 0f, side * 2.9f));
                Flag(s, V(0f, 3.66f, 0f), 0.8f);
            }

            // The arch leans on the upper steps of the pillars.
            s.At();
            const int parts = 6;
            Vector3 On(float along) => V(0f, 2.72f + 0.72f * (1f - along * along), along * 2.68f);
            for (int i = 0; i < parts; i++)
            {
                Vector3 from = On(i * 2f / parts - 1f), to = On((i + 1) * 2f / parts - 1f), over = (to - from) * 0.02f; // Longer, so no gaps show.
                s.Bar(Tone.Wood, from - over, to + over, 0.16f, 0.13f, false);
            }
            Lantern(s, On(0f));
            foreach (float along in new[] { -0.66f, -0.33f, 0.33f, 0.66f }) Pennant(s, On(along) + V(0f, -0.05f, 0f), 0.36f, 0.36f);
            return s;
        }

        // ----- Parts -----

        /// <summary>Red above and white below, like the flag, hanging across a street along X. By the middle of its upper edge.</summary>
        private static void Pennant(SolidShape s, Vector3 top, float width, float length)
        {
            s.Sway = p => 0.15f * Math.Max(0f, top.y - p.y);
            Vector3 side = V(0f, 0f, width * 0.5f), half = V(0f, -length * 0.45f, 0f);
            s.Sheet(Tone.Red, top - side, top + side, top + side * 0.62f + half, top - side * 0.62f + half);
            Vector3 a = top - side * 0.62f + half, b = top + side * 0.62f + half, tip = top + V(0f, -length, 0f);
            s.Triangle(Tone.White, a, b, tip, Vector3.left);
            s.Triangle(Tone.White, a, b, tip, Vector3.right);
            s.Sway = null;
        }

        /// <summary>A small flag along the street, so that the usual camera sees it.</summary>
        private static void Flag(SolidShape s, Vector3 foot, float height)
        {
            Vector3 top = foot + V(0f, height, 0f), away = V(0.52f, -0.03f, 0f), half = V(0f, -0.17f, 0f);
            s.Rod(Tone.Bamboo, foot, top, 0.025f, 0.02f, 3, false, false);
            s.Sway = p => 0.12f * Math.Max(0f, p.x - top.x);
            s.Sheet(Tone.Red, top, top + away, top + away + half, top + half);
            s.Sheet(Tone.White, top + half, top + away + half, top + away + half * 2f, top + half * 2f);
            s.Sway = null;
        }

        private static void Lantern(SolidShape s, Vector3 top)
        {
            s.Sway = p => 0.07f * Math.Max(0f, top.y - p.y);
            s.Rod(Tone.Yellow, top + V(0f, -0.4f, 0f), top + V(0f, -0.24f, 0f), 0.08f, 0.15f, 5, true, false);
            s.Rod(Tone.Red, top + V(0f, -0.24f, 0f), top + V(0f, -0.06f, 0f), 0.17f, 0.04f, 5, false, false);
            s.Sway = null;
        }

        /// <summary>Around the middle of its lower edge, in a wall that faces Z minus.</summary>
        private static void Window(SolidShape s, float width, float height, bool hasShutters)
        {
            float half = width * 0.5f;
            s.Box(Tone.Glass, V(0f, 0f, -0.01f), V(width, height, 0.05f));
            // A soft shine across the glass.
            s.Quad(Tone.GlassLight, V(-half * 0.75f, height * 0.12f, -0.04f), V(-half * 0.35f, height * 0.12f, -0.04f), V(half * 0.55f, height * 0.9f, -0.04f), V(half * 0.15f, height * 0.9f, -0.04f), Vector3.back);
            s.Bar(Tone.Trim, V(-half - 0.06f, height + 0.03f, -0.04f), V(half + 0.06f, height + 0.03f, -0.04f), 0.1f, 0.09f);
            s.Bar(Tone.Trim, V(-half - 0.1f, -0.03f, -0.06f), V(half + 0.1f, -0.03f, -0.06f), 0.16f, 0.08f);
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.Trim, V(side * (half + 0.02f), 0f, -0.04f), V(0.08f, height, 0.1f));
            s.Panel(Tone.Trim, V(0f, 0f, -0.055f), 0.055f, height);
            s.Panel(Tone.Trim, V(0f, height * 0.52f, -0.055f), width, 0.055f);
            if (!hasShutters) return;
            foreach (int side in new[] { -1, 1 })
            {
                float wide = half * 0.62f, x = side * (half + 0.08f + wide * 0.5f);
                s.Box(Tone.Shutter, V(x, -0.02f, -0.04f), V(wide, height + 0.04f, 0.06f));
                for (int i = 0; i < 3; i++) s.Panel(Tone.ShutterDark, V(x, height * (0.1f + i * 0.3f), -0.075f), wide * 0.68f, height * 0.18f);
            }
        }

        /// <summary>Around the middle of its foot, in a wall that faces Z minus.</summary>
        private static void Door(SolidShape s, float width, float height)
        {
            float half = width * 0.5f;
            s.Box(Tone.Door, V(0f, 0f, -0.02f), V(width, height, 0.06f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Box(Tone.Trim, V(side * (half + 0.05f), 0f, -0.04f), V(0.1f, height + 0.1f, 0.12f));
                s.Panel(Tone.DoorDark, V(side * width * 0.22f, height * 0.09f, -0.06f), width * 0.3f, height * 0.36f);
                s.Panel(Tone.GlassLight, V(side * width * 0.22f, height * 0.56f, -0.06f), width * 0.3f, height * 0.32f);
            }
            s.Bar(Tone.Trim, V(-half, height + 0.05f, -0.04f), V(half, height + 0.05f, -0.04f), 0.12f, 0.1f);
            s.Ball(Tone.Yellow, V(half - 0.09f, height * 0.5f, -0.1f), Vector3.one * 0.09f, 4, 2);
        }

        private static void PlasticChair(SolidShape s, Vector3 foot)
        {
            s.Soft(Tone.Red, foot + V(0f, 0.36f, 0f), V(0.42f, 0.07f, 0.4f), 0.03f);
            s.Soft(Tone.Red, foot + V(0f, 0.42f, 0.18f), V(0.4f, 0.42f, 0.06f), 0.03f);
            foreach (float x in new[] { -0.17f, 0.17f })
            {
                foreach (float z in new[] { -0.15f, 0.15f }) s.Rod(Tone.RedDark, foot + V(x * 1.1f, 0f, z * 1.1f), foot + V(x, 0.37f, z), 0.025f, 0.03f, 4, false, false);
            }
        }

        /// <summary>A cage with a singing bird, as many houses in Java have one.</summary>
        private static void BirdCage(SolidShape s, Vector3 foot)
        {
            s.Rod(Tone.WoodDark, foot, foot + V(0f, 0.05f, 0f), 0.19f, 0.19f, 6);
            for (int i = 0; i < 6; i++)
            {
                double way = i * Math.PI / 3;
                Vector3 side = V((float)Math.Cos(way) * 0.175f, 0f, (float)Math.Sin(way) * 0.175f);
                s.Rod(Tone.Bamboo, foot + side, foot + side + V(0f, 0.34f, 0f), 0.013f, 0.013f, 3, false, false);
            }
            s.Rod(Tone.Red, foot + V(0f, 0.34f, 0f), foot + V(0f, 0.5f, 0f), 0.2f, 0.03f, 6, false, false);
            s.Rod(Tone.WoodDark, foot + V(0f, 0.5f, 0f), foot + V(0f, 0.8f, 0f), 0.012f, 0.012f, 3, false, false);
            s.Ball(Tone.Yellow, foot + V(0f, 0.16f, 0f), V(0.12f, 0.13f, 0.17f), 5, 3);
        }

        private static void Jar(SolidShape s, Vector3 foot, Tone sweets, Tone lid)
        {
            s.Rod(sweets, foot, foot + V(0f, 0.2f, 0f), 0.12f, 0.12f, 8, false, false);
            s.Rod(Tone.Cream, foot + V(0f, 0.2f, 0f), foot + V(0f, 0.25f, 0f), 0.12f, 0.1f, 8, false, false);
            s.Rod(lid, foot + V(0f, 0.25f, 0f), foot + V(0f, 0.31f, 0f), 0.115f, 0.105f, 8);
        }

        private static void Bananas(SolidShape s, Vector3 foot)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = -0.1f + i * 0.1f;
                s.Rod(Tone.Yellow, foot + V(x, 0.05f, -0.15f), foot + V(x * 0.8f, 0.09f, 0.02f), 0.02f, 0.055f, 5, false, false);
                s.Rod(Tone.Yellow, foot + V(x * 0.8f, 0.09f, 0.02f), foot + V(x * 0.3f, 0.17f, 0.14f), 0.055f, 0.02f, 5, false, false);
            }
        }

        /// <summary>A cloth with stripes that hangs along this curve from front to back.</summary>
        private static void Awning(SolidShape s, float west, float east, int stripes, Tone first, Tone second, Vector3[] curve)
        {
            float width = (east - west) / stripes;
            for (int i = 0; i < stripes; i++)
            {
                Vector3 from = V(west + i * width, 0f, 0f), to = V(west + (i + 1) * width, 0f, 0f);
                for (int j = 0; j + 1 < curve.Length; j++) s.Quad(i % 2 == 0 ? first : second, from + curve[j], to + curve[j], to + curve[j + 1], from + curve[j + 1], Vector3.up);
            }
            Vector3 down = V(0f, -0.02f, 0f);
            for (int j = 0; j + 1 < curve.Length; j++) s.Quad(second, V(west, 0f, 0f) + curve[j] + down, V(east, 0f, 0f) + curve[j] + down, V(east, 0f, 0f) + curve[j + 1] + down, V(west, 0f, 0f) + curve[j + 1] + down, Vector3.down);
        }

        /// <summary>The hanging edge of a cloth: striped flaps with round ends.</summary>
        private static void Valance(SolidShape s, float west, float east, float top, float z, int flaps, Tone first, Tone second, float length = 0.2f)
        {
            float width = (east - west) / flaps;
            s.Sway = p => 0.08f * Math.Max(0f, top - p.y);
            for (int i = 0; i < flaps; i++)
            {
                float x = west + i * width;
                Tone tone = i % 2 == 0 ? first : second;
                Vector3 a = V(x, top, z), b = V(x + width, top, z), c = V(x + width, top - length * 0.65f, z), d = V(x + width * 0.72f, top - length, z), e = V(x + width * 0.28f, top - length, z), f = V(x, top - length * 0.65f, z);
                s.Sheet(tone, a, b, c, f);
                s.Sheet(tone, f, c, d, e);
            }
            s.Sway = null;
        }
    }
}
