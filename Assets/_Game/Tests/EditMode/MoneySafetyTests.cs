using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Plays carelessly for weeks, pressing everything twice and reloading at random, and checks the money and the guests after every step.</summary>
    public sealed class MoneySafetyTests
    {
        private EconomyValues values;
        private HotelGame game;
        private Random luck;
        private Random rareLuck;
        private List<int> endedDays;
        private int faults;
        private int acFaults;
        private int brokenBookings;
        private int moves;
        private HashSet<int> kept;
        private HashSet<int> cookedMornings;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.BargainChance = 0.33;
            values.OfficeGuestChance = 0.3;
            values.OfficeExtra = 30000;
            values.KeepPriceStayChance = 0.85;
            values.TowelChance = 0.6;
            values.ReturnChance = 0.35;
            values.TipChance = 0.5; // More often than in the game, to test tips well.
            values.FewestDaysBetweenToiletProblems = 1;
            values.MostDaysBetweenToiletProblems = 3;
            values.FanCost = 200000;
            values.FanPriceExtra = 10000;
            values.FanWishChance = 0.5;
            values.FewestDaysBetweenFanFaults = 1;
            values.MostDaysBetweenFanFaults = 2;
            values.MinutesToRepairFan = 120;
            values.TechnicianCost = 25000;
            values.TechnicianMinutes = 60;
            values.PriceStep = 5000;
            values.LowestPriceChange = -20000;
            values.HighestPriceChange = 50000;
            values.HighestTolerance = 30000;
            values.ExpensiveStayChance = 0.35;
            values.RestChance = 0.35;
            values.LongStayChance = 0.15;
            values.RestPercent = 60;
            values.LongStayPercent = 90;
            values.RestMinutes = 180;
            values.WishChance = 0.3;
            values.InsistChance = 0.35;
            values.InvitesPerDay = 3;
            values.InviteChance = 0.5;
            values.InviteChanceWhenTidy = 0.85;
            values.NightsAreQuick = true;
            values.TakesBookings = true;
            values.BookingExtraPercent = 20;
            values.FirstEventDay = 5; // A wedding every nine days, to test bookings well.
            values.DaysBetweenEvents = 3;
            values.BedsAreMadeByHand = true;
            values.CarriesByHand = true;
            values.MinutesToFetchBoxes = 120;
            values.AcCost = 600000;
            values.RoomExtras = new[]
            {
                new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 },
                new RoomExtraValues { kind = RoomExtras.SpringBed, cost = 750000, priceExtra = 20000, starsNeeded = 1 },
                new RoomExtraValues { kind = RoomExtras.PremiumBed, cost = 1500000, priceExtra = 35000, starsNeeded = 2 }
            };
            values.AcPriceExtra = 30000;
            values.Helpers = new[] { new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 2 } };
            values.Troubles = new TroubleValues { roomsNeeded = 2, fewestDays = 0.5f, mostDays = 2, minutesToFix = 90, powerCost = 30000, waterCost = 25000, refund = 15000, quietChance = 0.5f };
            values.Decor = new[]
            {
                new DecorValues { slot = DecorSlot.Garden, cost = 300000, styles = 3, starsNeeded = 1, priceExtra = 5000, tipChance = 0.1f },
                new DecorValues { slot = DecorSlot.Bench, cost = 150000, styles = 3, starsNeeded = 1, patienceMinutes = 30, drinkers = 2, visitorChance = 0.2f }
            };
            values.NewStylePercent = 25;
            values.Restaurant = new[] { new RestaurantValues { cost = 1500000, starsNeeded = 2, guestChance = 0.5f, otherDiners = 2 }, new RestaurantValues { cost = 2200000, starsNeeded = 2, guestChance = 1, otherDiners = 0 } };
            values.MealPrice = 25000;
            values.MealCost = 12000;
            values.DaysBetweenBookings = 4;
            values.AcTechnicianCost = 50000;
            values.AcTechnicianMinutes = 90;
            values.SkillLevels = new[] { 0, 30, 100, 250, 100000 }; // Nobody reaches the end, so all experience can be counted.
            endedDays = new List<int>();
            kept = new HashSet<int>();
            cookedMornings = new HashSet<int>();
            faults = acFaults = brokenBookings = moves = 0;
        }

        private void Use(HotelGame newGame)
        {
            game = newGame;
            game.FanBroke += guest =>
            {
                faults++;
                if (guest.Room.HasAc) acFaults++;
            };
            game.GuestMissed += guest =>
            {
                if (guest.reason == MissedReason.BookingBroken) brokenBookings++;
            };
            game.GuestMoved += (guest, from) => moves++;
            game.DayEnded += (summary, wasSkipping) => endedDays.Add(summary.Day);
        }

        /// <summary>These have their own luck, so adding one doesn't change everything else in the game of each seed.</summary>
        private void PressSomethingRare()
        {
            if (rareLuck.Next(2) == 0) game.MoveDisturbedGuest();
            if (rareLuck.Next(300) == 0) game.BuyRestaurant();
            if (rareLuck.Next(300) == 0) game.Decorate((DecorSlot)rareLuck.Next(2), 1 + rareLuck.Next(3));
        }

        private void PressSomething()
        {
            switch (luck.Next(32))
            {
                case 31:
                    if (luck.Next(4) > 0) game.AcceptBooking(game.Rooms[luck.Next(Math.Max(1, game.BuiltRooms))]);
                    else if (luck.Next(4) == 0) game.DeclineBooking();
                    break;
                case 30:
                    game.Invite();
                    game.FetchBoxes();
                    game.Sweep(luck.Next(3));
                    if (luck.Next(3) == 0) game.SolveTrouble();
                    if (luck.Next(6) == 0) game.AskForQuiet();
                    if (luck.Next(3) == 0) game.GiveRefund();
                    if (luck.Next(20) == 0 && !game.Hire(HelperRole.Receptionist)) game.Dismiss(HelperRole.Receptionist);
                    break;
                case 27:
                    if (luck.Next(4) == 0) game.ChangePrice(game.Rooms[luck.Next(game.Rooms.Count)], luck.Next(3) - 1);
                    if (luck.Next(10) == 0) game.UseUsualPrice(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 28:
                    game.LeavesBecauseOfPrice();
                    game.AnswerWish(luck.Next(2) == 0);
                    if (luck.Next(25) == 0) game.DeclineGuest();
                    break;
                case 29:
                    if (game.GuestAtTable != null && game.MindsPriceOf(game.Rooms[luck.Next(game.Rooms.Count)])) game.AnswerPrice(luck.Next(2) == 0);
                    break;
                case 25:
                    game.UseStorage();
                    game.StartWashing();
                    break;
                case 26:
                    if (luck.Next(4) == 0) game.BuyStorage();
                    break;
                case 0:
                    foreach (Guest guest in game.Guests.ToList()) game.GuestReachesTable(guest);
                    break;
                case 1:
                    if (game.IsGuestDue) game.GuestArrives();
                    break;
                case 2:
                    game.AnswerQuestion();
                    game.WelcomeBack();
                    if (luck.Next(2) == 0) game.SetWishDiscount(luck.Next(2) == 0);
                    if (luck.Next(2) == 0) game.SetMothersDiscount(luck.Next(2) == 0);
                    break;
                case 3:
                    game.AnswerBargain((BargainAnswer)luck.Next(2));
                    break;
                case 4:
                    game.AssignRoom(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 5:
                    game.CollectPayment();
                    break;
                case 6:
                    foreach (Guest guest in game.Guests.ToList()) game.GuestReachesRoom(guest);
                    break;
                case 7:
                    foreach (Guest guest in game.Guests.ToList()) game.GuestIsGone(guest);
                    break;
                case 8:
                    game.TidySheet(game.Rooms[luck.Next(game.Rooms.Count)]);
                    if (luck.Next(4) > 0) break; // Mostly with one tap, below.
                    game.CleanRoom(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 9:
                    game.BringTowel(game.Rooms[luck.Next(game.Rooms.Count)]);
                    if (luck.Next(10) == 0) game.FixToilet();
                    break;
                case 10:
                    if (luck.Next(5) == 0) game.BuyMattress(game.Rooms[luck.Next(game.Rooms.Count)]);
                    else game.BuyBreakfastDisplay();
                    break;
                case 11:
                    Room site = game.Rooms[luck.Next(1, game.Rooms.Count)];
                    if (!game.FinishBuilding(site)) game.StartBuilding(site);
                    game.AskForStar();
                    game.BuyWestLand();
                    if (!game.FinishUpstairs()) game.StartUpstairs();
                    break;
                case 12:
                    if (luck.Next(4) == 0) game.OrderSupplies((StockItem)luck.Next(5), luck.Next(2));
                    break;
                case 13:
                    game.ServeOrders(luck.Next(2) == 0);
                    break;
                case 14:
                    if (luck.Next(5) == 0) game.BuyCanopy();
                    break;
                case 15:
                    if (luck.Next(3) == 0 && !game.HireCleaner() && luck.Next(4) == 0) game.DismissCleaner();
                    break;
                case 16:
                case 17:
                    game.StartCleaning(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 18:
                    game.StartRepair(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 19:
                    if (luck.Next(3) == 0) game.CallTechnician(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 20:
                    if (luck.Next(2) == 0) game.PauseOwnerWork();
                    else game.BuyFan(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 23:
                    game.BuyAc(game.Rooms[luck.Next(game.Rooms.Count)]);
                    game.Buy(game.Rooms[luck.Next(game.Rooms.Count)], UpgradeKind.Bathroom);
                    game.BuyBed(game.Rooms[luck.Next(game.Rooms.Count)]);
                    break;
                case 22:
                    game.PutRoomFirst(luck.Next(8));
                    break;
                case 21:
                    game.StartCooking();
                    break;
                default:
                    game.StartSkipping();
                    break;
            }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(17)]
        [TestCase(8)]
        public void NothingIsEverPaidTwice(int seed)
        {
            luck = new Random(seed);
            rareLuck = new Random(seed + 100);
            Use(new HotelGame(values, luck.NextDouble));
            game.TidyLand();
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            bool isRich = seed % 4 != 0; // A poor player never gets a fan, but has to manage without money.
            if (isRich) game.AddTestMoney(6000000);

            if (seed == 6 || seed == 17) OpenAllRooms();

            int lastDay = isRich ? 60 : 120; // A poor and careless player has few guests, so that game runs longer.
            while (Loop.Goes(game.Clock.Day < lastDay))
            {
                PressSomething();
                PressSomethingRare();
                if (luck.Next(3) == 0) game.PassTime(luck.Next(30));
                if (luck.Next(40) == 0) Reload();
                CheckMoney();
                CheckGuests();
                CheckWork();
                CheckBooking();
            }
            if (seed == 6 || seed == 17)
            {
                Assert.IsTrue(game.Stays.Any(stay => RoomPlan.Of(stay.roomNumber).Site == Site.Upstairs));
                Assert.IsTrue(game.Stays.Any(stay => stay.hadBathroom));
                Assert.IsTrue(game.Stays.Any(stay => stay.bed != RoomExtras.None));
                Assert.Greater(moves, 0);
                Assert.Less(Total(TransactionKind.Decoration), 0);
                Assert.Less(Total(TransactionKind.Restaurant), 0);
                Assert.Less(Total(TransactionKind.MealCost), 0);
                Assert.AreEqual(-Total(TransactionKind.MealCost) * values.MealPrice, Total(TransactionKind.MealSales) * values.MealCost, "Every meal is paid for once.");
                Assert.Less(Total(TransactionKind.Utilities), 0);
                Assert.Less(Total(TransactionKind.ReceptionistWage), 0);
            }
            Assert.Greater(kept.Count, 0, "Some booked guests came.");
            if (isRich) Assert.Greater(faults, 0);
            if (isRich) Assert.IsTrue(game.Rooms.Any(room => room.HasAc));
            Assert.Greater(game.XpOf(Worker.Sari, Skill.Cleaning), 0);
            Assert.Greater(game.XpOf(Worker.Owner, Skill.Cleaning), 0);
            Assert.Greater(game.Stays.Count, 3);
            Assert.IsTrue(game.Stays.Any(stay => stay.tip > 0));
            Assert.Less(Total(TransactionKind.Wage), 0);
            Assert.IsTrue(game.Stock.Orders.Any(order => order.HasArrived));
            CollectionAssert.AreEqual(Enumerable.Range(1, lastDay - 1), endedDays, "Every day ends exactly once.");
        }

        private void OpenAllRooms()
        {
            game.AddTestMoney(52000000); // Enough for the beds too, and the food stall after them.
            SaveData save = game.ToSave();
            save.stars = 2;
            save.upstairsStages = 1; // Then nobody asks how much the guests like the hotel.
            Use(new HotelGame(values, luck.NextDouble, save));
            while (Loop.Goes(game.BuiltRooms < game.Rooms.Count))
            {
                game.BuyWestLand();
                game.StartUpstairs();
                game.FinishUpstairs();
                Room next = game.Rooms.First(room => !room.IsBuilt);
                Assert.IsTrue(game.StartBuilding(next));
                game.FinishBuilding(next);
            }
        }

        /// <summary>Each booking ends in one way only: one payment, one missed guest, or nothing.</summary>
        private void CheckBooking()
        {
            Assert.AreEqual(game.Missed.Count(guest => guest.reason == MissedReason.BookingBroken), brokenBookings);
            if (game.Booking?.state == BookingState.Kept) kept.Add(game.Booking.day);
            if (!game.HasBookedGuest) return;
            Assert.IsTrue(game.Rooms[game.Booking.roomNumber - 1].IsBuilt);
            bool isHere = game.Guests.Any(guest => guest.IsBooked && (guest.State == GuestState.Arriving || guest.State == GuestState.AtTable));
            Assert.IsTrue(isHere || game.IsGuestDue || game.Clock.Day <= game.Booking.day, "Nobody waits past midnight outside.");
            Stay inside = game.Stays.FirstOrDefault(stay => !stay.HasLeft && stay.roomNumber == game.Booking.roomNumber);
            if (inside != null) Assert.Less(inside.checkOutAt, game.BookedArrival, "The room isn't promised twice.");
        }

        /// <summary>Nobody gets stuck, however carelessly the hotel is run.</summary>
        private void CheckGuests()
        {
            Assert.LessOrEqual(game.Guests.Count(guest => guest.State == GuestState.Arriving || guest.State == GuestState.AtTable), 1);
            foreach (Room room in game.Rooms)
            {
                var inside = game.Guests.Where(guest => guest.Room == room && guest.State != GuestState.Leaving).ToList();
                bool isTaken = room.State == RoomState.Reserved || room.State == RoomState.Occupied;
                Assert.AreEqual(isTaken ? 1 : 0, inside.Count, room.State + " room " + room.Number);
                if (isTaken) Assert.AreEqual(room.State == RoomState.Occupied, inside[0].State == GuestState.Staying);
            }
            Assert.AreEqual(game.Stays.Count(stay => !stay.HasLeft),
                game.Guests.Count(guest => guest.State == GuestState.WalkingToRoom || guest.State == GuestState.Staying));
            foreach (Stay stay in game.Stays)
            {
                int nights = HotelGame.NightsOf(stay.length);
                Assert.LessOrEqual(stay.checkOutAt - stay.paidAt, 28 * 60 + Math.Max(0, nights - 1) * 24 * 60, "One payment is for one stay.");
                Assert.Greater(stay.checkOutAt, stay.paidAt);
                if (stay.towelAskedAt == 0) continue;
                int askedAt = GameClock.MinuteOfDayOf(stay.towelAskedAt);
                Assert.IsTrue(askedAt >= 8 * 60 && askedAt < 22 * 60, "Nobody asks for a towel at night.");
            }
        }

        /// <summary>Every finished job gave its experience exactly once, whoever did it, and every fee was paid once.</summary>
        private void CheckWork()
        {
            int dirty = game.Rooms.Count(room => room.State == RoomState.Dirty);
            int cleaned = game.Stays.Count(stay => stay.HasLeft) + moves - dirty;
            Assert.AreEqual(10 * cleaned, game.XpOf(Worker.Owner, Skill.Cleaning) + game.XpOf(Worker.Sari, Skill.Cleaning));

            // An AC gives 30 points or costs 50000, a fan 20 points or 25000. What isn't repaired yet counts for neither.
            var calls = game.Wallet.Transactions.Where(item => item.kind == TransactionKind.Technician).ToList();
            int acCalls = calls.Count(item => item.amount == -values.AcTechnicianCost);
            int fanCalls = calls.Count(item => item.amount == -values.TechnicianCost);
            Assert.AreEqual(calls.Count, acCalls + fanCalls);
            bool isOpen = game.Fans.BrokenRoom > 0 && game.Fans.TechnicianDoneAt == 0;
            bool isAcOpen = isOpen && game.Rooms[game.Fans.BrokenRoom - 1].HasAc;
            int acRepairs = acFaults - acCalls - (isAcOpen ? 1 : 0);
            int fanRepairs = faults - acFaults - fanCalls - (isOpen && !isAcOpen ? 1 : 0);
            Assert.AreEqual(30 * acRepairs + 20 * fanRepairs, game.XpOf(Worker.Owner, Skill.Repair));
            Assert.AreEqual(0, game.XpOf(Worker.Sari, Skill.Repair));
            Assert.AreEqual(-game.Rooms.Count(room => room.HasAc) * values.AcCost, Total(TransactionKind.Ac));
            Assert.AreEqual(-game.Rooms.Count(room => room.Has(RoomExtras.Bathroom)) * 900000, Total(TransactionKind.Bathroom));
            Assert.AreEqual(-game.Rooms.Count(room => room.HasFan) * values.FanCost, Total(TransactionKind.Fan));

            if (game.IsBreakfastCooked) cookedMornings.Add(game.Clock.Day);
            Assert.AreEqual(10 * cookedMornings.Count, game.XpOf(Worker.Owner, Skill.Cooking), "Cooking counts once a day.");
            foreach (Transaction sale in game.Wallet.Transactions.Where(item => item.kind == TransactionKind.BreakfastSales))
            {
                int day = GameClock.DayOf(sale.minute);
                long fromBuSri = sale.amount / values.BreakfastPrice * values.BreakfastCost;
                long paid = game.SummaryOf(day).FoodCost - CostOfDrinksAndMeals(day);
                if (cookedMornings.Contains(day)) Assert.LessOrEqual(paid, fromBuSri, "Cooking never costs more.");
                else Assert.AreEqual(fromBuSri, paid);
            }

            int openJobs = game.Rooms.Count(room => game.JobIn(room) != null);
            int sheetsOnBeds = game.Rooms.Count(room => game.JobIn(room)?.tookSheet ?? false);
            Assert.AreEqual(values.StartingStock + Delivered(StockItem.Sheet), game.SheetsOwned + sheetsOnBeds, "Sheets are washed, never lost or doubled.");
            int soapUsed = values.StartingStock + Delivered(StockItem.Soap) - game.Stock.AmountOf(StockItem.Soap);
            Assert.LessOrEqual(soapUsed, cleaned + openJobs + game.Laundry.LoadsWashed + 2, "One room or one load never takes two soaps.");
            foreach (Room room in game.Rooms)
            {
                if (game.JobIn(room) != null) Assert.AreEqual(RoomState.Dirty, room.State);
                foreach (JobKind kind in new[] { JobKind.StandardRepair, JobKind.MajorRepair })
                {
                    if (game.JobIn(room, kind) != null) Assert.IsTrue(game.CanRepairFan(room) && room.HasAc == (kind == JobKind.MajorRepair));
                }
            }
            if (game.OwnerRoom != null) Assert.AreNotEqual(game.OwnerRoom.Number, game.Cleaner.RoomNumber, "Two workers are never in one room.");
        }

        private long CostOfDrinksAndMeals(int day)
        {
            return -game.Wallet.Transactions.Where(item => (item.kind == TransactionKind.DrinkCost || item.kind == TransactionKind.MealCost) && GameClock.DayOf(item.minute) == day).Sum(item => item.amount);
        }

        private void Reload()
        {
            SaveData save = game.ToSave();
            save.cleanerHired |= luck.Next(2) == 0; // A careless player takes long to reach her level.
            Assert.IsNull(save.FindProblem());
            long balance = game.Wallet.Balance;
            int count = game.Wallet.Transactions.Count;
            var reviews = game.Stays.Select(stay => stay.stars).ToList();
            Use(new HotelGame(values, luck.NextDouble, save));
            Assert.AreEqual(balance, game.Wallet.Balance);
            Assert.AreEqual(count, game.Wallet.Transactions.Count);
            CollectionAssert.AreEqual(reviews, game.Stays.Select(stay => stay.stars));
        }

        private void CheckMoney()
        {
            IReadOnlyList<Transaction> all = game.Wallet.Transactions;
            Assert.GreaterOrEqual(game.Wallet.Balance, 0);
            Assert.AreEqual(0, Total(TransactionKind.Wage) % values.CleanerWage, "Always a whole wage or nothing.");
            Assert.AreEqual(0, Total(TransactionKind.ReceptionistWage) % 25000);
            Assert.AreEqual(Total(TransactionKind.BreakfastSales) / values.BreakfastPrice, game.BreakfastsSold);
            if (game.Cleaner.RoomNumber > 0) Assert.AreEqual(RoomState.Dirty, game.Rooms[game.Cleaner.RoomNumber - 1].State);
            Assert.AreEqual(all.Sum(item => item.amount), game.Wallet.Balance);
            Assert.AreEqual(all.Count, all[all.Count - 1].id, "Ids count up without gaps.");
            Assert.AreEqual(game.Stays.Count, all.Count(item => item.kind == TransactionKind.RoomPayment));
            Assert.AreEqual(game.Stays.Sum(stay => stay.Total), Total(TransactionKind.RoomPayment));
            Assert.AreEqual(game.Stays.Sum(stay => stay.tip), Total(TransactionKind.Tip));
            Assert.LessOrEqual(all.Count(item => item.kind == TransactionKind.BreakfastDisplay), 1);
            foreach (TransactionKind kind in new[] { TransactionKind.BreakfastSales, TransactionKind.BreakfastFood, TransactionKind.Wage, TransactionKind.ReceptionistWage })
            {
                var days = all.Where(item => item.kind == kind).Select(item => GameClock.DayOf(item.minute)).ToList();
                Assert.AreEqual(days.Count, days.Distinct().Count());
            }
            Assert.AreEqual(-game.Stock.Orders.Sum(order => game.Stock.OrderCost(order.item, order.supplier)), Total(TransactionKind.Supplies));
            foreach (StockItem item in new[] { StockItem.Sheet, StockItem.Soap })
            {
                Assert.GreaterOrEqual(game.Stock.AmountOf(item), 0);
                Assert.LessOrEqual(game.Stock.AmountOf(item), values.StartingStock + Delivered(item));
            }
            Assert.LessOrEqual(game.Laundry.InMachine, game.MachineSize);
            foreach (StockItem item in new[] { StockItem.Food, StockItem.Drink }) Assert.GreaterOrEqual(game.Stock.AmountOf(item), 0);
            Assert.LessOrEqual(all.Count(item => item.kind == TransactionKind.Storage), 1);
            Assert.IsTrue(game.Stays.All(stay => stay.HasLeft == stay.stars > 0), "One review for every guest who left.");
        }

        private int Delivered(StockItem item) => game.Stock.Orders.Where(order => order.item == item && order.HasArrived).Sum(order => order.quantity);

        private long Total(TransactionKind kind) => game.Wallet.Transactions.Where(item => item.kind == kind).Sum(item => item.amount);

        [Test]
        public void ManyDaysAtOnceEndOneByOne()
        {
            values.NightsAreQuick = false; // A quick night stops at midnight, and drops the rest of the time.
            luck = new Random(1);
            Use(new HotelGame(values, luck.NextDouble));
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.PassTime(100 * GameClock.MinutesPerDay);
            Assert.AreEqual(101, game.Clock.Day);
            CollectionAssert.AreEqual(Enumerable.Range(1, 100), endedDays);
            Assert.AreEqual(1000000, game.Wallet.Balance, "Nobody was served, so nothing was paid.");
        }

        [Test]
        public void DamagedSavesAreRecognised()
        {
            Assert.IsNotNull(new SaveData().FindProblem(), "No rooms.");
            var save = new SaveData { balance = 5 };
            save.rooms.Add(new RoomSave());
            Assert.IsNull(save.FindProblem(), "A save from version 0.1 has no transactions.");
            save.transactions.Add(new Transaction { id = 1, amount = 4 });
            Assert.IsNotNull(save.FindProblem(), "The money doesn't add up.");
            save.transactions.Add(new Transaction { id = 1, amount = 1 });
            Assert.IsNotNull(save.FindProblem(), "The same id twice.");
            save.transactions[1].id = 2;
            Assert.IsNull(save.FindProblem());
            save.rooms[0].state = (RoomState)99;
            Assert.IsNotNull(save.FindProblem());
        }
    }
}
