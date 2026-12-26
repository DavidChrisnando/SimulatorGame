#if UNITY_EDITOR // TestScene only exists in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The kampung around the hotel is heard by the time of day, and hardly while the game waits.</summary>
    public sealed class AmbienceTest
    {
        private const int RainyDay = 4;

        private float usualRainChance = -1f;
        private HotelGame game;
        private GameSounds sounds;

        private static EconomyConfig Economy => AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset");

        [TearDown]
        public void TearDown()
        {
            if (usualRainChance >= 0f) Economy.rainChance = usualRainChance;
            usualRainChance = -1f;
            TestScene.CleanUp();
        }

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

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator TheRainIsHeardAndTheBirdsWait()
        {
            usualRainChance = Economy.rainChance;
            Economy.rainChance = 1f;
            yield return TestScene.LoadNewGame();
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);

            yield return Continue(13 * 60 + 2);
            Assert.AreEqual(0f, sounds.LoopVolume(SoundKind.Rain), "Still dry.");
            for (int frame = 0; frame < 30; frame++) yield return null; // One sound is made in each.
            Assert.IsTrue(game.PetCat());
            Assert.AreEqual(1, sounds.TimesPlayed(SoundKind.Purr));
            foreach (AudioSource source in sounds.GetComponents<AudioSource>()) Assert.IsFalse(source.ignoreListenerVolume, "The volume button is for every sound.");

            (int from, int until) = FindRain();
            yield return Continue(from - 2);
            yield return WaitFor(() => sounds.LoopVolume(SoundKind.Rain) > 0.8f, "the rain");
            Assert.Less(sounds.LoopVolume(SoundKind.Day), 0.5f);
            Assert.Less(sounds.LoopVolume(SoundKind.Evening), 0.5f);
            Assert.LessOrEqual(sounds.TimesPlayed(SoundKind.Thunder), 2);
            Assert.AreEqual(0, sounds.TimesPlayed(SoundKind.Drip));
            Object.FindFirstObjectByType<TitleScreen>().Open();
            yield return WaitFor(() => sounds.LoopVolume(SoundKind.Rain) < 0.25f, "the soft rain of the title screen");
            for (int frame = 0; frame < 10; frame++) yield return null;
            Assert.Greater(sounds.LoopVolume(SoundKind.Rain), 0.05f, "Very soft, but it goes on.");
            Time.timeScale = 1f;

            yield return Continue(until - 14);
            yield return WaitFor(() => sounds.LoopVolume(SoundKind.Rain) > 0.3f, "the end of the rain");
            yield return WaitFor(() => sounds.TimesPlayed(SoundKind.Drip) > 0, "drops after the rain");
            Assert.IsFalse(game.IsRaining);
            yield return WaitFor(() => sounds.LoopVolume(SoundKind.Rain) <= 0f, "silence");
        }

        /// <summary>Closes the game and continues it on the rainy day, on which nobody comes by themselves.</summary>
        private IEnumerator Continue(int minuteOfDay)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = SaveAt(director.Game, minuteOfDay);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            game = Object.FindFirstObjectByType<HotelDirector>().Game;
            sounds = Object.FindFirstObjectByType<GameSounds>();
        }

        private static SaveData SaveAt(HotelGame game, int minuteOfDay)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(RainyDay) + minuteOfDay;
            save.plannedDay = RainyDay;
            save.visitors.Clear();
            return save;
        }

        /// <summary>The minutes of the day at which the rain begins and at which it is dry again.</summary>
        private (int from, int until) FindRain()
        {
            EconomyValues values = Economy.ToValues();
            int from = 0;
            for (int minute = 13 * 60; minute < GameClock.MinutesPerDay; minute++)
            {
                bool rains = new HotelGame(values, () => 0.5, SaveAt(game, minute)).IsRaining;
                if (rains && from == 0) from = minute;
                if (!rains && from > 0) return (from, minute);
            }
            Assert.Fail("It doesn't rain on day " + RainyDay);
            return (0, 0);
        }

        /// <summary>The limit is generous, because a busy computer needs much longer.</summary>
        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float giveUpAt = Time.realtimeSinceStartup + 60f;
            while (!condition())
            {
                Assert.Less(Time.realtimeSinceStartup, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif
