using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Decoration in fixed places: what it costs, what it does, and that nothing ever takes it away.</summary>
    public sealed class DecorTests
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
            values.NewStylePercent = 25;
            values.Decor = new[]
            {
                new DecorValues { slot = DecorSlot.Garden, cost = 300000, styles = 3, starsNeeded = 1, priceExtra = 5000 },
                new DecorValues { slot = DecorSlot.Bench, cost = 150000, styles = 3, starsNeeded = 1, patienceMinutes = 30 },
                new DecorValues { slot = DecorSlot.Lights, cost = 250000, styles = 3, starsNeeded = 1, tipChance = 1 },
                new DecorValues { slot = DecorSlot.Paint, cost = 800000, styles = 4, oldStyles = 1, starsNeeded = 1, priceExtra = 10000 },
                new DecorValues { slot = DecorSlot.Terrace, cost = 400000, styles = 3, starsNeeded = 1, drinkers = 4 },
                new DecorValues { slot = DecorSlot.RoadSign, cost = 350000, styles = 3, starsNeeded = 1, visitorChance = 1 },
                new DecorValues { slot = DecorSlot.Curtains, cost = 600000, styles = 3, starsNeeded = 2, isQuiet = true }
            };
            game = new HotelGame(values, () => 0.5);
            game.TidyLand();
            game.AddTestMoney(10000000);
            foreach (Room room in game.Rooms.Take(2)) Build(room);
        }

        private void Build(Room room)
        {
            while (Loop.Goes(!room.IsBuilt))
            {
                Assert.IsTrue(game.StartBuilding(room));
                game.FinishBuilding(room);
                if (!game.IsOpen) game.OpenBusiness();
            }
        }

        private void Load(Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void ItOpensWithTheFirstStarAndTheCurtainsWithTheSecond()
        {
            Assert.IsFalse(game.HasDecor);
            Assert.IsNull(game.NextDecor);
            Assert.IsFalse(game.Decorate(DecorSlot.Bench, 1));
            Load(save => save.stars = 1);
            Assert.IsTrue(game.HasDecor);
            Assert.AreEqual(DecorSlot.Bench, game.NextDecor.slot, "The cheapest comes first.");
            Assert.IsFalse(game.IsStyleForSale(DecorSlot.Curtains, 1));
            Load(save => save.stars = 2);
            Assert.IsTrue(game.IsStyleForSale(DecorSlot.Curtains, 1));
        }

        [Test]
        public void AnotherStyleIsCheaperAndDoesTheSame()
        {
            Load(save => save.stars = 1);
            long money = game.Wallet.Balance;
            long price = game.RoomPrice(game.Rooms[0]);
            var changed = new List<DecorSlot>();
            game.Decorated += changed.Add;

            Assert.IsTrue(game.Decorate(DecorSlot.Paint, 2));
            Assert.AreEqual(money - 800000, game.Wallet.Balance);
            Assert.AreEqual(price + 10000, game.RoomPrice(game.Rooms[0]));
            Assert.IsFalse(game.Decorate(DecorSlot.Paint, 2), "It is there already.");
            Assert.IsFalse(game.Decorate(DecorSlot.Paint, 5), "There are only four.");
            Assert.IsFalse(game.Decorate(DecorSlot.Paint, 0));

            Assert.IsTrue(game.Decorate(DecorSlot.Paint, 3));
            Assert.AreEqual(money - 800000 - 200000, game.Wallet.Balance);
            Assert.AreEqual(price + 10000, game.RoomPrice(game.Rooms[0]), "A style is only about taste.");
            CollectionAssert.AreEqual(new[] { DecorSlot.Paint, DecorSlot.Paint }, changed);
        }

        [Test]
        public void WithoutEnoughMoneyNothingHappens()
        {
            Load(save =>
            {
                save.stars = 1;
                save.transactions.Clear();
                save.balance = 149999;
            });
            Assert.IsTrue(game.IsStyleForSale(DecorSlot.Bench, 1));
            Assert.IsFalse(game.CanDecorate(DecorSlot.Bench, 1));
            Assert.IsFalse(game.Decorate(DecorSlot.Bench, 1));
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Bench));
        }

        [Test]
        public void BuildingAndLoadingKeepEveryChoice()
        {
            Load(save => save.stars = 1);
            Assert.IsTrue(game.Decorate(DecorSlot.Garden, 3));
            Assert.IsTrue(game.Decorate(DecorSlot.RoadSign, 2));
            Build(game.Rooms[2]);
            Load(save => save.stars = 2);
            Assert.AreEqual(3, game.StyleOf(DecorSlot.Garden));
            Assert.AreEqual(2, game.StyleOf(DecorSlot.RoadSign));
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Bench));
        }

        [Test]
        public void WallsThatWerePaintedCreamStayCream()
        {
            Load(save =>
            {
                save.stars = 1;
                save.decor = new List<int> { 0, 0, 0, 1 }; // Bought when the walls still started in mint.
            });
            Assert.AreEqual(1, game.StyleOf(DecorSlot.Paint));
            Load();
            Assert.AreEqual(1, game.StyleOf(DecorSlot.Paint));
            Assert.AreEqual(200000, game.DecorCost(DecorSlot.Paint), "Another colour costs a part, because the first one is paid.");

            Assert.IsTrue(game.Decorate(DecorSlot.Paint, 4), "Mint is a colour to buy now.");
            Assert.IsFalse(game.IsStyleForSale(DecorSlot.Paint, 1), "Cream is no longer for sale, because every wall starts cream.");
            Assert.IsFalse(game.Decorate(DecorSlot.Paint, 1));
        }

        [Test]
        public void OlderSavesHaveNoneAndAMissingStyleBecomesTheLastOne()
        {
            Load(save =>
            {
                save.stars = 1;
                save.decor = null;
            });
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Garden));
            Load(save => save.decor = new List<int> { 9 });
            Assert.AreEqual(3, game.StyleOf(DecorSlot.Garden));

            SaveData broken = game.ToSave();
            broken.decor[0] = -1;
            Assert.IsNotNull(broken.FindProblem());
        }

        [Test]
        public void GuestsWaitLongerWithABenchAlsoWhenTheReviewIsReadLater()
        {
            const int slowAfter = 75;
            var stay = new Stay { arrivedAt = 100, paidAt = 100 + slowAfter + 20 };
            Assert.IsTrue(GuestOpinion.PointsOf(stay).Any(point => point.Complaint == Complaint.SlowService));
            stay.extraPatience = 30;
            Assert.IsFalse(GuestOpinion.PointsOf(stay).Any(point => point.Complaint == Complaint.SlowService));

            Load(save => save.stars = 1);
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 1;
            game.AddTestStays(12);
            while (Loop.Goes(!game.IsGuestDue)) game.PassTime(1);
            Guest guest = game.GuestArrives();
            long before = game.ServeBefore(guest);
            Assert.IsTrue(game.Decorate(DecorSlot.Bench, 1));
            Assert.AreEqual(before + 30, game.ServeBefore(guest));
        }

        [Test]
        public void TheRoadsideSignBringsVisitorsAndTheTerraceMoreDrinks()
        {
            Load(save => save.stars = 1);
            game.AddTestStays(12);
            Assert.IsTrue(game.BuyCanopy());
            int DrinksOfNextDay()
            {
                int sold = 0;
                void Count(int drinks, long gain) => sold = drinks;
                game.DrinksSold += Count;
                game.PassTime(GameClock.MinutesPerDay);
                game.DrinksSold -= Count;
                return sold;
            }

            values.FewestDrinkers = values.MostDrinkers = 6;
            Assert.AreEqual(6, DrinksOfNextDay());
            Assert.IsTrue(game.Decorate(DecorSlot.Terrace, 1));
            Assert.AreEqual(10, DrinksOfNextDay());

            int came = game.Guests.Count + game.Missed.Count;
            Assert.AreEqual(0, came, "Nobody comes by in this test yet.");
            Assert.IsTrue(game.Decorate(DecorSlot.RoadSign, 1));
            bool isDue = false;
            for (int i = 0; i < 2 * GameClock.MinutesPerDay && !isDue; i++)
            {
                game.PassTime(1);
                isDue = game.IsGuestDue;
            }
            Assert.IsTrue(isDue);
        }

        [Test]
        public void WithCurtainsNobodyIsKeptAwake()
        {
            values.Troubles = new TroubleValues { roomsNeeded = 2, fewestDays = 1, mostDays = 1, minutesToFix = 90 };
            void Expect(int style) => Load(save =>
            {
                save.stars = 2;
                save.decor = new List<int> { 0, 0, 0, 0, 0, 0, style };
                save.minute = GameClock.StartOfDay(5) + 20 * 60;
                save.stays.Clear();
                for (int i = 0; i < 2; i++)
                {
                    save.rooms[i].state = RoomState.Occupied;
                    save.stays.Add(new Stay { number = i + 1, roomNumber = i + 1, guestNumber = i + 1, arrivedAt = save.minute - 60, paidAt = save.minute - 30, checkOutAt = save.minute + 14 * 60, roomPrice = 75000 });
                }
                save.trouble = new TroubleSave { nextAt = save.minute + 1, nextKind = TroubleKind.Noise };
            });

            Expect(0);
            game.PassTime(1);
            Assert.AreEqual(TroubleKind.Noise, game.Trouble.Kind);
            Expect(1);
            game.PassTime(60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
        }

        private void AddFreePlaces()
        {
            values.Decor = values.Decor.Concat(new[]
            {
                new DecorValues { slot = DecorSlot.Yard, styles = 2, starsNeeded = 1 },
                new DecorValues { slot = DecorSlot.Pots, styles = 2, starsNeeded = 1 },
                new DecorValues { slot = DecorSlot.Doorway, styles = 1, starsNeeded = 1 },
                new DecorValues { slot = DecorSlot.Uniform, styles = 1, starsNeeded = 2 },
                new DecorValues { slot = DecorSlot.LongDisplay, styles = 1, starsNeeded = 3 }
            }).ToArray();
        }

        [Test]
        public void WhatIsOnlyForTheLookIsFreeAndNeverComesByItself()
        {
            AddFreePlaces();
            Load();
            Assert.IsFalse(game.Decorate(DecorSlot.Yard, 1), "Not before the first star.");
            Load(save => save.stars = 1);
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Yard));
            Assert.AreEqual(DecorSlot.Bench, game.NextDecor.slot, "The goal doesn't ask for it.");
            Assert.IsTrue(game.HasFreeDecorWithStar(2));
            Load(save => save.stars = 2);
            Assert.IsFalse(game.HasUniforms);

            long money = game.Wallet.Balance;
            long price = game.RoomPrice(game.Rooms[0]);
            int entries = game.ToSave().transactions.Count;
            Assert.IsFalse(game.IsStyleForSale(DecorSlot.Yard, 0), "There is nothing to take away.");
            Assert.IsTrue(game.Decorate(DecorSlot.Yard, 2));
            Assert.IsTrue(game.Decorate(DecorSlot.Uniform, 1));
            Assert.IsTrue(game.HasUniforms);
            Load();
            Assert.AreEqual(2, game.StyleOf(DecorSlot.Yard));
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Pots), "A choice in a newer save stays as it is.");
            Assert.IsTrue(game.Decorate(DecorSlot.Uniform, 0));
            Assert.IsFalse(game.HasUniforms);
            Assert.AreEqual(money, game.Wallet.Balance);
            Assert.AreEqual(price, game.RoomPrice(game.Rooms[0]));
            Assert.AreEqual(entries, game.ToSave().transactions.Count);

            Assert.IsTrue(game.Decorate(DecorSlot.Bench, 1));
            Assert.IsFalse(game.Decorate(DecorSlot.Bench, 0), "What the player paid for can't be lost.");
        }

        [Test]
        public void AnOlderHotelWithStarsKeepsWhatCameByItself()
        {
            AddFreePlaces();
            void LoadOlder(int stars) => Load(save =>
            {
                save.stars = stars;
                save.decor = new List<int> { 3 };
            });
            LoadOlder(0);
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Yard), "A simple hotel stays simple.");
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Doorway));
            LoadOlder(1);
            Assert.AreEqual(2, game.StyleOf(DecorSlot.Yard));
            Assert.AreEqual(1, game.StyleOf(DecorSlot.Pots));
            Assert.IsFalse(game.HasUniforms);
            LoadOlder(3);
            Assert.AreEqual(3, game.StyleOf(DecorSlot.Garden));
            Assert.AreEqual(2, game.StyleOf(DecorSlot.Pots));
            Assert.IsTrue(game.HasUniforms);
            Assert.AreEqual(1, game.StyleOf(DecorSlot.LongDisplay));
        }

        [Test]
        public void ItCountsAsAPurchaseAndNotAsACostOfTheDay()
        {
            Load(save => save.stars = 1);
            long profit = game.SummaryOf(game.Clock.Day).Profit;
            long bought = game.SummaryOf(game.Clock.Day).Purchases;
            Assert.IsTrue(game.Decorate(DecorSlot.Lights, 1));
            Assert.AreEqual(profit, game.SummaryOf(game.Clock.Day).Profit);
            Assert.AreEqual(bought + 250000, game.SummaryOf(game.Clock.Day).Purchases);
        }
    }
}
