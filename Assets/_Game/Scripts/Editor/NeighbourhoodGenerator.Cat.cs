using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // The cat that visits the yard, from simple shapes, once standing and once sitting. The game shows one of the two.
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildCat(SceneBuilder b, HotelDirector director)
        {
            Material orange = Colour("Cat orange", 0.93f, 0.56f, 0.2f);
            Material stripe = Colour("Cat stripe", 0.74f, 0.36f, 0.1f);
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);

            // Without colliders, so nobody bumps into it. It is 45 cm long, looks along Z, and stands just above the paving.
            Transform cat = b.Group("Cat", null, new Vector3(9.6f, 0f, 2.55f));
            var feet = new Vector3(0f, 0.03f, 0f);

            Transform standing = b.Group("Cat standing", cat, feet);
            b.Shape("Cat standing body", standing, PrimitiveType.Sphere, new Vector3(0f, 0.17f, -0.03f), new Vector3(0.15f, 0.16f, 0.34f), orange, false);
            for (int i = 0; i < 4; i++)
            {
                var leg = new Vector3(i % 2 == 0 ? -0.045f : 0.045f, 0f, i < 2 ? 0.08f : -0.13f);
                b.Box("Cat standing leg " + (i + 1), standing, leg + Vector3.up * 0.03f, new Vector3(0.04f, 0.12f, 0.04f), orange, false);
                b.Box("Cat standing paw " + (i + 1), standing, leg, new Vector3(0.044f, 0.03f, 0.05f), white, false);
            }
            for (int i = 0; i < 3; i++)
            {
                b.Shape("Cat standing stripe " + (i + 1), standing, PrimitiveType.Sphere, new Vector3(0f, 0.18f, 0.04f - i * 0.075f), new Vector3(0.152f, 0.155f, 0.03f), stripe, false);
            }
            CatHead(b, standing, "Cat standing", new Vector3(0f, 0.27f, 0.15f), orange, stripe, white);
            Transform standingTail = CatTail(b, standing, "Cat standing", new Vector3(0f, 0.2f, -0.18f), orange, stripe);

            Transform sitting = b.Group("Cat sitting", cat, feet);
            b.Shape("Cat sitting body", sitting, PrimitiveType.Sphere, new Vector3(0f, 0.12f, -0.02f), new Vector3(0.17f, 0.17f, 0.3f), orange, false, new Vector3(-55f, 0f, 0f));
            b.Shape("Cat sitting chest", sitting, PrimitiveType.Sphere, new Vector3(0f, 0.16f, 0.055f), new Vector3(0.09f, 0.14f, 0.07f), white, false);
            for (int side = -1; side <= 1; side += 2)
            {
                string id = side < 0 ? "left" : "right";
                b.Shape("Cat sitting thigh " + id, sitting, PrimitiveType.Sphere, new Vector3(side * 0.07f, 0.06f, -0.04f), new Vector3(0.07f, 0.12f, 0.16f), orange, false);
                b.Box("Cat sitting leg " + id, sitting, new Vector3(side * 0.035f, 0.03f, 0.085f), new Vector3(0.04f, 0.12f, 0.04f), orange, false);
                b.Box("Cat sitting paw " + id, sitting, new Vector3(side * 0.035f, 0f, 0.09f), new Vector3(0.044f, 0.03f, 0.05f), white, false);
            }
            for (int i = 0; i < 2; i++)
            {
                b.Shape("Cat sitting stripe " + (i + 1), sitting, PrimitiveType.Sphere, new Vector3(0f, 0.17f - i * 0.06f, -0.02f - i * 0.045f), new Vector3(0.172f, 0.03f, 0.16f), stripe, false, new Vector3(35f, 0f, 0f));
            }
            CatHead(b, sitting, "Cat sitting", new Vector3(0f, 0.31f, 0.06f), orange, stripe, white);
            Transform sittingTail = CatTail(b, sitting, "Cat sitting", new Vector3(0f, 0.04f, -0.11f), orange, stripe);

            var spot = SceneBuilder.Need<CatSpot>(ObjectOf(cat));
            b.Connect(spot, "director", director);
            b.Connect(spot, "standing", ObjectOf(standing));
            b.Connect(spot, "sitting", ObjectOf(sitting));
            b.Connect(spot, "tails", standingTail, sittingTail);
        }

        /// <summary>The panel for its name. The panel itself is made with the rest of the screen.</summary>
        internal static void ConnectCatConversation(SceneBuilder b, GameObject canvas, HotelDirector director, ChoicePanel panel)
        {
            var names = SceneBuilder.Need<CatConversation>(canvas);
            b.Connect(names, "director", director);
            b.Connect(names, "panel", panel);
        }

        private static void CatHead(SceneBuilder b, Transform cat, string id, Vector3 position, Material orange, Material stripe, Material white)
        {
            Transform head = b.Group(id + " head", cat, position);
            b.Shape(id + " face", head, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.155f, 0.14f, 0.14f), orange, false);
            b.Shape(id + " muzzle", head, PrimitiveType.Sphere, new Vector3(0f, -0.025f, 0.052f), new Vector3(0.075f, 0.05f, 0.05f), white, false);
            b.Shape(id + " forehead", head, PrimitiveType.Cube, new Vector3(0f, 0.052f, 0.03f), new Vector3(0.018f, 0.02f, 0.07f), stripe, false, new Vector3(35f, 0f, 0f));
            for (int side = -1; side <= 1; side += 2)
            {
                string part = side < 0 ? " left" : " right";
                // A square on its corner, with its lower half in the head.
                b.Shape(id + " ear" + part, head, PrimitiveType.Cube, new Vector3(side * 0.048f, 0.058f, 0f), new Vector3(0.05f, 0.05f, 0.02f), orange, false, new Vector3(0f, 0f, 45f));
                b.Shape(id + " eye" + part, head, PrimitiveType.Sphere, new Vector3(side * 0.034f, 0.012f, 0.057f), new Vector3(0.024f, 0.03f, 0.016f), Colour("Arang", 0.23f, 0.24f, 0.25f), false);
            }
        }

        /// <summary>The group is where the tail begins, so turning it swings the tail.</summary>
        private static Transform CatTail(SceneBuilder b, Transform cat, string id, Vector3 position, Material orange, Material stripe)
        {
            Transform tail = b.Group(id + " tail", cat, position);
            b.Shape(id + " tail start", tail, PrimitiveType.Cube, new Vector3(0f, 0.035f, -0.045f), new Vector3(0.032f, 0.032f, 0.13f), orange, false, new Vector3(40f, 0f, 0f));
            b.Shape(id + " tail end", tail, PrimitiveType.Cube, new Vector3(0f, 0.115f, -0.1f), new Vector3(0.028f, 0.028f, 0.11f), stripe, false, new Vector3(75f, 0f, 0f));
            return tail;
        }
    }
}
