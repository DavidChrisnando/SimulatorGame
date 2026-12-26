using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // The places of the neighbours' stories, and what stays at the hotel afterwards. Nothing here is solid.
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildQuests(SceneBuilder b, HotelDirector director)
        {
            Transform stories = b.Group("Stories");

            Transform notebook = b.Group("Story notebook spot", stories, new Vector3(-14.6f, 0f, 3.4f));
            Transform lost = b.Group("Story notebook", notebook);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            b.Box("Story notebook crate", lost, Vector3.zero, new Vector3(0.5f, 0.3f, 0.36f), wood, false);
            Shape(b, "Story notebook pages", lost, new Vector3(0f, 0.33f, 0f), new Vector3(0.29f, 0.05f, 0.21f), Colour("Sheet", 0.93f, 0.92f, 0.88f), 15f);
            Shape(b, "Story notebook cover", lost, new Vector3(0f, 0.365f, 0f), new Vector3(0.32f, 0.02f, 0.24f), Colour("Flower red", 0.85f, 0.2f, 0.22f), 15f);
            QuestSpot search = Story(b, director, notebook, QuestPlace.Notebook, lost);
            // All of them on the north side of the street, on Bu Sri's way from the west gateway to the house of Pak RT.
            b.Connect(search, "hidingPlaces", b.Group("Story hiding place 1", stories, new Vector3(-14.6f, 0f, 3.4f)),
                b.Group("Story hiding place 2", stories, new Vector3(-8.6f, 0f, 3.4f)), b.Group("Story hiding place 3", stories, new Vector3(9.4f, 0f, 3.5f)));

            Transform flowers = MarkedPlace(b, director, stories, "Story flowers", new Vector3(-4.5f, 0f, 2.9f), QuestPlace.Flowers);
            Transform radioPlace = MarkedPlace(b, director, stories, "Story radio", new Vector3(2.8f, 0f, 4.95f), QuestPlace.Radio);
            Transform hotelPhoto = MarkedPlace(b, director, stories, "Story hotel photo", new Vector3(1.2f, 0f, -1.8f), QuestPlace.HotelPhoto);
            Transform gatewayPhoto = MarkedPlace(b, director, stories, "Story gateway photo", new Vector3(-15f, 0f, 1.6f), QuestPlace.GatewayPhoto);

            var arrow = SceneBuilder.Need<GoalArrow>(b.Find("Goal arrow"));
            b.Connect(arrow, "warung", TransformOf("Warung spot"));
            b.Connect(arrow, "questPlaces", null, flowers, radioPlace, hotelPhoto, gatewayPhoto);

            var kept = SceneBuilder.Need<QuestKeepsakes>(ObjectOf(stories));
            b.Connect(kept, "director", director);
            b.Connect(kept, "recipe", ObjectOf(Frame(b, stories, "Story recipe", new Vector3(4.42f, 0.9f, 6.7f), false)));
            b.Connect(kept, "photo", ObjectOf(Frame(b, stories, "Story photo", new Vector3(4.72f, 0.9f, 6.7f), true)));
            b.Connect(kept, "radio", ObjectOf(Radio(b, stories, new Vector3(2.8f, 0f, 4.42f))));
            // In the gap of the jasmine in front of the west fence.
            Transform bed = b.Group("Story bougainvillea", stories, new Vector3(-4.5f, 0f, 3.6f));
            b.Connect(kept, "flowers", Enumerable.Range(1, 4).Select(stage => (Object)ObjectOf(Bougainvillea(b, bed, stage))).ToArray());
        }

        private static QuestSpot Story(SceneBuilder b, HotelDirector director, Transform place, QuestPlace number, Transform look)
        {
            var spot = SceneBuilder.Need<QuestSpot>(ObjectOf(place));
            if (spot != null) spot.Use(number);
            b.Connect(spot, "director", director);
            b.Connect(spot, "look", ObjectOf(look));
            return spot;
        }

        /// <summary>A yellow circle on the ground, only while the owner has something to do there.</summary>
        private static Transform MarkedPlace(SceneBuilder b, HotelDirector director, Transform stories, string id, Vector3 position, QuestPlace number)
        {
            Transform place = b.Group(id + " spot", stories, position);
            Transform mark = b.Group(id + " mark", place);
            b.Shape(id + " circle", mark, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(0.7f, 0.01f, 0.7f), Colour("Goal arrow", 1f, 0.8f, 0.15f, "Unlit"), false);
            Story(b, director, place, number, mark);
            return place;
        }

        /// <summary>A small frame at the back of the reception table, with a foot that is higher than the third star's table top.</summary>
        private static Transform Frame(SceneBuilder b, Transform parent, string id, Vector3 position, bool isPhoto)
        {
            Transform frame = b.Group(id, parent, position);
            b.Box(id + " foot", frame, Vector3.zero, new Vector3(0.14f, 0.08f, 0.08f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
            b.Box(id + " wood", frame, new Vector3(0f, 0.08f, 0f), new Vector3(0.26f, isPhoto ? 0.2f : 0.26f, 0.03f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
            b.Box(id + " paper", frame, new Vector3(0f, 0.1f, -0.014f), new Vector3(0.22f, isPhoto ? 0.16f : 0.22f, 0.012f), isPhoto ? Colour("Tiles", 0.55f, 0.78f, 0.85f) : Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            if (isPhoto)
            {
                b.Box(id + " street", frame, new Vector3(0f, 0.1f, -0.022f), new Vector3(0.22f, 0.05f, 0.01f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
                b.Box(id + " hotel", frame, new Vector3(0.02f, 0.14f, -0.024f), new Vector3(0.1f, 0.06f, 0.01f), Colour("Wall", 0.92f, 0.86f, 0.71f), false);
                b.Box(id + " roof", frame, new Vector3(0.02f, 0.2f, -0.024f), new Vector3(0.12f, 0.02f, 0.01f), Colour("Roof", 0.71f, 0.34f, 0.23f), false);
            }
            else
            {
                for (int line = 0; line < 4; line++)
                {
                    b.Box($"{id} line {line + 1}", frame, new Vector3(line == 3 ? -0.03f : 0f, 0.27f - 0.045f * line, -0.022f), new Vector3(line == 3 ? 0.1f : 0.16f, 0.012f, 0.01f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
                }
            }
            return frame;
        }

        private static Transform Radio(SceneBuilder b, Transform parent, Vector3 position)
        {
            Transform radio = b.Group("Story old radio", parent, position, 180f);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            b.Box("Story radio stool", radio, new Vector3(0f, 0.4f, 0f), new Vector3(0.44f, 0.05f, 0.3f), wood, false);
            b.Box("Story radio leg west", radio, new Vector3(-0.17f, 0f, 0f), new Vector3(0.05f, 0.4f, 0.24f), wood, false);
            b.Box("Story radio leg east", radio, new Vector3(0.17f, 0f, 0f), new Vector3(0.05f, 0.4f, 0.24f), wood, false);
            b.Box("Story radio body", radio, new Vector3(0f, 0.45f, 0f), new Vector3(0.38f, 0.24f, 0.16f), Colour("Sign wood", 0.36f, 0.22f, 0.12f), false);
            // Turned around, so its front looks to the street like everything else.
            b.Box("Story radio cloth", radio, new Vector3(0.07f, 0.48f, 0.08f), new Vector3(0.2f, 0.18f, 0.02f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            b.Box("Story radio scale", radio, new Vector3(-0.1f, 0.59f, 0.08f), new Vector3(0.12f, 0.06f, 0.02f), Colour("Window lit", 0.76f, 0.54f, 0.26f, "Unlit"), false);
            b.Shape("Story radio knob", radio, PrimitiveType.Sphere, new Vector3(-0.1f, 0.52f, 0.09f), new Vector3(0.05f, 0.05f, 0.04f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            Shape(b, "Story radio aerial", radio, new Vector3(-0.15f, 0.83f, 0f), new Vector3(0.012f, 0.3f, 0.012f), Colour("Metal", 0.55f, 0.57f, 0.6f), 0f, 12f);
            return radio;
        }

        /// <summary>From a seedling to a bush full of flowers. It stays lower than the fence, so it hides nothing.</summary>
        private static Transform Bougainvillea(SceneBuilder b, Transform bed, int stage)
        {
            string id = "Story bougainvillea " + stage;
            Transform plant = b.Group(id, bed);
            Material green = Colour("Leaves", 0.25f, 0.45f, 0.22f);
            Material pink = Colour("Bougainvillea", 0.86f, 0.24f, 0.52f);
            b.Shape(id + " pot", plant, PrimitiveType.Cylinder, new Vector3(0f, 0.13f, 0f), new Vector3(0.42f, 0.11f, 0.42f), Colour("Pot", 0.75f, 0.4f, 0.25f), false);
            float height = 0.14f + 0.15f * stage;
            Shape(b, id + " stem", plant, new Vector3(0f, 0.24f + 0.5f * height, 0f), new Vector3(0.035f, height, 0.035f), Colour("Wood", 0.5f, 0.33f, 0.2f));
            float top = 0.24f + height;
            float wide = 0.12f + 0.12f * stage;
            for (int i = 0; i < stage; i++)
            {
                float side = i == 0 ? 0f : i % 2 == 0 ? -1f : 1f;
                b.Shape($"{id} leaves {i + 1}", plant, PrimitiveType.Sphere, new Vector3(side * 0.45f * wide, top - 0.06f * i, 0.03f * side), new Vector3(wide, 0.75f * wide, 0.8f * wide), green, false);
            }
            int flowers = stage == 3 ? 3 : stage == 4 ? 9 : 0;
            for (int i = 0; i < flowers; i++)
            {
                // Spread over the front of the leaves.
                float turn = (i * 137.5f) * Mathf.Deg2Rad;
                float away = (0.35f + 0.6f * i / flowers) * wide * 0.75f;
                var place = new Vector3(Mathf.Cos(turn) * away * 1.2f, top + Mathf.Sin(turn) * away * 0.45f, -0.33f * wide);
                float size = stage == 3 ? 0.07f : 0.14f;
                b.Shape($"{id} flower {i + 1}", plant, PrimitiveType.Sphere, place, new Vector3(size, size, 0.7f * size), pink, false);
            }
            return plant;
        }

        private static void Shape(SceneBuilder b, string id, Transform parent, Vector3 centre, Vector3 size, Material material, float turn = 0f, float tilt = 0f) =>
            b.Shape(id, parent, PrimitiveType.Cube, centre, size, material, false, new Vector3(0f, turn, tilt));
    }
}
