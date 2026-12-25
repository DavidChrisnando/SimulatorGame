using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class SoundTests
    {
        [Test]
        public void EverySoundCanBeHeardAndNeverClicks()
        {
            foreach (SoundKind kind in Enum.GetValues(typeof(SoundKind)))
            {
                float[] sound = SoundMaker.Make(kind);
                float loudest = sound.Max(Math.Abs);
                Assert.Greater(loudest, 0.1f, kind + " is too soft.");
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
            foreach (SoundKind kind in Enum.GetValues(typeof(SoundKind)))
            {
                foreach (SoundKind other in Enum.GetValues(typeof(SoundKind)))
                {
                    if (kind < other) Assert.IsFalse(SoundMaker.Make(kind).SequenceEqual(SoundMaker.Make(other)), $"{kind} is the same as {other}.");
                }
            }
        }
    }
}
