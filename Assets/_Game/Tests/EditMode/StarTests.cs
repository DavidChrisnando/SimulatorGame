using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class StarTests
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
            game.AddTestMoney(10000000);
            game.BuyPlot();
            Build(game.Rooms[0]);
            game.OpenBusiness();
        }

        private void Build(Room room)
        {
            while (!room.IsBuilt)
            {
                Assert.IsTrue(game.StartBuilding(room));
                game.FinishBuilding(room);
            }
        }

        private void MeetEverything()
        {
            Build(game.Rooms[1]);
            game.AddTestStays(12); // With 4 stars each.
            foreach (Room room in game.Rooms.Take(2))
            {
                Assert.IsTrue(game.BuyMattress(room));
                Assert.IsTrue(game.BuyFan(room));
            }
            Assert.IsTrue(game.BuyBreakfastDisplay());
            Assert.IsTrue(game.BuyCanopy());
        }

        [Test]
        public void TheChecklistStartsWithRoomTwo()
        {
            Assert.IsFalse(game.IsStarAvailable);
            Build(game.Rooms[1]);
            Assert.IsTrue(game.IsStarAvailable);
            Assert.IsFalse(game.AskForStar());
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0 }, game.StarGoals().Select(goal => goal.Done));
            CollectionAssert.AreEqual(new double[] { 2, 2, 2, 4 }, game.StarGoals().Select(goal => goal.Needed));
        }

        [Test]
        public void AStarIsEarnedOnceAndRaisesThePrice()
        {
            MeetEverything();
            long price = game.RoomPrice(game.Rooms[0]);
            long money = game.Wallet.Balance;
            int earned = 0;
            game.StarEarned += stars => earned++;
            Assert.IsTrue(game.AskForStar());
            Assert.IsFalse(game.AskForStar());
            Assert.AreEqual(1, earned);
            Assert.AreEqual(price + 10000, game.RoomPrice(game.Rooms[0]));
            Assert.AreEqual(money, game.Wallet.Balance, "It is free.");
            Assert.IsFalse(game.IsStarAvailable);
        }

        [Test]
        public void MoneyAloneIsNotEnough()
        {
            MeetEverything();
            SaveData save = game.ToSave();
            foreach (Stay stay in save.stays) stay.stars = 3;
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsFalse(game.CanAskForStar);
            Assert.AreEqual(StarNeed.Rating, game.StarGoals().Single(goal => !goal.IsReached).Need);
        }

        [Test]
        public void ItStaysAfterLoadingAndWithBadReviews()
        {
            MeetEverything();
            game.AskForStar();
            SaveData save = game.ToSave();
            foreach (Stay stay in save.stays) stay.stars = 1;
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            Assert.AreEqual(1, game.Stars);
        }

        [Test]
        public void TheStarOpensTheLandForRoomThree()
        {
            Room third = game.Rooms[2];
            MeetEverything();
            Assert.IsFalse(game.IsForSale(third));
            game.AskForStar();
            Assert.AreEqual(1800000, game.BuildCostLeft(third));
            Assert.AreEqual(3, game.CompareInvestments().Single(item => item.Investment == Investment.NextRoom).RoomNumber);
            Assert.IsTrue(game.StartBuilding(third));
            game = new HotelGame(values, () => 0.5, game.ToSave());
            third = game.Rooms[2];
            Assert.AreEqual(1, third.StagesPaid, "A paid step survives loading.");
            Build(third);
            Assert.AreEqual(3, game.Rooms.Count(room => room.IsBuilt));
            Assert.IsTrue(game.PutRoomFirst(3));
            Assert.AreEqual(1, game.Stars);
        }

        [Test]
        public void KamarThreeCanBeFurnishedLikeTheOthers()
        {
            values.AcCost = 600000;
            values.AcPriceExtra = 30000;
            MeetEverything();
            game.AskForStar();
            Room third = game.Rooms[2];
            Assert.IsFalse(game.BuyMattress(third), "It isn't built yet.");
            Build(third);
            long before = game.RoomPrice(third);
            long money = game.Wallet.Balance;
            Assert.IsTrue(game.BuyMattress(third) && game.BuyFan(third) && game.BuyAc(third));
            Assert.AreEqual(money - values.MattressCost - values.FanCost - 600000, game.Wallet.Balance);
            Assert.Greater(game.RoomPrice(third), before);
            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.IsTrue(game.Rooms[2].HasBetterMattress && game.Rooms[2].HasAc);
        }

        [Test]
        public void ASaveWithTwoRoomsGetsAnEmptyPlaceForTheThird()
        {
            MeetEverything();
            SaveData save = game.ToSave();
            save.rooms.RemoveRange(2, save.rooms.Count - 2);
            game = new HotelGame(values, () => 0.5, save);
            Assert.AreEqual(6, game.Rooms.Count);
            Assert.AreEqual(RoomState.NotBuilt, game.Rooms[2].State);
            Assert.IsTrue(game.AskForStar());
            Assert.IsTrue(game.CanBuild(game.Rooms[2]));
        }

        [Test]
        public void AnOlderSaveCanStillEarnIt()
        {
            MeetEverything();
            SaveData save = game.ToSave();
            save.stars = 0;
            game = new HotelGame(values, () => 0.5, save);
            Assert.IsTrue(game.AskForStar());
        }
    }
}
