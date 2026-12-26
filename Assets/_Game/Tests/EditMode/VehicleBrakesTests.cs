using System;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class VehicleBrakesTests
    {
        private static readonly float[] FramesPerSecond = { 10f, 15f, 30f, 60f };

        [Test]
        public void AVehicleStopsSoftlyAtTheRightPlace()
        {
            foreach (float frames in FramesPerSecond)
            {
                foreach (float top in new[] { 0.95f, 1.9f, 3.4f, 4.3f, 6.5f })
                {
                    float speed = top, place = 0f, end = VehicleBrakes.RoadToStop(top) + 1f, slowest = top;
                    for (float time = 0f; time < 12f; time += 1f / frames)
                    {
                        float before = speed;
                        place += VehicleBrakes.Drive(ref speed, end - place, top, 1f / frames);
                        Assert.LessOrEqual(speed, slowest + 0.0001f, "It never speeds up again.");
                        Assert.Less((before - speed) * frames, VehicleBrakes.Soft * 1.25f, "No jolt.");
                        slowest = speed;
                    }
                    Assert.AreEqual(0f, speed, $"{top} metres per second at {frames} frames.");
                    Assert.AreEqual(end, place, 0.07f);
                }
            }
        }

        [Test]
        public void TheBrakesAreHonest()
        {
            foreach (float frames in FramesPerSecond)
            {
                float speed = 4.3f, driven = 0f;
                for (int i = 0; i < 3f * frames; i++) driven += VehicleBrakes.Drive(ref speed, -1f, 4.3f, 1f / frames);
                Assert.AreEqual(0f, speed);
                Assert.AreEqual(4.3f * 4.3f / (2f * VehicleBrakes.Hard), driven, 0.06f, "Nobody can stop at once.");
            }
        }

        [Test]
        public void ItReachesItsUsualSpeedAndNeverMore()
        {
            float speed = 0f;
            for (int i = 0; i < 300; i++)
            {
                VehicleBrakes.Drive(ref speed, 100f, 3.4f, 1f / 30f);
                Assert.LessOrEqual(speed, 3.4f);
            }
            Assert.AreEqual(3.4f, speed, 0.001f);
            Assert.AreEqual(0f, VehicleBrakes.Drive(ref speed, 100f, 3.4f, 0f), "Nothing moves on the pause screen.");
            Assert.AreEqual(0f, VehicleBrakes.SafeSpeed(-3f));
            for (float free = 0f; free < 5f; free += 0.01f) Assert.Less(Math.Abs(VehicleBrakes.SafeSpeed(free + 0.01f) - VehicleBrakes.SafeSpeed(free)), 0.03f);
        }
    }
}
