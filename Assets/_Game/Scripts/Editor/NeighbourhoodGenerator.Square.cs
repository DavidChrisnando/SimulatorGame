using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // The square south of the street, across from the hotel, with Jiliani's models: a hall, an old tree, three food carts and children.
    // Like the market it isn't joined with anything, and only a roof or the leaves of the tree ever hide.
    public static partial class NeighbourhoodGenerator
    {
        private const int Kids = 7;
        private const float KidHip = 0.44f;

        private static readonly string[] SquareFiles = new[]
        {
            "Ground_Square_01", "Prop_Pendopo_01", "Prop_Pendopo_01_Roof", "Plant_Banyan_01", "Plant_Banyan_01_Roof", "Prop_Flagpole_01", "Prop_Goal_01", "Prop_Bench_01",
            "Prop_FoodCart_01", "Prop_FoodCart_02", "Prop_FoodCart_03", "Prop_StallTable_01", "Prop_Football_01", "Prop_SkippingRope_01", "Prop_Kite_01"
        }.Concat(Enumerable.Range(1, Kids).SelectMany(kid => new[] { "Character_Kid_0" + kid, "Character_Kid_0" + kid + "_Leg" })).ToArray();

        private static void BuildSquare(SceneBuilder b, HotelDirector director, Transform kampung)
        {
            if (kampung == null) return;
            SquareGate(b, director, kampung);
            Transform square = b.Group("Square");
            if (square == null) return;
            string missing = string.Join(", ", SquareFiles.Where(file => RoomModel(file) == null));
            if (missing != "")
            {
                Debug.LogWarning("The square isn't built, because these models are missing: " + missing);
                return;
            }
            PlaceRoomModel(b, "Ground_Square_01", "Square ground", square, new Vector3(0f, 0f, -26.5f), false);

            Transform hall = b.Group("Square hall", square, new Vector3(-9f, MarketFloor, -23.8f));
            if (hall != null)
            {
                PlaceRoomModel(b, "Prop_Pendopo_01", "Square hall model", hall, Vector3.zero);
                // Low steps, so the owner can walk in from every side.
                Solid(b, "Square hall step", hall, new Vector3(0f, 0.11f, 0f), new Vector3(7.4f, 0.22f, 6.2f));
                Solid(b, "Square hall floor", hall, new Vector3(0f, 0.21f, 0f), new Vector3(6.8f, 0.42f, 5.6f));
                for (int i = 0; i < 8; i++) Solid(b, "Square hall post " + (i + 1), hall, new Vector3(-3.1f + i % 4 / 3f * 6.2f, 1.5f, i < 4 ? -2.5f : 2.5f), new Vector3(0.3f, 2.2f, 0.3f));
                for (int i = 0; i < 4; i++) Solid(b, "Square hall pillar " + (i + 1), hall, new Vector3(i % 2 == 0 ? -1.3f : 1.3f, 1.5f, i < 2 ? -1f : 1f), new Vector3(0.24f, 2.2f, 0.24f));
                for (int i = 0; i < 2; i++) Solid(b, "Square hall bench " + (i + 1), hall, new Vector3(i == 0 ? -2f : 2f, 0.65f, 1.7f), new Vector3(1.5f, 0.45f, 0.45f));
                MarketRoof(b, hall, "Square hall", "Prop_Pendopo_01", new Vector3(0f, 3.6f, 0f), new Vector3(8.2f, 2.2f, 7f));
            }
            Transform tree = b.Group("Square tree", square, new Vector3(10.1f, MarketFloor, -23f));
            if (tree != null)
            {
                PlaceRoomModel(b, "Plant_Banyan_01", "Square tree model", tree, Vector3.zero);
                Solid(b, "Square tree ring", tree, new Vector3(0f, 0.25f, 0f), new Vector3(3.8f, 0.5f, 3.8f));
                Solid(b, "Square tree trunk", tree, new Vector3(0f, 1.4f, 0f), new Vector3(1.6f, 1.8f, 1.6f));
                MarketRoof(b, tree, "Square tree", "Plant_Banyan_01", new Vector3(0f, 4.3f, 0f), new Vector3(5.2f, 3.6f, 5.2f));
            }
            SquareThing(b, square, "Square flag", "Prop_Flagpole_01", new Vector3(2.6f, MarketFloor, -21.4f), 0f, new Vector3(0f, 0.2f, 0f), new Vector3(1.8f, 0.4f, 1.8f));
            SquareThing(b, square, "Square goal west", "Prop_Goal_01", new Vector3(-3.3f, MarketFloor, -27.4f), 270f, new Vector3(0f, 0.8f, 0.35f), new Vector3(2.8f, 1.6f, 0.8f));
            SquareThing(b, square, "Square goal east", "Prop_Goal_01", new Vector3(7.7f, MarketFloor, -27.4f), 90f, new Vector3(0f, 0.8f, 0.35f), new Vector3(2.8f, 1.6f, 0.8f));
            for (int i = 0; i < 2; i++)
            {
                SquareThing(b, square, "Square table " + (i + 1), "Prop_StallTable_01", new Vector3(11.3f, MarketFloor, -27.4f - 2.8f * i), 0f, new Vector3(0f, 0.5f, 0f), new Vector3(1.4f, 1f, 1.7f));
                SquareThing(b, square, "Square bench " + (i + 1), "Prop_Bench_01", new Vector3(-10.4f + 2.8f * i, MarketFloor, -32.4f), 180f, new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 0.5f));
            }

            // The sellers stand beside their carts, because an awning would cover their faces.
            string[] carts = { "bakso", "es", "sate" };
            float[] places = { 4.9f, -2.9f, 7.6f };
            int[] looks = { 1, 5, 2 };
            var sellers = new Object[carts.Length];
            for (int i = 0; i < carts.Length; i++)
            {
                string id = "Square cart " + carts[i];
                float side = carts[i] == "sate" ? -1.25f : 1.35f, z = carts[i] == "sate" ? -32f : -21.4f;
                SquareThing(b, square, id, $"Prop_FoodCart_0{i + 1}", new Vector3(places[i], MarketFloor, z), 0f, new Vector3(0f, 1f, 0f), new Vector3(1.9f, 2f, 1f));
                MarketSign(b, b.Find(id)?.transform, id + " sign", "sign." + carts[i], new Vector3(0f, 0.78f, -0.47f), new Vector2(1.3f, 0.34f), 0.22f);
                sellers[i] = MarketPerson(b, square, id + " seller", places[i] + side, z, 180f, looks[i]);
            }

            Transform children = b.Group("Square children", square);
            var life = SceneBuilder.Need<SquareLife>(ObjectOf(square));
            b.Connect(life, "director", director);
            b.Connect(life, "sellers", sellers);
            if (children == null) return;
            Object[] players = { Kid(b, children, 1, 0.2f, -26.4f, 90f), Kid(b, children, 2, 5.2f, -25.9f, 200f), Kid(b, children, 3, 3.6f, -29.2f, 0f) };
            Transform ball = b.Group("Square ball", children, new Vector3(0.6f, 0.22f, -26.4f));
            PlaceRoomModel(b, "Prop_Football_01", "Square ball model", ball, Vector3.zero);

            Transform ropes = b.Group("Square rope place", children, new Vector3(-7.4f, MarketFloor, -29.3f));
            Transform rope = b.Group("Square rope", ropes, new Vector3(0f, 0.62f, 0f));
            PlaceRoomModel(b, "Prop_SkippingRope_01", "Square rope model", rope, Vector3.zero);
            Solid(b, "Square rope box", ropes, new Vector3(0f, 0.6f, 0f), new Vector3(3f, 1.2f, 0.6f));
            Kid(b, children, 4, -8.75f, -29.3f, 90f);
            Kid(b, children, 5, -6.05f, -29.3f, 270f);
            Object jumper = Kid(b, children, 6, -7.4f, -29.3f, 180f);

            SquareKid last = Kid(b, children, 7, -2f, -31.6f, 20f);
            Transform flyer = last != null ? last.transform : null;
            if (ropes == null || flyer == null || ball == null || rope == null) return; // Somebody deleted them from the scene.
            Solid(b, "Square kite box", flyer, new Vector3(0f, 0.6f, 0f), new Vector3(0.5f, 1.2f, 0.5f));
            Transform hand = b.Group("Square kite hand", flyer, new Vector3(0.18f, 0.98f, 0.12f));
            Transform kite = b.Group("Square kite", children, new Vector3(-0.8f, 3.6f, -26.9f), 0f);
            Transform hangs = b.Group("Square kite tilt", kite);
            if (hangs != null) hangs.localRotation = Quaternion.Euler(-20f, 0f, 0f);
            PlaceRoomModel(b, "Prop_Kite_01", "Square kite model", hangs, Vector3.zero, false);
            Transform line = b.Group("Square kite line", children);
            b.Shape("Square kite line model", line, PrimitiveType.Cube, Vector3.zero, new Vector3(0.018f, 0.018f, 1f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);

            MarketPerson(b, children, "Square parent 1", -4.6f, -24.6f, 150f, 6);
            MarketPerson(b, children, "Square parent 2", -5.6f, -31.6f, 340f, 3);

            b.Connect(life, "children", ObjectOf(children));
            b.Connect(life, "players", players);
            b.Connect(life, "ball", ball);
            b.Connect(life, "rope", rope);
            b.Connect(life, "jumper", jumper);
            b.Connect(life, "kite", kite);
            b.Connect(life, "kiteLine", line);
            b.Connect(life, "kiteHand", hand);
        }

        /// <summary>A child of three models: the body, and the same leg twice. The models look south, and the child along its own Z.</summary>
        private static SquareKid Kid(SceneBuilder b, Transform children, int number, float x, float z, float turn)
        {
            string id = "Square kid " + number, file = "Character_Kid_0" + number;
            Transform kid = b.Group(id, children, new Vector3(x, MarketFloor, z), turn);
            if (kid == null) return null;
            Transform turned = b.Group(id + " turned", kid, Vector3.zero, 180f);
            Transform body = b.Group(id + " body", turned);
            PlaceRoomModel(b, file, id + " model", body, Vector3.zero);
            Transform left = b.Group(id + " left leg", body, new Vector3(-0.085f, KidHip, 0f));
            Transform right = b.Group(id + " right leg", body, new Vector3(0.085f, KidHip, 0f));
            PlaceRoomModel(b, file + "_Leg", id + " left leg model", left, Vector3.zero);
            PlaceRoomModel(b, file + "_Leg", id + " right leg model", right, Vector3.zero);
            var life = SceneBuilder.Need<SquareKid>(ObjectOf(kid));
            b.Connect(life, "body", body);
            b.Connect(life, "leftLeg", left);
            b.Connect(life, "rightLeg", right);
            return life;
        }

        private static void SquareThing(SceneBuilder b, Transform square, string id, string file, Vector3 place, float turn, Vector3 boxMiddle, Vector3 box)
        {
            Transform thing = b.Group(id, square, place, turn);
            if (thing == null) return;
            PlaceRoomModel(b, file, id + " model", thing, Vector3.zero);
            Solid(b, id + " box", thing, boxMiddle, box);
        }

        /// <summary>The mouth of the lane across from the hotel. The invisible wall is one of the edges of the street.</summary>
        private static void SquareGate(SceneBuilder b, HotelDirector director, Transform kampung)
        {
            Material[] colours = { HouseColours() };
            Transform gate = b.Group("Square gate", kampung, new Vector3(0f, 0f, -3.1f));
            Transform closed = b.Group("Square gate closed", gate);
            b.Model("Square gate posts", closed, Vector3.zero, SolidShape.Load("Path gate posts", KampungShapes.BarrierPosts), colours);
            b.Model("Square gate barrier", closed, Vector3.zero, SolidShape.Load("Path gate barrier", KampungShapes.Barrier), colours);
            Transform face = b.Group("Square gate face", closed, new Vector3(0f, 0.81f, -0.11f));
            ScreenGenerator.SignText(b, "Square gate text", face, new Vector2(1.9f, 0.66f), Words("sign.square_closed"), 0.2f, DarkInk);
            var spot = SceneBuilder.Need<AreaGate>(ObjectOf(gate));
            b.Connect(spot, "director", director);
            b.Connect(spot, "closed", ObjectOf(closed));
            b.Connect(spot, "wall", b.Find("Edge south lane"));
            b.SetNumber(spot, "area", (int)VillageArea.Square);
        }
    }
}
