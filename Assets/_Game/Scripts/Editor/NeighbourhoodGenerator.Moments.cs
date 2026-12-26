using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Where the owner has a moment for themselves: a bamboo daybed and a water tap.
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildMoments(SceneBuilder b, HotelDirector director)
        {
            BuildDaybed(b, director);
            BuildTap(b, director);
        }

        /// <summary>
        /// Along the west fence, behind the bathroom and before Kamar 3. The ways to the bathroom, to the rooms in the west and of the cat
        /// all stay free. The bed is 45 cm high, because that is how high people sit.
        /// </summary>
        private static void BuildDaybed(SceneBuilder b, HotelDirector director)
        {
            const float width = 0.88f, length = 1.6f, height = 0.45f;
            Material bamboo = Colour("Bamboo", 0.85f, 0.72f, 0.4f);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Transform place = b.Group("Daybed place", null, new Vector3(-6.42f, 0f, 8.05f));

            Transform bed = b.Group("Daybed", place);
            Solid(b, "Daybed body", bed, new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, length));
            for (int i = 0; i < 4; i++)
            {
                var leg = new Vector3((i % 2 == 0 ? -0.5f : 0.5f) * (width - 0.1f), 0f, (i < 2 ? -0.5f : 0.5f) * (length - 0.1f));
                b.Box("Daybed leg " + (i + 1), bed, leg, new Vector3(0.09f, height - 0.05f, 0.09f), wood, false);
            }
            b.Box("Daybed rail west", bed, new Vector3(-0.41f, 0.3f, 0f), new Vector3(0.06f, 0.1f, length), wood, false);
            b.Box("Daybed rail east", bed, new Vector3(0.41f, 0.3f, 0f), new Vector3(0.06f, 0.1f, length), wood, false);
            for (int i = 0; i < 8; i++)
            {
                b.Box("Daybed slat " + (i + 1), bed, new Vector3(0f, height - 0.05f, -0.7f + i * 0.2f), new Vector3(width, 0.05f, 0.18f), bamboo, false);
            }
            // A low back along the fence, and a cushion at the end that is further from the street.
            b.Box("Daybed back", bed, new Vector3(-0.41f, 0.72f, 0f), new Vector3(0.05f, 0.06f, length), bamboo, false);
            for (int i = 0; i < 5; i++)
            {
                b.Box("Daybed back post " + (i + 1), bed, new Vector3(-0.41f, height, -0.76f + i * 0.38f), new Vector3(0.04f, 0.27f, 0.04f), bamboo, false);
            }
            b.Box("Daybed cushion", bed, new Vector3(0.03f, height, 0.67f), new Vector3(0.52f, 0.08f, 0.22f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);

            var rest = SceneBuilder.Need<RestSpot>(ObjectOf(b.Group("Daybed spot", place, new Vector3(0.87f, 0f, 0f))));
            b.Connect(rest, "director", director);
            b.Connect(rest, "bed", ObjectOf(bed));
            b.Connect(rest, "seat", b.Group("Daybed seat", place, new Vector3(0.3f, 0f, 0f), 90f));
            b.Connect(rest, "pillow", b.Group("Daybed pillow", place, new Vector3(0.03f, height, 0.6f)));
            b.Connect(rest, "beside", b.Group("Daybed beside", place, new Vector3(0.95f, 0.05f, 0f), 180f));
        }

        /// <summary>
        /// At the outside of the bathroom, on the last bit of the wall that its open door leaves free. The cat passes behind it. It
        /// moves together with the bathroom.
        /// </summary>
        private static void BuildTap(SceneBuilder b, HotelDirector director)
        {
            Material stone = Colour("Path", 0.6f, 0.58f, 0.55f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Transform place = b.Group("Yard tap place", null, ToiletPlace + new Vector3(1.34f, 0f, 1.29f));

            Transform tap = b.Group("Yard tap", place);
            Solid(b, "Yard tap body", tap, new Vector3(0.05f, 0.45f, 0f), new Vector3(0.3f, 0.9f, 0.4f));
            b.Box("Yard tap post", tap, new Vector3(-0.07f, 0f, 0f), new Vector3(0.12f, 0.95f, 0.16f), stone, false);
            b.Box("Yard tap basin", tap, new Vector3(0.13f, 0f, 0f), new Vector3(0.36f, 0.12f, 0.42f), stone, false);
            b.Box("Yard tap spout", tap, new Vector3(0.07f, 0.82f, 0f), new Vector3(0.18f, 0.04f, 0.04f), metal, false);
            b.Box("Yard tap nose", tap, new Vector3(0.15f, 0.76f, 0f), new Vector3(0.04f, 0.08f, 0.04f), metal, false);
            b.Box("Yard tap handle", tap, new Vector3(0.05f, 0.86f, 0f), new Vector3(0.03f, 0.06f, 0.1f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);
            Transform water = b.Group("Yard tap water", tap);
            b.Box("Yard tap stream", water, new Vector3(0.15f, 0.1f, 0f), new Vector3(0.025f, 0.67f, 0.025f), Colour("Langit", 0.66f, 0.84f, 0.92f), false);

            var wash = SceneBuilder.Need<WashSpot>(ObjectOf(b.Group("Yard tap spot", place, new Vector3(0.65f, 0f, 0f))));
            b.Connect(wash, "director", director);
            b.Connect(wash, "tap", ObjectOf(tap));
            b.Connect(wash, "water", ObjectOf(water));
        }

        /// <summary>The panel is made with the rest of the screen.</summary>
        internal static void ConnectMoments(SceneBuilder b, GameObject canvas, HotelDirector director, ChoicePanel panel)
        {
            var moments = SceneBuilder.Need<MomentConversation>(canvas);
            b.Connect(moments, "director", director);
            b.Connect(moments, "panel", panel);
        }
    }
}
