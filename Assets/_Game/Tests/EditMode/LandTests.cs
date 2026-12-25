using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The land beyond Kamar 3, and Kamar 4 on it.</summary>
    public sealed class LandTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.FanCost = 200000;
            values.FanPriceExtra = 10000;
            game = new HotelGame(values, () => 0.5);
            game.TidyLand();
            game.AddTestMoney(20000000);
            Build(1);
            game.OpenBusiness();
            Build(2);
            game.AddTestStays(12);
            foreach (Room room in game.Rooms.Take(2))
            {
                game.BuyMattress(room);
                game.BuyFan(room);
            }
            game.BuyBreakfastDisplay();
            game.BuyCanopy();
            Assert.IsTrue(game.AskForStar());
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
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void TheLandIsForSaleWithThreeRooms()
        {
            Assert.IsFalse(game.IsWestLandForSale);
            Assert.IsFalse(game.BuyWestLand());
            Assert.IsFalse(game.IsForSale(game.Rooms[3]));
            Build(3);
            Assert.IsTrue(game.IsWestLandForSale);
            Assert.IsFalse(game.IsForSale(game.Rooms[3]), "First the land.");

            long before = game.Wallet.Balance;
            int said = 0;
            game.LandBought += () => said++;
            Assert.IsTrue(game.BuyWestLand());
            Assert.IsFalse(game.BuyWestLand(), "Only once.");
            Assert.AreEqual(1, said);
            Assert.AreEqual(before - 1200000, game.Wallet.Balance);
            Assert.AreEqual(TransactionKind.WestLand, game.Wallet.Transactions.Last().kind);
            Build(4);
            Assert.AreEqual(before - 1200000 - 2400000, game.Wallet.Balance);
            Assert.AreEqual(4, game.BuiltRooms);
        }

        [Test]
        public void WithoutEnoughMoneyNothingIsBought()
        {
            Build(3);
            game.Wallet.TrySpend(game.Wallet.Balance - 1199999, TransactionKind.Supplies);
            Assert.IsTrue(game.IsWestLandForSale);
            Assert.IsFalse(game.CanBuyWestLand);
            Assert.IsFalse(game.BuyWestLand());
            Assert.IsFalse(game.HasWestLand);
            Assert.AreEqual(1199999, game.Wallet.Balance);
        }

        [Test]
        public void ItIsStillThereAfterLoadingAlsoHalfBuilt()
        {
            Build(3);
            game.BuyWestLand();
            game.StartBuilding(game.Rooms[3]);
            Reload();
            Assert.IsTrue(game.HasWestLand);
            Assert.AreEqual(1, game.Rooms[3].StagesPaid);
            Assert.AreEqual(1600000, game.BuildCostLeft(game.Rooms[3]));
            Build(4);
            Reload();
            Assert.IsTrue(game.Rooms[3].IsBuilt);
        }

        [Test]
        public void AnOlderHotelWithThreeRoomsKeepsEverything()
        {
            Build(3);
            long money = game.Wallet.Balance;
            Reload(save =>
            {
                save.rooms.RemoveRange(3, save.rooms.Count - 3);
                save.hasWestLand = false;
            });
            Assert.AreEqual(8, game.Rooms.Count);
            Assert.AreEqual(3, game.BuiltRooms);
            Assert.AreEqual(money, game.Wallet.Balance);
            Assert.IsTrue(game.IsWestLandForSale);
        }

        [Test]
        public void ARoomCannotStandOnLandOfSomeoneElse()
        {
            Build(3);
            game.BuyWestLand();
            Build(4);
            SaveData save = game.ToSave();
            save.hasWestLand = false;
            Assert.IsNotNull(save.FindProblem());
        }

        [Test]
        public void TheAdviceCountsTheLandToo()
        {
            InvestmentAdvice Room() => game.CompareInvestments().Single(advice => advice.Investment == Investment.NextRoom);
            Assert.AreEqual(3, Room().RoomNumber);
            Build(3);
            Assert.AreEqual(4, Room().RoomNumber);
            Assert.AreEqual(3600000, Room().Cost);
            game.BuyWestLand();
            Assert.AreEqual(2400000, Room().Cost);
            Build(4);
            Assert.AreEqual(5, Room().RoomNumber, "The next one is upstairs.");
            Assert.IsFalse(Room().IsOwned);
        }

        [Test]
        public void KamarFourIsFarFromTheToiletAndFurtherForSari()
        {
            Assert.IsTrue(Room.IsNearToilet(1));
            Assert.IsFalse(Room.IsNearToilet(2));
            Assert.IsTrue(Room.IsNearToilet(3));
            Assert.IsFalse(Room.IsNearToilet(4));
            Assert.AreEqual(new[] { 0, 0, 4, 8 }, new[] { 1, 2, 3, 4 }.Select(RoomPlan.ExtraMinutesTo).ToArray());
            Assert.AreEqual(0, RoomPlan.ExtraMinutesBetween(3, 4));
            Assert.AreEqual(8, RoomPlan.ExtraMinutesBetween(4, 2));
        }

        [Test]
        public void KamarFourTakesGuestsAndSariCanPutItFirst()
        {
            Build(3);
            game.BuyWestLand();
            Build(4);
            Room room = game.Rooms[3];
            for (int i = 0; i < 5 * 24 * 60 && (game.GuestAtTable == null || !game.IsFreeFor(game.GuestAtTable, room)); i++)
            {
                game.PassTime(1);
                if (game.IsGuestDue) game.GuestArrives();
                Guest coming = game.Guests.FirstOrDefault(guest => guest.State == GuestState.Arriving);
                if (coming != null) game.GuestReachesTable(coming);
            }
            Guest guest = game.GuestAtTable;
            Assert.IsNotNull(guest);
            if (!guest.HasAgreed) game.AnswerQuestion();
            Assert.IsTrue(game.AssignRoom(room));
            long price = game.AmountDue(guest);
            Assert.IsTrue(game.CollectPayment());
            Reload();
            Stay stay = game.Stays.Last();
            Assert.AreEqual(4, stay.roomNumber);
            Assert.AreEqual(price, stay.Total);
            Assert.AreEqual(RoomState.Occupied, game.Rooms[3].State);
            guest = game.Guests.Single();
            game.GuestFinishesStay(guest);
            game.GuestIsGone(guest);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[3].State);
            Assert.IsTrue(game.HireCleaner());
            Assert.IsTrue(game.PutRoomFirst(4));
            for (int i = 0; i < 3 * 24 * 60 && game.Rooms[3].State == RoomState.Dirty; i++) game.PassTime(1);
            Assert.AreEqual(RoomState.Ready, game.Rooms[3].State);
        }
    }
}
