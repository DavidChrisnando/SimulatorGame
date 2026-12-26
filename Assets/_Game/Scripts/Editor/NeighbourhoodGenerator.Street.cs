using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>The street in front of the hotel.</summary>
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildStreet(SceneBuilder b)
        {
            Transform street = b.Group("Street");
            // Thin slabs without colliders: the owner walks on the ground just below them.
            b.Box("Asphalt", street, Vector3.zero, new Vector3(60f, 0.02f, 5f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
            b.Box("Verge", street, new Vector3(0f, 0f, 3.25f), new Vector3(60f, 0.03f, 1.5f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            Gapura(b, street, "Gapura west", -19f);
            Gapura(b, street, "Gapura east", 19f);
            // The ground got bridges at both ends of the path behind the hotel, and another name because saved models are used again.
            // One mesh for everything flat and one for everything that stands, both with the same picture of colours. Without
            // colliders, so the walkable area stays as it is.
            Material colours = PictureColours("Street colours", StreetShapes.LoadColours());
            b.Model("Street ground model", street, Vector3.zero, StreetShapes.Load("Street ground with bridges to the path", StreetShapes.Ground), new[] { colours }, false);
            Standing(b, "Street things model", street, StreetShapes.Load("Street things", StreetShapes.Things), new[] { colours }, LowShadow);
            for (int i = 1; i <= 8; i++) b.Retire("Bush " + i); // The hedges took the place of these equal balls.
        }

        /// <summary>The gateway at each end of a kampung street. Guests walk through the middle.</summary>
        private static void Gapura(SceneBuilder b, Transform parent, string id, float x)
        {
            Material brick = Colour("Brick", 0.66f, 0.33f, 0.24f);
            Transform gate = b.Group(id, parent, new Vector3(x, 0f, 0f));
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(gate));
            b.Box(id + " south post", gate, new Vector3(0f, 0f, -2.9f), new Vector3(0.7f, 3.4f, 0.7f), brick);
            b.Box(id + " north post", gate, new Vector3(0f, 0f, 2.9f), new Vector3(0.7f, 3.4f, 0.7f), brick);
            b.Box(id + " beam", gate, new Vector3(0f, 3.4f, 0f), new Vector3(0.8f, 0.4f, 7f), brick);
            RoundCollider(b.Find(id + " north post"));
            // The boxes stop people and tell the camera what is in its way, and the model is what everybody sees.
            if (StandingModel(b, id + " model", gate, SolidShape.Load("Gapura", HouseShapes.Gapura), NearShadow) == null) return;
            HideShapes(b, id + " south post", id + " north post", id + " beam");
        }

        /// <summary>
        /// The north post stands on the pavement, right on the way from the warung to the houses at the ends. The owner gets stuck at
        /// a flat side and slides around a round one.
        /// </summary>
        private static void RoundCollider(GameObject post)
        {
            if (post == null || !post.TryGetComponent(out BoxCollider flat)) return;
            Undo.DestroyObjectImmediate(flat);
            var round = SceneBuilder.Need<CapsuleCollider>(post);
            round.center = Vector3.zero; // In the size of the post itself, which is 0.7 metres wide.
            round.radius = 0.5f;
            round.height = 1f;
        }
    }
}
