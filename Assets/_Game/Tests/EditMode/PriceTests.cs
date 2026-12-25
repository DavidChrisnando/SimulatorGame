using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The prices the player sets, longer and shorter stays, wishes, and saying no.</summary>
    public sealed class PriceTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double luck;

        private Room Room1 => game.Rooms[0];

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.PriceStep = 5000;
            values.LowestPriceChange = -20000;
            values.HighestPriceChange = 50000;
            values.HighestTolerance = 30000;
            values.ExpensiveStayChance = 0.35;
            values.RestPercent = 60;
            values.LongStayPercent = 90;
            values.RestMinutes = 180;
            values.StaysBeforeStock = 100;
            luck = 0.5;
            game = new HotelGame(values, () => luck);
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(Room1);
            game.FinishBuilding(Room1);
            game.OpenBusiness();
            Assert.IsFalse(game.ChangePrice(Room1, 1), "The first guest comes before the prices.");
            game.AddTestStays(1);
        }

        private Guest Next()
        {
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            return guest;
        }

        private void Raise(int steps)
        {
            for (int i = 0; i < Math.Abs(steps); i++) Assert.IsTrue(game.ChangePrice(Room1, Math.Sign(steps)));
        }

        private Stay LetStay(Guest guest)
        {
            game.AnswerQuestion();
            Assert.IsTrue(game.AssignRoom(Room1));
            Assert.IsTrue(game.CollectPayment());
            game.GuestReachesRoom(guest);
            return guest.Stay;
        }

        [Test]
        public void ThePriceHasLimitsAndIsSaved()
        {
            Raise(10);
            Assert.IsFalse(game.ChangePrice(Room1, 1));
            Assert.AreEqual(125000, game.RoomPrice(Room1));
            Assert.AreEqual(75000, game.UsualPrice(Room1));
            game = new HotelGame(values, () => luck, game.ToSave());
            Assert.AreEqual(125000, game.RoomPrice(Room1));
            Assert.IsTrue(game.UseUsualPrice(Room1));
            Raise(-4);
            Assert.IsFalse(game.ChangePrice(Room1, -1));
            Assert.AreEqual(55000, game.RoomPrice(Room1));
        }

        [Test]
        public void AGuestWithEnoughToleranceSaysNothing()
        {
            Raise(3); // 15.000 more, and this guest accepts 15.000.
            Guest guest = Next();
            Assert.IsFalse(game.LeavesBecauseOfPrice());
            Assert.IsFalse(game.MindsPriceOf(Room1));
            Assert.AreEqual(90000, LetStay(guest).Total);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(Complaint.Expensive, guest.Stay.complaint);
            Assert.AreEqual(2, guest.Stay.stars);
        }

        [Test]
        public void ALittleTooExpensiveCanBeTalkedAbout()
        {
            Raise(5);
            Guest guest = Next();
            Assert.IsFalse(game.LeavesBecauseOfPrice());
            Assert.IsTrue(game.MindsPriceOf(Room1));
            game.AnswerQuestion();
            Assert.IsTrue(game.AnswerPrice(true));
            Assert.IsFalse(game.MindsPriceOf(Room1), "Once is enough.");
            Stay stay = LetStay(guest);
            Assert.AreEqual(75000, stay.Total);
            Assert.AreEqual(0, stay.aboveUsual);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(3, stay.stars);
        }

        [Test]
        public void KeepingAHighPriceCanSendTheGuestAway()
        {
            Raise(5);
            Next();
            game.AnswerQuestion();
            Assert.IsFalse(game.AnswerPrice(false), "The chance is 35%.");
            Assert.AreEqual(MissedReason.TooExpensive, game.Missed.Last().reason);
            Assert.AreEqual(RoomState.Ready, Room1.State);
        }

        [Test]
        public void FarTooExpensiveLeavesAtOnce()
        {
            Raise(6);
            Guest guest = Next();
            Assert.IsTrue(game.LeavesBecauseOfPrice());
            Assert.AreEqual(GuestState.Leaving, guest.State);
            Assert.AreEqual(1, game.Missed.Count);
            Assert.IsFalse(game.LeavesBecauseOfPrice());
        }

        [Test]
        public void ACheapRoomGivesABetterReview()
        {
            Raise(-3);
            Guest guest = Next();
            Assert.AreEqual(60000, LetStay(guest).Total);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(4, guest.Stay.stars);
            Assert.AreEqual(Praise.GoodPrice, guest.Stay.praise);
        }

        [TestCase(1, 0, StayLength.Rest, 45000)]
        [TestCase(0, 1, StayLength.TwoNights, 135000)]
        [TestCase(0, 0, StayLength.Night, 75000)]
        public void EachLengthHasItsPrice(double rest, double longer, StayLength length, long price)
        {
            values.RestChance = rest;
            values.LongStayChance = longer;
            Guest guest = Next();
            Assert.AreEqual(length, guest.Length);
            Stay stay = LetStay(guest);
            Assert.AreEqual(price, stay.Total);
            Assert.AreEqual(price, game.Wallet.Transactions.Last().amount);
            int today = game.Clock.Day;
            int nights = HotelGame.NightsOf(length);
            Assert.AreEqual(today + nights, GameClock.DayOf(stay.checkOutAt));
            Assert.AreEqual(nights, Enumerable.Range(today, 6).Count(stay.SleptUntil), "Breakfast after every night.");
        }

        [Test]
        public void AGuestWhoRestsLeavesOnTheSameDay()
        {
            values.RestChance = 1;
            Guest guest = Next();
            LetStay(guest);
            game.PassTime(181);
            Assert.AreEqual(GuestState.Leaving, guest.State);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
        }

        [TestCase(false, false, 0.5, true)]
        [TestCase(true, false, 0.4, false)]
        [TestCase(true, true, 0.4, true)]
        [TestCase(true, true, 0.6, false)]
        public void AWishThatCannotComeTrue(bool insists, bool discount, double answerLuck, bool staysHere)
        {
            values.WishChance = 1;
            values.InsistChance = insists ? 1 : 0;
            luck = 0;
            Guest guest = Next();
            Assert.AreEqual(Facilities.SoftMattress, guest.Wishes);
            Assert.AreEqual(insists, guest.Insists);
            Assert.IsTrue(game.IsWishMissing);
            luck = answerLuck;
            Assert.IsTrue(game.AnswerWish(discount));
            Assert.AreEqual(staysHere, guest.HasAgreed);
            if (!staysHere)
            {
                Assert.AreEqual(MissedReason.NoFacility, game.Missed.Last().reason);
                return;
            }
            Stay stay = LetStay(guest);
            Assert.AreEqual(discount ? 65000 : 75000, stay.Total);
            game.GuestFinishesStay(guest);
            Assert.AreEqual(discount ? 3 : 2, stay.stars);
            Assert.AreEqual(Complaint.ThinMattress, stay.complaint);
        }

        [Test]
        public void AWishThatIsThereCostsNothing()
        {
            values.WishChance = 1;
            luck = 0;
            game.BuyMattress(Room1);
            Guest guest = Next();
            Assert.IsFalse(game.IsWishMissing);
            Assert.IsFalse(game.AnswerWish(true));
            Assert.AreEqual(100000, LetStay(guest).Total);
        }

        [Test]
        public void SayingNoCostsNoStar()
        {
            Guest guest = Next();
            game.AnswerQuestion();
            game.AssignRoom(Room1);
            Assert.IsTrue(game.DeclineGuest());
            Assert.IsFalse(game.DeclineGuest());
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(MissedReason.Declined, guest.LeftBecause);
            Assert.AreEqual(1, game.ReviewCount);
            Assert.IsTrue(game.GuestIsGone(guest));
        }

        [Test]
        public void AChatTellsWhatBothersTheGuestAndMakesATipMoreLikely()
        {
            values.TipChance = 0;
            values.ExtraTipChanceForChat = 0.6;
            Raise(3);
            Guest guest = Next();
            Assert.IsFalse(game.CanChatWith(guest));
            Stay stay = LetStay(guest);
            Assert.IsTrue(game.CanChatWith(guest));
            Assert.AreEqual(Complaint.Expensive, game.ChatWith(guest));
            Assert.IsFalse(game.CanChatWith(guest), "One chat in a stay.");
            game.GuestFinishesStay(guest);
            Assert.Greater(stay.tip, 0);
            Assert.AreEqual(2, stay.stars, "A chat alone gives no star.");
            Assert.IsTrue(GuestOpinion.PointsOf(stay).Any(point => point.Praise == Praise.Friendly));
        }

        [Test]
        public void EveryReviewHasSomethingTheGuestLiked()
        {
            game.AddTestStays(2);
            var loaded = new HotelGame(values, () => 0.5, game.ToSave());
            Stay[] reviews = loaded.Stays.Where(stay => stay.stars > 0).ToArray();
            Assert.GreaterOrEqual(reviews.Length, 2);
            foreach (Stay stay in reviews) Assert.AreNotEqual(Praise.None, GuestOpinion.MainPraise(stay));
            Assert.AreEqual(Praise.Clean, GuestOpinion.MainPraise(new Stay { roomNumber = 1, stars = 1, hadOldSheets = true }));
            Assert.AreEqual(Praise.CoolRoom, GuestOpinion.MainPraise(new Stay { roomNumber = 1, praise = Praise.CoolRoom }), "What was saved stays.");
        }

        [Test]
        public void TheReviewShowsEverythingThatChangedTheStars()
        {
            var stay = new Stay
            {
                roomNumber = 1, hadBetterMattress = true, towelAskedAt = 100, towelDueAt = 160, towelGivenAt = 200, leftAt = 900,
                toiletProblem = ToiletProblem.NoPaper, aboveUsual = 20000
            };
            var points = GuestOpinion.PointsOf(stay);
            CollectionAssert.AreEqual(new[] { Praise.SoftMattress, Praise.Clean }, points.Where(point => point.IsPraise).Select(point => point.Praise));
            CollectionAssert.AreEqual(new[] { Complaint.LateTowel, Complaint.NoPaper, Complaint.Expensive }, points.Where(point => !point.IsPraise).Select(point => point.Complaint));
            Assert.AreEqual(-2, points.Sum(point => point.Stars));
        }
    }
}
