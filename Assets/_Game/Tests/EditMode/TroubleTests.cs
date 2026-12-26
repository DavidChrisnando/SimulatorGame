using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>No electricity, water or WiFi, and guests who make noise.</summary>
    public sealed class TroubleTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double chance;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.Helpers = new[]
            {
                new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 2 },
                new HelperValues { role = HelperRole.Technician, wage = 10000, roomsNeeded = 2 }
            };
            values.Troubles = new TroubleValues { roomsNeeded = 3, fewestDays = 1, mostDays = 1, minutesToFix = 90, powerCost = 30000, waterCost = 25000, refund = 15000, quietChance = 0.65f };
            chance = 0.5;
            game = new HotelGame(values, () => chance);
            game.AddTestMoney(5000000);
            game.TidyLand();
            Build(1);
            game.OpenBusiness();
            Build(2);
            game.AddTestStays(12);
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

        /// <summary>The same game with a trouble that starts in a minute, on day 5 at this hour, and guests in the first rooms.</summary>
        private void Expect(TroubleKind kind, int hour, int guests, Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(5) + hour * 60;
            foreach (Room room in game.Rooms.Take(3)) save.rooms[room.Number - 1].state = RoomState.Ready;
            for (int i = 0; i < guests; i++)
            {
                save.rooms[i].state = RoomState.Occupied;
                save.stays.Add(new Stay
                {
                    number = save.stays.Max(stay => stay.number) + 1, roomNumber = i + 1, guestNumber = i + 1, arrivedAt = save.minute - 60, paidAt = save.minute - 30,
                    checkOutAt = save.minute + 14 * 60, roomPrice = 75000
                });
            }
            save.trouble = new TroubleSave { nextAt = save.minute + 1, nextKind = kind };
            save.plannedDay = 5;
            save.visitors.Clear(); // A new visitor would end the fast time.
            save.transactions.Clear();
            save.balance = 1000000;
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => chance, save);
        }

        private static void Pay(SaveData save, HelperRole role) => save.helpers = new System.Collections.Generic.List<Helper> { new Helper { role = role, isHired = true, paidDay = 5 } };

        [TestCase(TroubleKind.Power, 30000)]
        [TestCase(TroubleKind.Water, 25000)]
        [TestCase(TroubleKind.Wifi, 0)]
        public void ThePlayerSolvesItWithThePhoneAndNobodyMinds(TroubleKind kind, long cost)
        {
            Expect(kind, 10, guests: 1);
            Guest teller = null;
            game.TroubleStarted += guest => teller = guest;
            game.PassTime(1);
            Assert.AreEqual(kind, game.Trouble.Kind);
            Assert.IsNotNull(teller);
            Assert.AreEqual(TaskKind.Trouble, game.Tasks()[0].Kind);
            Assert.AreEqual(cost, game.TroubleCost);
            game.PassTime(60);
            Assert.IsTrue(game.SolveTrouble());
            Assert.IsFalse(game.SolveTrouble(), "It is only paid once.");
            Assert.AreEqual(1000000 - cost, game.Wallet.Balance);
            game.PassTime(120);
            Assert.AreEqual(TroubleKind.None, teller.Stay.trouble);
        }

        [Test]
        public void WaitingTooLongCostsAStarAndThenItPasses()
        {
            Expect(TroubleKind.Power, 10, guests: 2);
            game.PassTime(1 + 90);
            Assert.IsTrue(game.Guests.All(guest => guest.Stay.trouble == TroubleKind.None));
            game.PassTime(1);
            Assert.IsTrue(game.Guests.All(guest => guest.Stay.trouble == TroubleKind.Power));
            Assert.AreEqual(-1, GuestOpinion.PointsOf(game.Guests[0].Stay).Single(point => point.Complaint == Complaint.NoPower).Stars);
            game.PassTime(10 * 60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Assert.AreEqual(1000000, game.Wallet.Balance);
        }

        [Test]
        public void AnEmptyHotelAndASmallOneHaveNoTroubles()
        {
            Expect(TroubleKind.Power, 10, guests: 0);
            game.PassTime(60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Expect(TroubleKind.Power, 10, guests: 1, save => save.rooms[2].state = RoomState.NotBuilt);
            game.PassTime(60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
        }

        [Test]
        public void HelpersAtWorkSolveItWithoutStoppingTheTime()
        {
            Expect(TroubleKind.Water, 10, 1, save => Pay(save, HelperRole.Technician));
            HelperRole? helper = null;
            game.TroubleEnded += (kind, who) => helper = who;
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(5);
            Assert.AreEqual(TroubleKind.Water, game.Trouble.Kind);
            Assert.IsTrue(game.IsSkipping);
            Assert.IsEmpty(game.Tasks());
            game.PassTime(70);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Assert.AreEqual(HelperRole.Technician, helper);
            Assert.AreEqual(1000000, game.Wallet.Balance, "He repairs the pump, so no tank is needed.");

            Expect(TroubleKind.Power, 10, 1, save => Pay(save, HelperRole.Receptionist));
            game.PassTime(20);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Assert.AreEqual(970000, game.Wallet.Balance);
        }

        [Test]
        public void NoiseNeedsTwoGuestsAndComesInTheEvening()
        {
            Expect(TroubleKind.Noise, 10, guests: 2);
            game.PassTime(60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Expect(TroubleKind.Noise, 19, guests: 1);
            game.PassTime(60);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Expect(TroubleKind.Noise, 19, guests: 2);
            game.PassTime(1);
            Assert.AreEqual(TroubleKind.Noise, game.Trouble.Kind);
            Assert.AreNotSame(game.DisturbedGuest, game.NoisyGuest);
        }

        [Test]
        public void ANoisyGuestMayListenOnlyOnce()
        {
            Expect(TroubleKind.Noise, 19, guests: 2);
            game.PassTime(1);
            chance = 0.9;
            Assert.IsFalse(game.AskForQuiet());
            Assert.IsFalse(game.CanAskForQuiet);
            Assert.IsTrue(game.DoesTroubleNeedOwner);
            Guest disturbed = game.DisturbedGuest;
            Assert.IsTrue(game.GiveRefund());
            Assert.AreEqual(985000, game.Wallet.Balance);
            game.PassTime(120);
            Assert.AreEqual(TroubleKind.None, disturbed.Stay.trouble);
        }

        [Test]
        public void OnlyTheDisturbedGuestMindsTheNoise()
        {
            Expect(TroubleKind.Noise, 19, guests: 2);
            game.PassTime(1);
            Guest disturbed = game.DisturbedGuest;
            Guest noisy = game.NoisyGuest;
            game.PassTime(91);
            Assert.AreEqual(TroubleKind.Noise, disturbed.Stay.trouble);
            Assert.AreEqual(TroubleKind.None, noisy.Stay.trouble);
        }

        [Test]
        public void AGuestCanMoveToAnotherRoom()
        {
            Expect(TroubleKind.Noise, 19, guests: 2, save => save.rooms[2].hasBetterMattress = true);
            game.PassTime(1);
            Guest guest = game.DisturbedGuest;
            Room old = guest.Room;
            int movedFrom = 0;
            game.GuestMoved += (who, from) => movedFrom = from;
            Assert.AreEqual(3, game.RoomToMoveTo.Number);
            Assert.IsTrue(game.MoveDisturbedGuest());
            Assert.AreEqual(old.Number, movedFrom);
            Assert.AreEqual(RoomState.Dirty, old.State);
            Assert.AreEqual(RoomState.Occupied, game.Rooms[2].State);
            Assert.AreSame(guest, game.GuestIn(game.Rooms[2]));
            Assert.IsTrue(guest.Stay.hadBetterMattress);
            Assert.AreEqual(1000000, game.Wallet.Balance);

            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => chance, save);
            Assert.AreEqual(guest.Number, game.GuestIn(game.Rooms[2]).Number);
            game.PassTime(15 * 60);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[2].State, "The guest leaves from the new room.");
        }

        [Test]
        public void WithoutAFreeRoomNobodyMoves()
        {
            Expect(TroubleKind.Noise, 19, guests: 3);
            game.PassTime(1);
            Assert.IsNull(game.RoomToMoveTo);
            Assert.IsFalse(game.MoveDisturbedGuest());
        }

        [Test]
        public void ATroubleIsSavedAndADamagedOneIsFound()
        {
            Expect(TroubleKind.Noise, 19, guests: 2);
            game.PassTime(1);
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            var again = new HotelGame(values, () => chance, save);
            Assert.AreEqual(game.Trouble.DueAt, again.Trouble.DueAt);
            Assert.AreEqual(game.DisturbedGuest.Number, again.DisturbedGuest.Number);
            save.trouble.noisyRoom = 12;
            Assert.IsNotNull(save.FindProblem());
            save.trouble = null;
            Assert.IsNull(save.FindProblem());
            Assert.AreEqual(TroubleKind.None, new HotelGame(values, () => chance, save).Trouble.Kind);
        }
    }
}
