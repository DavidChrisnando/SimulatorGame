using System;
using System.IO;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class SoundTests
    {
        private static readonly SoundKind[] Feedback = { SoundKind.Money, SoundKind.Bell, SoundKind.Alert, SoundKind.Message, SoundKind.Fanfare };
        private static readonly SoundKind[] Weather = { SoundKind.Rain, SoundKind.Thunder, SoundKind.Drip };
        private static readonly SoundKind[] Street = { SoundKind.Engine, SoundKind.BikeBell, SoundKind.Bowl, SoundKind.Cluck, SoundKind.HandWater, SoundKind.Bump };
        private static readonly SoundKind[] Music = { SoundKind.Song, SoundKind.Dance, SoundKind.Senam, SoundKind.Guitar };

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
            foreach (SoundKind kind in Soundscape.Loops.Concat(Soundscape.Visitors).Concat(Weather).Concat(Street).Concat(Music).Append(SoundKind.Purr).Append(SoundKind.Meow))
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
            Assert.Greater(Soundscape.Pause(SoundKind.Rooster, 5 * 60), 0f);
            Assert.AreEqual(0f, Soundscape.Pause(SoundKind.Rooster, 12 * 60), "A rooster crows early.");
            foreach (SoundKind kind in new[] { SoundKind.Sparrow, SoundKind.Dove, SoundKind.Motorbike, SoundKind.Leaves })
            {
                Assert.Greater(Soundscape.Pause(kind, 8 * 60), 0f, kind.ToString());
                Assert.AreEqual(0f, Soundscape.Pause(kind, 2 * 60), kind.ToString());
            }
        }

        [Test]
        public void TheRainIsWarmAndSteadyAndLouderThanTheWind()
        {
            float[] rain = SoundMaker.Make(SoundKind.Rain), wind = SoundMaker.Make(SoundKind.Day);
            Assert.Greater(Average(rain, 0, rain.Length), Average(wind, 0, wind.Length));
            // In white noise the steps between two numbers are 1.4 times as large as the numbers. In a dull sound they are small.
            float[] steps = Enumerable.Range(1, rain.Length - 1).Select(i => rain[i] - rain[i - 1]).ToArray();
            Assert.Less(Average(steps, 0, steps.Length), Average(rain, 0, rain.Length) * 0.6f, "It hisses.");
            // Plain rushing gives about 3 here. Single drops make it more.
            double squares = rain.Average(value => (double)value * value);
            Assert.Greater(rain.Average(value => Math.Pow(value, 4)) / (squares * squares), 4, "No drops are heard in it.");
            float[] seconds = Enumerable.Range(0, rain.Length / SoundMaker.Rate).Select(i => Average(rain, i * SoundMaker.Rate, SoundMaker.Rate)).ToArray();
            Assert.Less(seconds.Max(), seconds.Min() * 2f, "It comes and goes.");
        }

        [Test]
        public void TheThunderSwellsSlowlyAndNeverStartles()
        {
            float[] thunder = SoundMaker.Make(SoundKind.Thunder);
            int part = SoundMaker.Rate / 4;
            float[] parts = Enumerable.Range(0, thunder.Length / part).Select(i => Average(thunder, i * part, part)).ToArray();
            float loudest = parts.Max();
            Assert.Less(parts[0], loudest * 0.2f);
            Assert.GreaterOrEqual(Array.IndexOf(parts, loudest), 4, "A second passes before it is loudest.");
            for (int i = 1; i < parts.Length; i++) Assert.Less(parts[i] - parts[i - 1], loudest * 0.5f, "It cracks after quarter " + i);
            Assert.Less(Loudness(thunder), Loudness(SoundMaker.Make(SoundKind.Rain)) * 2f);
        }

        [Test]
        public void TheRainSwellsAndFadesAlsoWhenHoursPassInSeconds()
        {
            var rain = new RainSound(() => 0.5);
            float before = 0f;
            for (int frame = 0; frame < 30 * 3; frame++) // A whole rain in the middle of three seconds.
            {
                rain.Pass(frame >= 30 && frame < 60 ? 1f : 0f, 1f / 30, true);
                Assert.Less(Math.Abs(rain.Level - before), 0.02f);
                Assert.IsFalse(rain.IsThunderDue || rain.IsDripDue);
                before = rain.Level;
            }
            Assert.AreEqual(0f, rain.Level, 0.001f);
            Run(rain, 1f, 10);
            Assert.AreEqual(1f, rain.Level, 0.001f);
        }

        [Test]
        public void ARainHasAtMostTwoThundersAndOnlyWhileItIsHeavy()
        {
            var numbers = new Random(5);
            var seen = new int[4];
            for (int i = 0; i < 200; i++)
            {
                var rain = new RainSound(numbers.NextDouble);
                Assert.AreEqual(0, Run(rain, 0.5f, 60).thunders, "In light rain.");
                Assert.AreEqual(0, Run(rain, 1f, 60, true).thunders, "While the game waits.");
                seen[Run(rain, 1f, 600).thunders]++;
                Assert.AreEqual(0, Run(rain, 0f, 60).thunders, "When it is dry.");
            }
            Assert.Greater(seen[0], 0);
            Assert.Greater(seen[1], seen[0]);
            Assert.Greater(seen[2], 0);
            Assert.AreEqual(0, seen[3]);
        }

        [Test]
        public void DropsFallOnlyForAWhileAfterTheRain()
        {
            var rain = new RainSound(new Random(5).NextDouble);
            Assert.AreEqual(0, Run(rain, 0f, 60).drips, "It hasn't rained.");
            Assert.AreEqual(0, Run(rain, 1f, 30).drips, "The rain hides them.");
            int first = Run(rain, 0f, 10).drips, second = Run(rain, 0f, 15).drips;
            Assert.That(first, Is.InRange(4, 15));
            Assert.That(second, Is.InRange(1, first - 1), "They get fewer.");
            Assert.AreEqual(0, Run(rain, 0f, 60).drips);
        }

        [Test]
        public void BirdsWaitForTheEndOfTheRainAndFrogsLikeIt()
        {
            const int morning = 8 * 60, afternoon = 16 * 60, evening = 19 * 60;
            var rain = new RainSound(() => 0.5);
            Assert.AreEqual(Soundscape.Pause(SoundKind.Sparrow, morning), Soundscape.Pause(SoundKind.Sparrow, morning, rain));
            Assert.AreEqual(0f, Soundscape.Pause(SoundKind.Frogs, evening, rain), "Without rain they are only in the evening loop.");
            Run(rain, 1f, 20);
            foreach (SoundKind kind in Soundscape.Visitors)
            {
                foreach (int minute in new[] { morning, afternoon, evening }.Where(minute => kind != SoundKind.Frogs)) Assert.AreEqual(0f, Soundscape.Pause(kind, minute, rain), kind.ToString());
            }
            foreach (SoundKind kind in Soundscape.Loops) Assert.That(Soundscape.LoopInRain(kind, rain.Level), Is.InRange(0.1f, 0.35f), kind.ToString());
            Run(rain, 0f, 10);
            Assert.Greater(Soundscape.Pause(SoundKind.Sparrow, afternoon, rain), 0f);
            Assert.Greater(Soundscape.Pause(SoundKind.Frogs, evening, rain), 0f);
            Assert.AreEqual(0f, Soundscape.Pause(SoundKind.Frogs, afternoon, rain));
            foreach (SoundKind kind in Soundscape.Loops) Assert.AreEqual(1f, Soundscape.LoopInRain(kind, rain.Level), 0.001f);
            Run(rain, 0f, 60);
            Assert.AreEqual(0f, Soundscape.Pause(SoundKind.Frogs, evening, rain));
        }

        [Test]
        public void EveryPieceOfMusicIsAsLongAsTheMovesAndLouderThanTheWind()
        {
            CollectionAssert.AreEquivalent(Music, Enum.GetValues(typeof(SoundKind)).Cast<SoundKind>().Where(SoundMaker.IsMusic));
            StringAssert.Contains("#define MOVE_SECONDS 12.8\n", File.ReadAllText("Assets/_Game/Art/Lighting/CozyMoves.hlsl").Replace("\r", ""));
            Assert.AreEqual(12.8, SoundMaker.MusicSeconds);
            float wind = Loudness(SoundMaker.Make(SoundKind.Day));
            foreach (SoundKind kind in Music)
            {
                float[] sound = SoundMaker.Make(kind);
                Assert.IsTrue(SoundMaker.IsLoop(kind));
                Assert.AreEqual(12.8, sound.Length / (double)SoundMaker.Rate, 0.0001, kind.ToString());
                Assert.Greater(Loudness(sound), wind, kind.ToString());
            }
        }

        [Test]
        public void TheDanceAndTheExerciseHaveASteadyBeat()
        {
            // The deep taps come on the second and fourth beat of the dance, when the hips are at the side, and on the first and third of the senam.
            foreach ((SoundKind kind, int first) in new[] { (SoundKind.Dance, 1), (SoundKind.Senam, 0) })
            {
                float[] sound = SoundMaker.Make(kind);
                int beat = sound.Length / 32, part = SoundMaker.Rate / 10;
                for (int i = 0; i < 32; i += 2)
                {
                    float strong = Average(sound, (i + first) * beat, part), weak = Average(sound, (i + 1 - first) * beat, part);
                    Assert.Greater(strong, weak * 1.1f, $"{kind}, beat {i}");
                }
            }
        }

        [Test]
        public void TheSongTakesABreathBetweenItsTwoHalves()
        {
            float[] song = SoundMaker.Make(SoundKind.Song);
            int beat = song.Length / 32;
            float whole = Average(song, 0, song.Length);
            Assert.Less(Average(song, 15 * beat, beat), whole * 0.25f);
            Assert.Less(Average(song, 31 * beat + beat / 2, beat / 2), whole * 0.25f, "It ends softly, so it can begin again.");
        }

        /// <summary>Lets it rain this strongly for some seconds and counts what is heard.</summary>
        private static (int thunders, int drips) Run(RainSound rain, float strength, int seconds, bool isHurried = false)
        {
            int thunders = 0, drips = 0;
            for (int frame = 0; frame < seconds * 30; frame++)
            {
                rain.Pass(strength, 1f / 30, isHurried);
                if (rain.IsThunderDue) thunders++;
                if (rain.IsDripDue) drips++;
            }
            return (thunders, drips);
        }

        private static float Average(float[] sound, int start, int count)
        {
            double sum = 0;
            for (int i = start; i < start + count; i++) sum += sound[i] * sound[i];
            return (float)Math.Sqrt(sum / count);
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
