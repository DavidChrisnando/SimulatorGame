using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The fan: buying it, a guest who asks for one, and a fault that costs time or money.</summary>
    public sealed class FanTests
    {
        private EconomyValues values;
        private HotelGame game;

        private Room Room1 => game.Rooms[0];

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.Jobs = TestValues.JobsWithSlowCleaning;
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.TowelChance = values.TipChance = 0;
            values.MostDaysBetweenToiletProblems = 0;
            values.BargainChance = 0;
            values.FanCost = 200000;
            values.FanPriceExtra = 10000;
            values.FanWishChance = 1;
            values.FewestDaysBetweenFanFaults = values.MostDaysBetweenFanFaults = 1;
            values.MinutesToRepairFan = 120;
            values.TechnicianCost = 25000;
            values.TechnicianMinutes = 60;
            values.AcCost = 600000;
            values.AcPriceExtra = 30000;
            values.AcTechnicianCost = 50000;
            values.AcTechnicianMinutes = 90;

            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(Room1);
            game.FinishBuilding(Room1);
            game.OpenBusiness();
        }

        private void Reload(Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private Guest GuestAtTable()
        {
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            return guest;
        }

        private Guest LetIn(Guest guest)
        {
            if (!guest.HasAgreed) Assert.IsTrue(game.AnswerQuestion());
            Assert.IsTrue(game.AssignRoom(Room1));
            Assert.IsTrue(game.CollectPayment());
            game.GuestReachesRoom(guest);
            return guest;
        }

        /// <summary>A guest sleeps in Kamar 1, and the next day the fan breaks.</summary>
        private Guest GuestWithBrokenFan(bool withAc = false)
        {
            game.BuyMattress(Room1);
            game.BuyFan(Room1);
            if (withAc) Assert.IsTrue(game.BuyAc(Room1));
            Guest guest = LetIn(GuestAtTable());
            guest.Stay.checkOutAt = game.Clock.Minute + 3 * GameClock.MinutesPerDay;
            for (int i = 0; i < 2 * GameClock.MinutesPerDay && game.Fans.BrokenRoom == 0; i++) game.PassTime(1);
            Assert.IsTrue(game.IsFanBroken(Room1));
            return guest;
        }

        private void Wait(double seconds)
        {
            for (int i = 0; i < 20; i++) game.PassTime(seconds / 20 * values.MinutesPerSecond);
        }

        [Test]
        public void TheFanComesAfterTheMattressAndIsPaidOnce()
        {
            Assert.IsFalse(game.IsFanForSale(Room1));
            game.BuyMattress(Room1);
            long before = game.Wallet.Balance;
            long price = game.RoomPrice(Room1);
            Assert.IsTrue(game.BuyFan(Room1));
            Assert.IsFalse(game.BuyFan(Room1));
            Assert.AreEqual(before - 200000, game.Wallet.Balance);
            Assert.AreEqual(price + 10000, game.RoomPrice(Room1));
            Reload();
            Assert.IsTrue(game.HasWorkingFan(Room1));
        }

        [Test]
        public void NobodyAsksForAFanBeforeItCanBeBought()
        {
            Assert.IsFalse(GuestAtTable().WantsFan);
        }

        [Test]
        public void AFanMakesTheGuestWhoAskedHappy()
        {
            game.BuyMattress(Room1);
            game.BuyFan(Room1);
            Guest guest = GuestAtTable();
            Assert.IsTrue(guest.WantsFan);
            Assert.IsFalse(game.IsWishMissing);
            LetIn(guest);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(5, guest.Stay.stars);
            Assert.AreEqual(Praise.CoolRoom, guest.Stay.praise);
        }

        [TestCase(false, 3, Complaint.NoFan, 100000)]
        [TestCase(true, 4, Complaint.None, 90000)]
        public void WithoutAFanThePlayerGivesAStarOrADiscount(bool discount, int stars, Complaint complaint, int paid)
        {
            game.BuyMattress(Room1);
            Guest guest = GuestAtTable();
            Assert.IsTrue(game.IsWishMissing);
            game.AnswerQuestion();
            Assert.IsTrue(game.SetWishDiscount(discount));
            LetIn(guest);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(paid, guest.Stay.Total);
            Assert.AreEqual(stars, guest.Stay.stars);
            Assert.AreEqual(complaint, guest.Stay.complaint);
        }

        [Test]
        public void TheOwnerRepairsItInTwentySecondsAndLearnsRepair()
        {
            var gains = new List<SkillGain>();
            game.SkillGained += gains.Add;
            Guest guest = GuestWithBrokenFan();
            long before = game.Wallet.Balance;
            Assert.AreEqual(20, game.RepairSecondsLeft(Room1), 0.001);
            Assert.IsTrue(game.StartRepair(Room1));
            Assert.IsFalse(game.StartRepair(Room1));
            Wait(19.9);
            Assert.IsTrue(game.IsFanBroken(Room1));
            Wait(0.2);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(1, gains.Count);
            Assert.AreEqual(20, game.XpOf(Worker.Owner, Skill.Repair));
            Assert.AreEqual(0, game.XpOf(Worker.Owner, Skill.Cleaning));
            Assert.AreEqual(before, game.Wallet.Balance);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(5, guest.Stay.stars);
        }

        [Test]
        public void ConnectingTheWiresRepairsItAtOnceWithTheSameResult()
        {
            GuestWithBrokenFan();
            long before = game.Wallet.Balance;
            game.StartRepair(Room1);
            Wait(5);
            Assert.IsTrue(game.RepairNow(Room1));
            Assert.IsFalse(game.RepairNow(Room1));
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(before, game.Wallet.Balance);
            Assert.Greater(game.XpOf(Worker.Owner, Skill.Repair), 0);
        }

        [Test]
        public void TheWiresAreGoneOnceTheTechnicianIsCalled()
        {
            GuestWithBrokenFan();
            Assert.IsTrue(game.CallTechnician(Room1));
            Assert.IsFalse(game.CanRepairFan(Room1));
            Assert.IsFalse(game.RepairNow(Room1));
            Assert.IsTrue(game.IsFanBroken(Room1));
        }

        [Test]
        public void HalfARepairIsStillThereAfterLoading()
        {
            GuestWithBrokenFan();
            game.StartRepair(Room1);
            Wait(10);
            Reload();
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(10, game.RepairSecondsLeft(Room1), 0.001);
            game.StartRepair(Room1);
            Wait(10.1);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(20, game.XpOf(Worker.Owner, Skill.Repair));
            Reload();
            Assert.AreEqual(20, game.XpOf(Worker.Owner, Skill.Repair));
        }

        [Test]
        public void TheTechnicianCostsMoneyOnceAndTeachesNothing()
        {
            Guest guest = GuestWithBrokenFan();
            long before = game.Wallet.Balance;
            game.StartRepair(Room1);
            Wait(5);
            Assert.IsTrue(game.CallTechnician(Room1));
            Assert.IsFalse(game.CallTechnician(Room1));
            Assert.IsFalse(game.StartRepair(Room1));
            Assert.IsFalse(game.IsOwnerWorking, "The technician does the work now.");
            game.PassTime(59);
            Assert.IsTrue(game.IsFanBroken(Room1));
            Reload();
            Room done = null;
            game.TechnicianFinished += room => done = room;
            game.PassTime(1);
            Assert.AreEqual(Room1, done);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(before - 25000, game.Wallet.Balance);
            Assert.AreEqual(0, game.XpOf(Worker.Owner, Skill.Repair));
            Assert.IsFalse(game.Guests.Single().Stay.fanFailed);
        }

        [Test]
        public void WaitingTooLongCostsStars()
        {
            Guest guest = GuestWithBrokenFan();
            game.PassTime(120);
            Assert.IsFalse(guest.Stay.fanFailed);
            game.PassTime(1);
            Assert.IsTrue(guest.Stay.fanFailed);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(3, guest.Stay.stars);
            Assert.AreEqual(Complaint.BrokenFan, guest.Stay.complaint);
        }

        [Test]
        public void ARoomWithABrokenFanStaysInUseAtTheOldPrice()
        {
            Guest first = GuestWithBrokenFan();
            game.GuestFinishesStay(first);
            game.GuestIsGone(first);
            game.CleanRoom(Room1);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(100000, game.RoomPrice(Room1));
            Guest second = GuestAtTable();
            Assert.IsTrue(game.IsWishMissing, "This guest wants a fan that works.");
            LetIn(second);
            game.PassTime(500);
            Assert.IsFalse(second.Stay.fanFailed, "Nothing was promised.");
        }

        [Test]
        public void CleaningAndRepairInOneRoomAreTwoJobs()
        {
            Guest guest = GuestWithBrokenFan();
            game.StartRepair(Room1);
            Wait(10);
            game.GuestFinishesStay(guest);
            Assert.IsTrue(game.StartCleaning(Room1));
            Assert.IsFalse(game.IsOwnerRepairing);
            Wait(2);
            Reload();
            Assert.AreEqual(0.25, game.CleaningProgress(Room1), 0.001);
            Assert.AreEqual(10, game.RepairSecondsLeft(Room1), 0.001);
        }

        [Test]
        public void TheRepairGoesOnWhenTheGuestLeavesAndTheRoomIsCleanedAfterwards()
        {
            Guest guest = GuestWithBrokenFan();
            game.StartRepair(Room1);
            Wait(10);
            game.GuestFinishesStay(guest);
            Assert.IsTrue(game.IsOwnerRepairing);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            Wait(10.1);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(RoomState.Dirty, Room1.State, "Repairing doesn't clean.");
            Assert.AreEqual(0, game.XpOf(Worker.Owner, Skill.Cleaning));
        }

        [Test]
        public void TheMostUrgentTaskComesFirst()
        {
            Guest guest = GuestWithBrokenFan();
            long now = game.Clock.Minute;
            long repairDue = game.Fans.DueAt;
            guest.Stay.towelAskedAt = now;
            guest.Stay.towelDueAt = repairDue - 1;
            Assert.AreEqual("Towel Repair", Kinds());
            Assert.AreEqual(1, game.Tasks()[0].RoomNumber);
            Assert.AreEqual(repairDue - 1, game.Tasks()[0].DueAt);
            guest.Stay.towelDueAt = repairDue + 1;
            Assert.AreEqual("Repair Towel", Kinds());
            Assert.IsFalse(game.Tasks()[0].IsLate);

            // What is already too late makes room for what can still be done in time.
            guest.Stay.towelDueAt = now - 1;
            Assert.AreEqual("Repair Towel", Kinds());
            Assert.IsTrue(game.Tasks()[1].IsLate);
            game.CallTechnician(Room1);
            Assert.AreEqual("Towel", Kinds(), "The technician already takes care of it.");
        }

        private string Kinds() => string.Join(" ", game.Tasks().ConvertAll(task => task.Kind.ToString()));

        [Test]
        public void EverythingAtOnceIsStillFourSeparateTasks()
        {
            Guest guest = GuestWithBrokenFan();
            guest.Stay.towelAskedAt = game.Clock.Minute;
            guest.Stay.towelDueAt = game.Clock.Minute + 60;
            Reload(save =>
            {
                save.toiletProblem = ToiletProblem.Dirty;
                save.toiletStartedAt = save.minute;
            });
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.CallTechnician(Room1));
            Assert.IsTrue(game.BringTowel(Room1));
            Assert.IsTrue(game.FixToilet());
            Assert.IsFalse(game.BringTowel(Room1));
            Assert.IsFalse(game.FixToilet());
            game.GuestFinishesStay(game.Guests.Single());
            Assert.IsTrue(game.StartCleaning(Room1), "The technician isn't in the way.");
            game.PassTime(60);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Cleaning));
            Assert.AreEqual(before - 25000, game.Wallet.Balance);
        }

        [Test]
        public void TheAcTakesThePlaceOfTheFanAndIsPaidOnce()
        {
            Assert.IsFalse(game.BuyAc(Room1));
            game.BuyMattress(Room1);
            Assert.IsFalse(game.IsAcForSale(Room1), "The fan comes first.");
            game.BuyFan(Room1);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.BuyAc(Room1));
            Assert.IsFalse(game.BuyAc(Room1));
            Assert.AreEqual(before - 600000, game.Wallet.Balance);
            Assert.AreEqual(130000, game.RoomPrice(Room1), "The extra for the AC replaces the one for the fan.");
            Reload();
            Assert.IsTrue(Room1.HasAc);
            Guest guest = GuestAtTable();
            Assert.IsFalse(game.IsWishMissing, "An AC is fine for someone who asks for a fan.");
            LetIn(guest);
            Assert.AreEqual(130000, guest.Stay.Total);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(5, guest.Stay.stars);
        }

        [Test]
        public void ABrokenFanIsRepairedBeforeTheAcCanBeBought()
        {
            Guest guest = GuestWithBrokenFan();
            Assert.IsFalse(game.IsAcForSale(Room1), "Someone sleeps there.");
            game.GuestFinishesStay(guest);
            Assert.IsFalse(game.IsAcForSale(Room1));
            game.StartRepair(Room1);
            Wait(20.1);
            Assert.IsTrue(game.IsAcForSale(Room1));
        }

        [Test]
        public void AnAcTakesThirtySecondsAndTeachesMore()
        {
            var gains = new List<SkillGain>();
            Guest guest = GuestWithBrokenFan(true);
            Assert.AreEqual(100000, game.RoomPrice(Room1));
            Assert.AreEqual(30, game.RepairSecondsLeft(Room1), 0.001);
            game.StartRepair(Room1);
            Assert.IsTrue(game.IsOwnerRepairing);
            Wait(15);
            Reload();
            Assert.AreEqual(15, game.RepairSecondsLeft(Room1), 0.001);
            Assert.AreEqual(0.5, game.RepairProgress(Room1), 0.001);
            game.SkillGained += gains.Add;
            game.StartRepair(Room1);
            Assert.AreEqual(15, game.OwnerSecondsLeft, 0.001);
            Wait(15.1);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(30, game.XpOf(Worker.Owner, Skill.Repair));
            Assert.AreEqual(JobKind.MajorRepair, gains.Single().Job);
            Assert.IsTrue(gains.Single().IsNewLevel, "One big repair is enough for level 2.");
            Assert.AreEqual(26, game.SecondsAtLevel(JobKind.MajorRepair, 2));
        }

        [Test]
        public void TheTechnicianForAnAcCostsMoreAndTakesLonger()
        {
            GuestWithBrokenFan(true);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.CallTechnician(Room1));
            game.PassTime(89);
            Assert.IsTrue(game.IsFanBroken(Room1));
            game.PassTime(1);
            Assert.IsTrue(game.HasWorkingFan(Room1));
            Assert.AreEqual(before - 50000, game.Wallet.Balance);
            Assert.AreEqual(0, game.XpOf(Worker.Owner, Skill.Repair));
        }

        [Test]
        public void ABrokenAcIsInTheReview()
        {
            Guest guest = GuestWithBrokenFan(true);
            game.PassTime(121);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(3, guest.Stay.stars);
            Assert.AreEqual(Complaint.BrokenAc, guest.Stay.complaint);
        }

        [Test]
        public void AnAcWithoutAFanBeforeItMakesTheSaveInvalid()
        {
            SaveData save = game.ToSave();
            save.rooms[0].hasAc = true;
            Assert.IsNotNull(save.FindProblem());
        }

        [Test]
        public void ABrokenFanWhereNoneIsMakesTheSaveInvalid()
        {
            SaveData save = game.ToSave();
            save.brokenFanRoom = 1;
            Assert.IsNotNull(save.FindProblem());
        }
    }
}
