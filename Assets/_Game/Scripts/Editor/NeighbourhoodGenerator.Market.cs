using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEditor;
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
            "Prop_Warung_02", "Prop_Warung_03", "Prop_StallTable_01", "Prop_Crates_01", "Prop_Becak_01",
            "Prop_MarketHall_01_Roof", "Prop_MarketStall_01_Roof", "Prop_MarketStall_02_Roof", "Prop_MarketStall_03_Roof", "Prop_FishStall_01_Roof",
            "Prop_MarketCover_01", "Prop_FishCover_01", "Prop_HallCover_01"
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

            // Nothing that sells ever disappears. Only a roof goes away, while it covers the owner.
            Transform hall = b.Group("Market hall", market, new Vector3(57f, 0f, 18f));
            RemoveHiding(hall);
            b.Retire("Market hall box"); // The hall was solid until 28 December. Now the owner can walk in at both ends.
            Transform hallRoof = null;
            if (hall != null)
            {
                PlaceRoomModel(b, "Prop_MarketHall_01", "Market hall model", hall, Vector3.zero);
                Solid(b, "Market hall floor", hall, new Vector3(0f, 0.105f, 0f), new Vector3(17f, 0.21f, 7f));
                Solid(b, "Market hall counters", hall, new Vector3(0f, 0.65f, -2.3f), new Vector3(15.9f, 1.3f, 1.8f));
                Solid(b, "Market hall wall", hall, new Vector3(0f, 1.3f, 3f), new Vector3(16f, 2.6f, 0.4f));
                hallRoof = MarketRoof(b, hall, "Market hall", "Prop_MarketHall_01", new Vector3(0f, 3.4f, 0f), new Vector3(17.6f, 1.3f, 8f));
            }
            var table = new Vector3(2.5f, 1.1f, 1.7f);
            MarketStall(b, market, "Market stall 1", "Prop_MarketStall_01", new Vector3(53f, MarketFloor, 11.6f), table);
            MarketStall(b, market, "Market stall 2", "Prop_MarketStall_02", new Vector3(57f, MarketFloor, 11.6f), table);
            MarketStall(b, market, "Market stall 3", "Prop_MarketStall_03", new Vector3(61f, MarketFloor, 11.6f), table);
            MarketStall(b, market, "Market stall 4", "Prop_MarketStall_02", new Vector3(52.4f, MarketFloor, 7.4f), table);
            MarketStall(b, market, "Market fish", "Prop_FishStall_01", new Vector3(57f, MarketFloor, 7.6f), new Vector3(4f, 1.2f, 1.9f));
            MarketStall(b, market, "Market stall 5", "Prop_MarketStall_01", new Vector3(61.6f, MarketFloor, 7.4f), table);
            // A warung is a small house, so it goes away as a whole for somebody behind it, like the other houses.
            Transform food = MarketHouse(b, market, "Market warung food", "Prop_Warung_02", new Vector3(47.2f, MarketFloor, 8.4f));
            Transform coffee = MarketHouse(b, market, "Market warung coffee", "Prop_Warung_03", new Vector3(66.8f, MarketFloor, 8.4f));

            MarketSign(b, hallRoof, "Market hall sign", "sign.market", new Vector3(0f, 2.8f, -4.25f), new Vector2(3.4f, 0.75f), 0.55f);
            MarketSign(b, food, "Market food sign", "sign.market_food", new Vector3(0f, 2.86f, -2.06f), new Vector2(3.2f, 0.5f), 0.32f);
            MarketSign(b, coffee, "Market coffee sign", "sign.market_coffee", new Vector3(0f, 2.86f, -2.06f), new Vector2(3.2f, 0.5f), 0.32f);

            // Blue cloth over the goods, from when the sellers go home until they come back.
            Transform covers = b.Group("Market covers", market);
            string[] stalls = { "1", "2", "3", "4", "5" };
            Vector3[] places = { new Vector3(53f, MarketFloor, 11.6f), new Vector3(57f, MarketFloor, 11.6f), new Vector3(61f, MarketFloor, 11.6f), new Vector3(52.4f, MarketFloor, 7.4f), new Vector3(61.6f, MarketFloor, 7.4f) };
            if (covers != null)
            {
                for (int i = 0; i < stalls.Length; i++) PlaceRoomModel(b, "Prop_MarketCover_01", "Market cover " + stalls[i], covers, places[i]);
                PlaceRoomModel(b, "Prop_FishCover_01", "Market cover fish", covers, new Vector3(57f, MarketFloor, 7.6f));
                PlaceRoomModel(b, "Prop_HallCover_01", "Market cover hall", covers, new Vector3(57f, 0f, 18f));
            }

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
                MarketSign(b, entrance, "Market entrance sign", "sign.market_hours", new Vector3(0f, 1.05f, 0f), new Vector2(2.3f, 0.86f), 0.26f);
            }

            // The last number is the look, from 0: first the four of men and then the four of women. Neighbours never have the same one.
            // Sellers look south, to whoever stands before them, and buyers north.
            Object[] sellers =
            {
                MarketPerson(b, market, "Market seller 1", 53f, 12.5f, 180f, 4), MarketPerson(b, market, "Market seller 2", 57f, 8.6f, 180f, 1),
                MarketPerson(b, market, "Market seller 3", 61.6f, 8.3f, 180f, 6), MarketPerson(b, market, "Market seller 4", 53.9f, 17.3f, 180f, 7, 0.21f),
                MarketPerson(b, market, "Market seller 5", 60.1f, 17.3f, 180f, 0, 0.21f), MarketPerson(b, market, "Market seller 6", 52.4f, 8.3f, 180f, 3),
                MarketPerson(b, market, "Market seller 7", 57f, 12.5f, 180f, 2), MarketPerson(b, market, "Market seller 8", 61f, 12.5f, 180f, 5),
                MarketPerson(b, market, "Market seller 9", 57f, 17.3f, 180f, 4, 0.21f)
            };
            Object[] cooks = { MarketPerson(b, market, "Market cook 1", 47.4f, 6.67f, 180f, 5, 0.19f), MarketPerson(b, market, "Market cook 2", 67f, 6.67f, 180f, 2, 0.19f) };
            // Only half of them stay after 09.00, the first ones, and one in the afternoon.
            Object[] buyers =
            {
                MarketPerson(b, market, "Market buyer 1", 57.6f, 5.9f, -8f, 4), MarketPerson(b, market, "Market buyer 2", 53.6f, 14.2f, 6f, 3),
                MarketPerson(b, market, "Market buyer 3", 61.7f, 5.8f, -15f, 3), MarketPerson(b, market, "Market buyer 4", 52.4f, 9.9f, 12f, 0),
                MarketPerson(b, market, "Market buyer 5", 59.6f, 14.2f, 0f, 5), MarketPerson(b, market, "Market buyer 6", 48.6f, 4.9f, 10f, 1)
            };
            b.Connect(life, "sellers", sellers);
            b.Connect(life, "cooks", cooks);
            b.Connect(life, "buyers", buyers);
            b.Connect(life, "covers", ObjectOf(covers));
        }

        /// <summary>A table with goods, which always stays, and a cloth above it. The owner can stand right beside it.</summary>
        private static void MarketStall(SceneBuilder b, Transform market, string id, string file, Vector3 place, Vector3 table)
        {
            Transform stall = b.Group(id, market, place);
            if (stall == null) return; // Somebody deleted it from the scene.
            RemoveHiding(stall);
            PlaceRoomModel(b, file, id + " model", stall, Vector3.zero);
            Solid(b, id + " box", stall, new Vector3(0f, table.y * 0.5f, 0f), table);
            MarketRoof(b, stall, id, file, new Vector3(0f, 2.36f, 1.1f), new Vector3(2.9f, 0.3f, 1.4f));
        }

        /// <summary>The roof of something on the market. The box is above everybody and only tells the camera where the roof is.</summary>
        private static Transform MarketRoof(SceneBuilder b, Transform under, string id, string file, Vector3 middle, Vector3 size)
        {
            Transform roof = b.Group(id + " roof", under);
            if (roof == null) return null;
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(roof));
            PlaceRoomModel(b, file + "_Roof", id + " roof model", roof, Vector3.zero);
            Solid(b, id + " roof box", roof, middle, size);
            return roof;
        }

        private static Transform MarketHouse(SceneBuilder b, Transform market, string id, string file, Vector3 place)
        {
            Transform house = b.Group(id, market, place);
            if (house == null) return null;
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(house));
            PlaceRoomModel(b, file, id + " model", house, Vector3.zero);
            Solid(b, id + " box", house, new Vector3(0f, 1.7f, -0.4f), new Vector3(4.6f, 3.4f, 4.5f));
            return house;
        }

        /// <summary>In the first version a stall disappeared as a whole.</summary>
        private static void RemoveHiding(Transform thing)
        {
            if (thing != null && thing.TryGetComponent(out HideWhenBlocking hides)) Undo.DestroyObjectImmediate(hides);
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
