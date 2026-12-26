using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class SoundTests
    {
        private static readonly SoundKind[] Feedback = { SoundKind.Money, SoundKind.Bell, SoundKind.Alert, SoundKind.Message, SoundKind.Fanfare };

        [Test]
        public void EverySoundCanBeHeardAndNeverClicks()
        {
            foreach (SoundKind kind in Enum.GetValues(typeof(SoundKind)))
            {
                float[] sound = SoundMaker.Make(kind);
                float loudest = sound.Max(Math.Abs);
                Assert.Greater(loudest, 0.07f, kind + " is too soft.");
                Assert.LessOrEqual(loudest, 0.75f, kind + " is too loud beside another sound.");
                // Between the end and the beginning of a repeated sound, the step is no larger than inside it.
                float largestStep = Enumerable.Range(1, sound.Length - 1).Max(i => Math.Abs(sound[i] - sound[i - 1]));
                float atTheSeam = Math.Abs(sound[0] - sound[sound.Length - 1]);
                Assert.LessOrEqual(atTheSeam, SoundMaker.IsLoop(kind) ? largestStep : 0.01f, kind + " clicks.");
            }
        }

        [Test]
        public void ASoundIsTheSameEveryTime()
        {
            CollectionAssert.AreEqual(SoundMaker.Make(SoundKind.Broom), SoundMaker.Make(SoundKind.Broom));
            float[][] all = Enum.GetValues(typeof(SoundKind)).Cast<SoundKind>().Select(SoundMaker.Make).ToArray();
            for (int i = 0; i < all.Length; i++)
            {
                for (int j = i + 1; j < all.Length; j++) Assert.IsFalse(all[i].SequenceEqual(all[j]), $"{(SoundKind)i} is the same as {(SoundKind)j}.");
            }
        }

        [Test]
        public void TheAmbienceStaysUnderTheSoundsThatTellSomething()
        {
            float softestFeedback = Feedback.Min(kind => Loudness(SoundMaker.Make(kind)));
            foreach (SoundKind kind in Soundscape.Loops.Concat(Soundscape.Visitors))
            {
                Assert.Less(Loudness(SoundMaker.Make(kind)), softestFeedback * 0.75f, kind + " is too loud.");
            }
        }

        [Test]
        public void FeedbackSoundsAreAboutEquallyLoud()
        {
            float[] loudness = Feedback.Select(kind => Loudness(SoundMaker.Make(kind))).ToArray();
            Assert.Less(loudness.Max(), loudness.Min() * 1.6f);
        }

        [Test]
        public void TheAmbienceFollowsTheDayWithoutGapsOrJumps()
        {
            foreach (SoundKind kind in Soundscape.Loops) Assert.IsTrue(SoundMaker.IsLoop(kind), kind + " must repeat.");
            for (int minute = 0; minute < GameClock.MinutesPerDay; minute++)
            {
                int next = (minute + 1) % GameClock.MinutesPerDay;
                Assert.AreEqual(1f, Soundscape.Loops.Sum(kind => Soundscape.LoopLevel(kind, minute)), 0.001f, "At minute " + minute);
                foreach (SoundKind kind in Soundscape.Loops)
                {
                    Assert.Less(Math.Abs(Soundscape.LoopLevel(kind, next) - Soundscape.LoopLevel(kind, minute)), 0.05f, kind + " jumps at minute " + minute);
                }
            }
        }

        [Test]
        public void TheTokekIsOnlyHeardAtNightAndTheBirdsAndMotorbikesByDay()
        {
            Assert.Greater(Soundscape.Pause(SoundKind.Gecko, 23 * 60), 0f);
            Assert.AreEqual(0f, Soundscape.Pause(SoundKind.Gecko, 12 * 60));
            foreach (SoundKind kind in new[] { SoundKind.Sparrow, SoundKind.Dove, SoundKind.Motorbike })
            {
                Assert.Greater(Soundscape.Pause(kind, 8 * 60), 0f, kind.ToString());
                Assert.AreEqual(0f, Soundscape.Pause(kind, 2 * 60), kind.ToString());
            }
        }

        /// <summary>The loudest tenth of a second, as an average. Nearer to what an ear hears than the highest point.</summary>
        private static float Loudness(float[] sound)
        {
            int window = Math.Min(sound.Length, SoundMaker.Rate / 10);
            double loudest = 0;
            for (int start = 0; start <= sound.Length - window; start += window / 4)
            {
                double sum = 0;
                for (int i = start; i < start + window; i++) sum += sound[i] * sound[i];
                loudest = Math.Max(loudest, sum / window);
            }
            return (float)Math.Sqrt(loudest);
        }
    }
}
