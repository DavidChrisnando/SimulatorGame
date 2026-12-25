using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Which floor something is on. 0 is the ground.</summary>
    public static class Floors
    {
        /// <summary>From one floor to the next, in metres. NeighbourhoodGenerator builds with it too.</summary>
        public const float Height = 2.85f;

        /// <summary>Someone on the stairs belongs to the floor that is closest.</summary>
        public static int Of(Vector3 position) => Mathf.Max(0, Mathf.RoundToInt(position.y / Height));
    }
}
