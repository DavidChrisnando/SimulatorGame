using HotelJuragan.Gameplay;
using UnityEngine;
using Side = HotelJuragan.EditorTools.KampungShapes.Side;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The village around the hotel. Each side is two meshes: what is close and has a shadow, and what is flat or far away and has none.
    /// Nothing has a collider, because the invisible walls already keep people away and nothing is high enough to hide the owner.
    /// </summary>
    public static partial class NeighbourhoodGenerator
    {
        private static Transform BuildKampung(SceneBuilder b, HotelDirector director)
        {
            Transform kampung = b.Group("Kampung");
            if (kampung == null) return null;
            // Saved models are used again, so three of the near models got another name with their street lamps, and two again when the
            // owner could walk up to them.
            Material[] colours = { HouseColours() };
            foreach (Side side in new[] { Side.North, Side.West, Side.East, Side.South })
            {
                string name = "Kampung " + side.ToString().ToLowerInvariant();
                b.Model(name + " model", kampung, Vector3.zero, SolidShape.Load(name + (side == Side.South ? "" : side == Side.North ? " with lamps" : " near the street"), () => KampungShapes.Near(side)), colours);
                b.Model(name + " far model", kampung, Vector3.zero, SolidShape.Load(name + " far", () => KampungShapes.Far(side)), colours, false);
            }

            // The neighbours turn on their lamps when the hotel does, and go to bed at 23.00.
            Material glass = Colour("Tiles", 0.55f, 0.78f, 0.85f);
            b.Model("Kampung windows model", kampung, Vector3.zero, SolidShape.Load("Kampung windows", KampungShapes.Windows), new[] { glass }, false);
            var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(kampung));
            b.Connect(lamps, "director", director);
            b.Connect(lamps, "off", glass);
            b.Connect(lamps, "lit", Colour("Window lit", 0.76f, 0.54f, 0.26f, "Unlit"));
            b.SetNumber(lamps, "bedtime", 23);
            return kampung;
        }
    }
}
