using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>A bathroom inside a room: buying it, and what guests think of it.</summary>
    public sealed class BathroomTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double luck;

        private Room Room2 => game.Rooms[1];

        [SetUp]
        public void SetUp()
        {
            luck = 0.5;
            values = TestValues.LikeTheGame();
            values.FanCost = 200000;
            values.FanPriceExtra = 10000;
            values.AcCost = 600000;
            values.AcPriceExtra = 30000;
            values.RoomExtras = new[] { new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 } };
            game = new HotelGame(values, () => luck);
            game.TidyLand();
            game.AddTestMoney(20000000);
            Build(1);
            game.OpenBusiness();
            Build(2);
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

        private void Reload(System.Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => luck, save);
        }

        private void GetStar() => Reload(save => save.stars = 1);

        private void BuyMattressAndFan(Room room)
        {
            Assert.IsTrue(game.BuyMattress(room));
            Assert.IsTrue(game.BuyFan(room));
        }

        private Guest NextGuest()
        {
            for (int i = 0; i < 5 * 24 * 60 && game.GuestAtTable == null; i++)
            {
                game.PassTime(1);
                if (game.IsGuestDue) game.GuestArrives();
                foreach (Guest coming in game.Guests.ToList()) game.GuestReachesTable(coming);
            }
            Assert.IsNotNull(game.GuestAtTable);
            return game.GuestAtTable;
        }

        private Stay StayIn(Guest guest, Room room)
        {
            if (!guest.HasAgreed) game.AnswerQuestion();
            Assert.IsTrue(game.AssignRoom(room));
            Assert.IsTrue(game.CollectPayment());
            game.GuestReachesRoom(guest);
            return guest.Stay;
        }

        [Test]
        public void ItComesAfterTheStarAndTheFan()
        {
            BuyMattressAndFan(Room2);
            Assert.IsFalse(game.IsBathroomForSale(Room2), "No star yet.");
            GetStar();
            Assert.IsFalse(game.IsBathroomForSale(game.Rooms[0]), "No fan yet.");
            Assert.IsTrue(game.HasChoiceOfUpgrades(Room2));
            CollectionAssert.AreEqual(new[] { UpgradeKind.Ac, UpgradeKind.Bathroom }, game.UpgradesFor(Room2).Select(upgrade => upgrade.Kind));
            CollectionAssert.AreEqual(new long[] { 20000, 25000 }, game.UpgradesFor(Room2).Select(upgrade => upgrade.Gain));
        }

        [TestCase(UpgradeKind.Mattress)]
        [TestCase(UpgradeKind.Fan)]
        [TestCase(UpgradeKind.Ac)]
        [TestCase(UpgradeKind.Bathroom)]
        public void EveryUpgradeCostsAndBringsWhatTheButtonSays(UpgradeKind kind)
        {
            GetStar();
            if (kind != UpgradeKind.Mattress) game.BuyMattress(Room2);
            if (kind > UpgradeKind.Fan) game.BuyFan(Room2);
            Upgrade offer = game.UpgradesFor(Room2).Single(upgrade => upgrade.Kind == kind);
            long money = game.Wallet.Balance, price = game.RoomPrice(Room2);
            Assert.IsTrue(game.Buy(Room2, kind));
            Assert.IsFalse(game.Buy(Room2, kind), "Only once.");
            Assert.AreEqual(money - offer.Cost, game.Wallet.Balance);
            Assert.AreEqual(price + offer.Gain, game.RoomPrice(Room2));
            Reload();
            Assert.AreEqual(price + offer.Gain, game.RoomPrice(Room2));
            Assert.IsFalse(game.Buy(Room2, kind));
        }

        [Test]
        public void WithoutEnoughMoneyNothingChanges()
        {
            BuyMattressAndFan(Room2);
            GetStar();
            game.Wallet.TrySpend(game.Wallet.Balance - 899999, TransactionKind.Supplies);
            Assert.IsTrue(game.IsBathroomForSale(Room2));
            Assert.IsFalse(game.CanBuyBathroom(Room2));
            Assert.IsFalse(game.Buy(Room2, UpgradeKind.Bathroom));
            Assert.AreEqual(RoomExtras.None, Room2.Extras);
        }

        [Test]
        public void GuestsLikeItAndDoNotMindTheSharedToilet()
        {
            values.StaysBeforeToilet = 0;
            BuyMattressAndFan(Room2);
            GetStar();
            game.Buy(Room2, UpgradeKind.Bathroom);
            Guest guest = NextGuest();
            Stay stay = StayIn(guest, Room2);
            Assert.IsTrue(stay.hadBathroom);
            // The toilet is dirty for hours, but nobody uses it.
            Reload(save =>
            {
                save.toiletProblem = ToiletProblem.Dirty;
                save.toiletStartedAt = save.minute - 600;
            });
            game.PassTime(1);
            stay = game.Stays.Last();
            Assert.AreEqual(ToiletProblem.None, stay.toiletProblem);
            Assert.IsTrue(GuestOpinion.PointsOf(stay).Any(point => point.Praise == Praise.Bathroom && point.Stars == 1));
        }

        [Test]
        public void TheGoalGivesEveryRoomTheSimpleThingsFirst()
        {
            string Next()
            {
                Upgrade? upgrade = game.NextUpgrade(out Room room);
                if (upgrade.HasValue) Assert.IsTrue(game.Buy(room, upgrade.Value.Kind));
                return upgrade.HasValue ? upgrade.Value.Kind + " " + room.Number : "";
            }
            GetStar();
            string all = string.Join(", ", Enumerable.Range(0, 9).Select(i => Next()).Where(words => words != ""));
            Assert.AreEqual("Mattress 1, Mattress 2, Fan 1, Fan 2, Bathroom 1, Bathroom 2, Ac 1, Ac 2", all);
        }

        [Test]
        public void AMotherIsHappyWithIt()
        {
            BuyMattressAndFan(Room2);
            Assert.IsFalse(HotelGame.HasToiletNear(Room2));
            GetStar();
            game.Buy(Room2, UpgradeKind.Bathroom);
            Assert.IsTrue(HotelGame.HasToiletNear(Room2));
            var stay = new Stay { roomNumber = 2, withMother = true, paidAt = 1 };
            Assert.IsTrue(stay.IgnoredMother);
            stay.hadBathroom = true;
            Assert.IsFalse(stay.IgnoredMother);
            Assert.IsFalse(GuestOpinion.PointsOf(stay).Any(point => point.Praise == Praise.NearToilet), "One star for it, not two.");
        }

        [Test]
        public void GuestsAskForItOnceTheHotelHasAStar()
        {
            values.WishChance = 1;
            luck = 0.99; // The last wish in the list.
            Assert.AreEqual(Facilities.Breakfast, NextGuest().Wishes);
            GetStar();
            BuyMattressAndFan(Room2);
            Guest guest = NextGuest();
            Assert.AreEqual(Facilities.Bathroom, guest.Wishes);
            Assert.IsTrue(game.IsWishMissing);
            Assert.IsTrue(game.AnswerWish(false));
            StayIn(guest, Room2);
            Assert.AreEqual(Facilities.Bathroom, guest.Stay.missing);
            Assert.IsTrue(GuestOpinion.PointsOf(guest.Stay).Any(point => point.Complaint == Complaint.NoBathroom && point.Stars == -1));
        }
    }
}
