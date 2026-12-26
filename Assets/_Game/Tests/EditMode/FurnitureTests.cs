using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Furniture in the marked places of a room.</summary>
    public sealed class FurnitureTests
    {
        private EconomyValues values;
        private HotelGame game;
        private Room Room1 => game.Rooms[0];
        private Room Room2 => game.Rooms[1];

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.Furniture = new[]
            {
                new FurnitureValues { kind = FurnitureKind.Plant, cost = 60000, priceExtra = 2000 },
                new FurnitureValues { kind = FurnitureKind.Desk, cost = 120000, priceExtra = 3000 },
                new FurnitureValues { kind = FurnitureKind.Television, cost = 600000, priceExtra = 15000, starsNeeded = 1 }
            };
            var save = new SaveData { minute = 9 * GameClock.MinutesPerDay + 600, balance = 1000000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = 10, hasEarlyGuests = true };
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void APieceCostsOnceAndRaisesThePriceOfItsRoom()
        {
            long price = game.RoomPrice(Room1);
            Assert.IsTrue(game.PutFurniture(Room1, 1, FurnitureKind.Desk));
            Assert.AreEqual(FurnitureKind.Desk, Room1.FurnitureAt(1));
            Assert.AreEqual(880000, game.Wallet.Balance);
            Assert.AreEqual(price + 3000, game.RoomPrice(Room1));
            Assert.AreEqual(price, game.RoomPrice(Room2));
            Assert.IsFalse(game.PutFurniture(Room1, 0, FurnitureKind.Desk), "One of each in a room.");
            Assert.IsFalse(game.PutFurniture(Room1, 0, FurnitureKind.Television), "It needs a star.");
            Assert.IsFalse(game.PutFurniture(Room1, HotelGame.FurniturePlaces, FurnitureKind.Plant));
        }

        [Test]
        public void MovingIsFreeAlsoToAnotherRoom()
        {
            game.PutFurniture(Room1, 0, FurnitureKind.Desk);
            game.PutFurniture(Room1, 1, FurnitureKind.Plant);
            long money = game.Wallet.Balance;
            Assert.IsTrue(game.SwapFurniture(Room1, 0, 1));
            Assert.AreEqual(FurnitureKind.Plant, Room1.FurnitureAt(0));
            Assert.IsTrue(game.SwapFurniture(Room1, 0, 2), "Also to an empty place.");
            Assert.AreEqual(FurnitureKind.None, Room1.FurnitureAt(0));
            Assert.AreEqual(FurnitureKind.Plant, Room1.FurnitureAt(2));

            Assert.IsTrue(game.PutFurniture(Room1, 1, FurnitureKind.None));
            Assert.AreEqual(1, game.StoredFurniture(FurnitureKind.Desk));
            Assert.IsTrue(game.PutFurniture(Room2, 0, FurnitureKind.Desk));
            Assert.AreEqual(0, game.StoredFurniture(FurnitureKind.Desk));
            Assert.AreEqual(money, game.Wallet.Balance);
        }

        [Test]
        public void AnotherPieceSendsTheOldOneToTheStorageAndEverythingIsSaved()
        {
            game.PutFurniture(Room1, 0, FurnitureKind.Desk);
            game.PutFurniture(Room1, 0, FurnitureKind.Plant);
            game.PutFurniture(Room2, 2, FurnitureKind.Plant);
            Use(game.ToSave());
            Assert.AreEqual(1, game.StoredFurniture(FurnitureKind.Desk));
            Assert.AreEqual(FurnitureKind.Plant, Room1.FurnitureAt(0));
            Assert.AreEqual(FurnitureKind.Plant, Room2.FurnitureAt(2));
            Assert.AreEqual(1000000 - 120000 - 60000 - 60000, game.Wallet.Balance);
        }

        [Test]
        public void NothingMovesWhileTheRoomIsNotFree()
        {
            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Building;
            save.rooms[0].furniture = null; // As in an older save.
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsFalse(game.PutFurniture(Room1, 0, FurnitureKind.Plant));
            Assert.IsFalse(game.SwapFurniture(Room1, 0, 1));
            Assert.AreEqual(1000000, game.Wallet.Balance);
        }

        [Test]
        public void ThereIsNoFurnitureWithoutMoney()
        {
            SaveData save = game.ToSave();
            save.balance = 50000;
            save.transactions.Clear();
            Use(save);
            Assert.IsTrue(game.IsFurniturePossible(Room1, 0, FurnitureKind.Plant));
            Assert.IsFalse(game.PutFurniture(Room1, 0, FurnitureKind.Plant));
            Assert.AreEqual(50000, game.Wallet.Balance);
        }
    }
}
