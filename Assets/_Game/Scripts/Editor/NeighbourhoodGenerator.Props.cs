using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // What people hold for a moment: a broom to sweep and a glass of tea.
    public static partial class NeighbourhoodGenerator
    {
        /// <summary>Both are hidden until HandThings puts a copy of them into a hand.</summary>
        private static void BuildHandThings(SceneBuilder b)
        {
            Transform all = b.Group("Hand things");
            Material wood = Colour("Sign wood", 0.36f, 0.22f, 0.12f);
            Material twigs = Colour("Dry leaves", 0.72f, 0.45f, 0.16f);

            Transform broom = b.Group("Hand broom", all);
            b.Shape("Hand broom stick", broom, PrimitiveType.Cylinder, new Vector3(0f, -0.26f, 0f), new Vector3(0.035f, 0.34f, 0.035f), Colour("Bamboo", 0.85f, 0.72f, 0.4f), false);
            b.Shape("Hand broom band", broom, PrimitiveType.Cylinder, new Vector3(0f, -0.61f, 0f), new Vector3(0.075f, 0.03f, 0.075f), wood, false);
            b.Shape("Hand broom twigs", broom, PrimitiveType.Cube, new Vector3(0f, -0.71f, 0f), new Vector3(0.17f, 0.18f, 0.07f), twigs, false);
            b.Shape("Hand broom ends", broom, PrimitiveType.Cube, new Vector3(0f, -0.79f, 0f), new Vector3(0.23f, 0.09f, 0.08f), twigs, false);

            Transform glass = b.Group("Hand glass", all);
            b.Shape("Hand glass tea", glass, PrimitiveType.Cylinder, new Vector3(-0.005f, 0.015f, 0.04f), new Vector3(0.075f, 0.042f, 0.075f), Colour("Sweet tea", 0.6f, 0.27f, 0.1f), false);
            b.Shape("Hand glass rim", glass, PrimitiveType.Cylinder, new Vector3(-0.005f, 0.069f, 0.04f), new Vector3(0.079f, 0.013f, 0.079f), Colour("Langit", 0.66f, 0.84f, 0.92f), false);
            b.Shape("Hand glass straw", glass, PrimitiveType.Cylinder, new Vector3(-0.02f, 0.1f, 0.05f), new Vector3(0.012f, 0.05f, 0.012f), Colour("Accent", 0.15f, 0.55f, 0.65f), false, new Vector3(0f, 0f, 12f));

            var things = SceneBuilder.Need<HandThings>(ObjectOf(all));
            b.Connect(things, "broom", ObjectOf(broom));
            b.Connect(things, "glass", ObjectOf(glass));
        }
    }
}
