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
            game.TidyLand();
            Build(game.Rooms[0]);
            game.OpenBusiness();
        }

        private void Build(Room room)
        {
            while (Loop.Goes(!room.IsBuilt))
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
            Assert.AreEqual(2100000, game.BuildCostLeft(third));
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
            Assert.AreEqual(8, game.Rooms.Count);
            Assert.AreEqual(RoomState.NotBuilt, game.Rooms[2].State);
            Assert.IsTrue(game.AskForStar());
            Assert.IsTrue(game.CanBuild(game.Rooms[2]));
        }

        /// <summary>One star and three rooms, with enough money for everything.</summary>
        private void StartWithThreeRooms()
        {
            values.RoomExtras = new[] { new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 } };
            values.AcCost = 600000;
            values.AcPriceExtra = 30000;
            MeetEverything();
            game.AskForStar();
            game.AddTestMoney(20000000);
            Build(game.Rooms[2]);
        }

        private void Reviews(int stars)
        {
            SaveData save = game.ToSave();
            foreach (Stay stay in save.stays) stay.stars = stars;
            game = new HotelGame(values, () => 0.5, save);
        }

        private void MeetEverythingAgain()
        {
            StartWithThreeRooms();
            game.BuyWestLand();
            Build(game.Rooms[3]);
            foreach (Room room in game.Rooms.Where(room => room.IsBuilt))
            {
                game.BuyMattress(room);
                game.BuyFan(room);
            }
            Assert.IsTrue(game.Buy(game.Rooms[0], UpgradeKind.Bathroom));
            Assert.IsTrue(game.Buy(game.Rooms[3], UpgradeKind.Bathroom));
            Reviews(5);
        }

        [Test]
        public void TheSecondStarNeedsABiggerAndBetterHotel()
        {
            StartWithThreeRooms();
            Assert.IsTrue(game.IsStarAvailable);
            CollectionAssert.AreEqual(new[] { StarNeed.Rooms, StarNeed.Cooling, StarNeed.Bathrooms, StarNeed.Rating }, game.StarGoals().Select(goal => goal.Need));
            CollectionAssert.AreEqual(new[] { 3, 2, 0, 4 }, game.StarGoals().Select(goal => goal.Done));
            CollectionAssert.AreEqual(new[] { 4, 4, 2, 4.3 }, game.StarGoals().Select(goal => goal.Needed));
            Assert.IsFalse(game.AskForStar());

            Assert.AreEqual(UpgradeKind.Mattress, game.UpgradeForStar(out Room room)?.Kind, "A fan needs the mattress first.");
            Assert.AreEqual(3, room.Number);
            game.BuyMattress(room);
            Assert.AreEqual(UpgradeKind.Fan, game.UpgradeForStar(out room)?.Kind);
            game.BuyFan(room);
            Assert.AreEqual(UpgradeKind.Bathroom, game.UpgradeForStar(out room)?.Kind);
            Assert.AreEqual(1, room.Number);
        }

        [Test]
        public void TheSecondStarIsEarnedOnceAndKept()
        {
            MeetEverythingAgain();
            Assert.IsNull(game.UpgradeForStar(out _));
            long price = game.RoomPrice(game.Rooms[0]);
            Assert.IsTrue(game.AskForStar());
            Assert.IsFalse(game.AskForStar());
            Assert.AreEqual(2, game.Stars);
            Assert.AreEqual(price + 10000, game.RoomPrice(game.Rooms[0]));
            Reviews(3);
            Assert.AreEqual(2, game.Stars);
        }

        [Test]
        public void ARoomWithoutAFanOrAFairRatingIsNotEnough()
        {
            MeetEverythingAgain();
            Reviews(4);
            Assert.AreEqual(StarNeed.Rating, game.StarGoals().Single(goal => !goal.IsReached).Need);
            Reviews(5);
            game.BuyWestLand();
            while (Loop.Goes(!game.HasUpstairs))
            {
                game.StartUpstairs();
                game.FinishUpstairs();
            }
            Build(game.Rooms[4]);
            Assert.AreEqual(StarNeed.Cooling, game.StarGoals().Single(goal => !goal.IsReached).Need, "Every open room counts.");
        }

        [Test]
        public void OfficesPayMoreForARoomWithEverythingWhileTheReviewsAreGood()
        {
            values.OfficeGuestChance = 1;
            values.OfficeExtra = 30000;
            MeetEverythingAgain();
            Assert.IsFalse(game.DoOfficesSendGuests, "First the star.");
            game.AskForStar();
            Reviews(4);
            Assert.IsFalse(game.DoOfficesSendGuests);
            Reviews(5);
            Assert.IsTrue(game.DoOfficesSendGuests);
            Assert.IsTrue(game.BuyAc(game.Rooms[0]));

            for (int i = 0; i < 3 * 24 * 60 && game.GuestAtTable == null; i++)
            {
                game.PassTime(1);
                if (game.IsGuestDue) game.GuestArrives();
                Guest coming = game.Guests.FirstOrDefault(one => one.State == GuestState.Arriving);
                if (coming != null) game.GuestReachesTable(coming);
            }
            Guest guest = game.GuestAtTable;
            Assert.IsTrue(guest.IsFromOffice);
            Assert.IsFalse(game.IsWishMissing);
            Assert.IsTrue(game.AnswerQuestion());
            Assert.AreEqual(game.RoomPrice(game.Rooms[0]) + 30000, game.PriceFor(guest, game.Rooms[0]));
            Assert.AreEqual(game.RoomPrice(game.Rooms[3]), game.PriceFor(guest, game.Rooms[3]), "It has no AC.");
            game.AssignRoom(game.Rooms[0]);
            Assert.IsTrue(game.CollectPayment());
            Assert.AreEqual(30000, game.Stays.Last().priceChange);
        }

        [TestCase(1, false)]
        [TestCase(2, true)]
        [TestCase(3, true)]
        public void UniformsComeWithTheSecondStar(int stars, bool expected)
        {
            SaveData save = game.ToSave();
            save.stars = stars;
            Assert.AreEqual(expected, new HotelGame(values, () => 0.5, save).HasUniforms);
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
