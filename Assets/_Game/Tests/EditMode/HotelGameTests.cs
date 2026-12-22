using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class HotelGameTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double nextRandom;

        private Room Room1 => game.Rooms[0];
        private Room Room2 => game.Rooms[1];

        [SetUp]
        public void SetUp()
        {
            nextRandom = 0.99; // High numbers mean: nobody bargains.
            values = new EconomyValues
            {
                Jobs = TestValues.Jobs,
                SkillLevels = TestValues.SkillLevels,
                CleaningTimeWithoutStock = 1.5,
                MinutesPerSecond = 2,
                ReviewsInRating = 10,
                ReviewsBeforeRatingCounts = 5,
                StartingCash = 5900000,
                PlotPrice = 50000000,
                DownPayment = 5000000,
                InstalmentPercent = 20,
                FirstRoomCost = 850000,
                SecondRoomStages = new long[] { 300000, 350000, 350000 },
                MattressCost = 350000,
                RoomPrice = 75000,
                RoomPriceWithMattress = 100000,
                DiscountAmount = 10000,
                JokeBonus = 5000,
                MinutesBeforeGuestArrives = 8,
                FirstStayMinutes = 50,
                TowelChance = 0, // Tests about towels change these.
                MinutesToBringTowel = 60,
                TipChance = 0,
                ExtraTipChanceForFastTowel = 0,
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
                ExtraWeekendBuyers = 2,
                StaysBeforeStock = 1000, // StockTests covers sheets and soap.
                Suppliers = new SupplierValues[0],
                BargainChance = 0.33,
                KeepPriceStayChance = 0.85,
                JokeStayChance = 0.75
            };
            game = new HotelGame(values, () => nextRandom);
        }

        private void Open()
        {
            Assert.IsTrue(game.BuyPlot());
            Assert.IsTrue(game.StartBuilding(Room1));
            Assert.IsTrue(game.FinishBuilding(Room1));
            Assert.IsTrue(game.OpenBusiness());
        }

        private Guest GuestComesToTable()
        {
            Guest guest = game.GuestArrives();
            Assert.IsNotNull(guest);
            Assert.IsTrue(game.GuestReachesTable(guest));
            return guest;
        }

        private Guest GuestPaysFor(Room room)
        {
            Guest guest = GuestComesToTable();
            Assert.IsTrue(game.AnswerQuestion());
            Assert.IsTrue(game.AssignRoom(room));
            Assert.IsTrue(game.CollectPayment());
            return guest;
        }

        private void GuestStaysAndLeaves(Guest guest)
        {
            Assert.IsTrue(game.GuestReachesRoom(guest));
            Assert.IsTrue(game.GuestFinishesStay(guest));
            Assert.IsTrue(game.GuestIsGone(guest));
        }

        private void ServeAndClean(Room room)
        {
            GuestStaysAndLeaves(GuestPaysFor(room));
            Assert.IsTrue(game.CleanRoom(room));
        }

        [Test]
        public void OpeningHappensInOrderAndLeaves50000()
        {
            Assert.IsFalse(game.StartBuilding(Room1), "The plot comes first.");
            Assert.IsTrue(game.BuyPlot());
            Assert.IsFalse(game.BuyPlot());
            Assert.IsFalse(game.OpenBusiness(), "There is no room yet.");
            Assert.IsFalse(game.IsForSale(Room2), "Room 2 waits until the business is open.");
            Assert.IsTrue(game.StartBuilding(Room1));
            Assert.IsFalse(game.OpenBusiness(), "The room is not finished.");
            Assert.IsTrue(game.FinishBuilding(Room1));
            Assert.IsNull(game.GuestArrives(), "Guests wait for the opening.");
            Assert.IsTrue(game.OpenBusiness());
            Assert.AreEqual(50000, game.Wallet.Balance);
        }

        [Test]
        public void AVisitPaysOnceAndLeavesADirtyRoom()
        {
            Open();
            Guest guest = GuestPaysFor(Room1);
            Assert.AreEqual(110000, game.Wallet.Balance);
            Assert.AreEqual(44985000, game.LandDebt);
            Assert.AreEqual(5015000, game.LandPaid);
            Assert.AreEqual(RoomState.Reserved, Room1.State);
            Assert.IsFalse(game.CollectPayment());

            Assert.IsTrue(game.GuestReachesRoom(guest));
            Assert.AreEqual(RoomState.Occupied, Room1.State);
            Assert.IsTrue(game.GuestFinishesStay(guest));
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            Assert.IsTrue(game.GuestIsGone(guest));
            Assert.AreEqual(0, game.Guests.Count);

            Assert.IsNull(game.GuestArrives(), "Nobody comes while the only room is dirty.");
            Assert.IsTrue(game.CleanRoom(Room1));
            Assert.IsNotNull(game.GuestArrives());
        }

        [Test]
        public void TheBetterMattressRaisesThePrice()
        {
            Open();
            for (int i = 0; i < 5; i++)
            {
                Assert.IsFalse(game.BuyMattress(Room1), "Too expensive after " + i + " guests.");
                ServeAndClean(Room1);
            }
            Assert.IsTrue(game.BuyMattress(Room1));
            Assert.IsFalse(game.BuyMattress(Room1));
            Assert.AreEqual(0, game.Wallet.Balance);
            GuestPaysFor(Room1);
            Assert.AreEqual(80000, game.Wallet.Balance);
        }

        [Test]
        public void TwoRoomsCanBeOccupiedTogether()
        {
            Open();
            long spent = 0;
            for (int stage = 1; stage <= 3; stage++)
            {
                while (!game.CanBuild(Room2)) ServeAndClean(Room1);
                Assert.AreEqual(RoomState.NotBuilt, Room2.State);
                long before = game.Wallet.Balance;
                Assert.IsTrue(game.StartBuilding(Room2));
                Assert.IsFalse(game.StartBuilding(Room2), "One step at a time.");
                spent += before - game.Wallet.Balance;
                Assert.IsTrue(game.FinishBuilding(Room2));
            }
            Assert.AreEqual(1000000, spent);
            Assert.AreEqual(RoomState.Ready, Room2.State);

            Guest first = GuestPaysFor(Room1);
            Guest second = GuestPaysFor(Room2);
            Assert.IsTrue(game.GuestReachesRoom(first));
            Assert.IsTrue(game.GuestReachesRoom(second));
            Assert.IsTrue(game.Rooms.All(room => room.State == RoomState.Occupied));
            Assert.IsNull(game.GuestArrives());
        }

        [TestCase(BargainAnswer.GiveDiscount, 0.99, true, 52000)]
        [TestCase(BargainAnswer.KeepPrice, 0.84, true, 60000)]
        [TestCase(BargainAnswer.KeepPrice, 0.86, false, 0)]
        [TestCase(BargainAnswer.Joke, 0.74, true, 64000)]
        [TestCase(BargainAnswer.Joke, 0.76, false, 0)]
        public void BargainingFollowsTheChances(BargainAnswer answer, double luck, bool stays, long pays)
        {
            Open();
            nextRandom = 0;
            Guest first = GuestComesToTable();
            Assert.IsFalse(first.Bargains, "The first guest is always easy.");
            game.AnswerQuestion();
            game.AssignRoom(Room1);
            game.CollectPayment();
            GuestStaysAndLeaves(first);
            game.CleanRoom(Room1);

            Guest guest = GuestComesToTable();
            Assert.IsTrue(guest.Bargains);
            Assert.IsFalse(game.AssignRoom(Room1), "The guest has not agreed yet.");
            nextRandom = luck;
            Assert.IsTrue(game.AnswerBargain(answer));
            Assert.AreEqual(stays, guest.HasAgreed);

            long before = game.Wallet.Balance;
            Assert.AreEqual(stays, game.AssignRoom(Room1));
            Assert.AreEqual(stays, game.CollectPayment());
            Assert.AreEqual(before + pays, game.Wallet.Balance);
            if (!stays) Assert.IsTrue(game.GuestIsGone(guest));
        }

        [Test]
        public void InstalmentsStopWhenTheLandIsPaidOff()
        {
            values.PlotPrice = values.DownPayment + 20000;
            Open();
            GuestStaysAndLeaves(GuestPaysFor(Room1));
            Assert.AreEqual(5000, game.LandDebt);
            game.CleanRoom(Room1);
            GuestStaysAndLeaves(GuestPaysFor(Room1));
            Assert.AreEqual(0, game.LandDebt);
            Assert.AreEqual(50000 + 60000 + 70000, game.Wallet.Balance);
            game.CleanRoom(Room1);
            GuestPaysFor(Room1);
            Assert.AreEqual(50000 + 60000 + 70000 + 75000, game.Wallet.Balance);
        }

        private void SaveAndLoad() => game = new HotelGame(values, () => nextRandom, game.ToSave());

        [Test]
        public void SavingWhileBuildingGivesAFinishedRoom()
        {
            game.BuyPlot();
            game.StartBuilding(Room1);
            SaveAndLoad();
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(50000, game.Wallet.Balance);
            Assert.AreEqual(45000000, game.LandDebt);
            Assert.IsFalse(game.IsOpen);
            Assert.IsTrue(game.OpenBusiness());
        }

        [Test]
        public void SavingWithAnUnpaidGuestSendsThemAwayWithoutPayment()
        {
            Open();
            GuestComesToTable();
            game.AnswerQuestion();
            game.AssignRoom(Room1);
            nextRandom = 0; // Everyone who may bargain does.
            SaveAndLoad();
            Assert.AreEqual(0, game.Guests.Count);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(50000, game.Wallet.Balance);
            Assert.IsFalse(game.GuestArrives().Bargains, "The first paying guest is still to come, and is always easy.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SavingWithAPaidGuestContinuesTheStayWithoutASecondPayment(bool alreadyInRoom)
        {
            Open();
            Guest guest = GuestPaysFor(Room1);
            if (alreadyInRoom) game.GuestReachesRoom(guest);
            SaveAndLoad();
            Assert.AreEqual(RoomState.Occupied, Room1.State);
            Assert.AreEqual(110000, game.Wallet.Balance);
            Assert.AreEqual(44985000, game.LandDebt);

            guest = game.Guests.Single();
            Assert.IsTrue(game.GuestFinishesStay(guest));
            Assert.AreEqual(110000, game.Wallet.Balance);

            SaveAndLoad();
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            Assert.AreEqual(0, game.Guests.Count);
        }

        [Test]
        public void EveryStageOfKamarTwoSurvivesSaving()
        {
            Open();
            for (int stage = 1; stage <= 3; stage++)
            {
                while (!game.CanBuild(Room2)) ServeAndClean(Room1);
                game.StartBuilding(Room2);
                long balance = game.Wallet.Balance;
                SaveAndLoad(); // While the workers are busy. The step is paid for, so it is done after loading.
                Assert.AreEqual(balance, game.Wallet.Balance);
                Assert.AreEqual(stage < 3 ? RoomState.NotBuilt : RoomState.Ready, Room2.State);
                if (stage == 3) break;
                Assert.AreEqual(stage, Room2.StagesPaid);
                Assert.AreEqual(stage == 1 ? 700000 : 350000, game.SecondRoomCostLeft);
                SaveAndLoad(); // Between two steps.
                Assert.AreEqual(stage, Room2.StagesPaid);
            }
        }

        [Test]
        public void AnOlderSaveKeepsAFinishedKamarTwo()
        {
            Open();
            SaveData save = game.ToSave();
            save.rooms[1].state = RoomState.Ready; // Older saves say nothing about steps.
            save.rooms[1].stagesPaid = 0;
            game = new HotelGame(values, () => 0.99, save);
            Assert.AreEqual(RoomState.Ready, Room2.State);
            Assert.IsFalse(game.IsForSale(Room2));
        }

        [Test]
        public void SavingKeepsTheMattress()
        {
            Open();
            while (!game.CanBuyMattress(Room1)) ServeAndClean(Room1);
            game.BuyMattress(Room1);
            SaveAndLoad();
            Assert.IsTrue(Room1.HasBetterMattress);
            Assert.IsFalse(Room2.HasBetterMattress);
            Assert.AreEqual(RoomState.NotBuilt, Room2.State);
        }

        [Test]
        public void TheClockStartsWhenTheBusinessOpens()
        {
            game.PassTime(100);
            Assert.AreEqual(GameClock.StartMinute, game.Clock.Minute);
            Open();
            for (int i = 0; i < 30; i++) game.PassTime(0.1);
            Assert.AreEqual(GameClock.StartMinute + 3, game.Clock.Minute, 1, "Small steps add up.");
            game.PassTime(GameClock.MinutesPerDay);
            Assert.AreEqual(2, game.Clock.Day);
        }

        [Test]
        public void GuestsArriveOnlyDuringTheDay()
        {
            Open();
            Assert.IsFalse(game.IsGuestDue);
            game.PassTime(10);
            Assert.IsTrue(game.IsGuestDue);
            game.PassTime(GameClock.StartOfDay(1) + 21 * 60 - game.Clock.Minute);
            Assert.IsFalse(game.IsGuestDue, "It is 21.00.");
            game.PassTime(11 * 60);
            Assert.IsTrue(game.IsGuestDue, "It is 08.00 the next day.");
        }

        [Test]
        public void TheFirstGuestRestsAndTheSecondStaysUntilMorning()
        {
            Open();
            game.PassTime(10);
            Guest first = GuestPaysFor(Room1);
            Assert.AreEqual(GameClock.StartMinute + 10, first.ArrivedAt);
            Assert.AreEqual(first.ArrivedAt, first.Stay.paidAt);
            Assert.AreEqual(first.Stay.paidAt + 50, first.Stay.checkOutAt);
            game.GuestReachesRoom(first);
            game.PassTime(49);
            Assert.AreEqual(GuestState.Staying, first.State);
            game.PassTime(1);
            Assert.AreEqual(GuestState.Leaving, first.State);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            game.GuestIsGone(first);
            game.CleanRoom(Room1);

            Guest second = GuestPaysFor(Room1);
            Assert.AreEqual(2, GameClock.DayOf(second.Stay.checkOutAt));
            Assert.That(GameClock.MinuteOfDayOf(second.Stay.checkOutAt), Is.InRange(7 * 60, 10 * 60));
        }

        [Test]
        public void SkippingStopsAtCheckOutAndAtTheNextGuest()
        {
            Assert.IsFalse(game.StartSkipping());
            Open();
            ServeAndClean(Room1);
            Guest guest = GuestPaysFor(Room1);
            Assert.IsFalse(game.StartSkipping(), "The guest is still walking to the room.");
            game.GuestReachesRoom(guest);
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(100000);
            Assert.AreEqual(GameClock.StartOfDay(2), game.Clock.Minute, "The day's summary comes first.");
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(100000);
            Assert.AreEqual(guest.Stay.checkOutAt, game.Clock.Minute);
            Assert.IsFalse(game.IsSkipping);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            game.GuestIsGone(guest);
            Assert.IsFalse(game.CanSkip, "Nothing happens until the room is clean.");

            game.CleanRoom(Room1);
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(100000);
            Assert.IsTrue(game.IsGuestDue);
            Assert.IsFalse(game.IsSkipping);
        }

        [Test]
        public void SavingKeepsTheTimeAndTheCheckOut()
        {
            Open();
            ServeAndClean(Room1);
            Guest guest = GuestPaysFor(Room1);
            game.GuestReachesRoom(guest);
            game.PassTime(300);
            long minute = game.Clock.Minute;
            SaveAndLoad();
            Assert.AreEqual(minute, game.Clock.Minute);
            Assert.AreEqual(guest.ArrivedAt, game.Guests.Single().ArrivedAt);
            Assert.AreEqual(guest.Stay.checkOutAt, game.Guests.Single().Stay.checkOutAt);
        }

        [Test]
        public void SavesFromBeforeTheClockStillLoad()
        {
            var old = new SaveData { balance = 110000, ownsPlot = true, landDebt = 44985000, isOpen = true, hadPayingGuest = true };
            old.rooms.Add(new RoomSave { state = RoomState.Occupied, hasBetterMattress = true });
            old.rooms.Add(new RoomSave { state = RoomState.Ready });
            game = new HotelGame(values, () => nextRandom, old);
            Assert.AreEqual(GameClock.StartMinute, game.Clock.Minute);
            Assert.AreEqual(110000, game.Wallet.Balance);
            game.PassTime(50);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
        }

        /// <summary>Serves the first guest, then brings the second one to the room. The second asks for a towel.</summary>
        private Guest GuestWhoAsksForATowel()
        {
            values.TowelChance = 1;
            Open();
            ServeAndClean(Room1);
            Guest guest = GuestPaysFor(Room1);
            game.GuestReachesRoom(guest);
            Assert.IsFalse(game.IsWaitingForTowel(guest));
            Assert.IsFalse(game.BringTowel(Room1), "Nobody asked yet.");
            game.StartSkipping();
            game.PassTime(100000);
            Assert.IsTrue(game.IsWaitingForTowel(guest), "Skipping stops when a guest asks.");
            Assert.IsFalse(game.CanSkip);
            return guest;
        }

        private static void AssertReview(Stay stay, int stars, Praise praise, Complaint complaint)
        {
            Assert.AreEqual(stars, stay.stars);
            Assert.AreEqual(praise, stay.praise);
            Assert.AreEqual(complaint, stay.complaint);
        }

        [Test]
        public void AFastTowelGivesABetterReviewAndMaybeATip()
        {
            values.ExtraTipChanceForFastTowel = 1;
            Guest guest = GuestWhoAsksForATowel();
            SaveAndLoad();
            guest = game.Guests.Single();
            Assert.IsTrue(game.IsWaitingForTowel(guest), "The request is still there after loading.");
            Assert.IsTrue(game.BringTowel(Room1));
            Assert.IsFalse(game.BringTowel(Room1));

            long before = game.Wallet.Balance;
            nextRandom = 0;
            game.PassTime(2 * GameClock.MinutesPerDay);
            AssertReview(guest.Stay, 4, Praise.FastTowel, Complaint.ThinMattress);
            Assert.AreEqual(2500, guest.Stay.tip, "3% of Rp75.000, rounded to Rp500.");
            Assert.AreEqual(before + 2500, game.Wallet.Balance);
            Assert.AreEqual(3.5, game.Rating, 0.001);
            Assert.AreEqual(2, game.ReviewCount);

            SaveAndLoad();
            Assert.AreEqual(before + 2500, game.Wallet.Balance);
            Assert.AreEqual(4, game.Stays[1].stars);
        }

        [Test]
        public void ALateTowelCostsAStar()
        {
            Guest guest = GuestWhoAsksForATowel();
            game.PassTime(61);
            Assert.IsTrue(game.CanSkip, "It is too late, so the player may skip.");
            Assert.IsTrue(game.BringTowel(Room1));
            game.PassTime(2 * GameClock.MinutesPerDay);
            AssertReview(guest.Stay, 2, Praise.Clean, Complaint.LateTowel);
        }

        [Test]
        public void AForgottenTowelCostsTwoStarsAndTheTip()
        {
            values.TipChance = 1;
            Guest guest = GuestWhoAsksForATowel();
            game.PassTime(2 * GameClock.MinutesPerDay);
            AssertReview(guest.Stay, 1, Praise.Clean, Complaint.NoTowel);
            Assert.AreEqual(0, guest.Stay.tip);
        }

        [Test]
        public void SlowServiceCostsAStar()
        {
            Open();
            Guest guest = GuestComesToTable();
            game.PassTime(76);
            game.AnswerQuestion();
            game.AssignRoom(Room1);
            game.CollectPayment();
            GuestStaysAndLeaves(guest);
            AssertReview(guest.Stay, 2, Praise.Clean, Complaint.SlowService);
        }

        [Test]
        public void TheBetterMattressGivesABetterReview()
        {
            Open();
            while (!game.CanBuyMattress(Room1)) ServeAndClean(Room1);
            game.BuyMattress(Room1);
            Guest guest = GuestPaysFor(Room1);
            GuestStaysAndLeaves(guest);
            AssertReview(guest.Stay, 4, Praise.SoftMattress, Complaint.None);
        }

        [Test]
        public void TheDaySummaryAddsUpAndComesOnce()
        {
            var summaries = new System.Collections.Generic.List<DaySummary>();
            game.DayEnded += (summary, wasSkipping) => summaries.Add(summary);
            Open();
            ServeAndClean(Room1);
            game.PassTime(GameClock.MinutesPerDay);
            DaySummary day = summaries.Single();
            Assert.AreEqual(1, day.Day);
            Assert.AreEqual(75000, day.Income);
            Assert.AreEqual(15000, day.Instalments);
            Assert.AreEqual(5850000, day.Purchases);
            Assert.AreEqual(1, day.GuestsPaid);
            Assert.AreEqual(game.Wallet.Balance - values.StartingCash, day.MoneyChange);

            SaveAndLoad();
            Assert.AreEqual(75000, game.SummaryOf(1).Income);
            Assert.AreEqual(0, game.SummaryOf(2).Income);
        }

        [TestCase(4.25, "4,3")]
        [TestCase(5, "5,0")]
        [TestCase(3.96, "4,0")]
        public void RatingsUseAComma(double rating, string expected)
        {
            Assert.AreEqual(expected, GameTexts.OneDecimal(rating));
        }

        [Test]
        public void EveryGuestHasAName()
        {
            var texts = new GameTexts("guest.name.1 = Bu Ratih\nguest.name.2 = Pak Darto");
            Assert.AreEqual("Bu Ratih", texts.GuestName(0));
            Assert.AreEqual("Pak Darto", texts.GuestName(7));
        }

        [Test]
        public void TheClockIsWrittenTheIndonesianWay()
        {
            var texts = new GameTexts("clock = {0}, Hari {1} \u00b7 {2}\nday.6 = Sabtu\nday.1 = Senin");
            Assert.AreEqual("Sabtu, Hari 6 \u00b7 16.20", texts.DayAndTime(GameClock.StartOfDay(6) + 16 * 60 + 20));
            Assert.AreEqual("Senin, Hari 8 \u00b7 00.05", texts.DayAndTime(GameClock.StartOfDay(8) + 5));
        }

        [Test]
        public void TransactionsAddUpToTheBalanceAndHaveUniqueIds()
        {
            Open();
            while (!game.CanBuyMattress(Room1)) ServeAndClean(Room1);
            game.BuyMattress(Room1);
            SaveAndLoad();
            GuestPaysFor(Room1);
            var all = game.Wallet.Transactions;
            Assert.AreEqual(game.Wallet.Balance, all.Sum(item => item.amount));
            Assert.AreEqual(all.Count, all.Select(item => item.id).Distinct().Count());
            Assert.AreEqual(values.StartingCash, all[0].amount);
            Assert.AreEqual(-values.MattressCost, all.Single(item => item.kind == TransactionKind.Mattress).amount);
        }

        [Test]
        public void AStayIsPaidOnlyOnce()
        {
            var wallet = new Wallet(1000, new GameClock(0));
            Assert.IsTrue(wallet.TryEarn(500, TransactionKind.RoomPayment, 1, 1));
            Assert.IsFalse(wallet.TryEarn(500, TransactionKind.RoomPayment, 1, 1), "The same stay again.");
            Assert.IsTrue(wallet.TryEarn(500, TransactionKind.RoomPayment, 1, 2));
            Assert.IsFalse(wallet.TrySpend(9000, TransactionKind.Mattress));
            wallet = new Wallet(wallet.Transactions.ToList(), new GameClock(0));
            Assert.AreEqual(2000, wallet.Balance);
            Assert.IsFalse(wallet.TryEarn(500, TransactionKind.RoomPayment, 1, 2), "The same stay after loading.");
        }

        [Test]
        public void AReceiptKeepsWhatReallyHappened()
        {
            Open();
            ServeAndClean(Room1);
            nextRandom = 0;
            Guest guest = GuestComesToTable();
            nextRandom = 0.99;
            game.AnswerBargain(BargainAnswer.GiveDiscount);
            game.AssignRoom(Room1);
            game.CollectPayment();
            game.GuestReachesRoom(guest);
            long paidAt = game.Clock.Minute;
            game.PassTime(60);
            SaveAndLoad();
            Assert.IsFalse(game.Stays[1].HasLeft);

            game.PassTime(2 * GameClock.MinutesPerDay);
            Assert.IsTrue(game.CleanRoom(Room1));
            while (!game.CanBuyMattress(Room1)) ServeAndClean(Room1);
            game.BuyMattress(Room1);
            Stay stay = game.Stays[1];
            Assert.AreEqual("HJ-00002", stay.ReceiptNumber);
            Assert.AreEqual(75000, stay.roomPrice, "A later price doesn't change an old receipt.");
            Assert.AreEqual(-10000, stay.priceChange);
            Assert.AreEqual(65000, stay.Total);
            Assert.AreEqual(paidAt, stay.paidAt);
            Assert.AreEqual(stay.checkOutAt, stay.leftAt);
            Assert.AreEqual(65000, game.Wallet.Transactions.Single(item =>
                item.stayNumber == 2 && item.kind == TransactionKind.RoomPayment).amount);
        }

        [TestCase(0, "Rp0")]
        [TestCase(500, "Rp500")]
        [TestCase(75000, "Rp75.000")]
        [TestCase(1500000, "Rp1.500.000")]
        [TestCase(-25000, "-Rp25.000")]
        public void RupiahUsesDots(long amount, string expected)
        {
            Assert.AreEqual(expected, Rupiah.Format(amount));
        }

        [Test]
        public void TextsReadIdsNewLinesAndValues()
        {
            var texts = new GameTexts("# note\n\nroom.name = Kamar {0}\nplot.offer = A = B\\nC\n");
            Assert.AreEqual("Kamar 2", texts.Get("room.name", 2));
            Assert.AreEqual("A = B\nC", texts.Get("plot.offer"));
            Assert.AreEqual("[nothing]", texts.Get("nothing"));
        }
    }
}
