using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The second floor, with Kamar 5 and Kamar 6 on it.</summary>
    public sealed class FloorTests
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
            game.AddTestMoney(30000000);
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
            Build(3);
            game.BuyWestLand();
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

        private void BuildFloor()
        {
            while (Loop.Goes(!game.HasUpstairs))
            {
                Assert.IsTrue(game.StartUpstairs());
                Assert.IsTrue(game.FinishUpstairs());
            }
        }

        private SaveData Reload(System.Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            return save;
        }

        [Test]
        public void TheFloorComesAfterFourRoomsAndInTwoSteps()
        {
            Assert.IsFalse(game.IsUpstairsOffered);
            Assert.IsFalse(game.StartUpstairs());
            Build(4);
            Assert.IsTrue(game.IsUpstairsForSale);
            Assert.IsFalse(game.StartBuilding(game.Rooms[4]), "First the stairs.");
            Assert.AreEqual(1500000, game.UpstairsCost);

            var grown = new System.Collections.Generic.List<int>();
            game.UpstairsGrew += grown.Add;
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.StartUpstairs());
            Assert.IsFalse(game.StartUpstairs(), "One step at a time.");
            Assert.IsFalse(game.CanSkip, "Hours don't pass while the workers are busy.");
            Assert.AreEqual(0, game.UpstairsStagesDone);
            Assert.IsTrue(game.FinishUpstairs());
            Assert.IsFalse(game.FinishUpstairs());
            Assert.IsFalse(game.HasUpstairs);
            Assert.AreEqual(2500000, game.UpstairsCost);
            BuildFloor();
            Assert.IsFalse(game.IsUpstairsOffered);
            Assert.AreEqual(new[] { 1, 2 }, grown.ToArray());
            Assert.AreEqual(before - 4000000, game.Wallet.Balance);
            Assert.AreEqual(2, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.Upstairs));

            Build(5);
            Build(6);
            Assert.AreEqual(before - 9200000, game.Wallet.Balance);
            Assert.AreEqual(6, game.BuiltRooms);
        }

        [Test]
        public void GuestsMustLikeTheHotelUntilTheWorkStarts()
        {
            Build(4);
            Reload(save => save.stays.ForEach(stay => stay.stars = 3));
            Assert.IsTrue(game.IsUpstairsOffered, "The player sees what is needed.");
            Assert.IsFalse(game.IsUpstairsForSale);
            Assert.IsFalse(game.StartUpstairs());
            Reload(save => save.stays.ForEach(stay => stay.stars = 5));
            Assert.IsTrue(game.StartUpstairs());
            game.FinishUpstairs();
            Reload(save => save.stays.ForEach(stay => stay.stars = 3));
            Assert.IsTrue(game.IsUpstairsForSale, "Half a floor can always be finished.");
        }

        [Test]
        public void WithoutEnoughMoneyNothingIsBuilt()
        {
            Build(4);
            game.Wallet.TrySpend(game.Wallet.Balance - 1499999, TransactionKind.Supplies);
            Assert.IsTrue(game.IsUpstairsForSale);
            Assert.IsFalse(game.CanBuildUpstairs);
            Assert.IsFalse(game.StartUpstairs());
            Assert.AreEqual(0, game.UpstairsStagesPaid);
            Assert.AreEqual(1499999, game.Wallet.Balance);
        }

        [Test]
        public void AStepThatIsPaidForIsFinishedAfterLoading()
        {
            Build(4);
            game.StartUpstairs();
            Reload();
            Assert.IsFalse(game.IsUpstairsBeingBuilt);
            Assert.AreEqual(1, game.UpstairsStagesDone);
            game.StartUpstairs();
            Reload();
            Assert.IsTrue(game.HasUpstairs);
            game.StartBuilding(game.Rooms[4]);
            Reload();
            Assert.AreEqual(1, game.Rooms[4].StagesPaid);
            Build(5);
            Reload();
            Assert.IsTrue(game.Rooms[4].IsBuilt);
            Assert.IsFalse(game.Rooms[5].IsBuilt);
        }

        [Test]
        public void AnOlderHotelWithFourRoomsKeepsEverything()
        {
            Build(4);
            long money = game.Wallet.Balance;
            Reload(save =>
            {
                save.rooms.RemoveRange(4, save.rooms.Count - 4);
                save.upstairsStages = 0;
                save.hasUpstairs = false;
            });
            Assert.AreEqual(8, game.Rooms.Count);
            Assert.AreEqual(4, game.BuiltRooms);
            Assert.AreEqual(money, game.Wallet.Balance);
            Assert.IsTrue(game.IsUpstairsForSale);
        }

        [Test]
        public void ARoomCannotStandInTheAir()
        {
            Build(4);
            BuildFloor();
            Build(5);
            SaveData save = game.ToSave();
            save.hasUpstairs = false;
            Assert.IsNotNull(save.FindProblem());
        }

        [Test]
        public void TheAdviceCountsTheFloorToo()
        {
            InvestmentAdvice Room() => game.CompareInvestments().Single(advice => advice.Investment == Investment.NextRoom);
            Build(4);
            Assert.AreEqual(5, Room().RoomNumber);
            Assert.AreEqual(6600000, Room().Cost);
            game.StartUpstairs();
            game.FinishUpstairs();
            Assert.AreEqual(5100000, Room().Cost);
            BuildFloor();
            Assert.AreEqual(2600000, Room().Cost);
        }

        [Test]
        public void TheStairsTakeSariTimeAndAMotherStaysDownstairs()
        {
            Assert.AreEqual(6, RoomPlan.ExtraMinutesTo(5));
            Assert.AreEqual(6, RoomPlan.ExtraMinutesTo(6));
            Assert.AreEqual(0, RoomPlan.ExtraMinutesBetween(5, 6));
            Assert.AreEqual(6, RoomPlan.ExtraMinutesBetween(6, 2), "Straight down the stairs.");
            Assert.AreEqual(10, RoomPlan.ExtraMinutesBetween(5, 1), "Past the stairs, although it is right below.");
            Assert.AreEqual(RoomPlan.ExtraMinutesBetween(4, 5), RoomPlan.ExtraMinutesBetween(5, 4));
            Assert.AreEqual(new[] { 5, 6, 7, 8, 0, 0, 0, 0 }, new[] { 1, 2, 3, 4, 5, 6, 7, 8 }.Select(RoomPlan.RoomAbove).ToArray());
            Assert.IsFalse(Room.IsNearToilet(5));
            Assert.AreEqual(14, RoomPlan.ExtraMinutesTo(8), "The far end of the long floor.");
        }

        // The longer floor, for Kamar 7 and Kamar 8

        /// <summary>Six rooms and two stars, or fewer stars to see what is missing.</summary>
        private void ContinueWithSixRooms(int stars)
        {
            Build(4);
            BuildFloor();
            Build(5);
            Build(6);
            Reload(save => save.stars = stars);
        }

        [Test]
        public void TheLongFloorNeedsSixRoomsAndTwoStars()
        {
            ContinueWithSixRooms(1);
            Assert.IsFalse(game.IsUpstairsOffered);
            Assert.IsFalse(game.StartUpstairs());
            Reload(save => save.stars = 2);
            Assert.IsTrue(game.IsLongFloorNext);
            Assert.AreEqual(3000000, game.UpstairsCost);
            Assert.IsFalse(game.StartBuilding(game.Rooms[6]), "First the floor.");
            Assert.IsTrue(game.StartUpstairs());
            Assert.IsTrue(game.HasUpstairs, "The rooms that are there stay open while the workers are busy.");
            Assert.IsFalse(game.HasLongFloor);
            Assert.IsTrue(game.FinishUpstairs());
            Assert.IsTrue(game.HasLongFloor);
            Build(7);
            Build(8);
            Assert.AreEqual(8, game.BuiltRooms);
            Assert.IsFalse(game.IsUpstairsOffered);
            Reload();
            Assert.AreEqual(8, game.BuiltRooms);
        }

        [Test]
        public void AFloorFromBeforeTheLongOneStaysShortAndIsNotLost()
        {
            ContinueWithSixRooms(2);
            Reload(save => save.rooms.RemoveRange(6, 2));
            Assert.IsTrue(game.HasUpstairs);
            Assert.IsFalse(game.HasLongFloor);
            Assert.AreEqual(8, game.Rooms.Count);
            Assert.IsTrue(game.IsUpstairsForSale);
        }

        [Test]
        public void ARoomNeedsTheLongFloorBelowIt()
        {
            ContinueWithSixRooms(2);
            BuildLongFloor();
            Build(7);
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            save.upstairsStages = 2;
            Assert.IsNotNull(save.FindProblem());
        }

        [Test]
        public void TheAdviceCountsTheLongFloor()
        {
            InvestmentAdvice Room() => game.CompareInvestments().Single(advice => advice.Investment == Investment.NextRoom);
            ContinueWithSixRooms(2);
            Assert.AreEqual(7, Room().RoomNumber);
            Assert.AreEqual(6000000, Room().Cost);
            BuildLongFloor();
            Assert.AreEqual(3000000, Room().Cost);
        }

        private void BuildLongFloor()
        {
            Assert.IsTrue(game.StartUpstairs());
            Assert.IsTrue(game.FinishUpstairs());
        }
    }
}
