using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The room that someone books by phone for the wedding on day 13.</summary>
    public sealed class BookingTests
    {
        private const int Wedding = 13;

        private EconomyValues values;
        private HotelGame game;
        private double luck;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.TakesBookings = true;
            values.StaysBeforeStock = 100;
            values.StaysBeforeToilet = 100;
            values.PriceStep = 5000;
            values.LowestPriceChange = -20000;
            values.HighestPriceChange = 50000;
            values.RestMinutes = 180;
            values.RestPercent = 60;
            values.LongStayPercent = 90;
            luck = 0.7;
            game = new HotelGame(values, () => luck);
            game.TidyLand();
            Build(0);
            game.OpenBusiness();
            game.AddTestStays(4);
        }

        private void Build(int room)
        {
            game.AddTestMoney(2000000);
            while (Loop.Goes(!game.Rooms[room].IsBuilt))
            {
                Assert.IsTrue(game.StartBuilding(game.Rooms[room]));
                game.FinishBuilding(game.Rooms[room]);
            }
        }

        /// <summary>Continues at this time, on a day without other visitors.</summary>
        private void ContinueAt(int day, int hour, int minute = 0, RoomState? room1 = null)
        {
            SaveData save = game.ToSave();
            save.minute = At(day, hour, minute);
            save.plannedDay = day;
            save.visitors.Clear();
            if (room1.HasValue) save.rooms[0].state = room1.Value;
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => luck, save);
        }

        private static long At(int day, int hour, int minute = 0) => GameClock.StartOfDay(day) + hour * 60 + minute;

        private void PassUntil(long minute)
        {
            while (Loop.Goes(game.Clock.Minute < minute)) game.PassTime(1);
        }

        private void GetAsked()
        {
            ContinueAt(Wedding - 1, 8, 58);
            PassUntil(At(Wedding - 1, 9));
            Assert.IsTrue(game.HasBookingToAnswer);
        }

        private void GetBooked()
        {
            GetAsked();
            Assert.IsTrue(game.AcceptBooking(game.Rooms[0]));
        }

        private Guest ServeBookedGuest()
        {
            Assert.IsTrue(game.IsGuestDue);
            Guest guest = game.GuestArrives();
            Assert.IsTrue(guest.IsBooked);
            Assert.IsTrue(game.GuestReachesTable(guest));
            return guest;
        }

        [Test]
        public void SomeoneAsksOnlyTheDayBeforeAWedding()
        {
            int asked = 0;
            foreach (int day in new[] { 11, 12, 13, 26, 40, 54 }) // 27 and 41 have other celebrations, and 55 is a wedding again.
            {
                ContinueAt(day, 8);
                game.BookingAsked += booking => asked = 100 * asked + booking.day;
                PassUntil(At(day, 10));
            }
            Assert.AreEqual(1355, asked);
        }

        [Test]
        public void NobodyAsksWhenItIsTurnedOffOrTheHotelIsTooNew()
        {
            values.TakesBookings = false;
            ContinueAt(Wedding - 1, 8);
            PassUntil(At(Wedding - 1, 10));
            Assert.IsNull(game.Booking);

            values.TakesBookings = true;
            SaveData save = game.ToSave();
            save.minute = At(Wedding - 1, 8);
            save.stays.RemoveRange(2, 2);
            game = new HotelGame(values, () => luck, save);
            PassUntil(At(Wedding - 1, 10));
            Assert.IsNull(game.Booking);
        }

        [Test]
        public void TheQuestionStopsTheFastTime()
        {
            ContinueAt(Wedding - 1, 8, 30);
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(200);
            Assert.IsFalse(game.IsSkipping);
            Assert.AreEqual(At(Wedding - 1, 9), game.Clock.Minute);
        }

        [Test]
        public void SayingNoOrNothingCostsNothing()
        {
            GetAsked();
            Assert.IsTrue(game.DeclineBooking());
            Assert.IsFalse(game.AcceptBooking(game.Rooms[0]));
            Assert.IsFalse(game.DeclineBooking());

            GetAsked();
            double rating = game.Rating;
            PassUntil(At(Wedding, 0));
            Assert.AreEqual(BookingState.Declined, game.Booking.state);
            ContinueAt(Wedding, 13);
            PassUntil(At(Wedding, 16));
            Assert.IsFalse(game.IsGuestDue);
            Assert.AreEqual(0, game.Missed.Count);
            Assert.AreEqual(rating, game.Rating);
        }

        [Test]
        public void TheBookedGuestComesOnTimeAndPaysOnce()
        {
            GetBooked();
            Assert.IsFalse(game.AcceptBooking(game.Rooms[0]), "One booking is one room.");
            ContinueAt(Wedding, 13);
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(300);
            Assert.AreEqual(At(Wedding, 14), game.Clock.Minute);
            Guest guest = ServeBookedGuest();
            Assert.AreEqual(game.Booking.guestNumber, guest.Number);
            Assert.IsFalse(game.DeclineGuest());
            Assert.IsFalse(game.IsGuestDue);

            long before = game.Wallet.Balance;
            Assert.IsTrue(game.AssignRoom(game.Rooms[0]));
            Assert.IsTrue(game.CollectPayment());
            Assert.IsFalse(game.CollectPayment());
            Assert.AreEqual(before + 75000, game.Wallet.Balance);
            Assert.AreEqual(BookingState.Kept, game.Booking.state);
            Assert.AreEqual(75000, game.Booking.price);
            game.GuestReachesRoom(guest);
            PassUntil(At(Wedding, 16));
            Assert.IsFalse(game.IsGuestDue, "They come only once.");
            Assert.AreEqual(0, game.Missed.Count);
        }

        [Test]
        public void ThePriceIsTheUsualOneWhateverThePlayerChanges()
        {
            GetAsked();
            game.ChangePrice(game.Rooms[0], 10);
            game.AcceptBooking(game.Rooms[0]);
            ContinueAt(Wedding, 13);
            game.BuyMattress(game.Rooms[0]);
            PassUntil(At(Wedding, 14));
            Guest guest = ServeBookedGuest();
            Assert.IsFalse(game.LeavesBecauseOfPrice());
            Assert.IsFalse(game.MindsPriceOf(game.Rooms[0]));
            Assert.AreEqual(75000, game.PriceFor(guest, game.Rooms[0]), "As promised, although the room is better now.");
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            Assert.AreEqual(75000, guest.Stay.Total);
            Assert.AreEqual(0, guest.Stay.aboveUsual);
        }

        [TestCase(75000, 90000)]
        [TestCase(85000, 100000)]
        [TestCase(100000, 120000)]
        [TestCase(110000, 130000)]
        [TestCase(120000, 145000)]
        [TestCase(130000, 155000)]
        public void ABookedGuestPaysAFifthMore(long usual, long booked)
        {
            values.BookingExtraPercent = 20;
            values.RoomPrice = usual;
            GetAsked();
            Assert.AreEqual(booked, game.BookingPrice(game.Rooms[0]));
            game.AcceptBooking(game.Rooms[0]);
            game.ChangePrice(game.Rooms[0], 2);
            ContinueAt(Wedding, 13);
            PassUntil(At(Wedding, 14));
            Guest guest = ServeBookedGuest();
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.AssignRoom(game.Rooms[0]));
            Assert.AreEqual(booked, game.AmountDue(guest));
            Assert.IsTrue(game.CollectPayment());
            Assert.IsFalse(game.CollectPayment());
            Assert.AreEqual(before + booked, game.Wallet.Balance);
            Assert.AreEqual(booked, guest.Stay.Total);
            Assert.AreEqual(booked, game.Booking.price);
            Assert.AreEqual(0, guest.Stay.aboveUsual, "They agreed to it, so they don't mind.");
            Assert.IsNull(game.ToSave().FindProblem());
        }

        [Test]
        public void TheExtraStaysTheSameInAnotherRoom()
        {
            values.BookingExtraPercent = 20;
            Build(1);
            game.AddTestMoney(1000000);
            game.BuyMattress(game.Rooms[1]);
            GetAsked();
            game.AcceptBooking(game.Rooms[1]);
            Assert.AreEqual(120000, game.Booking.price);
            ContinueAt(Wedding, 13);
            PassUntil(At(Wedding, 14));
            Guest guest = ServeBookedGuest();
            Assert.AreEqual(75000 + 20000, game.PriceFor(guest, game.Rooms[0]), "A simpler room is cheaper.");

            // The other way round, the better room costs no more than promised.
            Booking promised = game.Booking;
            promised.roomNumber = 1;
            promised.price = 90000;
            promised.extra = 15000;
            Assert.AreEqual(90000, game.PriceFor(guest, game.Rooms[1]));
        }

        [Test]
        public void TheBookedRoomIsCleanedBeforeTheOthers()
        {
            Build(1);
            GetAsked();
            game.AcceptBooking(game.Rooms[1]);
            SaveData save = game.ToSave();
            save.rooms[0].state = save.rooms[1].state = RoomState.Dirty;
            game = new HotelGame(values, () => luck, save);
            Assert.AreEqual(1, game.Tasks()[0].RoomNumber, "The day before it doesn't matter yet.");
            save.minute = At(Wedding, 13);
            save.plannedDay = Wedding;
            save.visitors.Clear();
            game = new HotelGame(values, () => luck, save);
            Assert.AreEqual(2, game.Tasks()[0].RoomNumber);
            Assert.AreEqual(At(Wedding, 14), game.Tasks()[0].DueAt);
            Assert.AreEqual(HotelTask.NoLimit, game.Tasks()[1].DueAt);
            PassUntil(At(Wedding, 14, 1));
            Assert.AreEqual(TaskKind.BookedGuest, game.Tasks()[0].Kind);
        }

        [Test]
        public void ABookingFromBeforeTheExtraKeepsItsPrice()
        {
            GetBooked();
            Assert.AreEqual(0, game.Booking.extra);
            values.BookingExtraPercent = 20;
            ContinueAt(Wedding, 13);
            PassUntil(At(Wedding, 14));
            Assert.AreEqual(75000, game.PriceFor(ServeBookedGuest(), game.Rooms[0]));
        }

        [Test]
        public void WithoutAReadyRoomTheGuestWaitsThenLeavesAndGivesOneStar()
        {
            GetBooked();
            ContinueAt(Wedding, 13, 0, RoomState.Dirty);
            int waited = 0, reviews = game.ReviewCount;
            game.BookedGuestWaits += booking => waited++;
            PassUntil(At(Wedding, 13, 39));
            Assert.IsFalse(game.IsBookedGuestOutside);
            PassUntil(At(Wedding, 13, 40));
            Assert.IsTrue(game.IsBookedGuestOutside && !game.IsBookedGuestWaiting, "They walk up to the gate.");
            PassUntil(At(Wedding, 14, 29));
            Assert.AreEqual(1, waited);
            Assert.IsTrue(game.IsBookedGuestWaiting);
            Assert.AreEqual(4, game.Rating);
            PassUntil(At(Wedding, 14, 30));
            Assert.AreEqual(BookingState.Broken, game.Booking.state);
            Assert.AreEqual(MissedReason.BookingBroken, game.Missed.Single().reason);
            Assert.AreEqual(3.4, game.Rating, 0.001, "Four times 4 stars, and one star.");
            Assert.AreEqual(reviews + 1, game.ReviewCount);
            PassUntil(At(Wedding, 16));
            Assert.AreEqual(1, game.Missed.Count);
            Assert.AreEqual(1, game.SummaryOf(Wedding).GuestsMissed);

            game = new HotelGame(values, () => luck, game.ToSave());
            Assert.AreEqual(3.4, game.Rating, 0.001);
            Assert.AreEqual(BookingState.Broken, game.Booking.state);
        }

        [Test]
        public void CleaningTheRoomInTimeStillSavesTheBooking()
        {
            GetBooked();
            ContinueAt(Wedding, 13, 0, RoomState.Dirty);
            PassUntil(At(Wedding, 14, 20));
            Assert.IsFalse(game.IsGuestDue);
            Assert.IsTrue(game.CleanRoom(game.Rooms[0]));
            Assert.IsFalse(game.IsBookedGuestWaiting || game.IsBookedGuestOutside);
            ServeBookedGuest();
        }

        [Test]
        public void AnotherReadyRoomIsFineToo()
        {
            Build(1);
            GetBooked();
            ContinueAt(Wedding, 13, 0, RoomState.Dirty);
            PassUntil(At(Wedding, 14));
            Guest guest = ServeBookedGuest();
            Assert.IsTrue(game.AssignRoom(game.Rooms[1]));
            Assert.IsTrue(game.CollectPayment());
            Assert.AreEqual(2, game.Booking.roomNumber);
            Assert.AreEqual(BookingState.Kept, game.Booking.state);
            Assert.AreEqual(75000, guest.Stay.Total);
        }

        [Test]
        public void NobodyElseGetsTheRoomThatDay()
        {
            Build(1);
            GetBooked();
            Assert.IsFalse(game.IsKeptForBooking(game.Rooms[0]));
            ContinueAt(Wedding, 10);
            Assert.IsTrue(game.IsKeptForBooking(game.Rooms[0]));
            Assert.IsTrue(game.CanGuestArrive, "Kamar 2 is free.");
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            game.AnswerQuestion();
            Assert.IsFalse(game.AssignRoom(game.Rooms[0]));
            Assert.IsTrue(game.AssignRoom(game.Rooms[1]));
            game.CollectPayment();
            game.GuestReachesRoom(guest);
            Assert.IsFalse(game.CanGuestArrive);
            PassUntil(At(Wedding, 14));
            ServeBookedGuest();
        }

        [Test]
        public void SomeoneWhoLeavesInTimeMayUseTheRoomTheNightBefore()
        {
            GetBooked();
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            game.AnswerQuestion();
            Assert.IsTrue(game.AssignRoom(game.Rooms[0]));
            game.CollectPayment();
            Assert.LessOrEqual(guest.Stay.checkOutAt, At(Wedding, 10));
        }

        [Test]
        public void NobodyAsksForSeveralNightsWhenOnlyTheHeldRoomIsFree()
        {
            values.LongStayChance = 1;
            GetBooked();
            Assert.AreEqual(StayLength.Night, game.GuestArrives().Length);
        }

        [Test]
        public void ARoomThatIsStillTakenByThenCanNotBePromised()
        {
            Build(1);
            values.LongStayChance = 1;
            ContinueAt(Wedding - 1, 8, 30);
            Guest guest = game.GuestArrives();
            Assert.AreNotEqual(StayLength.Night, guest.Length);
            game.GuestReachesTable(guest);
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            game.GuestReachesRoom(guest);
            PassUntil(At(Wedding - 1, 9));
            Assert.IsFalse(game.AcceptBooking(game.Rooms[0]));
            Assert.IsFalse(game.AcceptBooking(game.Rooms[2]), "It isn't built.");
            Assert.IsTrue(game.AcceptBooking(game.Rooms[1]));
        }

        [Test]
        public void TheLastFreeRoomIsNotTakenFromAGuestAtTheTable()
        {
            values.LongStayChance = 1;
            ContinueAt(Wedding - 1, 8, 58);
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            PassUntil(At(Wedding - 1, 9));
            Assert.IsFalse(game.CanBook(game.Rooms[0]));
            game.DeclineGuest();
            Assert.IsTrue(game.CanBook(game.Rooms[0]));
        }

        [Test]
        public void LoadingAtAnyMomentKeepsTheBooking()
        {
            GetAsked();
            game = new HotelGame(values, () => luck, game.ToSave());
            Assert.IsTrue(game.HasBookingToAnswer);
            game.AcceptBooking(game.Rooms[0]);
            ContinueAt(Wedding, 13, 59);
            PassUntil(At(Wedding, 14));
            Guest guest = ServeBookedGuest();
            game.AssignRoom(game.Rooms[0]);

            SaveData save = game.ToSave();
            Assert.AreEqual(0, save.visitors.Count, "The booked guest isn't an ordinary visitor.");
            game = new HotelGame(values, () => luck, save);
            Assert.AreEqual(guest.Number, ServeBookedGuest().Number);
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            game = new HotelGame(values, () => luck, game.ToSave());
            Assert.IsFalse(game.IsGuestDue);
            Assert.AreEqual(BookingState.Kept, game.Booking.state);
        }

        [Test]
        public void ABusyTableDoesNotKeepTheBookedGuestWaitingPastMidnight()
        {
            Build(1);
            GetBooked();
            ContinueAt(Wedding, 13, 50);
            game.GuestReachesTable(game.GuestArrives());
            PassUntil(At(Wedding, 23, 59));
            Assert.IsTrue(game.HasBookedGuest, "A room is ready, so they wait for their turn.");
            PassUntil(At(Wedding + 1, 0));
            Assert.AreEqual(BookingState.Broken, game.Booking.state);
            Assert.AreEqual(1, game.Missed.Count);
        }

        [Test]
        public void ABookedGuestAtTheTableIsNotLostByLoadingAfterMidnight()
        {
            GetBooked();
            ContinueAt(Wedding, 13, 59);
            PassUntil(At(Wedding, 14));
            ServeBookedGuest();
            PassUntil(At(Wedding + 1, 1));
            game = new HotelGame(values, () => luck, game.ToSave());
            game.PassTime(2);
            Guest guest = ServeBookedGuest();
            game.AssignRoom(game.Rooms[0]);
            Assert.IsTrue(game.CollectPayment());
            Assert.AreEqual(Wedding + 1, GameClock.DayOf(guest.Stay.checkOutAt), "Still one night.");
        }

        [Test]
        public void OlderAndDamagedSavesAreHandled()
        {
            SaveData save = game.ToSave();
            Assert.AreEqual(0, save.booking.day);
            save.booking = null;
            Assert.IsNull(save.FindProblem());
            Assert.IsNull(new HotelGame(values, () => luck, save).Booking);
            save.booking = new Booking { day = 13, state = BookingState.Accepted, roomNumber = 2 };
            Assert.IsNotNull(save.FindProblem(), "Kamar 2 isn't built.");
            save.booking.state = (BookingState)99;
            Assert.IsNotNull(save.FindProblem());
        }
    }
}
