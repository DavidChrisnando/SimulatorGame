using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    // Where the people of the street come together: the exercise on Sunday and the music on Friday.
    public static partial class NeighbourhoodGenerator
    {
        /// <summary>
        /// On the pavement west of the gate, because guests arrive from the east. Nobody stands on the road, and Pak RT keeps his place
        /// at x 2, and the boxes of the supplier theirs at x -1.
        /// </summary>
        private static void BuildGatherings(SceneBuilder b, HotelDirector director, Transform west, Transform east)
        {
            Transform points = b.Group("Gathering points");
            var front = StandingPlaces(b, points, "Exercise", null, new Vector3(-3.4f, 0f, 3.2f), new Vector3(-2.2f, 0f, 2.65f), new Vector3(-4.6f, 0f, 2.7f), new Vector3(-5.7f, 0f, 3.2f));
            var singer = new Vector3(-3.4f, 0f, 3.25f);
            var music = StandingPlaces(b, points, "Music", singer, singer, new Vector3(-4.6f, 0f, 2.7f), new Vector3(-2.2f, 0f, 2.65f), new Vector3(-5.7f, 0f, 3.1f));

            Transform guitar = BuildGuitar(b);
            var gathering = SceneBuilder.Need<StreetGathering>(director != null ? director.gameObject : null);
            b.Connect(gathering, "director", director);
            b.Connect(gathering, "ends", west, east);
            b.Connect(gathering, "exercisePlaces", front);
            b.Connect(gathering, "musicPlaces", music);
            b.Connect(gathering, "guestPlace", b.Group("Point gathering guest", points, new Vector3(-6.8f, 0f, 2.7f), 160f));
            b.Connect(gathering, "guitar", ObjectOf(guitar));

            var spot = SceneBuilder.Need<GatheringSpot>(ObjectOf(b.Group("Gathering spot", null, new Vector3(-3f, 0f, 2.9f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "gathering", gathering);
        }

        /// <summary>Bu Sri and Dimas stand in one place all day, so they get something to do.</summary>
        private static void BuildHabits(SceneBuilder b, HotelDirector director)
        {
            foreach (string person in new[] { "Bu Sri", "Receptionist" })
            {
                b.Connect(SceneBuilder.Need<Habits>(b.Find(person)), "director", director);
            }
        }

        /// <summary>They look at the street, or at this point. Whoever stands at it looks at the street.</summary>
        private static Object[] StandingPlaces(SceneBuilder b, Transform points, string name, Vector3? lookAt, params Vector3[] places)
        {
            var made = new Object[places.Length];
            for (int i = 0; i < places.Length; i++)
            {
                Vector3 way = lookAt.HasValue ? lookAt.Value - places[i] : Vector3.zero;
                float turn = way.sqrMagnitude > 0.01f ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : 180f;
                made[i] = b.Group($"Point {name.ToLowerInvariant()} {i + 1}", points, places[i], turn);
            }
            return made;
        }

        /// <summary>Its origin is the ground under the singer, who looks along Z. The neck points to their left.</summary>
        private static Transform BuildGuitar(SceneBuilder b)
        {
            Material wood = Colour("Sign wood", 0.36f, 0.22f, 0.12f);
            Material front = Colour("Cat orange", 0.93f, 0.56f, 0.2f);
            Transform guitar = b.Group("Street guitar", null, new Vector3(-3.4f, 0f, 3.25f), 180f);
            b.Shape("Street guitar body", guitar, PrimitiveType.Sphere, new Vector3(0.09f, 0.66f, 0.2f), new Vector3(0.27f, 0.28f, 0.1f), front, false);
            b.Shape("Street guitar waist", guitar, PrimitiveType.Sphere, new Vector3(-0.05f, 0.71f, 0.2f), new Vector3(0.21f, 0.21f, 0.095f), front, false);
            b.Shape("Street guitar hole", guitar, PrimitiveType.Sphere, new Vector3(-0.005f, 0.695f, 0.24f), new Vector3(0.075f, 0.075f, 0.025f), wood, false);
            b.Shape("Street guitar neck", guitar, PrimitiveType.Cube, new Vector3(-0.27f, 0.79f, 0.225f), new Vector3(0.36f, 0.04f, 0.03f), wood, false, new Vector3(0f, 0f, -19f));
            b.Shape("Street guitar head", guitar, PrimitiveType.Cube, new Vector3(-0.465f, 0.857f, 0.22f), new Vector3(0.09f, 0.065f, 0.028f), wood, false, new Vector3(0f, 0f, -19f));
            return guitar;
        }
    }
}
