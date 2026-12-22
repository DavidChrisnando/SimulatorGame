using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class BreakfastOrderTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.TipChance = 0;
            values.ExtraTipChanceForBreakfast = 1;
            game = new HotelGame(values, () => 0.5, SaveWithGuests(2));
        }

        /// <summary>Six in the morning of day 8 at level 2, with guests who came yesterday.</summary>
        private static SaveData SaveWithGuests(int count)
        {
            var save = new SaveData
            {
                minute = GameClock.StartOfDay(8) + 6 * 60, balance = 100000, ownsPlot = true, landDebt = 1000000,
                isOpen = true, hadPayingGuest = true, hasBreakfastDisplay = true, demandSeed = 5
            };
            for (int i = 1; i <= 4; i++) save.stays.Add(new Stay { number = i, roomNumber = 1, paidAt = i, leftAt = i + 1, stars = 3 });
            for (int room = 1; room <= 2; room++)
            {
                save.rooms.Add(new RoomSave { state = room <= count ? RoomState.Occupied : RoomState.Ready });
                if (room > count) continue;
                save.stays.Add(new Stay
                {
                    number = 10 + room, roomNumber = room, guestNumber = room, roomPrice = 75000,
                    arrivedAt = GameClock.StartOfDay(7) + 12 * 60, paidAt = GameClock.StartOfDay(7) + 12 * 60, checkOutAt = GameClock.StartOfDay(8) + 10 * 60
                });
            }
            return save;
        }

        [Test]
        public void TheTraysAreClearAndStayTheSame()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var orders = new BreakfastOrders(new Guest[0], seed);
                Assert.AreNotEqual(orders.Food[0], orders.Food[1]);
                Assert.AreNotEqual(orders.Drinks[0], orders.Drinks[1]);
                Assert.IsTrue(orders.Food.Concat(orders.Drinks).All(kind => kind >= 1 && kind <= BreakfastOrders.Kinds));
                var pieces = Enumerable.Range(0, 4).Select(piece => orders.TrayOf(piece) + ":" + orders.IsDrink(piece)).ToList();
                Assert.AreEqual(4, pieces.Distinct().Count(), "Each tray gets one food and one drink.");
            }
            BreakfastOrders first = game.TodaysOrders();
            BreakfastOrders again = game.TodaysOrders();
            Assert.AreEqual(2, first.Guests.Count);
            CollectionAssert.AreEqual(first.Food, again.Food);
            CollectionAssert.AreEqual(first.Drinks, again.Drinks);
        }

        [Test]
        public void ServingPersonallyOnlyAddsATipChance()
        {
            Assert.IsTrue(game.CanServeOrders);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.ServeOrders(true));
            Assert.AreEqual(before, game.Wallet.Balance);
            Assert.IsFalse(game.ServeOrders(true), "Only once a day.");
            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.IsFalse(game.CanServeOrders, "Loading doesn't bring it back.");
            game.PassTime(4 * 60);
            Assert.IsTrue(game.Stays.Skip(4).All(stay => stay.HasLeft && stay.tip > 0 && stay.stars == 3));
        }

        [Test]
        public void TheUsualWayCostsNothingAndSellsTheSame()
        {
            Assert.IsTrue(game.ServeOrders(false));
            Assert.IsFalse(game.CanServeOrders);
            Assert.AreEqual(0, game.OrdersServed);
            game.PassTime(4 * 60);
            long sold = game.Wallet.Transactions.Where(item => item.kind == TransactionKind.BreakfastSales).Sum(item => item.amount);
            Assert.IsTrue(game.Stays.All(stay => stay.tip == 0));

            var ignoring = new HotelGame(values, () => 0.5, SaveWithGuests(2));
            ignoring.PassTime(4 * 60);
            Assert.AreEqual(sold, ignoring.Wallet.Transactions.Where(item => item.kind == TransactionKind.BreakfastSales).Sum(item => item.amount));
            Assert.IsFalse(ignoring.CanServeOrders, "Breakfast is over.");
        }

        [Test]
        public void ItNeedsAGuestWhoSleptHereAndLevelTwo()
        {
            game = new HotelGame(values, () => 0.5, SaveWithGuests(0));
            Assert.IsFalse(game.CanServeOrders);
            SaveData save = SaveWithGuests(1);
            Assert.IsTrue(new HotelGame(values, () => 0.5, save).CanServeOrders);
            save.stays.RemoveAll(stay => stay.HasLeft);
            Assert.IsFalse(new HotelGame(values, () => 0.5, save).CanServeOrders);
        }

        [TestCase(-1, TestName = "PayingAt2359IsOneNight")]
        [TestCase(2, TestName = "PayingAt0002IsTheSameNight")]
        public void AGuestWhoPaysAroundMidnightGetsOneBreakfast(int minutesAfterMidnight)
        {
            // Nobody else is in, so every extra portion is for this guest.
            SaveData save = SaveWithGuests(1);
            Stay stay = save.stays.Last();
            stay.paidAt = GameClock.StartOfDay(8) + minutesAfterMidnight;
            save.plannedDay = 8;
            game = new HotelGame(values, () => 0.5, save);
            var empty = new HotelGame(values, () => 0.5, EmptyLike(save));
            Assert.IsTrue(game.CanServeOrders);
            Assert.AreEqual(1, game.TodaysOrders().Guests.Count);
            game.PassTime(4 * 60);
            empty.PassTime(4 * 60);
            Assert.AreEqual(empty.BreakfastsSold + 1, game.BreakfastsSold);

            // The next morning this guest is gone.
            Assert.IsTrue(game.Stays.Last().HasLeft);
            Assert.IsFalse(game.Stays.Last().SleptUntil(9));
            game.PassTime(23 * 60);
            empty.PassTime(23 * 60);
            Assert.AreEqual(empty.BreakfastsSold + 1, game.BreakfastsSold);
        }

        private static SaveData EmptyLike(SaveData save)
        {
            SaveData empty = SaveWithGuests(0);
            empty.plannedDay = save.plannedDay;
            return empty;
        }

        [Test]
        public void OnlyANightCountsForBreakfast()
        {
            long morning = GameClock.StartOfDay(8);
            var rest = new Stay { paidAt = morning + 8 * 60, checkOutAt = morning + 10 * 60 };
            Assert.IsFalse(rest.SleptUntil(8), "Someone who rests in the morning didn't sleep here.");
            Assert.IsFalse(rest.SleptUntil(9));
            var night = new Stay { paidAt = morning - 60, checkOutAt = morning + 9 * 60 };
            CollectionAssert.AreEqual(new[] { 8 }, Enumerable.Range(6, 5).Where(night.SleptUntil));
        }

        [Test]
        public void ThreeSuccessesUnlockTheQuickFinish()
        {
            SaveData save = SaveWithGuests(1);
            save.breakfastOrders = 2;
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsFalse(game.CanServeOrdersQuickly);
            game.ServeOrders(true);
            Assert.IsTrue(game.CanServeOrdersQuickly);
        }
    }
}
