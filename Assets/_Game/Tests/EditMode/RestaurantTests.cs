using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The food stall behind the canopy, the third star, and the bookings that come from the second star on.</summary>
    public sealed class RestaurantTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double luck;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.StaysBeforeStock = 100;
            values.StaysBeforeToilet = 100;
            values.FanCost = 200000;
            values.AcCost = 600000;
            values.RoomExtras = new[] { new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 } };
            values.Restaurant = new[]
            {
                new RestaurantValues { cost = 1500000, starsNeeded = 2, guestChance = 0.5f, otherDiners = 4 },
                new RestaurantValues { cost = 2200000, starsNeeded = 2, guestChance = 0.7f, otherDiners = 8 },
                new RestaurantValues { cost = 3200000, starsNeeded = 3, guestChance = 0.9f, otherDiners = 14 }
            };
            values.MealPrice = 25000;
            values.MealCost = 12000;
            values.Decor = new[] { new DecorValues { slot = DecorSlot.Parking, cost = 1200000, styles = 3, starsNeeded = 2, priceExtra = 10000 } };
            values.TakesBookings = true;
            values.DaysBetweenBookings = 4;
            luck = 0.7;
            game = new HotelGame(values, () => luck);
            game.TidyLand();
            game.AddTestMoney(60000000);
            Build(1);
            game.OpenBusiness();
            Build(2);
            game.AddTestStays(12);
            game.BuyBreakfastDisplay();
            game.BuyCanopy();
        }

        private void Build(int number)
        {
            Room room = game.Rooms[number - 1];
            while (Loop.Goes(!room.IsBuilt))
            {
                Assert.IsTrue(game.StartBuilding(room));
                game.FinishBuilding(room);
            }
        }

        private void Reload(System.Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => luck, save);
        }

        /// <summary>Continues at this time, on a day without visitors.</summary>
        private void ContinueAt(int day, int hour, int minute, int stars = 2)
        {
            Reload(save =>
            {
                save.stars = stars;
                save.minute = At(day, hour, minute);
                save.plannedDay = day;
                save.visitors.Clear();
            });
        }

        private static long At(int day, int hour, int minute = 0) => GameClock.StartOfDay(day) + hour * 60 + minute;

        private long Total(TransactionKind kind) => game.Wallet.Transactions.Where(item => item.kind == kind).Sum(item => item.amount);

        private void PassUntil(long minute)
        {
            while (Loop.Goes(game.Clock.Minute < minute)) game.PassTime(1);
        }

        [Test]
        public void TheStallGrowsStepByStepWithTheStars()
        {
            Assert.IsFalse(game.IsRestaurantForSale);
            Assert.IsFalse(game.BuyRestaurant());
            Reload(save => save.stars = 2);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.BuyRestaurant());
            Assert.IsTrue(game.BuyRestaurant());
            Assert.AreEqual(before - 3700000, game.Wallet.Balance);
            Assert.IsFalse(game.IsRestaurantForSale, "The last level needs a third star.");
            Reload(save => save.stars = 3);
            Assert.IsTrue(game.BuyRestaurant());
            Assert.IsFalse(game.IsRestaurantForSale);
            Assert.AreEqual(0, game.RestaurantCost);
            Reload();
            Assert.AreEqual(3, game.RestaurantLevel);
        }

        [Test]
        public void TheSecondChoiceStartsWithTheStarsAndIsTheStallBeforeDecoration()
        {
            Assert.IsNull(game.SidePlanBeside(5000000), "Before the first star the rooms need every rupiah.");
            Reload(save => save.stars = 1);
            Assert.IsNull(game.SidePlanBeside(5000000), "Nothing here is for sale with one star.");
            Reload(save => save.stars = 2);
            SidePlan stall = game.SidePlanBeside(500000).Value;
            Assert.IsNull(stall.Decor);
            Assert.AreEqual(1500000, stall.Cost, "The stall counts even when the main goal is cheaper.");
            game.BuyRestaurant();
            game.BuyRestaurant();
            Assert.IsNull(game.SidePlanBeside(1199999), "Decoration isn't a choice when it is dearer.");
            Assert.AreEqual(DecorSlot.Parking, game.SidePlanBeside(1200000).Value.Decor);
            game.Decorate(DecorSlot.Parking, 1);
            Assert.IsNull(game.SidePlanBeside(5000000));
        }

        [Test]
        public void PeopleEatOnceEachEveningAndTheFoodIsPaid()
        {
            ContinueAt(16, 19, 50);
            game.BuyRestaurant();
            Assert.IsTrue(game.IsDinnerTime);
            int sold = 0;
            game.MealsSold += (count, gain) =>
            {
                sold += count;
                Assert.AreEqual(count * 13000, gain);
            };
            PassUntil(At(16, 20, 5));
            Assert.IsFalse(game.IsDinnerTime);
            Assert.That(sold, Is.InRange(3, 6));
            Assert.AreEqual(sold * 25000, Total(TransactionKind.MealSales));
            Assert.AreEqual(-sold * 12000, Total(TransactionKind.MealCost));
            Reload(save => save.minute = At(16, 19, 55));
            PassUntil(At(16, 20, 5));
            Assert.AreEqual(sold * 25000, Total(TransactionKind.MealSales), "Loading an earlier minute sells nothing twice.");
        }

        [Test]
        public void TheEveningCountsAsIncomeOfTheDay()
        {
            ContinueAt(16, 19, 50);
            game.BuyRestaurant();
            PassUntil(At(16, 20, 5));
            var day = new DaySummary(16, game.Wallet.Transactions, game.Stays, game.Missed);
            Assert.AreEqual(Total(TransactionKind.MealSales) + Total(TransactionKind.DrinkSales), day.FoodSales);
            Assert.AreEqual(1500000, day.Purchases);
        }

        [Test]
        public void AnOlderSaveHasNoStall()
        {
            Assert.AreEqual(0, game.RestaurantLevel);
            ContinueAt(16, 19, 50);
            PassUntil(At(16, 20, 5));
            Assert.AreEqual(0, Total(TransactionKind.MealSales));
            SaveData save = game.ToSave();
            save.restaurantLevel = -1;
            Assert.IsNotNull(save.FindProblem());
            Reload(old => old.restaurantLevel = 9);
            Assert.AreEqual(3, game.RestaurantLevel, "A later version may have fewer levels.");
        }

        // The third star

        /// <summary>Eight rooms with everything in them, and two stars.</summary>
        private void BuildBigHotel()
        {
            Reload(save =>
            {
                save.stars = 2;
                save.hasWestLand = true;
                save.hasUpstairs = true;
                save.upstairsStages = 3;
                save.stays.ForEach(stay => stay.stars = 5);
            });
            for (int number = 3; number <= 8; number++) Build(number);
            foreach (Room room in game.Rooms) Assert.IsTrue(game.BuyMattress(room) && game.BuyFan(room) && game.BuyAc(room) && game.Buy(room, UpgradeKind.Bathroom));
        }

        [Test]
        public void TheThirdStarNeedsRoomsFoodAndParking()
        {
            BuildBigHotel();
            Assert.IsTrue(game.IsStarAvailable);
            Assert.AreEqual(new[] { StarNeed.Restaurant, StarNeed.Parking }, game.StarGoals().Where(goal => !goal.IsReached).Select(goal => goal.Need).ToArray());
            Assert.IsNull(game.UpgradeForStar(out _));
            game.BuyRestaurant();
            Assert.IsFalse(game.CanAskForStar);
            game.BuyRestaurant();
            Assert.IsTrue(game.Decorate(DecorSlot.Parking, 1));
            long price = game.RoomPrice(game.Rooms[0]);
            Assert.IsTrue(game.AskForStar());
            Assert.AreEqual(3, game.Stars);
            Assert.AreEqual(price + values.StarPriceExtra, game.RoomPrice(game.Rooms[0]));
            Assert.IsFalse(game.IsStarAvailable, "There is no fourth star yet.");
            Reload();
            Assert.AreEqual(3, game.Stars);
        }

        [Test]
        public void AStarNeedsRoomsThatExistInThisGame()
        {
            values.MoreRoomStages = values.MoreRoomStages.Take(3).ToList();
            Reload(save => { save.stars = 2; save.rooms.RemoveRange(6, 2); });
            Assert.AreEqual(6, game.Rooms.Count);
            Assert.IsFalse(game.IsStarAvailable);
        }

        // More bookings

        [Test]
        public void FromTheSecondStarSomeoneBooksForATripToo()
        {
            ContinueAt(19, 8, 58, stars: 1);
            PassUntil(At(19, 9));
            Assert.IsFalse(game.HasBookingToAnswer);
            ContinueAt(19, 8, 58);
            PassUntil(At(19, 9));
            Assert.IsTrue(game.HasBookingToAnswer);
            Assert.IsFalse(game.IsBookedForWedding);
            Assert.AreEqual(20, game.Booking.day);
        }
    }
}
