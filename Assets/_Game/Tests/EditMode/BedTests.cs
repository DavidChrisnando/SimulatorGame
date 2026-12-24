using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The beds after the first better mattress: buying them, and what guests think of them.</summary>
    public sealed class BedTests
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
            values.RoomExtras = new[]
            {
                new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 },
                new RoomExtraValues { kind = RoomExtras.SpringBed, cost = 750000, priceExtra = 20000, starsNeeded = 1 },
                new RoomExtraValues { kind = RoomExtras.PremiumBed, cost = 1500000, priceExtra = 35000, starsNeeded = 2 }
            };
            game = new HotelGame(values, () => luck);
            game.TidyLand();
            game.AddTestMoney(40000000);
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

        private void GetStars(int stars) => Reload(save => save.stars = stars);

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
        public void EachBedNeedsTheOneBeforeAndItsStar()
        {
            Assert.IsTrue(game.BuyMattress(Room2));
            GetStars(2);
            Assert.IsFalse(game.IsBedForSale(Room2), "No fan yet.");
            game.BuyFan(Room2);
            GetStars(0);
            Assert.IsFalse(game.IsBedForSale(Room2), "No star yet.");
            Assert.IsFalse(game.BuyBed(Room2));
            GetStars(1);
            Assert.IsFalse(game.Buy(Room2, UpgradeKind.PremiumBed), "The spring bed comes first.");
            CollectionAssert.AreEqual(new[] { UpgradeKind.Ac, UpgradeKind.Bathroom, UpgradeKind.SpringBed }, game.UpgradesFor(Room2).Select(upgrade => upgrade.Kind));
            Assert.IsTrue(game.BuyBed(Room2));
            Assert.AreEqual(RoomExtras.SpringBed, Room2.Bed);
            Assert.IsFalse(game.IsBedForSale(Room2), "The premium bed needs the second star.");
            GetStars(2);
            Assert.IsTrue(game.BuyBed(Room2));
            Assert.AreEqual(RoomExtras.PremiumBed, Room2.Bed);
            Assert.IsFalse(game.IsBedForSale(Room2));
            Assert.IsFalse(game.BuyBed(Room2));
        }

        [Test]
        public void EveryBedCostsAndBringsWhatTheButtonSays()
        {
            BuyMattressAndFan(Room2);
            GetStars(2);
            foreach (UpgradeKind kind in new[] { UpgradeKind.SpringBed, UpgradeKind.PremiumBed })
            {
                Upgrade offer = game.UpgradesFor(Room2).Single(upgrade => upgrade.Kind == kind);
                Assert.AreEqual(offer.Cost, game.BedCost(Room2));
                long money = game.Wallet.Balance, price = game.RoomPrice(Room2);
                Assert.IsTrue(game.Buy(Room2, kind));
                Assert.IsFalse(game.Buy(Room2, kind), "Only once.");
                Assert.AreEqual(money - offer.Cost, game.Wallet.Balance);
                Assert.AreEqual(TransactionKind.Bed, game.Wallet.Transactions.Last().kind);
                Assert.AreEqual(2, game.Wallet.Transactions.Last().roomNumber);
                Assert.AreEqual(price + offer.Gain, game.RoomPrice(Room2));
                Reload();
                Assert.AreEqual(price + offer.Gain, game.RoomPrice(Room2));
            }
        }

        [Test]
        public void WithoutEnoughMoneyNothingChanges()
        {
            BuyMattressAndFan(Room2);
            GetStars(1);
            game.Wallet.TrySpend(game.Wallet.Balance - 749999, TransactionKind.Supplies);
            Assert.IsTrue(game.IsBedForSale(Room2));
            Assert.IsFalse(game.CanBuyBed(Room2));
            Assert.IsFalse(game.BuyBed(Room2));
            Assert.AreEqual(RoomExtras.None, Room2.Extras);
        }

        [Test]
        public void TheGoalNamesBedsAfterEverythingTheStarsAskFor()
        {
            GetStars(2);
            var bought = new System.Collections.Generic.List<string>();
            for (Upgrade? next = game.NextUpgrade(out Room room); next.HasValue; next = game.NextUpgrade(out room))
            {
                Assert.IsTrue(game.Buy(room, next.Value.Kind));
                bought.Add(next.Value.Kind + " " + room.Number);
            }
            Assert.AreEqual("Mattress 1, Mattress 2, Fan 1, Fan 2, Bathroom 1, Bathroom 2, Ac 1, Ac 2, SpringBed 1, SpringBed 2, PremiumBed 1, PremiumBed 2", string.Join(", ", bought));
        }

        [Test]
        public void AStarNeverWaitsForABed()
        {
            GetStars(1);
            for (Upgrade? next = game.UpgradeForStar(out Room room); next.HasValue; next = game.UpgradeForStar(out room))
            {
                Assert.IsTrue(next.Value.Kind < UpgradeKind.SpringBed);
                Assert.IsTrue(game.Buy(room, next.Value.Kind));
            }
        }

        [TestCase(1, Praise.SoftMattress, 1)]
        [TestCase(2, Praise.SpringBed, 2)]
        [TestCase(3, Praise.PremiumBed, 2)]
        public void GuestsPraiseTheBedTheySleptIn(int level, Praise praise, int stars)
        {
            BuyMattressAndFan(Room2);
            GetStars(2);
            for (int i = 1; i < level; i++) Assert.IsTrue(game.BuyBed(Room2));
            Stay stay = StayIn(NextGuest(), Room2);
            Reload();
            stay = game.Stays.Last();
            Assert.AreEqual(Room2.Bed, stay.bed);
            OpinionPoint[] beds = GuestOpinion.PointsOf(stay).Where(point => point.Praise == Praise.SoftMattress || point.Praise >= Praise.SpringBed).ToArray();
            Assert.AreEqual(1, beds.Length, "Only the best bed counts.");
            Assert.AreEqual(praise, beds[0].Praise);
            Assert.AreEqual(stars, beds[0].Stars);
        }

        [Test]
        public void ASpringBedMakesUpForOneMoreThingThatWentWrong()
        {
            var stay = new Stay { roomNumber = 2, paidAt = 1, hadFan = true, hadBetterMattress = true, hadOldSheets = true };
            double soft = GuestOpinion.PointsOf(stay).Sum(point => point.Stars);
            stay.bed = RoomExtras.SpringBed;
            Assert.AreEqual(soft + 1, GuestOpinion.PointsOf(stay).Sum(point => point.Stars));
        }

        [Test]
        public void AnOldSaveKeepsItsRoomsAndPrices()
        {
            BuyMattressAndFan(Room2);
            GetStars(1);
            game.Buy(Room2, UpgradeKind.Bathroom);
            long price = game.RoomPrice(Room2);
            // A save from before the beds holds only the number 1 for the bathroom.
            Assert.AreEqual(1, (int)game.ToSave().rooms[1].extras);
            Reload();
            Assert.AreEqual(price, game.RoomPrice(Room2));
            Assert.AreEqual(RoomExtras.None, Room2.Bed);
            Assert.IsTrue(game.IsBedForSale(Room2));
        }
    }
}
