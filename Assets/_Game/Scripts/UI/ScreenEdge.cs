using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The sums behind the arrow at the edge of the screen. It knows nothing about the game, so it is easy to test.</summary>
    public static class ScreenEdge
    {
        // Parts of the screen's width or height. The arrow appears later than it hides, so it can't flicker at the edge.
        private const float AppearsWithin = 0.02f;
        private const float HidesWithin = 0.04f;

        /// <summary>Is a place out of view? The point comes from Camera.WorldToViewportPoint: z is below 0 behind the camera.</summary>
        public static bool IsOutOfView(Vector3 point, bool wasOutOfView)
        {
            float margin = wasOutOfView ? HidesWithin : AppearsWithin;
            return point.z <= 0f || point.x < margin || point.x > 1f - margin || point.y < margin || point.y > 1f - margin;
        }

        /// <summary>
        /// The way from the middle of the screen to a place, as seen by the camera. Because the camera only gives how far
        /// something is to the right and up, this also works for a place behind it.
        /// </summary>
        public static Vector2 DirectionTo(Vector3 seenByCamera)
        {
            var direction = new Vector2(seenByCamera.x, seenByCamera.y);
            return direction.sqrMagnitude < 0.0001f ? new Vector2(0f, -1f) : direction.normalized;
        }

        /// <summary>
        /// How far the arrow can go from the middle in this direction: to the edge of the area, or until just before a button.
        /// Everything is in pixels, and half is half the size of the arrow with the space around it.
        /// </summary>
        public static float Reach(Vector2 middle, Vector2 direction, Rect area, IReadOnlyList<Rect> taken, int takenCount, float half)
        {
            Cross(middle, direction, area, -half, out _, out float reach);
            for (int i = 0; i < takenCount; i++)
            {
                if (Cross(middle, direction, taken[i], half, out float enters, out _) && enters >= 0f) reach = Mathf.Min(reach, enters);
            }
            return Mathf.Max(0f, reach);
        }

        /// <summary>Where a line from the middle enters and leaves a box that is made larger on every side. False if it misses.</summary>
        private static bool Cross(Vector2 middle, Vector2 direction, Rect box, float larger, out float enters, out float leaves)
        {
            enters = float.NegativeInfinity;
            leaves = float.PositiveInfinity;
            return Narrow(middle.x, direction.x, box.xMin - larger, box.xMax + larger, ref enters, ref leaves)
                && Narrow(middle.y, direction.y, box.yMin - larger, box.yMax + larger, ref enters, ref leaves);
        }

        private static bool Narrow(float from, float speed, float low, float high, ref float enters, ref float leaves)
        {
            if (Mathf.Abs(speed) < 0.0001f) return from > low && from < high;
            float first = (low - from) / speed;
            float second = (high - from) / speed;
            enters = Mathf.Max(enters, Mathf.Min(first, second));
            leaves = Mathf.Min(leaves, Mathf.Max(first, second));
            return enters < leaves;
        }
    }
}
