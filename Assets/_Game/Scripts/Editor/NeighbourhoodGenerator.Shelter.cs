using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Where someone from the street waits for the rain to stop.
    public static partial class NeighbourhoodGenerator
    {
        /// <summary>
        /// Under the roof of Kamar 1, which every open hotel has. The roof begins at z 10.4 and the front wall at z 11.05. The place is
        /// west of the door, because the storage and the staff use the east side, and the pot stands further west.
        /// </summary>
        private static void BuildShelter(SceneBuilder b, HotelDirector director, Transform west, Transform east)
        {
            var spot = SceneBuilder.Need<ShelterSpot>(ObjectOf(b.Group("Shelter spot", null, new Vector3(-4.9f, 0f, 10.6f), 180f)));
            b.Connect(spot, "director", director);
            b.Connect(spot, "ends", west, east);
            // A little in front of the place itself, so the roof doesn't hide the arrow.
            b.Connect(SceneBuilder.Need<GoalArrow>(b.Find("Goal arrow")), "shelter", b.Group("Point shelter arrow", null, new Vector3(-4.9f, 0f, 9.8f)));
        }
    }
}
