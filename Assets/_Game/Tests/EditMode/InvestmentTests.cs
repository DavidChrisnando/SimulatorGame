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
            // The same numbers as Data/EconomyConfig.
            values = new EconomyValues
            {
                StartingCash = 5900000,
                PlotPrice = 50000000,
                DownPayment = 5000000,
                InstalmentPercent = 20,
                FirstRoomCost = 850000,
                SecondRoomCost = 1000000,
                MattressCost = 350000,
                RoomPrice = 75000,
                RoomPriceWithMattress = 100000,
                DiscountAmount = 10000,
                JokeBonus = 5000,
                MinutesBeforeGuestArrives = 8,
                FirstStayMinutes = 50,
                MinutesToBringTowel = 60,
                HighestTip = 25000,
                VisitorsOnWeekday = 1,
                VisitorsAtWeekend = 2,
                ExtraVisitorChance = 0.4,
                BreakfastDisplayCost = 180000,
                BreakfastPrice = 15000,
                BreakfastCost = 9000,
                BreakfastPortions = 10,
                FewestMorningBuyers = 1,
                MostMorningBuyers = 4,
                ExtraWeekendBuyers = 2
            };
        }

        private HotelGame OpenHotel(int seed)
        {
            var game = new HotelGame(values, new Random(seed).NextDouble);
            game.AddTestMoney(2000000); // Enough for any one investment.
            game.BuyPlot();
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
            while (game.Clock.Day < day) PlayMinute(game);
        }

        /// <summary>What a week brings in, without the price of the investment itself.</summary>
        private long WeekWith(Investment? choice, int seed)
        {
            HotelGame game = OpenHotel(seed);
            PlayUntilDay(game, 2);
            if (choice == Investment.Mattress)
            {
                while (!game.BuyMattress(game.Rooms[0])) PlayMinute(game);
            }
            else if (choice == Investment.Breakfast)
            {
                Assert.IsTrue(game.BuyBreakfastDisplay());
            }
            else if (choice == Investment.SecondRoom)
            {
                Assert.IsTrue(game.StartBuilding(game.Rooms[1]));
                game.FinishBuilding(game.Rooms[1]);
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
            Assert.Greater(ExtraPerWeek(Investment.SecondRoom), 0);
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
            Assert.AreEqual(Investment.SecondRoom, best, result);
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
            while (game.Clock.MinuteOfDay < 9 * 60) PlayMinute(game);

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
            while (game.Clock.MinuteOfDay < 9 * 60 + minutesFromSale) PlayMinute(game);
            game = new HotelGame(values, new Random(1).NextDouble, game.ToSave());
            while (game.Clock.MinuteOfDay < 12 * 60) PlayMinute(game);
            Assert.AreEqual(1, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.BreakfastSales));
            Assert.AreEqual(1, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.BreakfastFood));
            Assert.AreEqual(1, game.Mornings.Count(morning => morning.day == 2));
        }

        [Test]
        public void BreakfastWorksWithoutAnyMoneyLeft()
        {
            var save = new SaveData { ownsPlot = true, landDebt = 1000, isOpen = true, hadPayingGuest = true, hasBreakfastDisplay = true };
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
            Assert.AreEqual(3, game.CompareInvestments().Count);
            PlayUntilDay(game, 7);
            Assert.Greater(game.Stays.Count, stays, "Guests keep coming.");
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
            while (game.Rooms[0].State != RoomState.Dirty) game.PassTime(1);
            game.PassTime(2 * GameClock.MinutesPerDay);
            Assert.IsTrue(game.Missed.Skip(before).Any(guest => guest.reason == MissedReason.NotClean));
        }

        [Test]
        public void LoadingDoesNotLoseTheGuestAtTheTable()
        {
            HotelGame game = OpenHotel(6);
            PlayUntilDay(game, 3);
            while (!game.IsGuestDue)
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
            Assert.AreEqual(20000, mattress.GainEach, "Rp25.000 more, minus 20% for the land.");
            Assert.AreEqual(game.Stays.Count, mattress.Count);
            InvestmentAdvice room = advice.Single(item => item.Investment == Investment.SecondRoom);
            Assert.AreEqual(60000, room.GainEach);
            Assert.AreEqual(game.Missed.Count, room.Count);
            InvestmentAdvice breakfast = advice.Single(item => item.Investment == Investment.Breakfast);
            Assert.AreEqual(6000 * game.Mornings.Sum(item => item.buyers), breakfast.Gain);
            Assert.IsFalse(breakfast.IsOwned);
        }
    }
}
