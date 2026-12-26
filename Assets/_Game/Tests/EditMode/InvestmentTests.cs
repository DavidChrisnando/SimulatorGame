using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Plays whole weeks with a careful player to compare the first investments, and checks demand and breakfast.</summary>
    public sealed class InvestmentTests
    {
        private const int Week = 7;

        private EconomyValues values;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.StartingStock = 1000; // The player here never orders, and old sheets would spoil the rating.
        }

        private HotelGame OpenHotel(int seed)
        {
            var game = new HotelGame(values, new Random(seed).NextDouble);
            game.AddTestMoney(2000000); // Enough for any one investment.
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            return game;
        }

        /// <summary>A careful player who serves, cleans and brings towels straight away.</summary>
        private static void PlayMinute(HotelGame game)
        {
            game.PassTime(1);
            if (game.IsGuestDue)
            {
                game.GuestReachesTable(game.GuestArrives());
                if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
                else game.AnswerQuestion();
                Guest guest = game.GuestAtTable;
                game.AssignRoom(game.Rooms.First(room => room.State == RoomState.Ready));
                game.CollectPayment();
                game.GuestReachesRoom(guest);
            }
            foreach (Guest guest in game.Guests.Where(guest => guest.State == GuestState.Leaving).ToList()) game.GuestIsGone(guest);
            foreach (Room room in game.Rooms)
            {
                game.BringTowel(room);
                game.CleanRoom(room);
            }
        }

        private static void PlayUntilDay(HotelGame game, int day)
        {
            while (Loop.Goes(game.Clock.Day < day)) PlayMinute(game);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void TheFirstVisitorNeverComesLate(int seed)
        {
            HotelGame game = OpenHotel(seed);
            for (int day = 4; day <= 20; day++)
            {
                PlayUntilDay(game, day);
                PlayMinute(game);
                long first = game.ToSave().visitors.Min();
                Assert.That(GameClock.MinuteOfDayOf(first), Is.InRange(10 * 60, 11 * 60 + 30), "Day " + day);
            }
        }

        [TestCase(18, 54, false, 19, 4)]
        [TestCase(18, 54, true, 19, 4)]
        [TestCase(9, 0, true, 10, 30)]
        public void AnOlderSaveStillGetsAGuestSoonToday(int hour, int minute, bool isSomeonePlanned, int guestHour, int guestMinute)
        {
            HotelGame game = OpenHotel(1);
            PlayUntilDay(game, 6);
            SaveData save = game.ToSave();
            long today = GameClock.StartOfDay(6);
            save.minute = today + hour * 60 + minute;
            save.plannedDay = 6;
            save.visitors.Clear();
            if (isSomeonePlanned) save.visitors.Add(today + 19 * 60 + 50);
            foreach (Stay stay in save.stays.Where(stay => !stay.HasLeft)) stay.leftAt = save.minute - 1;
            foreach (RoomSave room in save.rooms.Where(room => room.state == RoomState.Occupied || room.state == RoomState.Dirty)) room.state = RoomState.Ready;
            save.hasEarlyGuests = false;

            game = new HotelGame(values, () => 0.5, save);
            CollectionAssert.AreEqual(new[] { today + guestHour * 60 + guestMinute }, game.ToSave().visitors);
            SaveData again = game.ToSave();
            again.visitors.Clear();
            game = new HotelGame(values, () => 0.5, again);
            Assert.IsEmpty(game.ToSave().visitors, "Only once, so loading again brings nobody.");
        }

        /// <summary>What a week brings in, without the price of the investment itself.</summary>
        private long WeekWith(Investment? choice, int seed)
        {
            HotelGame game = OpenHotel(seed);
            PlayUntilDay(game, 2);
            if (choice == Investment.Mattress)
            {
                while (Loop.Goes(!game.BuyMattress(game.Rooms[0]))) PlayMinute(game);
            }
            else if (choice == Investment.Breakfast)
            {
                Assert.IsTrue(game.BuyBreakfastDisplay());
            }
            else if (choice == Investment.NextRoom)
            {
                while (Loop.Goes(!game.Rooms[1].IsBuilt))
                {
                    Assert.IsTrue(game.StartBuilding(game.Rooms[1]));
                    game.FinishBuilding(game.Rooms[1]);
                }
            }
            long before = game.Wallet.Balance;
            PlayUntilDay(game, 2 + Week);
            return game.Wallet.Balance - before;
        }

        private long ExtraPerWeek(Investment choice)
        {
            const int games = 20;
            long extra = 0;
            for (int seed = 1; seed <= games; seed++) extra += WeekWith(choice, seed) - WeekWith(null, seed);
            return extra / games;
        }

        private string Compare(out Investment best)
        {
            var all = Enum.GetValues(typeof(Investment)).Cast<Investment>()
                .Select(choice => new { choice, extra = ExtraPerWeek(choice) })
                .OrderByDescending(item => item.extra).ToList();
            best = all[0].choice;
            string result = string.Join(", ", all.Select(item => $"{item.choice} {Rupiah.Format(item.extra)}"));
            TestContext.WriteLine("Extra per week: " + result);
            return result;
        }

        [Test]
        public void WithTheNormalNumbersEveryInvestmentHelps()
        {
            Compare(out _);
            Assert.Greater(ExtraPerWeek(Investment.Mattress), 0);
            Assert.Greater(ExtraPerWeek(Investment.Breakfast), 0);
            Assert.Greater(ExtraPerWeek(Investment.NextRoom), 0);
        }

        [Test]
        public void TheMattressWinsWhenTheStreetIsQuiet()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 1;
            values.ExtraVisitorChance = 0;
            values.FewestMorningBuyers = 0;
            values.MostMorningBuyers = 1;
            values.ExtraWeekendBuyers = 0;
            string result = Compare(out Investment best);
            Assert.AreEqual(Investment.Mattress, best, result);
        }

        [Test]
        public void BreakfastWinsWhenMorningsAreBusyAndFewWantARoom()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 1;
            values.ExtraVisitorChance = 0;
            values.FewestMorningBuyers = 5;
            values.MostMorningBuyers = 8;
            string result = Compare(out Investment best);
            Assert.AreEqual(Investment.Breakfast, best, result);
        }

        [Test]
        public void KamarTwoWinsWhenManyGuestsAreMissed()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 3;
            string result = Compare(out Investment best);
            Assert.AreEqual(Investment.NextRoom, best, result);
        }

        [Test]
        public void TheSameGuestsComeWhateverThePlayerBuys()
        {
            HotelGame plain = OpenHotel(5);
            HotelGame withBreakfast = OpenHotel(5);
            PlayUntilDay(plain, 2);
            PlayUntilDay(withBreakfast, 2);
            withBreakfast.BuyBreakfastDisplay();
            PlayUntilDay(plain, 9);
            PlayUntilDay(withBreakfast, 9);
            CollectionAssert.AreEqual(plain.Mornings.Select(item => item.buyers), withBreakfast.Mornings.Select(item => item.buyers));
            CollectionAssert.AreEqual(plain.Stays.Select(stay => stay.arrivedAt), withBreakfast.Stays.Select(stay => stay.arrivedAt));
            Assert.AreEqual(plain.Missed.Count, withBreakfast.Missed.Count);
        }

        [Test]
        public void BreakfastIsSoldOncePerMorningAndAddsUp()
        {
            HotelGame game = OpenHotel(3);
            Assert.IsFalse(game.BuyBreakfastDisplay(), "The first guest comes first.");
            PlayUntilDay(game, 2);
            Assert.IsTrue(game.BuyBreakfastDisplay());
            Assert.IsFalse(game.BuyBreakfastDisplay());
            while (Loop.Goes(game.Clock.MinuteOfDay < 9 * 60))
            {
                Assert.IsTrue(game.IsBreakfastOut);
                PlayMinute(game);
            }
            Assert.IsFalse(game.IsBreakfastOut);

            game = new HotelGame(values, new Random(1).NextDouble, game.ToSave());
            Assert.IsTrue(game.HasBreakfastDisplay);
            int sold = game.Mornings.Last().buyers;
            Assert.Greater(sold, 0);
            PlayUntilDay(game, 3);
            Assert.AreEqual(sold * 15000, game.Wallet.Transactions.Single(item => item.kind == TransactionKind.BreakfastSales).amount);
            Assert.AreEqual(-sold * 9000, game.Wallet.Transactions.Single(item => item.kind == TransactionKind.BreakfastFood).amount);

            DaySummary day = game.SummaryOf(2);
            Assert.AreEqual(sold * 9000, day.FoodCost);
            Assert.AreEqual(180000, day.Purchases);
            Assert.AreEqual(day.MoneyChange, game.Wallet.Transactions.Where(item => GameClock.DayOf(item.minute) == 2).Sum(item => item.amount));
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        public void ReloadingAroundTheSaleSellsExactlyOnce(int minutesFromSale)
        {
            HotelGame game = OpenHotel(3);
            PlayUntilDay(game, 2);
            game.BuyBreakfastDisplay();
            while (Loop.Goes(game.Clock.MinuteOfDay < 9 * 60 + minutesFromSale)) PlayMinute(game);
            game = new HotelGame(values, new Random(1).NextDouble, game.ToSave());
            while (Loop.Goes(game.Clock.MinuteOfDay < 12 * 60)) PlayMinute(game);
            Assert.AreEqual(1, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.BreakfastSales));
            Assert.AreEqual(1, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.BreakfastFood));
            Assert.AreEqual(1, game.Mornings.Count(morning => morning.day == 2));
        }

        [Test]
        public void BreakfastWorksWithoutAnyMoneyLeft()
        {
            var save = new SaveData { ownsPlot = true, isOpen = true, hadPayingGuest = true, hasBreakfastDisplay = true };
            save.rooms.Add(new RoomSave { state = RoomState.Dirty });
            var game = new HotelGame(values, new Random(1).NextDouble, save);
            Assert.AreEqual(0, game.Wallet.Balance);
            Assert.IsFalse(game.BuyMattress(game.Rooms[0]));
            game.PassTime(120);
            Assert.AreEqual(game.Mornings.Single().buyers * 6000, game.Wallet.Balance);
        }

        [Test]
        public void SavesFromBeforeBreakfastStillLoad()
        {
            HotelGame game = OpenHotel(3);
            PlayUntilDay(game, 4);
            SaveData old = game.ToSave();
            old.hasBreakfastDisplay = false;
            old.demandSeed = 0;
            old.plannedDay = 0;
            old.visitors.Clear();
            old.missed.Clear();
            old.mornings.Clear();
            int stays = old.stays.Count;
            game = new HotelGame(values, new Random(1).NextDouble, old);
            Assert.IsTrue(game.IsBreakfastForSale);
            Assert.AreEqual(4, game.CompareInvestments().Count);
            PlayUntilDay(game, 7);
            Assert.Greater(game.Stays.Count, stays, "Guests keep coming.");
        }

        [Test]
        public void TheCanopySellsDrinksOnceADayAlsoAfterReloading()
        {
            HotelGame game = OpenHotel(3);
            Assert.IsFalse(game.BuyCanopy(), "It is offered from level 2.");
            PlayUntilDay(game, 6);
            Assert.IsTrue(game.BuyCanopy());
            Assert.IsFalse(game.BuyCanopy());
            while (Loop.Goes(game.Clock.MinuteOfDay < 17 * 60)) PlayMinute(game);
            game = new HotelGame(values, new Random(1).NextDouble, game.ToSave());
            Assert.IsTrue(game.HasCanopy);
            PlayUntilDay(game, 7);
            long earned = game.Wallet.Transactions.Single(item => item.kind == TransactionKind.DrinkSales).amount;
            long paid = game.Wallet.Transactions.Single(item => item.kind == TransactionKind.DrinkCost).amount;
            Assert.AreEqual(earned * 2 / 5, -paid, "Rp2.000 of every Rp5.000 goes to the warung.");
            DaySummary day = game.SummaryOf(6);
            Assert.AreEqual(450000, day.Purchases);
            Assert.AreEqual(day.MoneyChange, game.Wallet.Transactions.Where(item => GameClock.DayOf(item.minute) == 6).Sum(item => item.amount));
        }

        [Test]
        public void AGuestWaitsOnTheBenchForADirtyRoom()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 3;
            HotelGame game = OpenHotel(4);
            PlayUntilDay(game, 5);
            Assert.IsTrue(game.BuyCanopy());
            int satDown = 0;
            game.GuestSatDown += () => satDown++;
            while (Loop.Goes(game.Rooms[0].State != RoomState.Dirty)) game.PassTime(1);
            foreach (Guest guest in game.Guests.ToList()) game.GuestIsGone(guest);
            int missedBefore = game.Missed.Count;
            while (Loop.Goes(!game.IsSomeoneOnBench)) game.PassTime(1);
            Assert.AreEqual(missedBefore, game.Missed.Count);
            game.CleanRoom(game.Rooms[0]);
            game.PassTime(11);
            Assert.IsTrue(game.IsGuestDue, "They come to the table once the room is clean.");
            Assert.IsFalse(game.IsSomeoneOnBench);
            Assert.AreEqual(1, satDown);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void NobodyWaitsOnTheBenchAtNight(int seed)
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 4;
            HotelGame game = OpenHotel(seed);
            PlayUntilDay(game, 6);
            Assert.IsTrue(game.BuyCanopy());
            while (Loop.Goes(game.Clock.Day < 20))
            {
                game.PassTime(1);
                foreach (Guest guest in game.Guests.ToList()) game.GuestIsGone(guest);
                int minute = game.Clock.MinuteOfDay;
                if (minute >= 21 * 60 || minute < 10 * 60) Assert.IsFalse(game.IsSomeoneOnBench, GameClock.FormatTime(minute));
            }
            Assert.IsTrue(game.Missed.Any(guest => guest.reason == MissedReason.NotClean));
        }

        [Test]
        public void BuildingStopsTheFastTime()
        {
            HotelGame game = OpenHotel(4);
            PlayUntilDay(game, 6);
            game.AddTestMoney(1000000);
            while (Loop.Goes(!game.StartSkipping())) game.PassTime(1);
            Assert.IsTrue(game.StartBuilding(game.Rooms[1]));
            Assert.IsFalse(game.IsSkipping);
        }

        [Test]
        public void AGuestLeavesWhenTheWaitIsTooLong()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 1;
            values.ExtraVisitorChance = 0;
            HotelGame game = OpenHotel(4);
            PlayUntilDay(game, 6);
            Assert.IsTrue(game.BuyCanopy());
            while (Loop.Goes(game.Rooms[0].State != RoomState.Dirty)) game.PassTime(1);
            while (Loop.Goes(!game.IsSomeoneOnBench)) game.PassTime(1);
            int missedBefore = game.Missed.Count;
            game.PassTime(131);
            Assert.IsFalse(game.IsSomeoneOnBench);
            Assert.AreEqual(missedBefore + 1, game.Missed.Count);
            Assert.AreEqual(MissedReason.NotClean, game.Missed.Last().reason);
        }

        [Test]
        public void CelebrationsAreAnnouncedThreeDaysBeforeAndBringMoreGuests()
        {
            HotelGame game = OpenHotel(3);
            var news = new System.Collections.Generic.List<string>();
            game.EventAnnounced += days => news.Add(game.Clock.Day + ":" + days);
            PlayUntilDay(game, 28);
            CollectionAssert.AreEqual(new[] { "10:3", "13:0", "24:3", "27:0" }, news);
            Assert.AreEqual(41, game.NextEventDay);
            Assert.AreEqual(3, game.NextEventNumber);

            int normal = 0, celebration = 0;
            for (int seed = 1; seed <= 30; seed++)
            {
                HotelGame other = OpenHotel(seed);
                PlayUntilDay(other, 14);
                normal += other.SummaryOf(6).GuestsMissed + other.SummaryOf(6).GuestsPaid;
                celebration += other.SummaryOf(13).GuestsMissed + other.SummaryOf(13).GuestsPaid;
            }
            Assert.Greater(celebration, normal + 30);
        }

        [Test]
        public void EachNewGameKeepsItsOwnStreet()
        {
            values.StreetsDiffer = true;
            var streets = new System.Collections.Generic.HashSet<Street>();
            for (int seed = 1; seed <= 30; seed++)
            {
                HotelGame game = OpenHotel(seed);
                streets.Add(game.Street);
                Assert.AreEqual(game.Street, new HotelGame(values, new Random(99).NextDouble, game.ToSave()).Street);
            }
            CollectionAssert.AreEquivalent(new[] { Street.QuietMornings, Street.BusyMornings, Street.ManyTravellers }, streets);

            SaveData old = OpenHotel(1).ToSave();
            old.street = Street.Ordinary; // What a save from before streets says.
            Assert.AreEqual(Street.Ordinary, new HotelGame(values, new Random(1).NextDouble, old).Street);
        }

        [Test]
        public void MissedGuestsSayWhy()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 3;
            HotelGame game = OpenHotel(4);
            PlayUntilDay(game, 4);
            Assert.IsTrue(game.Missed.Count > 0);
            Assert.IsTrue(game.Missed.All(guest => guest.reason == MissedReason.Full), "A careful player has no dirty rooms.");
            Assert.AreEqual(game.Missed.Count, game.SummaryOf(1).GuestsMissed + game.SummaryOf(2).GuestsMissed + game.SummaryOf(3).GuestsMissed);

            // From here on nobody cleans.
            int before = game.Missed.Count;
            while (Loop.Goes(game.Rooms[0].State != RoomState.Dirty)) game.PassTime(1);
            game.PassTime(2 * GameClock.MinutesPerDay);
            Assert.IsTrue(game.Missed.Skip(before).Any(guest => guest.reason == MissedReason.NotClean));
        }

        [Test]
        public void LoadingDoesNotLoseTheGuestAtTheTable()
        {
            HotelGame game = OpenHotel(6);
            PlayUntilDay(game, 3);
            while (Loop.Goes(!game.IsGuestDue))
            {
                game.PassTime(1);
                if (!game.IsGuestDue) foreach (Room room in game.Rooms) game.CleanRoom(room);
                foreach (Guest guest in game.Guests.Where(guest => guest.State == GuestState.Leaving).ToList()) game.GuestIsGone(guest);
            }
            game.GuestReachesTable(game.GuestArrives());
            game = new HotelGame(values, new Random(1).NextDouble, game.ToSave());
            Assert.AreEqual(0, game.Guests.Count(guest => guest.State == GuestState.AtTable));
            game.PassTime(2);
            Assert.IsTrue(game.IsGuestDue);
        }

        [Test]
        public void TheAdviceUsesOnlyWhatHappened()
        {
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 3;
            HotelGame game = OpenHotel(2);
            PlayUntilDay(game, 5);
            var advice = game.CompareInvestments();
            InvestmentAdvice mattress = advice.Single(item => item.Investment == Investment.Mattress);
            Assert.AreEqual(25000, mattress.GainEach);
            Assert.AreEqual(game.Stays.Count, mattress.Count);
            InvestmentAdvice room = advice.Single(item => item.Investment == Investment.NextRoom);
            Assert.AreEqual(72500, room.GainEach, "Rp75.000 minus soap for the room and the laundry.");
            Assert.AreEqual(game.Missed.Count, room.Count);
            InvestmentAdvice breakfast = advice.Single(item => item.Investment == Investment.Breakfast);
            Assert.AreEqual(6000 * game.Mornings.Sum(item => item.buyers), breakfast.Gain);
            Assert.IsFalse(breakfast.IsOwned);
        }
    }
}
