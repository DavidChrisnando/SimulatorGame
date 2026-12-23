using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Cooking breakfast before 09.00: it earns more, and nobody loses anything without it.</summary>
    public sealed class CookingTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.FewestMorningBuyers = values.MostMorningBuyers = 4;
            values.ExtraWeekendBuyers = 0;

            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
            game.BuyBreakfastDisplay();
            PassUntil(2, 6);
        }

        private void PassUntil(int day, int hour, int minute = 0)
        {
            game.PassTime(GameClock.StartOfDay(day) + hour * 60 + minute - game.Clock.Minute);
        }

        private void Wait(double seconds)
        {
            for (int i = 0; i < 20; i++) game.PassTime(seconds / 20 * values.MinutesPerSecond);
        }

        private void Reload(Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private int Sold => game.Mornings.Last().buyers;
        private int CookingXp => game.XpOf(Worker.Owner, Skill.Cooking);

        [Test]
        public void ACookedBreakfastCostsLessAndIsMadeOnceADay()
        {
            long shown = 0;
            game.BreakfastSold += (portions, gain) => shown = gain;
            Assert.AreEqual(8, game.CookingSecondsLeft, 0.001);
            Assert.IsTrue(game.StartCooking());
            Assert.IsFalse(game.StartCooking());
            Assert.IsNull(game.OwnerRoom);
            Wait(7.9);
            Assert.IsTrue(game.IsOwnerCooking);
            Wait(0.2);
            Assert.IsTrue(game.IsBreakfastCooked);
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(10, CookingXp);
            Assert.IsFalse(game.StartCooking(), "Once a day.");
            Reload();
            Assert.IsFalse(game.StartCooking());
            game.BreakfastSold += (portions, gain) => shown = gain;

            PassUntil(2, 10);
            Assert.AreEqual(4, Sold);
            Assert.AreEqual(0, game.SummaryOf(2).FoodCost, "The ingredients came with the display.");
            Assert.AreEqual(1, game.Stock.AmountOf(StockItem.Food));
            Assert.AreEqual(4 * 9500, shown);
            Assert.AreEqual(10, CookingXp);
            Assert.IsFalse(game.CanCookBreakfast, "The morning is over.");

            PassUntil(3, 0, 1);
            Assert.IsTrue(game.CanCookBreakfast);
            PassUntil(3, 10);
            Assert.AreEqual(4 * 9000, game.SummaryOf(3).FoodCost, "Without cooking everything goes as before.");
        }

        [Test]
        public void ItIsOnlyOfferedWhileItCanStillBeFinished()
        {
            PassUntil(2, 8, 44); // 8 seconds are 16 game minutes, so this would end at 09.00.
            Assert.IsFalse(game.StartCooking());
            PassUntil(3, 8, 43);
            Assert.IsTrue(game.StartCooking());
            Wait(7);
            Assert.IsTrue(game.CanCookBreakfast, "It stays possible while the owner is busy with it.");
            Wait(1.1);
            Assert.IsTrue(game.IsBreakfastCooked);
        }

        [Test]
        public void WithoutIngredientsThePlayerIsToldAndCanOrder()
        {
            Assert.IsTrue(game.CanOrder(StockItem.Food, 1), "The first order fits next to the ingredients that came with the display.");
            Assert.IsFalse(game.LacksIngredients);
            SaveData save = game.ToSave();
            save.foods = 0;
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsTrue(game.LacksIngredients);
            Assert.IsFalse(game.StartCooking());
            Assert.IsTrue(game.OrderSupplies(StockItem.Food, 1));
        }

        [Test]
        public void HalfDoneCookingIsSavedButNotForTomorrow()
        {
            game.StartCooking();
            Wait(4);
            game.PauseOwnerWork();
            Reload();
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(0.5, game.CookingProgress, 0.001);
            game.StartCooking();
            Wait(2);
            game.PauseOwnerWork();
            PassUntil(2, 9);
            Assert.AreEqual(0, game.CookingProgress);
            Assert.AreEqual(4 * 9000, game.SummaryOf(2).FoodCost, "Too late, so Bu Sri's food is sold.");
            Assert.AreEqual(0, CookingXp);
            PassUntil(3, 6);
            Assert.AreEqual(8, game.CookingSecondsLeft, 0.001);
        }

        [Test]
        public void CookingAtNineStopsWithoutCostingAnything()
        {
            PassUntil(2, 8, 55);
            game.StartCooking();
            PassUntil(2, 9);
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(4, Sold);
            Assert.AreEqual(4 * 9000, game.SummaryOf(2).FoodCost);
        }

        [Test]
        public void TheOwnerCooksOrCleansButNotBoth()
        {
            Reload(save => save.rooms[0].state = RoomState.Dirty);
            game.StartCooking();
            Wait(2);
            Assert.IsTrue(game.StartCleaning(game.Rooms[0]));
            Assert.IsFalse(game.IsOwnerCooking);
            Wait(8.1);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            Assert.AreEqual(0.25, game.CookingProgress, 0.001);
            Assert.AreEqual(0, CookingXp);
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Cleaning));
        }

        [Test]
        public void WithoutADisplayThereIsNothingToCook()
        {
            Reload(save => save.hasBreakfastDisplay = false);
            Assert.IsFalse(game.CanCookBreakfast);
            Assert.IsFalse(game.StartCooking());
        }
    }
}
