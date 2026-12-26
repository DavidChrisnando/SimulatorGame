#if UNITY_EDITOR // TestScene only exists in the Editor.
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The kampung around the hotel is heard by the time of day, and hardly while the game waits.</summary>
    public sealed class AmbienceTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(90000)]
        public IEnumerator TheKampungSoundsOfItsTimeOfDay()
        {
            yield return TestScene.LoadNewGame();
            yield return new WaitForSecondsRealtime(4f);
            var sounds = Object.FindFirstObjectByType<GameSounds>();
            Assert.Greater(sounds.LoopVolume(SoundKind.Day), 0.9f, "Morning.");
            Assert.AreEqual(0f, sounds.LoopVolume(SoundKind.Evening));
            Assert.AreEqual(0f, sounds.LoopVolume(SoundKind.Night));
            // The first one comes after a random pause, which takes longer while the computer is busy.
            float until = Time.realtimeSinceStartup + 25f;
            while (sounds.TimesPlayed(SoundKind.Sparrow) == 0 && Time.realtimeSinceStartup < until) yield return null;
            Assert.Greater(sounds.TimesPlayed(SoundKind.Sparrow), 0, "A sparrow.");
            Assert.AreEqual(0, sounds.TimesPlayed(SoundKind.Gecko));

            Object.FindFirstObjectByType<TitleScreen>().Open();
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(sounds.LoopVolume(SoundKind.Day), Is.InRange(0.01f, 0.25f), "Very soft while the game waits.");
            Time.timeScale = 1f;

            SaveData save = Object.FindFirstObjectByType<HotelDirector>().Game.ToSave();
            save.minute = 23 * 60;
            yield return null;
            SaveFile.Write(save);
            yield return null;
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return new WaitForSecondsRealtime(4f);
            sounds = Object.FindFirstObjectByType<GameSounds>();
            Assert.Greater(sounds.LoopVolume(SoundKind.Night), 0.9f, "Night.");
            Assert.AreEqual(0f, sounds.LoopVolume(SoundKind.Day));
        }
    }
}
#endif
