using System;
using HotelJuragan.Gameplay;
using UnityEngine;
using Building = HotelJuragan.EditorTools.KampungShapes.Building;
using Side = HotelJuragan.EditorTools.KampungShapes.Side;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// The village around the hotel. Each side is two meshes: what is close and has a shadow, and what is flat or far away and has none.
    /// They have no colliders, because the invisible walls keep people away and nothing there is high enough to hide the owner. Only
    /// the houses close to a path are, so each of those is apart, with a box that tells the camera when to hide it.
    /// </summary>
    public static partial class NeighbourhoodGenerator
    {
        private static Transform BuildKampung(SceneBuilder b, HotelDirector director)
        {
            Transform kampung = b.Group("Kampung");
            if (kampung == null) return null;
            // Saved models are used again, so a model that changed got another name.
            Material[] colours = { HouseColours() };
            Material glass = Colour("Tiles", 0.55f, 0.78f, 0.85f);
            foreach (Side side in new[] { Side.North, Side.West, Side.East, Side.South })
            {
                string name = "Kampung " + side.ToString().ToLowerInvariant();
                Standing(b, name + " model", kampung, SolidShape.Load(name + (side == Side.South ? " beside the lane" : side == Side.East ? " on the way to the market" : " beside the path"), () => KampungShapes.Near(side)), colours, FarShadow);
                b.Model(name + " far model", kampung, Vector3.zero, SolidShape.Load(name + (side == Side.West ? " far with garden, round" : side == Side.East ? " far on the way to the market" : side == Side.South ? " far behind the square" : " far, round"), () => KampungShapes.Far(side)), colours, false);
            }
            foreach (Building building in (Building[])Enum.GetValues(typeof(Building)))
            {
                string name = "Kampung house " + building;
                Transform house = b.Group(name, kampung);
                if (house == null) continue;
                SceneBuilder.Need<HideWhenBlocking>(ObjectOf(house));
                Standing(b, name + " model", house, SolidShape.Load(name, () => KampungShapes.Model(building)), colours, FarShadow);
                b.Model(name + " windows", house, Vector3.zero, SolidShape.Load(name + " windows", () => KampungShapes.WindowsOf(building)), new[] { glass }, false);
                Bounds box = KampungShapes.BoxOf(building);
                Solid(b, name + " box", house, box.center, box.size);
            }

            // The neighbours turn on their lamps when the hotel does, and go to bed at 23.00.
            b.Model("Kampung windows model", kampung, Vector3.zero, SolidShape.Load("Kampung windows without the houses in the south", KampungShapes.Windows), new[] { glass }, false);
            var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(kampung));
            b.Connect(lamps, "director", director);
            b.Connect(lamps, "off", glass);
            b.Connect(lamps, "lit", Colour("Window lit", 0.76f, 0.54f, 0.26f, "Unlit"));
            b.SetNumber(lamps, "bedtime", 23);
            return kampung;
        }
    }
}
