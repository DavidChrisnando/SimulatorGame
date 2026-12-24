using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>What the owner carries between the storage, the rooms and the toilet.</summary>
    public sealed class CarryTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.CarriesByHand = true;
            values.StaysBeforeStock = 2;
        }

        /// <summary>A hotel at noon on day 40 with this many taken rooms, where everyone just asked for a towel.</summary>
        private void Open(int guests, int stays = 3, System.Action<SaveData> change = null)
        {
            const long now = 39 * GameClock.MinutesPerDay + 12 * 60;
            var save = new SaveData { minute = now, balance = 1000000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = 40, hasWestLand = true, hasStock = true, sheets = 3, soaps = 3, papers = 2, hasToilet = true };
            for (int i = 1; i <= stays; i++)
            {
                save.stays.Add(new Stay { number = i, guestNumber = i, roomNumber = 1, stars = 4, arrivedAt = now - 5000, paidAt = now - 4900, checkOutAt = now - 4000, leftAt = now - 4000, roomPrice = 75000 });
            }
            for (int i = 1; i <= 4; i++)
            {
                save.rooms.Add(new RoomSave { state = i <= guests ? RoomState.Occupied : RoomState.Ready });
                if (i > guests) continue;
                save.stays.Add(new Stay { number = stays + i, guestNumber = 100 + i, roomNumber = i, arrivedAt = now - 100, paidAt = now - 90, checkOutAt = now + 1000, roomPrice = 75000, towelAskedAt = now - 5, towelDueAt = now + 55 });
            }
            change?.Invoke(save);
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private int Hands(HandItem item) => game.InHands(item);

        [Test]
        public void TheScreenNamesOnlyWhatShouldBeOrdered()
        {
            Open(1, 3, save =>
            {
                save.sheets = 5;
                save.soaps = 3;
                save.papers = 1;
            });
            Assert.AreEqual(new[] { StockItem.Paper }, game.ItemsToOrder().ToArray(), "Without a breakfast table nobody needs food.");
            Assert.IsTrue(game.OrderSupplies(StockItem.Paper, 0));
            Assert.IsEmpty(game.ItemsToOrder(), "It is on the way.");

            Open(1, 3, save =>
            {
                save.sheets = 0;
                save.dirtySheets = 5;
                save.soaps = 0;
                save.papers = 1;
            });
            Assert.AreEqual(new[] { StockItem.Soap, StockItem.Paper }, game.ItemsToOrder().ToArray(), "The emptiest first. Sheets in the wash come back.");
            Assert.AreEqual(5, game.AmountOwned(StockItem.Sheet));
        }

        [Test]
        public void ATowelComesFromTheStorage()
        {
            Open(1);
            Assert.IsTrue(game.MustVisitStorage);
            Assert.IsFalse(game.BringTowel(game.Rooms[0]), "Nothing in the hands.");
            Assert.AreEqual(StorageAction.TakeTowels, game.NextAtStorage);
            Assert.IsTrue(game.UseStorage());
            Assert.AreEqual(1, Hands(HandItem.Towel));
            Assert.IsTrue(game.BringTowel(game.Rooms[0]));
            Assert.AreEqual(0, Hands(HandItem.Towel));
            Assert.AreEqual(TowelState.OnTime, game.Stays.Last().Towel);
            Assert.IsFalse(game.MustVisitStorage);
        }

        [Test]
        public void InTheFirstStaysATowelIsSimplyThere()
        {
            Open(1, 0);
            Assert.IsFalse(game.CarriesByHand);
            Assert.AreEqual(StorageAction.None, game.NextAtStorage);
            Assert.IsTrue(game.BringTowel(game.Rooms[0]));
        }

        [Test]
        public void OnePressTakesEverythingForThreePlaces()
        {
            Open(2, 3, save =>
            {
                save.toiletProblem = ToiletProblem.NoPaper;
                save.toiletStartedAt = save.minute;
                save.sheetsInHands = 2;
            });
            Assert.AreEqual(StorageAction.PutSheets, game.NextAtStorage);
            Assert.IsTrue(game.UseStorage());
            Assert.AreEqual((2, 1, 0), (Hands(HandItem.Towel), Hands(HandItem.Paper), Hands(HandItem.DirtySheet)));
            Assert.AreEqual(2, game.Laundry.Dirty);
            Assert.AreEqual(1, game.Stock.AmountOf(StockItem.Paper));
            Assert.IsTrue(game.BringTowel(game.Rooms[0]) && game.BringTowel(game.Rooms[1]) && game.FixToilet());
            Assert.AreEqual(1, game.Stock.AmountOf(StockItem.Paper), "The roll was already taken.");
            Assert.AreEqual(0, Hands(HandItem.Paper));
        }

        [Test]
        public void FourGuestsNeedTwoWalksAndPaperKeepsItsPlace()
        {
            Open(4);
            game.UseStorage();
            Assert.AreEqual(HotelGame.HandSpace, Hands(HandItem.Towel));
            Assert.AreEqual(StorageAction.None, game.NextAtStorage, "The hands are full.");
            SaveData save = game.ToSave();
            save.toiletProblem = ToiletProblem.NoPaper;
            save.toiletStartedAt = save.minute;
            Use(save);
            Assert.AreEqual(StorageAction.TakePaper, game.NextAtStorage);
            Assert.IsTrue(game.UseStorage());
            Assert.AreEqual((2, 1), (Hands(HandItem.Towel), Hands(HandItem.Paper)), "One towel goes back on the shelf.");
            Assert.IsFalse(game.MustVisitStorage);
        }

        [Test]
        public void TheOldSheetGoesToTheBasketByHand()
        {
            Open(0, 3, save => save.rooms[0].state = save.rooms[1].state = RoomState.Dirty);
            int owned = game.SheetsOwned;
            Assert.IsTrue(game.CleanRoom(game.Rooms[0]) && game.CleanRoom(game.Rooms[1]));
            Assert.AreEqual(2, Hands(HandItem.DirtySheet));
            Assert.AreEqual(0, game.Laundry.Dirty);
            Assert.AreEqual(owned, game.SheetsOwned, "The two beds gave back what they took.");
            Assert.IsFalse(game.CanWash);
            Assert.IsTrue(game.MustPutSheets);
            Use(game.ToSave());
            Assert.AreEqual(2, Hands(HandItem.DirtySheet), "Also after loading.");
            Assert.IsTrue(game.UseStorage());
            Assert.AreEqual(2, game.Laundry.Dirty);
            Assert.IsTrue(game.CanWash);
            Assert.IsFalse(game.MustPutSheets);
        }

        [Test]
        public void TowelsCanWaitInTheHands()
        {
            Open(0);
            Assert.AreEqual(StorageAction.PrepareTowels, game.NextAtStorage);
            Assert.IsTrue(game.UseStorage());
            Assert.AreEqual(3, Hands(HandItem.Towel), "One for each room, up to three.");
            Assert.IsFalse(game.UseStorage());
        }

        [Test]
        public void WithoutPaperTheToiletCanStillBeFixed()
        {
            Open(0, 3, save =>
            {
                save.papers = 1;
                save.toiletProblem = ToiletProblem.NoPaper;
                save.toiletStartedAt = save.minute;
            });
            Assert.IsFalse(game.FixToilet(), "First to the storage.");
            SaveData empty = game.ToSave();
            empty.papers = 0;
            Use(empty);
            Assert.IsFalse(game.MustVisitStorage);
            Assert.IsTrue(game.FixToilet(), "Bu Sri has some.");
        }

        [Test]
        public void StaffBringTheirOwnTowels()
        {
            Open(1, 3, save => save.helpers.Add(new Helper { role = HelperRole.Receptionist, isHired = true, paidDay = 40 }));
            Assert.IsFalse(game.MustVisitStorage);
            for (int i = 0; i < 40; i++) game.PassTime(1);
            Assert.AreEqual(TowelState.OnTime, game.Stays.Last().Towel);
            Assert.AreEqual(0, Hands(HandItem.Towel));
        }

        [TestCase(0, SupplyLevel.Empty)]
        [TestCase(4, SupplyLevel.Low)]
        [TestCase(5, SupplyLevel.Enough)]
        public void TheShelfShowsWhatRunsLow(int soaps, SupplyLevel level)
        {
            Open(0, 3, save => save.soaps = soaps); // Four rooms.
            Assert.AreEqual(level, game.LevelOf(StockItem.Soap));
        }
    }
}
