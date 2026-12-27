using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // The market at the east end of the street, with Jiliani's models. It isn't joined with anything, so what is out of the picture isn't
    // drawn.
    public static partial class NeighbourhoodGenerator
    {
        private const float MarketFloor = 0.05f;

        private static readonly string[] MarketFiles =
        {
            "Ground_MarketPaving_01", "Prop_MarketHall_01", "Prop_MarketStall_01", "Prop_MarketStall_02", "Prop_MarketStall_03", "Prop_FishStall_01",
            "Prop_Warung_02", "Prop_Warung_03", "Prop_StallTable_01", "Prop_Crates_01", "Prop_Becak_01"
        };

        private static void BuildMarket(SceneBuilder b, HotelDirector director, Transform kampung)
        {
            if (kampung == null) return;
            MarketGate(b, director, kampung);
            Transform market = b.Group("Market");
            if (market == null) return;
            var life = SceneBuilder.Need<MarketLife>(ObjectOf(market));
            b.Connect(life, "director", director);
            Material[] colours = { HouseColours() };
            Standing(b, "Market plants model", market, SolidShape.Load("Market plants", KampungShapes.MarketNear), colours, FarShadow);
            b.Model("Market far model", market, Vector3.zero, SolidShape.Load("Market far", KampungShapes.MarketFar), colours, false);
            string missing = string.Join(", ", MarketFiles.Where(file => RoomModel(file) == null));
            if (missing != "")
            {
                Debug.LogWarning("The stalls of the market aren't built, because these models are missing: " + missing);
                return;
            }

            PlaceRoomModel(b, "Ground_MarketPaving_01", "Market paving", market, new Vector3(57f, 0f, 13.2f), false);

            // High things hide while they cover the owner. Their box stops people and tells the camera where they are.
            Transform hall = MarketThing(b, market, "Market hall", "Prop_MarketHall_01", new Vector3(57f, 0f, 18f), new Vector3(0f, 2.2f, 0.1f), new Vector3(17f, 4.4f, 6.9f));
            var stall = new Vector3(2.8f, 2.4f, 1.8f);
            var stallMiddle = new Vector3(0f, 1.2f, 0f);
            MarketThing(b, market, "Market stall 1", "Prop_MarketStall_01", new Vector3(53f, MarketFloor, 11.6f), stallMiddle, stall);
            MarketThing(b, market, "Market stall 2", "Prop_MarketStall_02", new Vector3(57f, MarketFloor, 11.6f), stallMiddle, stall);
            MarketThing(b, market, "Market stall 3", "Prop_MarketStall_03", new Vector3(61f, MarketFloor, 11.6f), stallMiddle, stall);
            MarketThing(b, market, "Market stall 4", "Prop_MarketStall_02", new Vector3(52.4f, MarketFloor, 7.4f), stallMiddle, stall);
            MarketThing(b, market, "Market fish", "Prop_FishStall_01", new Vector3(57f, MarketFloor, 7.6f), stallMiddle, new Vector3(4f, 2.4f, 2f));
            MarketThing(b, market, "Market stall 5", "Prop_MarketStall_01", new Vector3(61.6f, MarketFloor, 7.4f), stallMiddle, stall);
            var warungMiddle = new Vector3(0f, 1.7f, -0.4f);
            var warung = new Vector3(4.6f, 3.4f, 4.5f);
            Transform food = MarketThing(b, market, "Market warung food", "Prop_Warung_02", new Vector3(47.2f, MarketFloor, 8.4f), warungMiddle, warung);
            Transform coffee = MarketThing(b, market, "Market warung coffee", "Prop_Warung_03", new Vector3(66.8f, MarketFloor, 8.4f), warungMiddle, warung);

            MarketSign(b, hall, "Market hall sign", "sign.market", new Vector3(0f, 2.8f, -4.25f), new Vector2(3.4f, 0.75f), 0.55f);
            MarketSign(b, food, "Market food sign", "sign.market_food", new Vector3(0f, 2.62f, -2.4f), new Vector2(3.2f, 0.5f), 0.32f);
            MarketSign(b, coffee, "Market coffee sign", "sign.market_coffee", new Vector3(0f, 2.62f, -2.4f), new Vector2(3.2f, 0.5f), 0.32f);

            // Low things never cover anybody.
            var crates = new Vector2[] { new Vector2(49.4f, 11.6f), new Vector2(64.9f, 11.8f), new Vector2(47f, 13.6f), new Vector2(66.4f, 13.4f) };
            for (int i = 0; i < crates.Length; i++) LowThing(b, market, "Market crates " + (i + 1), "Prop_Crates_01", crates[i], new Vector3(-0.36f, 0.5f, 0f), new Vector3(1.35f, 1f, 0.5f));
            LowThing(b, market, "Market table 1", "Prop_StallTable_01", new Vector2(46.3f, 5.1f), new Vector3(0f, 0.5f, 0f), new Vector3(1.4f, 1f, 1.7f));
            LowThing(b, market, "Market table 2", "Prop_StallTable_01", new Vector2(67.7f, 5.1f), new Vector3(0f, 0.5f, 0f), new Vector3(1.4f, 1f, 1.7f));
            LowThing(b, market, "Market becak 1", "Prop_Becak_01", new Vector2(49.6f, 3.4f), new Vector3(-0.3f, 0.8f, 0f), new Vector3(2.3f, 1.6f, 1f));
            LowThing(b, market, "Market becak 2", "Prop_Becak_01", new Vector2(64.4f, 3.4f), new Vector3(-0.3f, 0.8f, 0f), new Vector3(2.3f, 1.6f, 1f));

            // The sign on the hall is out of the picture for somebody on the road, so there is a low one at the entrance too.
            Transform entrance = b.Group("Market entrance", market, new Vector3(54.3f, MarketFloor, 4.5f));
            if (entrance != null)
            {
                foreach (int side in new[] { -1, 1 }) b.Box("Market entrance post " + (side < 0 ? "west" : "east"), entrance, new Vector3(side * 1.05f, 0f, 0.09f), new Vector3(0.09f, 1.5f, 0.09f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
                Solid(b, "Market entrance box", entrance, new Vector3(0f, 0.75f, 0.09f), new Vector3(2.3f, 1.5f, 0.2f));
                MarketSign(b, entrance, "Market entrance sign", "sign.market", new Vector3(0f, 1.1f, 0f), new Vector2(2.3f, 0.62f), 0.5f);
            }

            // The last number is the look, from 0: first the four of men and then the four of women. Neighbours never have the same one.
            // Sellers look south, to whoever stands before them, and buyers north.
            Object[] sellers =
            {
                MarketPerson(b, market, "Market seller 1", 53f, 12.5f, 180f, 4), MarketPerson(b, market, "Market seller 2", 57f, 8.6f, 180f, 1),
                MarketPerson(b, market, "Market seller 3", 61.6f, 8.3f, 180f, 6), MarketPerson(b, market, "Market seller 4", 53.9f, 17.3f, 180f, 7, 0.21f),
                MarketPerson(b, market, "Market seller 5", 60.1f, 17.3f, 180f, 0, 0.21f), MarketPerson(b, market, "Market seller 6", 47.4f, 6.67f, 180f, 5, 0.19f),
                MarketPerson(b, market, "Market seller 7", 67f, 6.67f, 180f, 2, 0.19f)
            };
            // Only half of them stay after 09.00: the first ones.
            Object[] buyers =
            {
                MarketPerson(b, market, "Market buyer 1", 57.6f, 5.9f, -8f, 4), MarketPerson(b, market, "Market buyer 2", 53.6f, 14.2f, 6f, 3),
                MarketPerson(b, market, "Market buyer 3", 61.7f, 5.8f, -15f, 3), MarketPerson(b, market, "Market buyer 4", 52.4f, 9.9f, 12f, 0),
                MarketPerson(b, market, "Market buyer 5", 59.6f, 14.2f, 0f, 5), MarketPerson(b, market, "Market buyer 6", 48.6f, 4.9f, 10f, 1)
            };
            b.Connect(life, "sellers", sellers);
            b.Connect(life, "buyers", buyers);
        }

        private static Transform MarketThing(SceneBuilder b, Transform market, string id, string file, Vector3 place, Vector3 boxMiddle, Vector3 box)
        {
            Transform thing = b.Group(id, market, place);
            if (thing == null) return null; // Somebody deleted it from the scene.
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(thing));
            PlaceRoomModel(b, file, id + " model", thing, Vector3.zero);
            Solid(b, id + " box", thing, boxMiddle, box);
            return thing;
        }

        private static void LowThing(SceneBuilder b, Transform market, string id, string file, Vector2 place, Vector3 boxMiddle, Vector3 box)
        {
            Transform thing = b.Group(id, market, new Vector3(place.x, place.y > 4f ? MarketFloor : 0f, place.y));
            if (thing == null) return;
            PlaceRoomModel(b, file, id + " model", thing, Vector3.zero);
            Solid(b, id + " box", thing, boxMiddle, box);
        }

        private static Transform MarketPerson(SceneBuilder b, Transform market, string id, float x, float z, float turn, int look, float height = MarketFloor)
        {
            Transform person = b.Group(id, market, new Vector3(x, height, z), turn);
            if (person != null) Person(b, person, id, GuestShirts[look], null, RoomFile); // People from here carry no backpack.
            return person;
        }

        private static void MarketSign(SceneBuilder b, Transform on, string id, string words, Vector3 place, Vector2 size, float letters)
        {
            if (on == null) return;
            Transform sign = b.Group(id, on, place);
            b.Box(id + " board", sign, new Vector3(0f, -size.y * 0.5f, 0.03f), new Vector3(size.x, size.y, 0.05f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            ScreenGenerator.SignText(b, id + " text", sign, size, Words(words), letters, DarkInk);
        }

        /// <summary>
        /// The end of the street until the market opens: a barrier beside the road tells what opens it, and the invisible wall behind it
        /// stops only the owner. Guests and vehicles still come and go there.
        /// </summary>
        private static void MarketGate(SceneBuilder b, HotelDirector director, Transform kampung)
        {
            Material[] colours = { HouseColours() };
            Transform gate = b.Group("Market gate", kampung, new Vector3(30f, 0f, 3.2f));
            Transform board = b.Group("Market gate board", gate, new Vector3(2.1f, 0f, 1.7f)); // Between the pole at the end of the street and the grass.
            b.Model("Market gate posts", board, Vector3.zero, SolidShape.Load("Path gate posts", KampungShapes.BarrierPosts), colours);
            Transform closed = b.Group("Market gate closed", board);
            b.Model("Market gate barrier", closed, Vector3.zero, SolidShape.Load("Path gate barrier", KampungShapes.Barrier), colours);
            Transform face = b.Group("Market gate face", closed, new Vector3(0f, 0.81f, -0.11f));
            ScreenGenerator.SignText(b, "Market gate text", face, new Vector2(1.9f, 0.66f), Words("sign.market_closed"), 0.2f, DarkInk);
            var spot = SceneBuilder.Need<AreaGate>(ObjectOf(gate));
            b.Connect(spot, "director", director);
            b.Connect(spot, "closed", ObjectOf(closed));
            b.Connect(spot, "wall", b.Find("Edge east"));
            b.SetNumber(spot, "area", (int)VillageArea.Market);
        }
    }
}
