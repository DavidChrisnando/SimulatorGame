using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // The parts of the village that open later, and what the owner can do there. All of it belongs to the kampung, so it isn't joined
    // with the things of the street and can come and go.
    public static partial class NeighbourhoodGenerator
    {
        private static void BuildVillage(SceneBuilder b, HotelDirector director, Transform kampung)
        {
            if (kampung == null) return;
            Material[] colours = { HouseColours() };
            const float mouth = (KampungShapes.PathInner + KampungShapes.PathOuter) * 0.5f;
            foreach (int side in new[] { -1, 1 }) PathGate(b, director, kampung, side < 0 ? "west" : "east", side * mouth, colours);

            // The garden, with its owner beside it.
            Transform garden = b.Group("Garden", kampung, new Vector3(-KampungShapes.PathInner - 0.2f, 0f, KampungShapes.GardenPlace.z));
            Transform rows = b.Group("Garden rows", kampung);
            var stages = Enumerable.Range(1, 3).Select(stage => (Object)b.Model("Garden rows " + stage, rows, Vector3.zero,
                SolidShape.Load("Garden rows " + stage, () => KampungShapes.Garden(stage)), colours)).ToArray();
            Transform gardener = b.Group("Gardener", garden, new Vector3(0.85f, 0f, -1.3f), 270f);
            Person(b, gardener, "Gardener", Colour("Guest shirt 4", 0.35f, 0.6f, 0.4f));
            var spot = SceneBuilder.Need<GardenSpot>(ObjectOf(garden));
            b.Connect(spot, "director", director);
            b.Connect(spot, "gardener", ObjectOf(gardener));
            b.Connect(spot, "stages", stages);

            // The clinic itself is one of the buildings of the kampung.
            Transform face = b.Group("Clinic sign face", b.Find("Kampung house Clinic")?.transform, new Vector3(19.26f, 2.13f, 5.55f));
            ScreenGenerator.SignText(b, "Clinic sign text", face, new Vector2(1.9f, 0.42f), Words("sign.clinic"), 0.26f, DarkInk);
            Transform midwife = b.Group("Midwife", kampung, new Vector3(20.2f, 0f, 4.75f), 200f);
            Person(b, midwife, "Midwife", Colour("Guest shirt 6", 0.85f, 0.55f, 0.6f));
            ScreenGenerator.BuildVillageScreens(b, director, ObjectOf(midwife));
        }

        private static void PathGate(SceneBuilder b, HotelDirector director, Transform kampung, string name, float x, Material[] colours)
        {
            string id = "Path gate " + name;
            Transform gate = b.Group(id, kampung, new Vector3(x, 0f, 4.3f));
            b.Model(id + " posts", gate, Vector3.zero, SolidShape.Load("Path gate posts", KampungShapes.BarrierPosts), colours);
            Transform closed = b.Group(id + " closed", gate);
            b.Model(id + " barrier", closed, Vector3.zero, SolidShape.Load("Path gate barrier", KampungShapes.Barrier), colours);
            Solid(b, id + " wall", closed, new Vector3(0f, 1.5f, 0.2f), new Vector3(KampungShapes.PathOuter - KampungShapes.PathInner, 3f, 1f));
            Transform face = b.Group(id + " face", closed, new Vector3(0f, 0.81f, -0.11f));
            ScreenGenerator.SignText(b, id + " text", face, new Vector2(1.9f, 0.66f), Words("sign.path_closed"), 0.2f, DarkInk);
            var spot = SceneBuilder.Need<AreaGate>(ObjectOf(gate));
            b.Connect(spot, "director", director);
            b.Connect(spot, "closed", ObjectOf(closed));
            b.SetNumber(spot, "area", (int)VillageArea.PathBehind);
        }
    }
}
