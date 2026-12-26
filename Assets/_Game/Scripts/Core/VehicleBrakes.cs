using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// How a vehicle speeds up and stops. It slows down early and softly, and only for someone who runs in front of it as hard as it
    /// can. Even then it needs a few steps, so it can still touch them. All in metres and seconds.
    /// </summary>
    public static class VehicleBrakes
    {
        public const float Soft = 3.2f; // Metres per second, each second.
        public const float Hard = 6.5f;
        public const float SpeedsUp = 1.7f;

        private const float Closing = 2f; // In the last bit the speed is this many times the free road. That ends without a jolt.
        private const float LastBit = Soft / (Closing * Closing);
        private const float Stands = 0.06f; // Slower than this counts as standing, when the road ends as well.
        private const float LongestStep = 1f / 60f; // A slow phone gets the same result, in more steps.

        /// <summary>The fastest it may be, to stop softly at the end of the free road.</summary>
        public static float SafeSpeed(float free)
        {
            if (free <= 0f) return 0f;
            return free < LastBit ? Closing * free : (float)Math.Sqrt(2f * Soft * (free - LastBit * 0.5f));
        }

        /// <summary>How much road it needs for a soft stop from this speed.</summary>
        public static float RoadToStop(float speed) => speed * speed / (2f * Soft) + LastBit * 0.5f;

        /// <summary>Changes the speed for this frame, and tells how many metres the vehicle drives in it.</summary>
        /// <param name="free">Road until the place where it wants to stand. Less than 0 if it is past that already.</param>
        /// <param name="most">The speed it wants on a free road.</param>
        public static float Drive(ref float speed, float free, float most, float seconds)
        {
            float driven = 0f;
            while (seconds > 0.00001f)
            {
                float step = Math.Min(seconds, LongestStep);
                seconds -= step;
                float wanted = Math.Min(Math.Max(most, speed - Soft * step), SafeSpeed(free - driven));
                speed = wanted < speed ? Math.Max(wanted, speed - Hard * step) : Math.Min(wanted, speed + SpeedsUp * step);
                if (speed < Stands && free - driven < Stands) speed = 0f;
                driven += speed * step;
            }
            return driven;
        }
    }
}
