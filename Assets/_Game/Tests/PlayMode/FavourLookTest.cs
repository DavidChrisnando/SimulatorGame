#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>Pak RT waits at the gate with his evening request, also after loading, and goes home after the answer.</summary>
    public sealed class FavourLookTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator PakRtWaitsAtTheGateUntilHeHasAnAnswer()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);

            yield return Continue(save => SetTime(save, 2, 19 * 60 + 28));
            Assert.IsNull(GameObject.Find("Pak RT body"), "He is at home.");
            PakRtSpot pakRt = Object.FindFirstObjectByType<PakRtSpot>();
            yield return WaitFor(() => pakRt.ActionLabel != "", 15f, "Pak RT to come");

            // The game closes while he waits, and nothing calls him again after loading.
            yield return Continue(_ => { });
            pakRt = Object.FindFirstObjectByType<PakRtSpot>();
            yield return WaitFor(() => pakRt.ActionLabel != "", 10f, "Pak RT to come after loading");
            yield return new WaitForSeconds(12f); // Longer than he stays with news.
            Assert.AreEqual("Bicara", pakRt.ActionLabel, "He stays until he has an answer.");

            var director = Object.FindFirstObjectByType<HotelDirector>();
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            game = director.Game;
            int soaps = game.Stock.AmountOf(StockItem.Soap);
            pakRt.Act();
            Assert.AreEqual(director.Texts.Get("favour.ask.1"), WordsOf("Talk words"));
            panel.Choose(0);
            Assert.AreEqual(soaps - 1, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(director.Texts.Get("favour.thanks"), WordsOf("Talk words"));
            panel.Choose(0);
            Assert.IsFalse(panel.IsOpen);
            yield return null;
            Assert.AreEqual("", pakRt.ActionLabel);
            yield return WaitFor(() => GameObject.Find("Pak RT body") == null, 10f, "Pak RT to go home");

            // Two days later he asks for paper, and there is none.
            yield return Continue(save =>
            {
                SetTime(save, 4, 19 * 60 + 28);
                save.papers = 0;
            });
            pakRt = Object.FindFirstObjectByType<PakRtSpot>();
            director = Object.FindFirstObjectByType<HotelDirector>();
            panel = Object.FindFirstObjectByType<ChoicePanel>();
            yield return WaitFor(() => pakRt.ActionLabel != "", 15f, "Pak RT to come again");
            pakRt.Act();
            Assert.AreEqual(director.Texts.Get("favour.ask.2"), WordsOf("Talk words"));
            var give = GameObject.Find("Choice 1").GetComponent<Button>();
            Assert.IsFalse(give.interactable);
            Assert.AreEqual(director.Texts.Get("favour.none"), give.GetComponentInChildren<Text>().text);
            panel.Choose(1);
            Assert.IsFalse(director.Game.IsFavourAsked);
            Assert.AreEqual(director.Texts.Get("favour.understands"), WordsOf("Talk words"));
            panel.Choose(0);
            yield return WaitFor(() => GameObject.Find("Pak RT body") == null, 10f, "Pak RT to go home again");
        }

        private static string WordsOf(string name) => GameObject.Find(name).GetComponent<Text>().text;

        /// <summary>On a day on which nobody comes by themselves.</summary>
        private static void SetTime(SaveData save, int day, int minuteOfDay)
        {
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
        }

        /// <summary>Closes the game and continues it, with this change in the save.</summary>
        private static IEnumerator Continue(Action<SaveData> change)
        {
            yield return null; // Saving happens at the end of the frame.
            var director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            change(save);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds, string what)
        {
            float giveUpAt = Time.time + seconds;
            while (!condition())
            {
                Assert.Less(Time.time, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif
