using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class RatingTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.StartingStock = 200;
        }

        /// <summary>A hotel at midnight after day 7 with these reviews. Day 8 is a Monday.</summary>
        private void OpenWithReviews(int count, int stars)
        {
            var save = new SaveData
            {
                minute = GameClock.StartOfDay(8), balance = 100000, ownsPlot = true, landDebt = 1000000,
                isOpen = true, hadPayingGuest = true, demandSeed = 5
            };
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            for (int i = 1; i <= count; i++) save.stays.Add(new Stay { number = i, roomNumber = 1, paidAt = i, leftAt = i + 1, stars = stars });
            game = new HotelGame(values, () => 0.99, save);
        }

        private Guest ReceiveGuest()
        {
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            return guest;
        }

        /// <summary>Good service for some days. Gives the number of guests who paid.</summary>
        private int ServeDays(int days)
        {
            int before = game.Stays.Count;
            for (int i = 0; i < days * GameClock.MinutesPerDay; i++)
            {
                game.PassTime(1);
                if (game.IsGuestDue)
                {
                    Guest guest = ReceiveGuest();
                    if (guest.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
                    else game.AnswerQuestion();
                    game.AssignRoom(game.Rooms.First(room => room.State == RoomState.Ready));
                    game.CollectPayment();
                    game.GuestReachesRoom(guest);
                }
                foreach (Guest guest in game.Guests.Where(guest => guest.State == GuestState.Leaving).ToList()) game.GuestIsGone(guest);
                foreach (Room room in game.Rooms) game.CleanRoom(room);
            }
            return game.Stays.Count - before;
        }

        [Test]
        public void TheFirstReviewsChangeNothing()
        {
            OpenWithReviews(4, 1);
            Assert.AreEqual(RatingEffect.None, game.RatingEffect);
            OpenWithReviews(4, 5);
            Assert.AreEqual(RatingEffect.None, game.RatingEffect);
            OpenWithReviews(5, 1);
            Assert.AreEqual(RatingEffect.Fewer, game.RatingEffect);
        }

        [TestCase(2, 1)]
        [TestCase(3, 1)]
        [TestCase(5, 2)]
        public void SomeoneAlwaysComesAndGoodRatingsBringMore(int stars, int expected)
        {
            OpenWithReviews(10, stars);
            // With two rooms, no more than two of the three visitors of a five star hotel can stay.
            Assert.AreEqual(expected, ServeDays(1));
        }

        [Test]
        public void APoorRatingMeansABiggerDiscountOrARisk()
        {
            OpenWithReviews(10, 2);
            Guest guest = ReceiveGuest();
            Assert.IsTrue(guest.Bargains && guest.MindsRating);
            Assert.AreEqual(20000, game.DiscountAmount);
            Assert.IsTrue(game.AnswerBargain(BargainAnswer.GiveDiscount));
            Assert.IsTrue(guest.HasAgreed);
            Assert.AreEqual(55000, game.PriceFor(guest, game.Rooms[0]), "The room buttons show the agreed price.");
            game.AssignRoom(game.Rooms[0]);
            Assert.AreEqual(55000, game.AmountDue(guest));

            OpenWithReviews(10, 2);
            guest = ReceiveGuest();
            game.AnswerBargain(BargainAnswer.KeepPrice);
            Assert.AreEqual(GuestState.Leaving, guest.State);

            OpenWithReviews(10, 3);
            Assert.IsFalse(ReceiveGuest().MindsRating);
        }

        [Test]
        public void OrdinaryServiceAlwaysRepairsTheWorstRating()
        {
            // No mattress, no towels and no tips: every review gets only three stars.
            OpenWithReviews(20, 1);
            ServeDays(12);
            Assert.AreNotEqual(RatingEffect.Fewer, game.RatingEffect);
        }
    }
}
