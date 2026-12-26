using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>A guest who would like some tea in the evening, when there is little else to do.</summary>
    public sealed class TeaTests
    {
        private const int Friday = 5;
        private const int Evening = 19 * 60;

        private EconomyValues values;
        private HotelGame game;
        private double chance;
        private int asked;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.StaysBeforeStock = values.StaysBeforeToilet = 100;
            values.GuestsAskForTea = true;
            values.ExtraTipChanceForTea = 0.1;
            values.NightsAreQuick = true;
            values.Troubles = new TroubleValues { roomsNeeded = 1, fewestDays = 1, mostDays = 1, minutesToFix = 90, quietChance = 0.65f };
            chance = 0.5;
            asked = 0;
            game = new HotelGame(values, () => chance);
            game.AddTestMoney(5000000);
            game.TidyLand();
            Build(1);
            game.OpenBusiness();
            Build(2);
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

        /// <summary>Continues at 19.00 with guests who stay until the next morning in the first rooms.</summary>
        private void Continue(int day = Friday, int guests = 1, int earlierStays = 2, Action<SaveData> change = null)
        {
            game.AddTestStays(earlierStays);
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + Evening;
            save.plannedDay = day;
            save.visitors.Clear();
            for (int i = 0; i < guests; i++)
            {
                save.rooms[i].state = RoomState.Occupied;
                save.stays.Add(new Stay
                {
                    number = earlierStays + i + 1, roomNumber = i + 1, guestNumber = i + 1, arrivedAt = save.minute - 90, paidAt = save.minute - 60,
                    checkOutAt = GameClock.StartOfDay(day + 1) + 10 * 60, roomPrice = 75000
                });
            }
            save.trouble = new TroubleSave { nextAt = save.minute + 100 * GameClock.MinutesPerDay, nextKind = TroubleKind.Power };
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            Restore(save);
        }

        private void Restore(SaveData save)
        {
            game = new HotelGame(values, () => chance, save);
            game.TeaAsked += _ => asked++;
        }

        private void PassUntil(int hour, int minute, int day = Friday)
        {
            while (Loop.Goes(game.Clock.Minute < GameClock.StartOfDay(day) + hour * 60 + minute)) game.PassTime(1);
        }

        private Guest InRoom(int number) => game.GuestIn(game.Rooms[number - 1]);

        [Test]
        public void AGuestAsksOnceAndGetsTeaForNothing()
        {
            Continue(guests: 2);
            PassUntil(19, 19);
            Assert.IsNull(game.GuestWantingTea);
            PassUntil(19, 20);
            Guest guest = game.GuestWantingTea;
            Assert.IsNotNull(guest);
            Assert.AreEqual(game.Clock.Minute, guest.Stay.teaAskedAt);
            Assert.IsFalse(game.GiveTea(null));
            Assert.IsFalse(game.GiveTea(game.Guests.Single(other => other != guest)), "Nobody else asked.");
            long money = game.Wallet.Balance;
            PassUntil(19, 40);
            Assert.IsTrue(game.GiveTea(guest));
            Assert.IsFalse(game.GiveTea(guest));
            Assert.AreEqual(game.Clock.Minute, guest.Stay.teaGivenAt);
            Assert.IsNull(game.GuestWantingTea);
            Assert.AreEqual(money, game.Wallet.Balance);
            Assert.IsTrue(game.CanChatWith(guest), "The chat comes afterwards.");
            PassUntil(23, 0);
            Assert.AreEqual(1, asked, "One guest in an evening.");
        }

        [TestCase(1, 1)]
        [TestCase(2, 0)]
        [TestCase(3, 1)]
        [TestCase(4, 0)]
        [TestCase(5, 1)]
        [TestCase(6, 0)]
        [TestCase(7, 1)]
        [TestCase(8, 1)]
        [TestCase(9, 0)]
        public void OnThreeEveningsPakRtComesInstead(int day, int expected)
        {
            Continue(day);
            PassUntil(20, 0, day);
            Assert.AreEqual(expected, asked);
        }

        [Test]
        public void NobodyAsksTooEarlyInTheGameOrDuringATrouble()
        {
            Continue(earlierStays: 0);
            PassUntil(20, 0);
            Assert.AreEqual(0, asked, "This is the first stay.");

            SetUp();
            Continue(change: save => save.trouble = new TroubleSave { kind = TroubleKind.Power, startedAt = save.minute });
            PassUntil(20, 0);
            Assert.AreEqual(TroubleKind.Power, game.Trouble.Kind);
            Assert.AreEqual(0, asked);

            SetUp();
            values.GuestsAskForTea = false;
            Continue();
            PassUntil(20, 0);
            Assert.AreEqual(0, asked);
        }

        [Test]
        public void SomeoneWhoLeavesBeforeTheMorningDoesNotAsk()
        {
            Continue(change: save => save.stays.Last().checkOutAt = GameClock.StartOfDay(Friday) + 23 * 60);
            PassUntil(20, 0);
            Assert.AreEqual(0, asked);
        }

        [TestCase(-10, false)] // Asked before and still waiting.
        [TestCase(20, false)]
        [TestCase(120, false)] // 21.00
        [TestCase(121, true)]
        public void ATowelComesFirst(int minutesFromNow, bool wantsTea)
        {
            void PlanTowel(SaveData save, int room)
            {
                Stay stay = save.stays.Last(one => one.roomNumber == room && !one.HasLeft);
                stay.towelAskedAt = save.minute + minutesFromNow;
                stay.towelDueAt = stay.towelAskedAt + 60;
            }

            Continue(change: save => PlanTowel(save, 1));
            PassUntil(19, 20);
            Assert.AreEqual(wantsTea, game.GuestWantingTea != null);

            SetUp();
            chance = 0; // The first one who can.
            Continue(guests: 2, change: save => PlanTowel(save, 1));
            PassUntil(19, 20);
            Assert.AreEqual(InRoom(wantsTea ? 1 : 2), game.GuestWantingTea);
        }

        [Test]
        public void AfterTheTowelTheGuestCanAsk()
        {
            Continue(change: save =>
            {
                Stay stay = save.stays.Last();
                stay.towelAskedAt = stay.towelGivenAt = save.minute - 10;
                stay.towelDueAt = save.minute + 50;
            });
            PassUntil(19, 20);
            Assert.IsNotNull(game.GuestWantingTea);
        }

        [Test]
        public void AskingStopsLewatiAndThePlayerMayPressItAgain()
        {
            Continue();
            Assert.IsTrue(game.StartSkipping());
            PassUntil(19, 20);
            Assert.IsFalse(game.IsSkipping);
            Assert.IsTrue(game.StartSkipping());
            PassUntil(20, 0);
            Assert.IsTrue(game.IsSkipping);
            Assert.IsNotNull(game.GuestWantingTea);
        }

        [Test]
        public void TheWishEndsWithoutAnyHarmAndTheNightIsQuick()
        {
            Continue();
            PassUntil(20, 59);
            Guest guest = game.GuestWantingTea;
            Assert.IsNotNull(guest);
            Assert.IsEmpty(game.Tasks(), "It is a wish, not work.");
            int changes = 0;
            game.Changed += () => changes++;
            PassUntil(21, 0);
            Assert.IsNull(game.GuestWantingTea);
            Assert.AreEqual(1, changes, "The screen has to notice.");
            Assert.IsFalse(game.GiveTea(guest));
            PassUntil(22, 0);
            Assert.IsTrue(game.IsQuickNight);

            var plain = new Stay { roomNumber = 1, arrivedAt = guest.Stay.arrivedAt, paidAt = guest.Stay.paidAt, roomPrice = 75000 };
            CollectionAssert.AreEqual(GuestOpinion.PointsOf(plain), GuestOpinion.PointsOf(guest.Stay));
        }

        [Test]
        public void TheWishEndsWithTheStay()
        {
            Continue();
            PassUntil(19, 30);
            Guest guest = game.GuestWantingTea;
            Assert.IsTrue(game.GuestFinishesStay(guest));
            Assert.IsNull(game.GuestWantingTea);
            Assert.IsFalse(game.GiveTea(guest));
        }

        [Test]
        public void ALongStayAsksOnlyOnce()
        {
            Continue(change: save =>
            {
                Stay stay = save.stays.Last();
                stay.length = StayLength.ThreeNights;
                stay.checkOutAt = GameClock.StartOfDay(Friday + 3) + 10 * 60;
            });
            PassUntil(20, 0, Friday + 2); // Sunday.
            Assert.AreEqual(1, asked);
            Assert.IsNull(game.GuestWantingTea, "Yesterday's wish doesn't come back.");
        }

        [Test]
        public void TheWishAndTheTeaAreSaved()
        {
            Continue();
            PassUntil(19, 30);
            long askedAt = game.GuestWantingTea.Stay.teaAskedAt;
            Restore(game.ToSave());
            Assert.AreEqual(askedAt, game.GuestWantingTea.Stay.teaAskedAt);
            Assert.IsTrue(game.GiveTea(game.GuestWantingTea));
            Restore(game.ToSave());
            Assert.IsNull(game.GuestWantingTea);
            Assert.AreEqual(game.Clock.Minute, InRoom(1).Stay.teaGivenAt);
            Assert.AreEqual(1, asked);
        }

        [TestCase(0.05, true, true)]
        [TestCase(0.05, false, false)]
        [TestCase(0.15, true, false)]
        public void TeaMakesATipMoreLikely(double luck, bool gives, bool tips)
        {
            Continue();
            PassUntil(19, 30);
            Guest guest = game.GuestWantingTea;
            if (gives) Assert.IsTrue(game.GiveTea(guest));
            chance = luck;
            Assert.IsTrue(game.GuestFinishesStay(guest));
            Assert.AreEqual(tips, guest.Stay.tip > 0);
        }
    }
}
