using System.Collections.Generic;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The small evening request of Pak RT, and the guest he sends for it. Day 1 is a Monday, and day 13 has an event.</summary>
    public sealed class FavourTests
    {
        private const int Asks = 19 * 60 + 30;
        private const int GoesHome = 21 * 60;

        private EconomyValues values;
        private HotelGame game;
        private int asked;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.PakRtAsksFavours = true;
            values.StaysBeforeStock = 2;
            values.InvitesPerDay = 2; // With a chance of 0, so only a guest whom Pak RT sends comes along.
        }

        /// <summary>A quiet hotel with one free room at this time.</summary>
        private void Open(int day, int minuteOfDay, System.Action<SaveData> change = null, int stays = 3)
        {
            long now = GameClock.StartOfDay(day) + minuteOfDay;
            var save = new SaveData { minute = now, balance = 100000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = day, hasEarlyGuests = true, hasStock = true, sheets = 3, soaps = 3, papers = 2, hasToilet = true };
            for (int i = 1; i <= stays; i++)
            {
                save.stays.Add(new Stay { number = i, guestNumber = i, roomNumber = 1, stars = 4, arrivedAt = 1, paidAt = 2, checkOutAt = 3, leftAt = 3, roomPrice = 75000 });
            }
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            change?.Invoke(save);
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            asked = 0;
            game.FavourAsked += () => asked++;
        }

        private void PassUntil(int day, int minuteOfDay)
        {
            while (Loop.Goes(game.Clock.Minute < GameClock.StartOfDay(day) + minuteOfDay)) game.PassTime(1);
        }

        private bool AsksOn(int day, System.Action<SaveData> change = null, int stays = 3)
        {
            Open(day, Asks - 1, change, stays);
            Assert.IsFalse(game.IsFavourAsked, "Not before 19.30.");
            game.PassTime(1);
            Assert.AreEqual(game.IsFavourAsked ? 1 : 0, asked);
            return game.IsFavourAsked;
        }

        [Test]
        public void HeAsksOnThreeEveningsAWeekButNotOnAnEvent()
        {
            var days = new List<int>();
            for (int day = 1; day <= 21; day++)
            {
                if (AsksOn(day)) days.Add(day);
            }
            Assert.AreEqual(new[] { 2, 4, 6, 9, 11, 16, 18, 20 }, days, "On day 13 there is an event.");
        }

        [Test]
        public void SoapAndPaperTakeTurns()
        {
            var item = StockItem.Paper;
            foreach (int day in new[] { 2, 4, 6, 9, 11, 16, 18, 20 })
            {
                Assert.IsTrue(AsksOn(day));
                item = item == StockItem.Paper ? StockItem.Soap : StockItem.Paper;
                Assert.AreEqual(item, game.FavourItem, "On day " + day);
            }
        }

        [Test]
        public void HeOnlyAsksAHotelThatCanHelp()
        {
            Assert.IsFalse(AsksOn(2, null, 1), "The player doesn't know the usual days yet.");
            values.StaysBeforeStock = 4;
            Assert.IsFalse(AsksOn(2), "The hotel has no stock yet.");
            values.StaysBeforeStock = 0;
            Assert.IsFalse(AsksOn(2, null, 1));
            Assert.IsTrue(AsksOn(2, null, 2));
            Assert.IsFalse(AsksOn(2, save => save.trouble = new TroubleSave { kind = TroubleKind.Power, startedAt = save.minute - 10 }), "A trouble is enough.");
            values.PakRtAsksFavours = false;
            Assert.IsFalse(AsksOn(2));
        }

        [Test]
        public void AskingStopsLewati()
        {
            Open(2, 19 * 60);
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(60);
            Assert.IsTrue(game.IsFavourAsked);
            Assert.IsFalse(game.IsSkipping);
            Assert.AreEqual(Asks, game.Clock.MinuteOfDay);
        }

        [Test]
        public void GivingTakesOneFromTheStorage()
        {
            Assert.IsTrue(AsksOn(2));
            Assert.IsTrue(game.GiveFavour());
            Assert.AreEqual(2, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(2, game.Stock.AmountOf(StockItem.Paper));
            Assert.AreEqual(100000, game.Wallet.Balance);
            Assert.IsFalse(game.IsFavourAsked);
            Assert.IsFalse(game.GiveFavour() || game.DeclineFavour(), "He asks for one.");

            Assert.IsTrue(AsksOn(4));
            Assert.IsTrue(game.GiveFavour());
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(1, game.Stock.AmountOf(StockItem.Paper));
        }

        [Test]
        public void WithoutOneInTheStorageItCantBeGiven()
        {
            values.CarriesByHand = true;
            Assert.IsTrue(AsksOn(4, save => { save.papers = 0; save.papersInHands = 1; }));
            Assert.AreEqual(1, game.InHands(HandItem.Paper));
            Assert.IsFalse(game.CanGiveFavour);
            Assert.IsFalse(game.GiveFavour());
            Assert.AreEqual(1, game.InHands(HandItem.Paper), "What the owner carries is for the hotel.");
            Assert.IsTrue(game.IsFavourAsked, "There is still time to get one.");
            Assert.IsTrue(game.DeclineFavour());
        }

        [Test]
        public void SayingNoOrNothingCostsNothing()
        {
            values.NightsAreQuick = true;
            foreach (bool answers in new[] { true, false })
            {
                Assert.IsTrue(AsksOn(2));
                double? rating = game.Rating;
                if (answers) Assert.IsTrue(game.DeclineFavour());
                PassUntil(2, GoesHome - 1);
                Assert.AreEqual(!answers, game.IsFavourAsked);
                int changes = 0;
                game.Changed += () => changes++;
                game.PassTime(1);
                Assert.IsFalse(game.IsFavourAsked);
                Assert.AreEqual(answers ? 0 : 1, changes, "The screen hears that he goes home.");
                Assert.IsFalse(game.GiveFavour() || game.DeclineFavour());
                Assert.AreEqual(100000, game.Wallet.Balance);
                Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Soap));
                Assert.AreEqual(rating, game.Rating);
                PassUntil(2, 22 * 60);
                Assert.IsTrue(game.IsQuickNight, "The night passes quickly as always.");
                PassUntil(3, 9 * 60);
                Assert.IsFalse(game.WillPakRtSendGuest);
                Assert.IsFalse(game.Invite());
            }
        }

        [Test]
        public void TheNextDayOneInvitedPersonSurelyComes()
        {
            Assert.IsTrue(AsksOn(2));
            game.GiveFavour();
            Assert.IsFalse(game.WillPakRtSendGuest, "He tells people tomorrow.");
            PassUntil(3, 5 * 60);
            ContinueQuietly(3, 9 * 60);
            Assert.IsTrue(game.WillPakRtSendGuest);
            Assert.IsTrue(game.Invite());
            Assert.IsTrue(game.IsGuestDue);
            Assert.AreEqual(1, game.InvitedGuests);

            ContinueQuietly(3, 10 * 60);
            Assert.IsFalse(game.WillPakRtSendGuest, "Only one person, also after loading.");
            Assert.IsTrue(game.CanInvite);
            Assert.IsFalse(game.Invite());
            Assert.IsFalse(game.CanInvite, "The sure guest counted as an invitation too.");
        }

        [Test]
        public void SomeoneInvitedTheSameEveningDoesntUseUpTheSureGuest()
        {
            Assert.IsTrue(AsksOn(2));
            game.GiveFavour();
            values.InviteChance = values.InviteChanceWhenTidy = 1;
            ContinueQuietly(2, 19 * 60 + 40);
            Assert.IsTrue(game.Invite());
            ContinueQuietly(3, 9 * 60);
            Assert.IsTrue(game.WillPakRtSendGuest);
        }

        [Test]
        public void TheSureGuestIsLostAfterThatDay()
        {
            Assert.IsTrue(AsksOn(2));
            game.GiveFavour();
            ContinueQuietly(4, 9 * 60);
            Assert.IsFalse(game.WillPakRtSendGuest);
            Assert.IsFalse(game.Invite());
        }

        [Test]
        public void ClosingTheGameKeepsHimWaitingAndHisAnswer()
        {
            Assert.IsTrue(AsksOn(4));
            Use(game.ToSave());
            Assert.IsTrue(game.IsFavourAsked);
            Assert.AreEqual(StockItem.Paper, game.FavourItem);
            PassUntil(4, GoesHome - 1);
            Use(game.ToSave());
            Assert.IsTrue(game.GiveFavour());
            Use(game.ToSave());
            Assert.IsFalse(game.IsFavourAsked);
            Assert.AreEqual(1, game.Stock.AmountOf(StockItem.Paper));
            ContinueQuietly(5, 9 * 60);
            Assert.IsTrue(game.WillPakRtSendGuest);

            Assert.IsTrue(AsksOn(4));
            Use(game.ToSave());
            PassUntil(4, GoesHome);
            Assert.IsFalse(game.IsFavourAsked);
        }

        [Test]
        public void AnOlderSaveWasNeverAsked()
        {
            Open(1, 9 * 60);
            Assert.IsFalse(game.IsFavourAsked || game.WillPakRtSendGuest);
            Open(2, 20 * 60);
            Assert.IsFalse(game.IsFavourAsked, "He comes at 19.30 or another day.");
        }

        /// <summary>Continues at this time, on a day without visitors.</summary>
        private void ContinueQuietly(int day, int minuteOfDay)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            Use(save);
        }
    }
}
