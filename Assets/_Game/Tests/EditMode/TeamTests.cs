using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The receptionist and the technician, who are hired with the phone.</summary>
    public sealed class TeamTests
    {
        private const long ReceptionistWage = 25000;
        private const long TechnicianWage = 10000;

        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0; // Each test decides who comes.
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.FanCost = 200000;
            values.FanPriceExtra = 10000;
            values.TechnicianCost = 25000;
            values.TechnicianMinutes = 60;
            values.MinutesToRepairFan = 120;
            values.FewestDaysBetweenFanFaults = values.MostDaysBetweenFanFaults = 1;
            values.Helpers = new[]
            {
                new HelperValues { role = HelperRole.Receptionist, wage = ReceptionistWage, roomsNeeded = 2 },
                new HelperValues { role = HelperRole.Technician, wage = TechnicianWage, roomsNeeded = 2 }
            };
            Open(rooms: 2);
        }

        private void Open(int rooms)
        {
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            Build(1);
            game.OpenBusiness();
            if (rooms > 1) Build(2);
            game.AddTestStays(12);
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

        private void PassUntil(int day, int hour, int minute = 0) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 + minute - game.Clock.Minute);

        private void HireAndStart(HelperRole role)
        {
            Assert.IsTrue(game.Hire(role));
            PassUntil(game.Clock.Day + 1, 8, 1);
            Assert.IsTrue(game.IsAtWork(role));
        }

        private Guest GuestAtTable()
        {
            Guest guest = game.GuestArrives();
            Assert.IsNotNull(guest);
            Assert.IsTrue(game.GuestReachesTable(guest));
            return guest;
        }

        [Test]
        public void HelpersNeedEnoughRooms()
        {
            Open(rooms: 1);
            Assert.IsFalse(game.CanHire(HelperRole.Receptionist));
            Assert.IsFalse(game.Hire(HelperRole.Technician));
            Build(2);
            Assert.IsTrue(game.CanHire(HelperRole.Receptionist));
        }

        [Test]
        public void TheWageIsPaidOnceEachMorningAndCountsAsACost()
        {
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            Assert.IsFalse(game.Hire(HelperRole.Receptionist), "Nobody is hired twice.");
            Assert.IsFalse(game.IsPaidToday(HelperRole.Receptionist));
            PassUntil(3, 9);
            var wages = game.Wallet.Transactions.Where(item => item.kind == TransactionKind.ReceptionistWage).ToList();
            CollectionAssert.AreEqual(new[] { -ReceptionistWage, -ReceptionistWage }, wages.Select(item => item.amount));
            Assert.AreEqual(ReceptionistWage, game.SummaryOf(2).WageCost);
            Assert.AreEqual(0, game.SummaryOf(2).Purchases);
        }

        [Test]
        public void WithoutMoneyAHelperStaysHomeAndNothingIsOwed()
        {
            game.Hire(HelperRole.Receptionist);
            SaveData save = game.ToSave();
            save.transactions.Clear();
            save.balance = ReceptionistWage - 1;
            game = new HotelGame(values, () => 0.5, save);
            HelperRole? home = null;
            game.HelperStayedHome += role => home = role;
            PassUntil(2, 9);
            Assert.AreEqual(HelperRole.Receptionist, home);
            Assert.IsFalse(game.IsAtWork(HelperRole.Receptionist));
            Assert.AreEqual(ReceptionistWage - 1, game.Wallet.Balance);
            Assert.IsTrue(game.IsHired(HelperRole.Receptionist), "Tomorrow is another day.");
        }

        [Test]
        public void SomeoneWhoIsDismissedFinishesThePaidDay()
        {
            HireAndStart(HelperRole.Receptionist);
            Assert.IsTrue(game.Dismiss(HelperRole.Receptionist));
            Assert.IsTrue(game.IsAtWork(HelperRole.Receptionist));
            long before = game.Wallet.Balance;
            PassUntil(game.Clock.Day + 1, 9);
            Assert.IsFalse(game.IsAtWork(HelperRole.Receptionist));
            Assert.AreEqual(before, game.Wallet.Balance);
        }

        [Test]
        public void TheReceptionistServesAGuestWhoWaits()
        {
            HireAndStart(HelperRole.Receptionist);
            Guest served = null;
            game.ReceptionistServed += who => served = who;
            Guest guest = GuestAtTable();
            long before = game.Wallet.Balance;
            game.PassTime(20);
            Assert.AreEqual(GuestState.AtTable, guest.State, "The owner gets the first chance.");
            game.PassTime(20);
            Assert.AreEqual(GuestState.WalkingToRoom, guest.State);
            Assert.AreSame(guest, served);
            Assert.AreEqual(before + guest.Stay.Total, game.Wallet.Balance);
            Assert.LessOrEqual(guest.Stay.paidAt - guest.Stay.arrivedAt, 75, "So nobody complains about slow service.");
            Assert.AreEqual(1, game.DoneToday(HelperRole.Receptionist));
        }

        [Test]
        public void AfterEightInTheEveningTheOwnerServes()
        {
            HireAndStart(HelperRole.Receptionist);
            PassUntil(game.Clock.Day, 19, 40);
            Guest guest = GuestAtTable();
            game.PassTime(100);
            Assert.AreEqual(GuestState.AtTable, guest.State);
        }

        [Test]
        public void AGuestWhoBargainsGetsTheDiscountFromTheReceptionist()
        {
            values.BargainChance = 1;
            HireAndStart(HelperRole.Receptionist);
            Guest guest = GuestAtTable();
            Assert.IsTrue(guest.Bargains);
            game.PassTime(40);
            Assert.AreEqual(-values.DiscountAmount, guest.Stay.priceChange);
        }

        [Test]
        public void TheBestRoomHasWhatTheGuestAsksForAndThenEarnsMost()
        {
            values.FanWishChance = 1;
            game.BuyMattress(game.Rooms[0]);
            game.BuyMattress(game.Rooms[1]);
            game.BuyFan(game.Rooms[1]);
            Guest guest = GuestAtTable();
            Assert.IsTrue(guest.WantsFan);
            Assert.AreEqual(2, game.BestRoomFor(guest).Number);
            values.FanWishChance = 0;
        }

        [Test]
        public void TheTechnicianComesByHimselfAndAsksNoFee()
        {
            game.BuyMattress(game.Rooms[0]);
            game.BuyMattress(game.Rooms[1]);
            game.BuyFan(game.Rooms[0]);
            game.BuyFan(game.Rooms[1]);
            HireAndStart(HelperRole.Technician);
            Guest guest = GuestAtTable();
            Assert.IsTrue(game.AnswerQuestion());
            game.AssignRoom(game.Rooms[1]);
            game.CollectPayment();
            game.GuestReachesRoom(guest);
            long before = game.Wallet.Balance;
            game.PassTime(1);
            while (Loop.Goes(game.Fans.BrokenRoom == 0 && game.Clock.MinuteOfDay < 19 * 60)) game.PassTime(1);
            Assert.AreEqual(2, game.Fans.BrokenRoom);
            Assert.Greater(game.Fans.TechnicianDoneAt, 0);
            game.PassTime(values.TechnicianMinutes + 1);
            Assert.AreEqual(0, game.Fans.BrokenRoom);
            Assert.IsFalse(guest.Stay.fanFailed);
            Assert.AreEqual(before, game.Wallet.Balance);
            Assert.AreEqual(1, game.DoneToday(HelperRole.Technician));
        }

        [Test]
        public void TheTeamIsSaved()
        {
            HireAndStart(HelperRole.Technician);
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsTrue(game.IsAtWork(HelperRole.Technician));
            Assert.IsFalse(game.IsHired(HelperRole.Receptionist));

            save.helpers = null; // From before there were helpers.
            Assert.IsNull(save.FindProblem());
            Assert.IsFalse(new HotelGame(values, () => 0.5, save).IsHired(HelperRole.Technician));
        }
    }
}
