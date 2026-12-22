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
            while (!game.CanBuild(Room2)) ServeAndClean(Room1);
            Assert.IsTrue(game.StartBuilding(Room2));
            Assert.IsTrue(game.FinishBuilding(Room2));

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
        public void WalletEntriesAddUpToTheBalance()
        {
            var wallet = new Wallet(1000);
            wallet.Earn(500, "Test");
            Assert.IsFalse(wallet.TrySpend(2000, "Test"));
            Assert.IsTrue(wallet.TrySpend(300, "Test"));
            Assert.AreEqual(1200, wallet.Balance);
            Assert.AreEqual(wallet.Balance, wallet.Entries.Sum(entry => entry.Amount));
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
