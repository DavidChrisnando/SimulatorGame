using System.Collections.Generic;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The apps that come on the phone one after the other.</summary>
    public sealed class AppTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            game = new HotelGame(values, () => 0.5);
        }

        private void OpenWithOneRoom()
        {
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
        }

        [Test]
        public void AppsComeWhenTheyHaveSomethingToShow()
        {
            CollectionAssert.AreEqual(new[] { PhoneApp.Money, PhoneApp.Level }, game.Apps);
            Assert.IsFalse(game.HasNewApp, "The first two are nothing new.");
            var added = new List<PhoneApp>();
            game.AppAdded += added.Add;
            OpenWithOneRoom();
            Assert.IsEmpty(added);
            game.AddTestStays(1);
            CollectionAssert.AreEqual(new[] { PhoneApp.Reviews, PhoneApp.Prices }, added);
            game.AddTestStays(2);
            CollectionAssert.AreEqual(new[] { PhoneApp.Reviews, PhoneApp.Prices, PhoneApp.Advice }, added);
            game.AddTestStays(1);
            CollectionAssert.AreEqual(new[] { PhoneApp.Reviews, PhoneApp.Prices, PhoneApp.Advice, PhoneApp.Stock }, added);
            CollectionAssert.AreEqual(new[] { PhoneApp.Money, PhoneApp.Level, PhoneApp.Reviews, PhoneApp.Prices, PhoneApp.Advice, PhoneApp.Stock }, game.Apps);
        }

        [Test]
        public void TheMarkOfANewAppStaysUntilItIsOpened()
        {
            OpenWithOneRoom();
            game.AddTestStays(1);
            Assert.IsTrue(game.IsNewApp(PhoneApp.Prices));
            game.SeeApp(PhoneApp.Prices);
            Assert.IsFalse(game.IsNewApp(PhoneApp.Prices));
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            var before = new List<PhoneApp>(game.Apps);
            game = new HotelGame(values, () => 0.5, save);
            CollectionAssert.AreEqual(before, game.Apps);
            Assert.IsTrue(game.IsNewApp(PhoneApp.Reviews));
            Assert.IsFalse(game.IsNewApp(PhoneApp.Prices));
        }

        [Test]
        public void AnOlderSaveKeepsItsAppsInTheirPlaces()
        {
            OpenWithOneRoom();
            SaveData save = game.ToSave();
            save.apps = null;
            save.unseenApps = null;
            game = new HotelGame(values, () => 0.5, save);
            CollectionAssert.AreEqual(new[] { PhoneApp.Money, PhoneApp.Reviews, PhoneApp.Missed, PhoneApp.Advice, PhoneApp.Level, PhoneApp.Team, PhoneApp.Prices }, game.Apps);
            Assert.IsFalse(game.HasNewApp);
            game.AddTestStays(4);
            Assert.AreEqual(PhoneApp.Stock, game.Apps[7]);
        }
    }
}
