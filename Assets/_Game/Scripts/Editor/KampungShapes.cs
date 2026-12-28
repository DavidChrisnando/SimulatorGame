using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Tone = HotelJuragan.EditorTools.SolidShape.Tone;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The village around the hotel: neighbours' houses, a workshop, gardens, electricity and trees far away. All places are in the
    /// world, in metres, with x along the street and z going north. Nothing here can hide the owner: everything within 7 metres of
    /// where people walk is low, and from there on it stays under the line between the owner and the camera (see MayBeHigh).
    /// So most of it needs no colliders and never has to hide. Only the houses close to the path behind the hotel are too high for that. Each
    /// of them is a model of its own, which hides while it covers the owner. They are placeholders until Jiliani makes models.
    /// </summary>
    public static class KampungShapes
    {
        public enum Side { North, West, East, South }

        /// <summary>The buildings that hide while they cover the owner, because people walk close to them.</summary>
        public enum Building { NorthWest, NorthMiddle, NorthEast, Pink, Workshop, Clinic, SouthWest, SouthEast }

        /// <summary>
        /// Models of one side: what is close and has a shadow, what is flat or far and has none, and the glass of its windows, which
        /// is another material because it is lit in the evening.
        /// </summary>
        public sealed class Part
        {
            public readonly SolidShape Near = new SolidShape(31), Far = new SolidShape(32);
            public SolidShape Glass = new SolidShape();
            /// <summary>The middle of each window, how it is turned, how wide it is, and whether there is a porch in front of it.</summary>
            public List<(Vector3 middle, float turn, float width, bool hasPorch)> Lit = new List<(Vector3, float, float, bool)>();
        }

        // Heights of the flat layers above the ground, far enough from each other not to flicker.
        private const float OnGround = 0.03f, OnEarth = 0.055f;

        /// <summary>Where the path behind the hotel runs, in metres from the middle of the street. It is the same in the west and the east.</summary>
        public const float PathInner = 21.4f, PathOuter = 24.6f, PathSouth = 18f, PathNorth = 20.2f;

        /// <summary>Where the owner can walk on the market. The road of earth leads to it from the end of the street.</summary>
        public const float MarketWest = 44.5f, MarketEast = 69.5f, MarketNorth = 22.4f;

        /// <summary>Where the owner can walk in the south: half the width of the lane from the street, and the square at its end.</summary>
        public const float LaneSide = 1.5f, SquareSide = 12.9f, SquareNorth = -20f, SquareSouth = -33.2f;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static SolidShape Near(Side side, bool hasElectricity = true) => Make(side, null, hasElectricity).Near;

        public static SolidShape Far(Side side) => Make(side).Far;

        /// <summary>The surroundings of the market: what is close and has a shadow, and what is flat or far.</summary>
        public static SolidShape MarketNear() => Market().Near;

        public static SolidShape MarketFar() => Market().Far;

        public static SolidShape Windows()
        {
            var glass = new SolidShape();
            foreach (Side side in new[] { Side.North, Side.West, Side.East, Side.South }) Make(side, glass);
            return glass;
        }

        /// <summary>From where light falls on the ground in the evening. See Part.Lit.</summary>
        public static List<(Vector3 middle, float turn, float width, bool hasPorch)> LitWindows()
        {
            var lit = new List<(Vector3, float, float, bool)>();
            foreach (Side side in new[] { Side.North, Side.West, Side.East, Side.South }) lit.AddRange(Make(side).Lit);
            foreach (Building building in (Building[])Enum.GetValues(typeof(Building))) lit.AddRange(Make(building).Lit);
            return lit;
        }

        public static SolidShape Model(Building building) => Make(building).Near;

        /// <summary>The glass of its windows. It hides together with the building.</summary>
        public static SolidShape WindowsOf(Building building) => Make(building).Glass;

        /// <summary>The walls and the roof as one box, so the camera notices the building.</summary>
        public static Bounds BoxOf(Building building)
        {
            switch (building)
            {
                case Building.NorthWest: return Between(-19.4f, -11.7f, 21.8f, 28.9f, 4.4f);
                case Building.NorthMiddle: return Between(-4.6f, 2.6f, 22.3f, 29.6f, 4.4f);
                case Building.NorthEast: return Between(9.1f, 16.9f, 21.8f, 28.9f, 4.4f);
                case Building.Pink: return Between(-33.6f, -26.4f, 7.4f, 14.3f, 4.4f);
                case Building.Workshop: return Between(25.4f, 32.2f, 7.7f, 13.1f, 4.1f);
                case Building.SouthWest: return Between(-13.3f, -5.7f, -17.6f, -10.1f, 4.4f);
                case Building.SouthEast: return Between(4.9f, 12.1f, -17.6f, -10.1f, 4.4f);
                default: return Between(16.7f, 20.7f, 5.4f, 10.3f, 3.8f);
            }
            Bounds Between(float west, float east, float south, float north, float high) =>
                new Bounds(V((west + east) * 0.5f, high * 0.5f, (south + north) * 0.5f), V(east - west, high, north - south));
        }

        private static Part Make(Building building)
        {
            var part = new Part();
            switch (building)
            {
                case Building.NorthWest: House(part, V(-15.5f, 0f, 26f), 3f, 6.4f, 4.6f, true, Tone.HouseWall, Tone.HouseBase, Tone.Shutter, false); break;
                case Building.NorthMiddle: House(part, V(-1f, 0f, 26.6f), -3f, 6f, 4.8f, false, Tone.Cream, Tone.WarungBase, Tone.Teal, true); break;
                case Building.NorthEast: House(part, V(13f, 0f, 26f), 2f, 6.6f, 4.6f, true, Tone.WarungWall, Tone.Pot, Tone.Shutter, true); break;
                case Building.Pink: House(part, V(-30f, 0f, 11.6f), 0f, 6.2f, 4.6f, false, Tone.Pink, Tone.WhiteShade, Tone.Cream, false); break;
                case Building.Workshop: Workshop(part, V(28.8f, 0f, 10.4f)); break;
                case Building.SouthWest: House(part, V(-9.5f, 0f, -14.6f), 178f, 6.4f, 4.6f, true, Tone.WarungWall, Tone.WarungBase, Tone.Green, true); break;
                case Building.SouthEast: House(part, V(8.5f, 0f, -14.6f), 183f, 6f, 4.8f, false, Tone.HouseWall, Tone.HouseBase, Tone.Door, false); break;
                default: Clinic(part, V(18.7f, 0f, 8.4f)); break;
            }
            part.Near.At();
            return part;
        }

        private static Part Make(Side side, SolidShape glass = null, bool hasElectricity = true)
        {
            var part = new Part();
            if (glass != null) part.Glass = glass;
            switch (side)
            {
                case Side.North: North(part); break;
                case Side.West: West(part); break;
                case Side.East: East(part); break;
                default: South(part); break;
            }
            if (hasElectricity) Wires(part.Near, side);
            part.Near.At();
            part.Far.At();
            return part;
        }

        /// <summary>
        /// How high something may be at this distance from where people walk without coming between the owner and the camera, at every
        /// zoom. The camera looks down more steeply the further away it is, and nothing behind the camera can be in its way.
        /// </summary>
        public static float MayBeHigh(float metresFromPeople)
        {
            if (metresFromPeople < 6.2f) return 0.75f + 0.53f * metresFromPeople;
            return metresFromPeople < 8.7f ? 4.04f + (metresFromPeople - 6.2f) * 1.35f : 7.4f + (metresFromPeople - 8.7f) * 2.8f;
        }

        /// <summary>From here to the nearest place where the owner can walk: the street with the market at its end, the lane and the square in the south, or the plot with all its extra land.</summary>
        public static float FromPeople(Vector3 p)
        {
            float To(float west, float east, float south, float north)
            {
                float x = Math.Max(0f, Math.Max(west - p.x, p.x - east)), z = Math.Max(0f, Math.Max(south - p.z, p.z - north));
                return (float)Math.Sqrt(x * x + z * z);
            }
            float street = Math.Min(To(-29.3f, 29.3f, -2.5f, 4f), To(-14.2f, 7f, 4f, 15f));
            float market = Math.Min(To(29.3f, MarketEast, -2.5f, 4f), To(MarketWest, MarketEast, 4f, MarketNorth));
            float square = Math.Min(To(-LaneSide, LaneSide, SquareNorth, -2.5f), To(-SquareSide, SquareSide, SquareSouth, SquareNorth));
            return Math.Min(Math.Min(street, Math.Min(market, square)), FromPath(p));
        }

        /// <summary>From here to the path behind the hotel, which opens with the first star: a lane at both ends, and one that joins them.</summary>
        public static float FromPath(Vector3 p)
        {
            float To(float west, float east, float south, float north)
            {
                float x = Math.Max(0f, Math.Max(west - p.x, p.x - east)), z = Math.Max(0f, Math.Max(south - p.z, p.z - north));
                return (float)Math.Sqrt(x * x + z * z);
            }
            return Math.Min(To(-PathOuter, PathOuter, PathSouth, PathNorth), Math.Min(To(-PathOuter, -PathInner, 4f, PathNorth), To(PathInner, PathOuter, 4f, PathNorth)));
        }

        // ----- The four sides -----

        /// <summary>Behind the hotel: a footpath with three houses, a well, washing and chickens.</summary>
        private static void North(Part p)
        {
            SolidShape s = p.Near, f = p.Far;
            Path(f, 1, 1.3f, V(-24f, 0f, 18.6f), V(-17f, 0f, 19.6f), V(-9f, 0f, 19f), V(0f, 0f, 19.7f), V(9f, 0f, 19.1f), V(17f, 0f, 19.6f), V(24f, 0f, 18.4f));
            Yard(f, V(-15.5f, 0f, 22.6f), 5.6f, 3f, 3);
            Yard(f, V(-1f, 0f, 23f), 5.4f, 3.2f, 5);
            Yard(f, V(13f, 0f, 22.6f), 5.8f, 3f, 8);


            LowWall(s, V(-19.5f, 0f, 20.9f), V(-17f, 0f, 20.9f), Tone.HouseWall);
            LowWall(s, V(-14f, 0f, 20.9f), V(-11.4f, 0f, 20.9f), Tone.HouseWall);
            BambooFence(s, V(1.2f, 0f, 21.2f), V(4.6f, 0f, 21f));
            PlantShapes.Hedge(s, V(9f, 0f, 21f), V(11.4f, 0f, 21f), 0.8f, 3, Tone.Pink);
            PlantShapes.Hedge(s, V(14.6f, 0f, 21f), V(17f, 0f, 21f), 0.8f, 5, Tone.Pink);
            PlantShapes.Hedge(s, V(-5.4f, 0f, 21.3f), V(-3.2f, 0f, 21.3f), 0.75f, 8, Tone.Yellow);

            Washing(s, V(3.8f, 0f, 23.4f), V(7.6f, 0f, 22.6f), 1);
            Well(s, V(-8.6f, 0f, 23.4f));
            Tank(s, V(-10.2f, 0f, 27.4f));
            Coop(s, V(8f, 0f, 25.4f), 200f);
            Bricks(s, V(17.8f, 0f, 22.8f), 80f);

            PlantShapes.RoundTree(s, V(-7f, 0f, 30f), 5.6f, 11, Tone.Yellow);
            PlantShapes.RoundTree(s, V(6.6f, 0f, 31.2f), 6.2f, 14, Tone.Red);
            PlantShapes.RoundTree(s, V(20.6f, 0f, 29.8f), 5.4f, 21, Tone.Yellow);
            PlantShapes.Palm(s, V(-10.6f, 0f, 33.4f), 7.4f, 2);
            PlantShapes.Palm(s, V(2.6f, 0f, 34.4f), 8f, 5);
            PlantShapes.Bananas(s, V(-5.6f, 0f, 24.6f), 1.15f, 1);
            PlantShapes.Bananas(s, V(17.8f, 0f, 27.6f), 1.3f, 4);
            PlantShapes.Frangipani(s, V(19.6f, 0f, 24.8f), 2.4f, 3);
            PlantShapes.Bamboo(s, V(-20.4f, 0f, 30f), 5.6f, 2);

            // Low green between the hotel's fence and the path.
            PlantShapes.Hedge(s, V(-12.6f, 0f, 17.05f), V(-10.2f, 0f, 17.05f), 0.8f, 12);
            PlantShapes.Hedge(s, V(1.6f, 0f, 17.2f), V(3.4f, 0f, 17.2f), 0.8f, 19);
            PlantShapes.Flowers(s, V(-1f, 0f, 21.4f), 1.6f, 5, Tone.Orange, 31);
            GrassAlong(s, V(-22f, 0f, 17.7f), V(22f, 0f, 17.8f), 14, 41);
            GrassAlong(s, V(-21f, 0f, 20.5f), V(21f, 0f, 20.5f), 6, 71);

            FarRow(f, V(-31f, 0f, 37f), V(31f, 0f, 37f), 12, 1);
        }

        /// <summary>West of the warung: a house at the end of the street, a vegetable garden and bamboo.</summary>
        private static void West(Part p)
        {
            SolidShape s = p.Near, f = p.Far;
            Path(f, 5, 1.2f, V(-23f, 0f, 4.2f), V(-22.4f, 0f, 8.5f), V(-23.2f, 0f, 13f), V(-24f, 0f, 18.6f));
            DirtRoad(f, -30f, -45f, 1f);
            Yard(f, V(-29.5f, 0f, 7.8f), 5.2f, 2.8f, 12);
            LowWall(s, V(-33.5f, 0f, 5.75f), V(-30.6f, 0f, 5.75f), Tone.White);
            LowWall(s, V(-28.4f, 0f, 5.75f), V(-25.6f, 0f, 5.75f), Tone.White);
            PlantShapes.Hedge(s, V(-25.4f, 0f, 6.8f), V(-25.4f, 0f, 9.4f), 0.75f, 4, Tone.Yellow);
            BambooFence(s, V(-25.2f, 0f, 11f), V(-25.2f, 0f, 15.4f));
            PlantShapes.Flowers(s, V(-25.4f, 0f, 16.6f), 1.2f, 4, Tone.Pink, 77);

            Patch(f, Tone.WarungBase, OnEarth, V(GardenPlace.x, 0f, GardenPlace.z), GardenWide * 0.56f, GardenDeep * 0.6f, 61);
            BambooFence(s, V(-20.8f, 0f, 10.2f), V(-17f, 0f, 10.2f));
            PlantShapes.Bananas(s, V(-19.4f, 0f, 9f), 0.68f, 2);
            PlantShapes.RoundTree(s, V(-34.5f, 0f, 18.5f), 5.4f, 31, Tone.Red);
            PlantShapes.Palm(s, V(-38.6f, 0f, 12f), 7.6f, 12);
            PlantShapes.Bamboo(s, V(-32f, 0f, 25f), 5.4f, 6);
            PlantShapes.Frangipani(s, V(-35.8f, 0f, 8.4f), 2.4f, 9);
            PlantShapes.Bananas(s, V(-35.6f, 0f, 12f), 1.1f, 13);
            GrassAlong(s, V(-21f, 0f, 6.4f), V(-21.4f, 0f, 17f), 5, 91);
            GrassAlong(s, V(-31f, 0f, 2.6f), V(-40f, 0f, 2.8f), 4, 101);
            FarRow(f, V(-37.5f, 0f, 33f), V(-43f, 0f, 7f), 6, 7);
            FarRow(f, V(-43f, 0f, -5.5f), V(-39f, 0f, -21f), 4, 11);
        }

        /// <summary>East of Pak RT: a workshop for motorbikes at the street, a garden behind his house, and what grows around the market.</summary>
        private static void East(Part p)
        {
            SolidShape s = p.Near, f = p.Far;
            Path(f, 9, 1.2f, V(22f, 0f, 4.2f), V(22.6f, 0f, 9f), V(22f, 0f, 14f), V(24f, 0f, 18.4f));
            DirtRoad(f, 30f, 45f, 0f);
            Yard(f, V(28.6f, 0f, 6.6f), 4.6f, 2f, 15);
            Yard(f, V(15.6f, 0f, 14.6f), 3.6f, 1.9f, 18);
            Washing(s, V(12.6f, 0f, 14.9f), V(16.6f, 0f, 15.3f), 4);
            Coop(s, V(18.6f, 0f, 14.6f), 200f);
            PlantShapes.RoundTree(s, V(33.8f, 0f, 19f), 5.4f, 41, Tone.Yellow);
            PlantShapes.Palm(s, V(35f, 0f, 30f), 7.4f, 21);
            PlantShapes.Bananas(s, V(29.4f, 0f, 16f), 1.1f, 17);
            PlantShapes.Hedge(s, V(25.4f, 0f, 14f), V(25.4f, 0f, 16.6f), 0.75f, 27, Tone.Yellow);
            PlantShapes.Flowers(s, V(25.4f, 0f, 18f), 1.2f, 4, Tone.Orange, 83);
            PlantShapes.Bamboo(s, V(34.5f, 0f, 25f), 5.6f, 9);
            PlantShapes.Hedge(s, V(10.8f, 0f, 12.4f), V(14.6f, 0f, 12.4f), 0.8f, 23, Tone.Red);
            GrassAlong(s, V(20.8f, 0f, 6f), V(20.7f, 0f, 17f), 5, 121);
            GrassAlong(s, V(35f, 0f, 6.2f), V(41.5f, 0f, 6.2f), 3, 131);
        }

        /// <summary>What grows around the market at the end of the road, and the trees behind it.</summary>
        private static Part Market()
        {
            var part = new Part();
            SolidShape s = part.Near, f = part.Far;
            DirtRoad(f, 45f, 60f, 0f);
            DirtRoad(f, 60f, 84f, 0f);
            Path(f, 41, 5f, V(57f, 0f, 1.8f), V(57f, 0f, 3.2f), V(57f, 0f, 4.4f));
            PlantShapes.Hedge(s, V(42.4f, 0f, 7f), V(42.4f, 0f, 13f), 0.75f, 29, Tone.Red);
            PlantShapes.Hedge(s, V(72f, 0f, 7f), V(72f, 0f, 15f), 0.75f, 35, Tone.Yellow);
            PlantShapes.Bananas(s, V(39f, 0f, 12.5f), 1.1f, 25);
            PlantShapes.Flowers(s, V(42.4f, 0f, 15.6f), 1.2f, 4, Tone.Orange, 87);
            GrassAlong(s, V(38f, 0f, -5f), V(66f, 0f, -5f), 5, 137);
            FarRow(f, V(41f, 0f, 36f), V(74f, 0f, 35f), 6, 15);
            FarRow(f, V(82f, 0f, 28f), V(83f, 0f, 7f), 4, 17);
            FarRow(f, V(80f, 0f, -14f), V(42f, 0f, -17f), 6, 19);
            part.Near.At();
            part.Far.At();
            return part;
        }

        /// <summary>Across the street: low gardens first, and a rice field at both ends. The two houses beside the lane are apart, see Building.</summary>
        private static void South(Part p)
        {
            SolidShape s = p.Near, f = p.Far;
            Path(f, 13, 1.2f, V(-23.4f, 0f, -2.7f), V(-21f, 0f, -6.4f), V(-16f, 0f, -8.6f), V(-10f, 0f, -8.9f), V(0f, 0f, -8.2f), V(10f, 0f, -8.9f), V(16f, 0f, -8.5f), V(21f, 0f, -6.4f), V(23.4f, 0f, -2.7f));
            Yard(f, V(-9.5f, 0f, -10.8f), 5.2f, 2.2f, 22);
            Yard(f, V(8.5f, 0f, -10.8f), 5.2f, 2.2f, 25);
            Washing(s, V(-15.6f, 0f, -11.6f), V(-15.2f, 0f, -15f), 2);

            PlantShapes.Hedge(s, V(-13.6f, 0f, -9.9f), V(-11.2f, 0f, -9.9f), 0.75f, 33, Tone.Pink);
            PlantShapes.Hedge(s, V(10.6f, 0f, -9.9f), V(12.8f, 0f, -9.9f), 0.75f, 36, Tone.Yellow);
            PlantShapes.Flowers(s, V(-7.4f, 0f, -9.9f), 1.6f, 5, Tone.Red, 63);

            PlantShapes.RoundTree(s, V(-22.5f, 0f, -20.5f), 5.8f, 51, Tone.Red);
            PlantShapes.Palm(s, V(24f, 0f, -31f), 8f, 34);
            PlantShapes.Palm(s, V(-27f, 0f, -33f), 7.4f, 37);
            PlantShapes.Bananas(s, V(18f, 0f, -15f), 1.1f, 22);
            GrassAlong(s, V(-19f, 0f, -7.4f), V(-3f, 0f, -7.6f), 5, 141);
            GrassAlong(s, V(4f, 0f, -7.5f), V(19f, 0f, -7.3f), 5, 151);

            RiceField(p, V(28.5f, 0f, -11.5f), 12f, 9f, 1);
            RiceField(p, V(-28.5f, 0f, -11.5f), 12f, 9f, 2);
            FarRow(f, V(-33f, 0f, -47f), V(33f, 0f, -47f), 9, 23);
            foreach (int side in new[] { -1, 1 }) PlantShapes.Hedge(s, V(side * 10.6f, 0f, -35.4f), V(side * 5.8f, 0f, -35.4f), 0.75f, 38 + side, side < 0 ? Tone.Yellow : Tone.Pink);
        }

        // ----- Buildings -----

        /// <summary>
        /// A small house with a porch. "isHip" gives a limasan, with four slopes, and otherwise a pelana, with two and a wall at each
        /// end. Its middle is that of the walls, and its front faces Z minus.
        /// </summary>
        private static void House(Part part, Vector3 at, float turn, float wide, float deep, bool isHip, Tone wall, Tone low, Tone shutter, bool isMirrored)
        {
            SolidShape s = part.Near.At(at, turn);
            const float eave = 2.5f, porch = 1.5f, over = 0.45f;
            float x = wide * 0.5f, z = deep * 0.5f, side = isMirrored ? -1f : 1f;
            float ridge = eave + (deep + porch) * 0.29f, middle = -porch * 0.5f, front = -z - porch - over * 0.5f, back = z + over;

            s.Box(wall, V(0f, 0f, 0f), V(wide, eave + 0.1f, deep));
            s.Box(low, V(0f, 0f, 0f), V(wide + 0.12f, 0.5f, deep + 0.12f));
            s.Box(Tone.PorchFloor, V(0f, 0f, -z - porch * 0.5f), V(wide, 0.18f, porch));
            s.Box(Tone.PorchLine, V(side * x * 0.1f, 0f, -z - porch - 0.2f), V(1.3f, 0.1f, 0.5f));
            foreach (float post in new[] { -x + 0.15f, side * x * 0.42f, x - 0.15f })
            {
                s.Box(low, V(post, 0.15f, -z - porch + 0.15f), V(0.32f, 0.5f, 0.32f));
                s.Rod(Tone.Trim, V(post, 0.6f, -z - porch + 0.15f), V(post, eave + 0.1f, -z - porch + 0.15f), 0.1f, 0.08f, 5, false, false);
            }
            // A rail on the side without the door.
            float railFrom = side * x * 0.42f, railTo = side * (x - 0.15f);
            s.Bar(Tone.Trim, V(railFrom, 0.72f, -z - porch + 0.15f), V(railTo, 0.72f, -z - porch + 0.15f), 0.09f, 0.08f, false);

            if (isHip)
            {
                float top = Math.Max(0.7f, x - (back - front) * 0.42f), wideX = x + over;
                Vector3 a = V(-wideX, eave, front), b = V(wideX, eave, front), c = V(wideX, eave, back), d = V(-wideX, eave, back), west = V(-top, ridge, middle), east = V(top, ridge, middle);
                s.Tiles(a, b, west, east, 4, 0.9f);
                s.Tiles(c, d, east, west, 4, 0.9f);
                s.Tiles(b, c, east, east, 4, 0.9f);
                s.Tiles(d, a, west, west, 4, 0.9f);
                s.Rod(Tone.Ridge, west + V(-0.12f, 0.06f, 0f), east + V(0.12f, 0.06f, 0f), 0.13f, 0.13f, 6, true);
                foreach (Vector3 corner in new[] { a, d }) s.Rod(Tone.Ridge, corner + V(0f, 0.05f, 0f), west + V(0f, 0.05f, 0f), 0.09f, 0.11f, 4, false, false);
                foreach (Vector3 corner in new[] { b, c }) s.Rod(Tone.Ridge, corner + V(0f, 0.05f, 0f), east + V(0f, 0.05f, 0f), 0.09f, 0.11f, 4, false, false);
            }
            else
            {
                float wideX = x + over;
                s.Tiles(V(-wideX, eave, front), V(wideX, eave, front), V(-wideX, ridge, middle), V(wideX, ridge, middle), 4, 0.9f);
                s.Tiles(V(wideX, eave, back), V(-wideX, eave, back), V(wideX, ridge, middle), V(-wideX, ridge, middle), 4, 0.9f);
                s.Rod(Tone.Ridge, V(-wideX - 0.05f, ridge + 0.04f, middle), V(wideX + 0.05f, ridge + 0.04f, middle), 0.13f, 0.13f, 6, true);
                foreach (int end in new[] { -1, 1 })
                {
                    s.Triangle(wall, V(end * x, eave - 0.05f, -z - porch), V(end * x, eave - 0.05f, z), V(end * x, ridge - 0.12f, middle), V(end, 0f, 0f));
                    s.Bar(Tone.Trim, V(end * x, eave - 0.05f, -z - porch), V(end * x, eave - 0.05f, z), 0.1f, 0.13f);
                    s.Bar(Tone.Trim, V(end * wideX, eave - 0.02f, front), V(end * wideX, ridge, middle), 0.08f, 0.17f);
                    s.Bar(Tone.Trim, V(end * wideX, eave - 0.02f, back), V(end * wideX, ridge, middle), 0.08f, 0.17f);
                    s.Rod(Tone.Trim, V(end * x, eave + 0.55f, middle), V(end * (x + 0.05f), eave + 0.55f, middle), 0.2f, 0.2f, 7);
                }
            }

            Door(s, at, turn, V(-side * x * 0.16f, 0.16f, -z), 0f);
            Window(part, at, turn, V(side * x * 0.58f, 1f, -z), 0f, 1f, shutter);
            Window(part, at, turn, V(-side * x * 0.7f, 1f, -z), 0f, 0.7f, shutter);
            Window(part, at, turn, V(x, 1f, 0f), 270f, 0.9f, shutter);
            Window(part, at, turn, V(-x, 1f, 0f), 90f, 0.9f, shutter);
            s.At(at, turn);

            // Someone lives here: a bench and pots on the porch.
            s.Box(Tone.WoodLight, V(side * x * 0.62f, 0.18f, -z - 0.4f), V(1.2f, 0.4f, 0.4f));
            s.PottedPlant(V(-side * (x - 0.3f), 0.18f, -z - 0.75f), 0.75f, Tone.Pot, true);
            s.PottedPlant(V(side * (x + 0.25f), 0f, -z - porch + 0.2f), 0.75f, shutter == Tone.Teal ? Tone.Teal : Tone.Pot, false);
        }

        /// <summary>From a place in a turned house to the world, in the same way as SolidShape.At.</summary>
        private static Vector3 Out(Vector3 at, float turn, Vector3 p)
        {
            float cos = (float)Math.Cos(turn * Math.PI / 180), sin = (float)Math.Sin(turn * Math.PI / 180);
            return at + V(p.x * cos + p.z * sin, p.y, p.z * cos - p.x * sin);
        }

        private static void Window(Part part, Vector3 at, float turn, Vector3 foot, float wallTurn, float width, Tone shutter)
        {
            const float height = 1.05f;
            Vector3 place = Out(at, turn, foot);
            SolidShape s = part.Near.At(place, turn + wallTurn);
            Plate(s, Tone.Trim, V(0f, -0.1f, 0f), width + 0.24f, height + 0.2f, 0.06f);
            part.Lit.Add((place + V(0f, height * 0.5f, 0f), turn + wallTurn, width, wallTurn == 0f)); // Only the fronts have a porch.
            part.Glass.At(place, turn + wallTurn).Panel(Tone.GlassLight, V(0f, 0f, -0.075f), width, height);
            s.Panel(Tone.Trim, V(0f, 0f, -0.085f), 0.07f, height);
            s.Panel(Tone.Trim, V(0f, height * 0.62f, -0.085f), width, 0.06f);
            float leaf = width * 0.42f;
            foreach (int side in new[] { -1, 1 }) Plate(s, shutter, V(side * (width * 0.5f + 0.1f + leaf * 0.5f), -0.04f, 0f), leaf, height + 0.08f, 0.1f);
        }

        /// <summary>A flat box on a wall, without the back that nobody sees. It comes this far out of the wall.</summary>
        private static void Plate(SolidShape s, Tone tone, Vector3 foot, float width, float height, float thick)
        {
            float x = width * 0.5f;
            Vector3 P(int side, float up, float o) => foot + V(side * x, up, -o);
            s.Panel(tone, foot + V(0f, 0f, -thick), width, height);
            s.Quad(tone, P(-1, height, 0f), P(1, height, 0f), P(1, height, thick), P(-1, height, thick), Vector3.up);
            foreach (int side in new[] { -1, 1 }) s.Quad(tone, P(side, 0f, 0f), P(side, height, 0f), P(side, height, thick), P(side, 0f, thick), V(side, 0f, 0f));
        }

        private static void Door(SolidShape s, Vector3 at, float turn, Vector3 foot, float wallTurn)
        {
            s.At(Out(at, turn, foot), turn + wallTurn);
            Plate(s, Tone.Trim, V(0f, 0f, 0f), 1.12f, 2.06f, 0.05f);
            Plate(s, Tone.Door, V(0f, 0f, 0f), 0.9f, 1.95f, 0.08f);
            foreach (int side in new[] { -1, 1 })
            {
                s.Panel(Tone.DoorDark, V(side * 0.21f, 0.15f, -0.085f), 0.28f, 0.7f);
                s.Panel(Tone.DoorDark, V(side * 0.21f, 1.02f, -0.085f), 0.28f, 0.7f);
            }
        }

        /// <summary>A workshop (bengkel) for motorbikes, open to the street: tyres, a red air tank, tins and a workbench.</summary>
        private static void Workshop(Part part, Vector3 at)
        {
            SolidShape s = part.Near.At(at);
            const float x = 3f, z = 2.2f, eave = 2.6f, ridge = 4.05f;
            s.Box(Tone.GlassLight, V(0f, 0f, 1f), V(6f, eave + 0.1f, 2.4f));
            foreach (int side in new[] { -1, 1 })
            {
                s.Box(Tone.GlassLight, V(side * 2.85f, 0f, -1.2f), V(0.3f, eave + 0.1f, 2f));
                s.Triangle(Tone.GlassLight, V(side * x, eave, -z), V(side * x, eave, z), V(side * x, ridge - 0.1f, 0f), V(side, 0f, 0f));
                s.Triangle(Tone.Eave, V(side * (x - 0.01f), eave, -z), V(side * (x - 0.01f), eave, z), V(side * (x - 0.01f), ridge - 0.1f, 0f), V(-side, 0f, 0f));
                foreach (int end in new[] { -1, 1 }) s.Bar(Tone.Trim, V(side * 3.4f, eave - 0.02f, end * 2.75f), V(side * 3.4f, ridge, 0f), 0.08f, 0.17f);
            }
            s.Box(Tone.Inside, V(0f, 0.1f, -0.18f), V(5.4f, 2.4f, 0.04f));
            s.Box(Tone.WhiteShade, V(0f, 0f, -1.3f), V(5.9f, 0.1f, 2.4f));
            s.Tiles(V(-3.4f, eave, -2.75f), V(3.4f, eave, -2.75f), V(-3.4f, ridge, 0f), V(3.4f, ridge, 0f), 4, 0.9f);
            s.Tiles(V(3.4f, eave, 2.75f), V(-3.4f, eave, 2.75f), V(3.4f, ridge, 0f), V(-3.4f, ridge, 0f), 4, 0.9f);
            s.Rod(Tone.Ridge, V(-3.45f, ridge + 0.04f, 0f), V(3.45f, ridge + 0.04f, 0f), 0.13f, 0.13f, 6, true);
            // A striped edge, as at the warung.
            s.Sway = p => 0.08f * Math.Max(0f, eave - p.y);
            for (int i = 0; i < 9; i++)
            {
                float west = -3.33f + i * 0.74f;
                s.Sheet(i % 2 == 0 ? Tone.Teal : Tone.Cream, V(west, eave, -2.74f), V(west + 0.74f, eave, -2.74f), V(west + 0.6f, eave - 0.28f, -2.74f), V(west + 0.14f, eave - 0.28f, -2.74f));
            }
            s.Sway = null;

            // Tyres: a pile, and two on the wall.
            for (int i = 0; i < 3; i++)
            {
                Tyre(s, V(-2.3f, 0.1f, -1.9f) + V(i % 2 * 0.05f, i * 0.22f, 0f), Vector3.up * 0.2f, i == 2);
            }
            for (int i = 0; i < 2; i++) Tyre(s, V(-1.9f + i * 0.8f, 1.7f, -0.2f), Vector3.back * 0.14f, true);
            // The air tank on its feet, and a bench with a vice and tins.
            s.Rod(Tone.Red, V(1.3f, 0.5f, -1.75f), V(2.4f, 0.5f, -1.75f), 0.25f, 0.25f, 8, true);
            s.Box(Tone.Steel, V(1.85f, 0.72f, -1.75f), V(0.4f, 0.24f, 0.3f));
            foreach (float foot in new[] { 1.5f, 2.2f }) s.Box(Tone.RedDark, V(foot, 0.1f, -1.75f), V(0.1f, 0.2f, 0.4f));
            s.Box(Tone.Wood, V(0.9f, 0.82f, -0.6f), V(2.2f, 0.1f, 0.6f));
            foreach (float foot in new[] { 0f, 1.8f }) s.Box(Tone.WoodDark, V(foot, 0.1f, -0.6f), V(0.12f, 0.74f, 0.5f));
            var tins = new[] { Tone.Yellow, Tone.Blue, Tone.Red, Tone.Green, Tone.Orange };
            for (int i = 0; i < 3; i++) s.Rod(tins[i], V(0.2f + i * 0.5f, 0.92f, -0.55f), V(0.2f + i * 0.5f, 1.22f, -0.55f), 0.13f, 0.13f, 6);
            s.Box(Tone.WoodLight, V(0.95f, 1.65f, -0.3f), V(2f, 0.07f, 0.26f));
            for (int i = 0; i < 6; i++) s.Panel(tins[(i * 2 + 1) % 5], V(0.15f + i * 0.32f, 1.72f, -0.36f), 0.24f, 0.26f + i % 2 * 0.08f);
            Window(part, at, 0f, V(x, 1f, 1f), 270f, 0.9f, Tone.Teal);
            Window(part, at, 0f, V(-x, 1f, 1f), 90f, 0.9f, Tone.Teal);
            s.At();
        }

        /// <summary>The village clinic (Pustu): one small white room with a porch, a bench for who waits and a green cross on the gable.</summary>
        private static void Clinic(Part part, Vector3 at)
        {
            SolidShape s = part.Near.At(at);
            const float x = 1.7f, z = 1.7f, porch = 1.1f, eave = 2.45f, ridge = 3.6f, over = 0.22f, middle = -porch * 0.5f, front = -z - porch - 0.15f, back = z + 0.2f;
            s.Box(Tone.White, V(0f, 0f, 0f), V(x * 2f, eave + 0.1f, z * 2f));
            s.Box(Tone.Green, V(0f, 0f, 0f), V(x * 2f + 0.1f, 0.55f, z * 2f + 0.1f));
            s.Box(Tone.PorchFloor, V(0f, 0f, -z - porch * 0.5f), V(x * 2f, 0.12f, porch));
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Trim, V(side * (x - 0.1f), 0.1f, -z - porch + 0.12f), V(side * (x - 0.1f), eave + 0.1f, -z - porch + 0.12f), 0.08f, 0.07f, 5, false, false);
                s.Triangle(Tone.White, V(side * x, eave - 0.05f, -z - porch), V(side * x, eave - 0.05f, z), V(side * x, ridge - 0.1f, middle), V(side, 0f, 0f));
                s.Bar(Tone.Trim, V(side * (x + over), eave - 0.02f, front), V(side * (x + over), ridge, middle), 0.07f, 0.14f);
                s.Bar(Tone.Trim, V(side * (x + over), eave - 0.02f, back), V(side * (x + over), ridge, middle), 0.07f, 0.14f);
            }
            s.Tiles(V(-x - over, eave, front), V(x + over, eave, front), V(-x - over, ridge, middle), V(x + over, ridge, middle), 3, 0.9f);
            s.Tiles(V(x + over, eave, back), V(-x - over, eave, back), V(x + over, ridge, middle), V(-x - over, ridge, middle), 3, 0.9f);
            s.Rod(Tone.Ridge, V(-x - over - 0.04f, ridge + 0.03f, middle), V(x + over + 0.04f, ridge + 0.03f, middle), 0.11f, 0.11f, 6, true);

            Door(s, at, 0f, V(0.85f, 0.12f, -z), 0f);
            Window(part, at, 0f, V(-0.75f, 1.05f, -z), 0f, 0.8f, Tone.Green);
            Window(part, at, 0f, V(x, 1f, 0.2f), 270f, 0.8f, Tone.Green);
            Window(part, at, 0f, V(-x, 1f, 0.2f), 90f, 0.8f, Tone.Green);
            s.At(at);
            // Where people wait, and a board above the porch, beside the pole of the street. The words hang in front of it.
            s.Box(Tone.WoodLight, V(-0.75f, 0.5f, -z - 0.3f), V(1.4f, 0.08f, 0.4f));
            foreach (int side in new[] { -1, 1 }) s.Box(Tone.Wood, V(-0.75f + side * 0.55f, 0.12f, -z - 0.3f), V(0.08f, 0.38f, 0.34f));
            s.Box(Tone.White, V(0.35f, 1.9f, -z - porch + 0.02f), V(2.5f, 0.46f, 0.06f), true);
            s.Panel(Tone.Green, V(-0.65f, 1.95f, -z - porch - 0.02f), 0.11f, 0.36f);
            s.Panel(Tone.Green, V(-0.65f, 2.075f, -z - porch - 0.022f), 0.36f, 0.11f);
            s.PottedPlant(V(x - 0.25f, 0.12f, -z - porch + 0.45f), 0.6f, Tone.Teal, true);
        }

        /// <summary>A bamboo barrier across the mouth of a lane, 3.2 metres wide. Its middle is the ground between the posts, and it is seen from Z minus.</summary>
        public static SolidShape Barrier()
        {
            var s = new SolidShape(33);
            foreach (float height in new[] { 0.35f, 0.72f }) s.Rod(Tone.Bamboo, V(-1.55f, height, 0f), V(1.55f, height + 0.04f, 0f), 0.05f, 0.045f, 6);
            s.Rod(Tone.BambooDark, V(-1.45f, 0.3f, 0.06f), V(1.45f, 0.8f, 0.06f), 0.04f, 0.04f, 5);
            s.Box(Tone.WoodLight, V(0f, 0.45f, -0.07f), V(2.3f, 0.72f, 0.05f), true);
            foreach (int side in new[] { -1, 1 }) s.Panel(Tone.Yellow, V(side * 1.05f, 0.5f, -0.1f), 0.1f, 0.62f);
            return s;
        }

        /// <summary>What stays when the lane is open: both posts, and a small signpost on the right.</summary>
        public static SolidShape BarrierPosts()
        {
            var s = new SolidShape(34);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.BambooDark, V(side * 1.62f, 0f, 0f), V(side * 1.62f, 0.95f, 0f), 0.08f, 0.07f, 6);
                s.Rod(Tone.Red, V(side * 1.62f, 0.95f, 0f), V(side * 1.62f, 1.05f, 0f), 0.09f, 0.03f, 6);
            }
            return s;
        }

        private static void Tyre(SolidShape s, Vector3 from, Vector3 through, bool hasRim)
        {
            s.Rod(Tone.Rubber, from, from + through, 0.35f, 0.35f, 8, false, hasRim);
            if (hasRim) s.Rod(Tone.Steel, from + through * 0.9f, from + through * 1.06f, 0.17f, 0.17f, 5);
        }

        // ----- Around the houses -----

        private static void LowWall(SolidShape s, Vector3 from, Vector3 to, Tone tone)
        {
            s.At();
            s.Bar(tone, from + V(0f, 0.35f, 0f), to + V(0f, 0.35f, 0f), 0.18f, 0.7f);
            s.Bar(Tone.Ridge, from + V(0f, 0.74f, 0f), to + V(0f, 0.74f, 0f), 0.3f, 0.1f);
            foreach (Vector3 end in new[] { from, to }) s.Box(tone, end, V(0.36f, 1f, 0.36f));
        }

        private static void BambooFence(SolidShape s, Vector3 from, Vector3 to)
        {
            s.At();
            int count = (int)Math.Round(SolidShape.Distance(from, to) / 0.55f);
            for (int i = 0; i <= count; i++)
            {
                Vector3 foot = Vector3.Lerp(from, to, i / (float)count);
                s.Rod(i % 3 == 0 ? Tone.BambooDark : Tone.Bamboo, foot, foot + V(0f, 0.8f + i % 2 * 0.08f, 0f), 0.065f, 0.055f, 4, false, false);
            }
            foreach (float height in new[] { 0.28f, 0.62f }) s.Bar(Tone.BambooDark, from + V(0f, height, -0.06f), to + V(0f, height, -0.06f), 0.06f, 0.08f, false);
        }

        /// <summary>Washing on a line between two bamboo poles.</summary>
        private static void Washing(SolidShape s, Vector3 from, Vector3 to, int number)
        {
            s.At();
            const float high = 1.75f;
            foreach (Vector3 foot in new[] { from, to }) s.Rod(Tone.Bamboo, foot, foot + V(0f, high + 0.1f, 0f), 0.06f, 0.05f, 5);
            s.Rod(Tone.WhiteShade, from + V(0f, high, 0f), to + V(0f, high, 0f), 0.018f, 0.018f, 3, false, false);
            var cloths = new[] { Tone.White, Tone.Red, Tone.Yellow, Tone.Blue, Tone.Pink, Tone.Cream, Tone.Teal, Tone.Orange };
            Vector3 along = SolidShape.Unit(to - from);
            float length = SolidShape.Distance(from, to), start = 0.3f;
            s.Sway = p => 0.16f * Math.Max(0f, high - p.y);
            for (int i = 0; start < length - 0.5f; i++)
            {
                float wide = i % 3 == 0 ? 0.8f : 0.5f, drop = i % 3 == 0 ? 1.05f : i % 3 == 1 ? 0.62f : 0.78f;
                Tone tone = cloths[(i * 3 + number) % cloths.Length];
                Vector3 a = from + along * start + V(0f, high, 0f), b = a + along * Math.Min(wide, length - 0.2f - start), half = V(0f, -drop * 0.5f, 0.04f);
                s.Sheet(tone, a, b, b + half, a + half);
                s.Sheet(tone, a + half, b + half, b + V(0f, -drop, 0f), a + V(0f, -drop, 0f));
                start += wide + 0.14f;
            }
            s.Sway = null;
        }

        /// <summary>A water tank (toren) on a steel frame.</summary>
        private static void Tank(SolidShape s, Vector3 foot)
        {
            s.At();
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) s.Rod(Tone.Steel, foot + V(x * 0.62f, 0f, z * 0.62f), foot + V(x * 0.5f, 2.9f, z * 0.5f), 0.06f, 0.06f, 4, false, false);
                s.Bar(Tone.Steel, foot + V(x * 0.6f, 0.5f, -0.6f), foot + V(x * 0.52f, 2.5f, 0.52f), 0.05f, 0.05f, false);
            }
            s.Box(Tone.WhiteShade, foot + V(0f, 2.9f, 0f), V(1.4f, 0.12f, 1.4f), true);
            s.Rod(Tone.Orange, foot + V(0f, 3.02f, 0f), foot + V(0f, 4.2f, 0f), 0.6f, 0.6f, 9, false, false);
            s.Rod(Tone.Pot, foot + V(0f, 3.55f, 0f), foot + V(0f, 3.66f, 0f), 0.64f, 0.64f, 9);
            s.Rod(Tone.Orange, foot + V(0f, 4.2f, 0f), foot + V(0f, 4.45f, 0f), 0.6f, 0.24f, 9, false, false);
            s.Rod(Tone.Blue, foot + V(0f, 4.45f, 0f), foot + V(0f, 4.55f, 0f), 0.2f, 0.18f, 6);
            s.Rod(Tone.Blue, foot + V(0.7f, 0f, 0f), foot + V(0.62f, 3.2f, 0f), 0.04f, 0.04f, 4, false, false);
        }

        private static void Well(SolidShape s, Vector3 foot)
        {
            s.At();
            s.Rod(Tone.WhiteShade, foot, foot + V(0f, 0.72f, 0f), 0.68f, 0.64f, 8, false, false);
            s.Rod(Tone.HouseBase, foot + V(0f, 0.7f, 0f), foot + V(0f, 0.82f, 0f), 0.72f, 0.72f, 8);
            s.Rod(Tone.Glass, foot + V(0f, 0.8f, 0f), foot + V(0f, 0.835f, 0f), 0.5f, 0.5f, 8);
            foreach (int side in new[] { -1, 1 })
            {
                s.Rod(Tone.Wood, foot + V(side * 0.76f, 0f, 0f), foot + V(side * 0.76f, 1.95f, 0f), 0.07f, 0.06f, 4, false, false);
                s.Quad(Tone.Tile, foot + V(-1f, 1.8f, side * 0.62f), foot + V(1f, 1.8f, side * 0.62f), foot + V(1f, 2.25f, 0f), foot + V(-1f, 2.25f, 0f), V(0f, 1f, side));
                s.Quad(Tone.Eave, foot + V(-1f, 1.77f, side * 0.62f), foot + V(1f, 1.77f, side * 0.62f), foot + V(1f, 2.2f, 0f), foot + V(-1f, 2.2f, 0f), V(0f, -1f, -side));
            }
            s.Rod(Tone.Ridge, foot + V(-1.04f, 2.26f, 0f), foot + V(1.04f, 2.26f, 0f), 0.08f, 0.08f, 5, true);
            s.Rod(Tone.WoodLight, foot + V(-0.76f, 1.6f, 0f), foot + V(0.76f, 1.6f, 0f), 0.06f, 0.06f, 5, false, false);
            s.Rod(Tone.WhiteShade, foot + V(0.1f, 1.6f, 0f), foot + V(0.1f, 1.2f, 0f), 0.018f, 0.018f, 3, false, false);
            s.Rod(Tone.Blue, foot + V(0.1f, 0.95f, 0f), foot + V(0.1f, 1.2f, 0f), 0.12f, 0.17f, 7);
        }

        /// <summary>A chicken coop on legs, with a plank up to its door.</summary>
        private static void Coop(SolidShape s, Vector3 foot, float turn)
        {
            s.At(foot, turn);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) s.Box(Tone.WoodDark, V(x * 0.6f, 0f, z * 0.38f), V(0.1f, 0.5f, 0.1f));
            }
            s.Box(Tone.WoodLight, V(0f, 0.45f, 0f), V(1.4f, 0.75f, 0.95f), true);
            s.Panel(Tone.Inside, V(-0.32f, 0.5f, -0.485f), 0.4f, 0.55f);
            s.Panel(Tone.Inside, V(0.32f, 0.6f, -0.485f), 0.6f, 0.45f);
            for (int i = 0; i < 4; i++) s.Panel(Tone.Bamboo, V(0.1f + i * 0.15f, 0.58f, -0.495f), 0.05f, 0.5f);
            s.Bar(Tone.Wood, V(-0.32f, 0.02f, -1.25f), V(-0.32f, 0.5f, -0.48f), 0.3f, 0.05f);
            foreach (int side in new[] { -1, 1 })
            {
                s.Quad(Tone.Tile, V(-0.85f, 1.12f, side * 0.68f), V(0.85f, 1.12f, side * 0.68f), V(0.85f, 1.55f, 0f), V(-0.85f, 1.55f, 0f), V(0f, 1f, side));
                s.Quad(Tone.Eave, V(-0.85f, 1.09f, side * 0.68f), V(0.85f, 1.09f, side * 0.68f), V(0.85f, 1.5f, 0f), V(-0.85f, 1.5f, 0f), V(0f, -1f, -side));
                s.Triangle(Tone.WoodLight, V(side * 0.7f, 1.18f, -0.48f), V(side * 0.7f, 1.18f, 0.48f), V(side * 0.7f, 1.5f, 0f), V(side, 0f, 0f));
            }
            s.Rod(Tone.Ridge, V(-0.88f, 1.56f, 0f), V(0.88f, 1.56f, 0f), 0.07f, 0.07f, 5, true);
            s.At();
        }

        /// <summary>Bricks and roof tiles for a house that isn't finished yet.</summary>
        private static void Bricks(SolidShape s, Vector3 foot, float turn)
        {
            s.At(foot, turn);
            for (int i = 0; i < 3; i++) s.Box(i % 2 == 0 ? Tone.Tile : Tone.TileDark, V(i % 2 * 0.05f, i * 0.2f, 0f), V(1.3f - i * 0.08f, 0.19f, 0.7f));
            s.Box(Tone.TileLight, V(-0.25f, 0.6f, 0.05f), V(0.5f, 0.13f, 0.4f));
            for (int i = 0; i < 3; i++) s.Bar(i % 2 == 0 ? Tone.Ridge : Tone.TileLight, V(0.95f + i * 0.2f, 0.03f, -0.1f), V(1.05f + i * 0.2f, 0.45f, -0.1f), 0.5f, 0.09f);
            s.At();
        }

        /// <summary>The vegetable garden beside the west lane of the path. The owner can harvest there.</summary>
        public static readonly Vector3 GardenPlace = new Vector3(-18.6f, 0f, 12.6f);
        private const float GardenWide = 3.4f, GardenDeep = 3.6f;

        /// <summary>The rows of the garden, from 1 for young plants to 3 for ripe ones.</summary>
        public static SolidShape Garden(int stage)
        {
            var s = new SolidShape(31);
            Vegetables(s, GardenPlace, GardenWide, GardenDeep, 1, stage == 1 ? 0.35f : stage == 2 ? 0.7f : 1f, stage == 3);
            s.At();
            return s;
        }

        /// <summary>Rows of vegetables: cabbages and chillies. "size" is 1 for grown plants.</summary>
        private static void Vegetables(SolidShape s, Vector3 middle, float wide, float deep, int number, float size, bool isRipe)
        {
            int rows = Math.Max(2, (int)Math.Round(deep / 0.9f)), count = (int)(wide / 0.68f);
            for (int row = 0; row < rows; row++)
            {
                float z = middle.z + deep * ((row + 0.5f) / rows - 0.5f);
                s.At();
                s.Box(Tone.WoodDark, V(middle.x, 0f, z), V(wide, 0.14f, 0.5f));
                for (int i = 0; i < count; i++)
                {
                    Vector3 at = V(middle.x + wide * ((i + 0.5f) / count - 0.5f), 0.14f, z);
                    if (row % 3 == 1)
                    {
                        PlantShapes.Grass(s, at, 0.5f * size, number + i, Tone.Leaf);
                        if (isRipe && i % 2 == 0) s.Ball(Tone.Red, at + V(0.05f, 0.26f, -0.1f), V(0.1f, 0.18f, 0.1f), 4, 2);
                        continue;
                    }
                    s.Sway = p => 0.05f * Math.Max(0f, p.y - 0.14f);
                    s.Ball(row % 3 == 0 ? Tone.GreenLight : Tone.LeafLight, at + V(0f, 0.12f * size, 0f), V(0.5f, 0.4f, 0.5f) * size, 5, 3);
                    s.Sway = null;
                }
            }
        }

        /// <summary>A small rice field (sawah): water, low banks, rows of young rice, and reeds in a corner.</summary>
        private static void RiceField(Part part, Vector3 middle, float wide, float deep, int number)
        {
            SolidShape s = part.Near, f = part.Far;
            f.At();
            float x = wide * 0.5f, z = deep * 0.5f;
            f.Quad(Tone.HouseBase, middle + V(-x, OnGround, -z), middle + V(-x, OnGround, z), middle + V(x, OnGround, z), middle + V(x, OnGround, -z), Vector3.up);
            foreach (int side in new[] { -1, 1 })
            {
                f.Bar(Tone.LeafLight, middle + V(-x - 0.2f, 0.08f, side * z), middle + V(x + 0.2f, 0.08f, side * z), 0.5f, 0.26f);
                f.Bar(Tone.LeafLight, middle + V(side * x, 0.08f, -z), middle + V(side * x, 0.08f, z), 0.5f, 0.24f, false);
            }
            f.Bar(Tone.LeafLight, middle + V(0.6f, 0.07f, -z), middle + V(0.2f, 0.07f, z), 0.4f, 0.22f, false);
            // Each row is a low ridge of leaves in a few pieces, which looks thick and costs little.
            f.Sway = p => 0.07f * Math.Max(0f, p.y - 0.05f);
            for (int row = 0; row < 9; row++)
            {
                float at = middle.z + deep * ((row + 0.5f) / 9f - 0.5f) + (row < 4 ? -0.05f : 0.05f), start = middle.x - x + 0.55f;
                for (int i = 0; i < 4; i++)
                {
                    float from = start + i * 2.9f + (i > 1 ? 0.15f : -0.1f), to = from + PlantShapes.Vary(number * 50 + row * 4 + i, 2.3f, 2.65f), high = PlantShapes.Vary(number + row * 4 + i, 0.4f, 0.55f);
                    Tone tone = (i + row) % 3 == 0 ? Tone.LeafLight : Tone.GreenLight;
                    Vector3 west = V(from + 0.12f, high, at), east = V(to - 0.12f, high * 0.92f, at);
                    foreach (int side in new[] { -1, 1 }) f.Quad(tone, V(from, OnGround, at + side * 0.3f), V(to, OnGround, at + side * 0.3f), east, west, V(0f, 0.5f, side));
                    f.Triangle(tone, V(from, OnGround, at - 0.3f), V(from, OnGround, at + 0.3f), west, Vector3.left);
                    f.Triangle(tone, V(to, OnGround, at - 0.3f), V(to, OnGround, at + 0.3f), east, Vector3.right);
                }
            }
            f.Sway = null;
            for (int i = 0; i < 7; i++)
            {
                Vector3 at = middle + V((number % 2 == 0 ? 1f : -1f) * (x + 0.7f), 0f, -z + i * 0.55f);
                PlantShapes.Grass(s, at, PlantShapes.Vary(i, 0.8f, 1.3f), i * 2, Tone.Leaf);
            }
        }

        // ----- Flat things and trees far away -----

        /// <summary>A footpath of trodden earth with uneven sides.</summary>
        private static void Path(SolidShape f, int number, float width, params Vector3[] points)
        {
            f.At();
            var middle = new List<Vector3>();
            for (int i = 0; i + 1 < points.Length; i++)
            {
                for (int step = 0; step < 3; step++) middle.Add(Vector3.Lerp(points[i], points[i + 1], step / 3f));
            }
            middle.Add(points[points.Length - 1]);
            Vector3 Edge(int i, int side)
            {
                Vector3 along = SolidShape.Unit(middle[Math.Min(i + 1, middle.Count - 1)] - middle[Math.Max(i - 1, 0)]);
                bool isEnd = i == 0 || i == middle.Count - 1;
                return middle[i] + V(-along.z, 0f, along.x) * (side * width * (isEnd ? 0.5f : PlantShapes.Vary(number * 40 + i * 2 + side, 0.38f, 0.62f))) + V(0f, OnGround, 0f);
            }
            for (int i = 0; i + 1 < middle.Count; i++) f.Quad(Tone.PorchLine, Edge(i, -1), Edge(i, 1), Edge(i + 1, 1), Edge(i + 1, -1), Vector3.up);
        }

        /// <summary>The street goes on as a road of earth, with grass between the two tracks.</summary>
        private static void DirtRoad(SolidShape f, float from, float to, float bend)
        {
            Path(f, 17, 4.8f, V(from, 0f, 0f), V((from + to) * 0.5f, 0f, 0.3f * bend), V(to, 0f, bend));
            f.At();
            for (int i = 0; i < 5; i++)
            {
                float x = from + (to - from) * (i + 0.6f) / 5.4f;
                Patch(f, Tone.LeafLight, OnEarth, V(x, 0f, 0.2f), 1.1f, 0.26f, 80 + i);
            }
        }

        /// <summary>Swept earth in front of a house.</summary>
        private static void Yard(SolidShape f, Vector3 middle, float halfWidth, float halfDepth, int number) => Patch(f, Tone.PorchFloor, OnEarth, middle, halfWidth * 0.78f, halfDepth, number);

        private static void Patch(SolidShape f, Tone tone, float height, Vector3 middle, float halfWidth, float halfDepth, int number)
        {
            f.At();
            const int corners = 11;
            Vector3 Edge(int i)
            {
                double way = 2 * Math.PI * (i % corners) / corners;
                float reach = PlantShapes.Vary(number * 20 + i % corners, 0.85f, 1.12f);
                return V(middle.x + (float)Math.Cos(way) * halfWidth * reach, height, middle.z + (float)Math.Sin(way) * halfDepth * reach);
            }
            for (int i = 0; i < corners; i++) f.Triangle(tone, V(middle.x, height, middle.z), Edge(i), Edge(i + 1), Vector3.up);
        }

        private static void GrassAlong(SolidShape s, Vector3 from, Vector3 to, int count, int number)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 at = Vector3.Lerp(from, to, (i + PlantShapes.Vary(number + i, 0.1f, 0.9f)) / count) + V(PlantShapes.Vary(number + i + 9, -0.3f, 0.3f), 0f, PlantShapes.Vary(number + i + 5, -0.35f, 0.35f));
                PlantShapes.Grass(s, at, PlantShapes.Vary(number + i + 3, 0.28f, 0.5f), number + i, i % 3 == 0 ? Tone.Leaf : Tone.LeafLight);
            }
        }

        /// <summary>A row of trees that hides where the world ends.</summary>
        private static void FarRow(SolidShape f, Vector3 from, Vector3 to, int count, int number)
        {
            for (int i = 0; i < count; i++)
            {
                int own = number * 30 + i;
                Vector3 at = Vector3.Lerp(from, to, count == 1 ? 0f : i / (count - 1f)) + V(PlantShapes.Vary(own, -1f, 1f), 0f, PlantShapes.Vary(own + 300, -1.2f, 1.2f));
                PlantShapes.FarTree(f, at, PlantShapes.Vary(own + 100, 6.6f, 8.6f), PlantShapes.Vary(own + 200, 4f, 6f), own);
            }
        }

        // ----- Electricity -----

        // The two poles at -17.6 and 17.6 and the cables from there to -30 and 30 are in StreetShapes.
        private const float PoleHeight = 4.6f, CableHeight = 4.4f, Arm = 0.28f, Sag = 0.18f;
        private const int CableParts = 4;

        /// <summary>A cable from pole to pole, and the direction in which the arms of both poles point.</summary>
        private sealed class Span
        {
            public Vector3 From, To, FromArm, ToArm;
            public Side Side;
        }

        private static readonly Vector3 WestPole = V(-17.6f, 0f, 4.35f), EastPole = V(17.6f, 0f, 4.35f);
        private static readonly Vector3 AlongZ = V(0f, 0f, 1f);
        private static readonly Vector3 Slanting = SolidShape.Unit(V(1f, 0f, -1f)), Other = SolidShape.Unit(V(1f, 0f, 1f));

        /// <summary>Every pole that stands here, with the direction of its arm.</summary>
        private static readonly (Vector3 foot, Vector3 arm, Side side)[] Poles =
        {
            (V(-30f, 0f, 4.35f), AlongZ, Side.West), (V(-20.9f, 0f, 14.4f), Slanting, Side.West),
            (V(30f, 0f, 4.35f), AlongZ, Side.East), (V(20.4f, 0f, 13f), Other, Side.East),
            (V(-14f, 0f, 17.4f), AlongZ, Side.North), (V(-1.6f, 0f, 17.4f), AlongZ, Side.North), (V(11f, 0f, 17.4f), AlongZ, Side.North),
            (V(-21.6f, 0f, -7.6f), Other, Side.South), (V(21.6f, 0f, -7.6f), Slanting, Side.South)
        };

        // The pole at 17.6 has its lamp in StreetShapes.
        private static readonly (Vector3 foot, float way, Side side)[] LampPoles =
        {
            (Poles[0].foot, -1f, Side.West), (WestPole, -1f, Side.West), (Poles[2].foot, -1f, Side.East), (Poles[4].foot, 1f, Side.North), (Poles[6].foot, 1f, Side.North)
        };

        /// <summary>Every street lamp. The light comes from here and falls straight down.</summary>
        public static readonly Vector3[] StreetLamps = LampPoles.Select(pole => pole.foot + V(0f, 3.62f, pole.way * 0.78f)).Append(EastPole + V(0f, 3.62f, -0.78f)).ToArray();

        /// <summary>Every electricity pole of the village, also the two in StreetShapes.</summary>
        public static readonly Vector3[] PoleFeet = Poles.Select(pole => pole.foot).Append(WestPole).Append(EastPole).ToArray();

        /// <summary>The same lamp as the one in StreetShapes: an arm, a metal cap and the glass below it.</summary>
        private static void StreetLamp(SolidShape s, Vector3 foot, float way)
        {
            s.Bar(Tone.Steel, foot + V(0f, 3.5f, 0f), foot + V(0f, 3.75f, way * 0.7f), 0.06f, 0.06f);
            s.Box(Tone.Steel, foot + V(0f, 3.66f, way * 0.78f), V(0.3f, 0.12f, 0.36f));
            s.Box(Tone.Yellow, foot + V(0f, 3.59f, way * 0.78f), V(0.22f, 0.07f, 0.28f), true);
        }

        private static readonly Span[] Spans = MakeSpans();

        private static Span[] MakeSpans()
        {
            Span Between(int from, int to, Side side) => new Span
            {
                From = from >= 0 ? Poles[from].foot : from == -1 ? WestPole : EastPole, FromArm = from >= 0 ? Poles[from].arm : AlongZ,
                To = Poles[to].foot, ToArm = Poles[to].arm, Side = side
            };
            return new[]
            {
                Between(-1, 1, Side.West), Between(1, 4, Side.West), Between(-2, 3, Side.East), Between(3, 6, Side.East),
                Between(4, 5, Side.North), Between(5, 6, Side.North), Between(0, 7, Side.South), Between(2, 8, Side.South)
            };
        }

        /// <summary>
        /// Places on the cables where a bird can sit, in the world. Each is the middle of a straight part of about 3 metres that goes
        /// along the street. The first eight hang in front at both ends of the street, and the others behind the hotel.
        /// </summary>
        public static readonly Vector3[] WirePerches = MakePerches();

        private static Vector3[] MakePerches()
        {
            var places = new List<Vector3>();
            void Add(Vector3 from, Vector3 to, params int[] parts)
            {
                foreach (int part in parts) places.Add((OnCable(from, to, part) + OnCable(from, to, part + 1)) * 0.5f + V(0f, 0.011f, 0f));
            }
            Vector3 up = V(0f, CableHeight, 0f), south = AlongZ * -Arm, north = AlongZ * Arm;
            foreach (Vector3 side in new[] { south, north })
            {
                Add(WestPole + up + side, V(-30f, CableHeight, 4.35f) + side, 0, 1);
                Add(EastPole + up + side, V(30f, CableHeight, 4.35f) + side, 0, 1);
            }
            foreach (Span span in Spans.Where(span => span.Side == Side.North))
            {
                Add(span.From + up + south, span.To + up + south, 1, 2);
                Add(span.From + up + north, span.To + up + north, 0, 3);
            }
            return places.ToArray();
        }

        /// <summary>Cables hang in straight parts, like those in StreetShapes.</summary>
        private static Vector3 OnCable(Vector3 from, Vector3 to, int part, float sag = Sag)
        {
            float way = part / (float)CableParts;
            return Vector3.Lerp(from, to, way) - V(0f, 4f * sag * way * (1f - way), 0f);
        }

        private static void Cable(SolidShape s, Vector3 from, Vector3 to, float sag = Sag, int step = 1)
        {
            for (int i = 0; i < CableParts; i += step) s.Rod(Tone.Rubber, OnCable(from, to, i, sag), OnCable(from, to, i + step, sag), 0.014f, 0.014f, 3, false, false);
        }

        private static void Wires(SolidShape s, Side side)
        {
            s.At();
            Vector3 up = V(0f, CableHeight, 0f);
            foreach ((Vector3 foot, Vector3 arm, Side own) in Poles.Where(pole => pole.side == side))
            {
                s.Rod(Tone.Steel, foot, foot + V(0f, PoleHeight, 0f), 0.13f, 0.09f, 6, false, false);
                s.Bar(Tone.WoodDark, foot + V(0f, CableHeight - 0.12f, 0f) - arm * 0.42f, foot + V(0f, CableHeight - 0.12f, 0f) + arm * 0.42f, 0.1f, 0.1f);
                foreach (int end in new[] { -1, 1 }) s.Rod(Tone.White, foot + V(0f, CableHeight - 0.08f, 0f) + arm * (end * Arm), foot + V(0f, CableHeight + 0.02f, 0f) + arm * (end * Arm), 0.06f, 0.045f, 4);
            }
            foreach ((Vector3 foot, float way, Side own) in LampPoles.Where(pole => pole.side == side)) StreetLamp(s, foot, way);
            foreach (Span span in Spans.Where(span => span.Side == side))
            {
                foreach (int end in new[] { -1, 1 }) Cable(s, span.From + up + span.FromArm * (end * Arm), span.To + up + span.ToArm * (end * Arm));
            }
            switch (side)
            {
                case Side.North:
                    Transformer(s, Poles[5].foot);
                    Cable(s, Poles[4].foot + up, V(-14.8f, 2.75f, 22.3f), 0.1f, 2);
                    Cable(s, Poles[5].foot + up, V(-1.4f, 2.75f, 22.7f), 0.1f, 2);
                    Cable(s, Poles[6].foot + up, V(12f, 2.75f, 22.2f), 0.1f, 2);
                    break;
                case Side.West: Cable(s, Poles[0].foot + up, V(-29f, 2.75f, 7.6f), 0.08f, 2); break;
                case Side.East: Cable(s, Poles[2].foot + up, V(29.5f, 2.8f, 7.7f), 0.08f, 2); break;
                default:
                    Cable(s, Poles[7].foot + up, V(-12.7f, 2.75f, -12.2f), 0.2f, 2);
                    Cable(s, Poles[8].foot + up, V(11.6f, 2.75f, -12.2f), 0.2f, 2);
                    break;
            }
        }

        /// <summary>The grey box on a pole that makes the current weaker for the houses.</summary>
        private static void Transformer(SolidShape s, Vector3 foot)
        {
            s.At();
            s.Box(Tone.HouseBase, foot + V(0f, 2.75f, -0.42f), V(0.62f, 0.75f, 0.5f));
            for (int i = -1; i <= 1; i++)
            {
                s.Panel(Tone.Steel, foot + V(i * 0.17f, 2.85f, -0.675f), 0.08f, 0.55f);
                s.Rod(Tone.White, foot + V(i * 0.17f, 3.54f, -0.42f), foot + V(i * 0.17f, 3.74f, -0.42f), 0.05f, 0.035f, 4);
            }
            s.Box(Tone.WoodDark, foot + V(0f, 2.65f, -0.35f), V(0.8f, 0.1f, 0.8f), true);
        }
    }
}
