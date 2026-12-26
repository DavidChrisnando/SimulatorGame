using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Guests who come back: only happy ones, after some days, with what really happened in their last stay.</summary>
    public sealed class ReturningGuestTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.ReturnChance = 1;
        }

        /// <summary>A saved hotel on day 40 with one earlier stay, and someone who comes for a room now.</summary>
        private Guest SomeoneComes(int rooms = 1, int stars = 4, int daysAgo = 6, Action<SaveData> change = null)
        {
            const long now = 39 * GameClock.MinutesPerDay + 12 * 60;
            var save = new SaveData { minute = now, balance = 1000000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = 40, hasEarlyGuests = true };
            for (int i = 0; i < Math.Max(2, rooms); i++) save.rooms.Add(new RoomSave { state = i < rooms ? RoomState.Ready : RoomState.NotBuilt });
            for (int i = 1; i <= 2; i++) save.stays.Add(StayOf(i, 100 + i, 1, now - 8 * GameClock.MinutesPerDay)); // Unhappy guests.
            Stay last = StayOf(3, 42, stars, now - daysAgo * GameClock.MinutesPerDay);
            last.hadBetterMattress = true;
            save.stays.Add(last);
            save.visitors.Add(now + 1);
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            game.PassTime(1);
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            return guest;
        }

        private static Stay StayOf(int number, int guest, int stars, long leftAt)
        {
            return new Stay
            {
                number = number, guestNumber = guest, roomNumber = 1, stars = stars,
                arrivedAt = leftAt - 900, paidAt = leftAt - 880, checkOutAt = leftAt, leftAt = leftAt, roomPrice = 75000
            };
        }

        [Test]
        public void AStoryGoesOnWithEachChat()
        {
            Guest guest = SomeoneComes(change: save => save.stays[2].toldStory = true);
            bool IsSame(int number) => number == guest.Number;
            Assert.AreEqual(1, game.StoryPartsFrom(IsSame), "The chat of the last stay.");
            Assert.AreEqual(0, game.StoryPartsFrom(number => number == 101));
            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.AreEqual(1, game.StoryPartsFrom(IsSame));
        }

        [Test]
        public void EveryNameHasAStoryThatFitsOnTheScreen()
        {
            var texts = new GameTexts(File.ReadAllText(Path.GetFullPath(Path.Combine(FolderOfThisFile(), "..", "..", "Data", "Texts.txt"))));
            int names = texts.CountLines("guest.name");
            Assert.Greater(names, 0);
            for (int number = 0; number < names; number++)
            {
                string story = "story." + texts.NameNumber(number);
                Assert.AreEqual(3, texts.CountLines(story), story);
                for (int part = 1; part <= 3; part++) Assert.LessOrEqual(texts.Get($"{story}.{part}").Length, 85, $"{story}.{part}");
            }
            for (int day = 1; day <= 7; day++)
            {
                for (int place = 1; place <= HotelGame.OrderPlaces; place++)
                {
                    Assert.IsTrue(texts.Has($"warung.customer.{place}"));
                    Assert.Greater(texts.CountLines($"warung.customer.{place}.thanks"), 0);
                    StringAssert.DoesNotStartWith("[", texts.OrderedItem(day, place));
                }
            }
        }

        private static string FolderOfThisFile([CallerFilePath] string path = "") => Path.GetDirectoryName(path);

        [Test]
        public void AReturningGuestNoticesWhatChanged()
        {
            Guest guest = SomeoneComes();
            Assert.AreEqual(GuestMemory.SameRoom, game.MemoryOf(guest), "An older stay doesn't say how the hotel was.");

            void Then(SaveData save, int number, Action<Stay> change)
            {
                values.DaysBetweenMothers = 30;
                save.stays[1].withMother = true; // So nobody brings their mother now.
                save.stays[2].number = number;
                save.stays[2].hotelRooms = 1;
                change(save.stays[2]);
            }
            GuestMemory Says(int number, Action<Stay> change, Action<SaveData> now = null)
            {
                Guest someone = SomeoneComes(3, 4, 6, save => { Then(save, number, change); now?.Invoke(save); });
                return game.MemoryOf(someone);
            }

            Assert.AreEqual(GuestMemory.MoreRooms, Says(4, stay => { }));
            Assert.AreEqual(GuestMemory.SameRoom, Says(3, stay => { }), "Not every time.");
            Assert.AreEqual(GuestMemory.SoftMattress, Says(4, stay => stay.hotelRooms = 3));
            Assert.AreEqual(GuestMemory.NewStar, Says(4, stay => stay.hotelRooms = 3, save => save.stars = 1));
            Assert.AreEqual(GuestMemory.SoftMattress, Says(4, stay => { stay.hotelRooms = 3; stay.hotelStars = 1; }, save => save.stars = 1));
            Assert.AreEqual(GuestMemory.NewMattress, Says(4, stay => { stay.hotelRooms = 3; stay.hadBetterMattress = false; }, save => save.rooms[0].hasBetterMattress = true));
            Assert.AreEqual(GuestMemory.NewAc, Says(4, stay => stay.hotelRooms = 3, save => save.rooms[0].hasBetterMattress = save.rooms[0].hasFan = save.rooms[0].hasAc = true));
            Assert.AreEqual(GuestMemory.NewBathroom, Says(4, stay => stay.hotelRooms = 3, save => save.rooms[0].extras = RoomExtras.Bathroom));
            Assert.AreEqual(GuestMemory.NewBed, Says(4, stay => stay.hotelRooms = 3, save => save.rooms[0].extras = RoomExtras.SpringBed));
            Assert.AreEqual(GuestMemory.NewBed, Says(4, stay => { stay.hotelRooms = 3; stay.bed = RoomExtras.SpringBed; }, save => save.rooms[0].extras = RoomExtras.SpringBed | RoomExtras.PremiumBed));
            Assert.AreEqual(GuestMemory.Towel, Says(4, stay =>
            {
                stay.hotelRooms = 3;
                stay.towelAskedAt = stay.paidAt + 10;
                stay.towelDueAt = stay.paidAt + 70;
                stay.towelGivenAt = stay.paidAt + 20;
            }));
        }

        [Test]
        public void AHappyGuestComesBackAndPaysTheNormalPrice()
        {
            values.BargainChance = 1;
            Guest guest = SomeoneComes();
            Assert.AreEqual(42, guest.Number);
            Assert.AreEqual(3, guest.LastStay.number);
            Assert.IsFalse(guest.Bargains);
            Assert.IsFalse(guest.BringsMother, "There is only one room to choose.");
            Assert.IsTrue(game.WelcomeBack());
            Assert.IsFalse(game.WelcomeBack());
            game.AssignRoom(game.Rooms[0]);
            Assert.IsTrue(game.CollectPayment());
            Assert.AreEqual(75000, game.Stays.Last().Total);
            Assert.AreEqual(42, game.Stays.Last().guestNumber);
        }

        [Test]
        public void OthersDoNotComeBack()
        {
            Assert.IsNull(SomeoneComes(stars: 3).LastStay, "The stay wasn't good.");
            Assert.IsNull(SomeoneComes(daysAgo: 4).LastStay, "Too soon.");
            Assert.IsNull(SomeoneComes(daysAgo: 31).LastStay, "Too long ago.");
            Guest guest = SomeoneComes(change: save => save.stays.Add(StayOf(4, 42, 2, save.minute - 5 * GameClock.MinutesPerDay)));
            Assert.IsNull(guest.LastStay, "The latest stay counts.");
            Assert.IsFalse(game.WelcomeBack());
        }

        [Test]
        public void TheMotherIsHappyNextToTheToilet()
        {
            Guest guest = SomeoneComes(rooms: 2);
            Assert.IsTrue(guest.BringsMother);
            Assert.IsFalse(game.IsMothersRoomMissing);
            Stay stay = StayIn(game.Rooms[0]);
            Assert.AreEqual(4, stay.stars);
            Assert.AreEqual(Praise.NearToilet, stay.praise);
        }

        [Test]
        public void TheOtherRoomCostsAStarOrADiscount()
        {
            SomeoneComes(rooms: 2, change: save => save.rooms[0].state = RoomState.Dirty);
            Assert.IsTrue(game.IsMothersRoomMissing);
            Stay stay = StayIn(game.Rooms[1]);
            Assert.AreEqual(2, stay.stars);
            Assert.AreEqual(75000, stay.Total);

            SomeoneComes(rooms: 2, change: save => save.rooms[0].state = RoomState.Dirty);
            stay = StayIn(game.Rooms[1], true);
            Assert.AreEqual(3, stay.stars);
            Assert.AreEqual(65000, stay.Total);
        }

        [Test]
        public void TheMotherIsAlsoHappyInKamarThree()
        {
            SomeoneComes(rooms: 3, change: save => save.rooms[0].state = RoomState.Dirty);
            Assert.IsFalse(game.IsMothersRoomMissing, "Kamar 3 is near the toilet too.");
            Stay stay = StayIn(game.Rooms[2]);
            Assert.AreEqual(4, stay.stars);
            Assert.AreEqual(Praise.NearToilet, stay.praise);
            Assert.AreEqual(75000, stay.Total);

            SomeoneComes(rooms: 3, change: save => save.rooms[0].state = save.rooms[2].state = RoomState.Dirty);
            Assert.IsTrue(game.IsMothersRoomMissing);
            Assert.AreEqual(2, StayIn(game.Rooms[1]).stars);
        }

        [Test]
        public void TheDiscountIsOnlyForTheOtherRoom()
        {
            Guest guest = SomeoneComes(rooms: 2, change: save => save.rooms[0].state = RoomState.Dirty);
            Assert.IsFalse(game.SetMothersDiscount(true), "The guest hasn't said anything yet.");
            game.WelcomeBack();
            Assert.IsTrue(game.SetMothersDiscount(true));
            game.AssignRoom(game.Rooms[1]);
            game.CleanRoom(game.Rooms[0]);
            Assert.IsFalse(game.IsMothersRoomMissing);
            Assert.AreEqual(65000, game.AmountDue(guest));
            game.AssignRoom(game.Rooms[0]);
            Assert.AreEqual(75000, game.AmountDue(guest));
            game.CollectPayment();
            Assert.AreEqual(75000, game.Stays.Last().Total);
        }

        [Test]
        public void AMotherComesAtMostOnceAWeek()
        {
            Guest guest = SomeoneComes(rooms: 2, change: save =>
            {
                Stay recent = StayOf(4, 7, 3, save.minute - 5 * GameClock.MinutesPerDay);
                recent.withMother = true;
                save.stays.Add(recent);
            });
            Assert.IsNotNull(guest.LastStay);
            Assert.IsFalse(guest.BringsMother);
        }

        /// <summary>Lets the guest at the table stay until they leave.</summary>
        private Stay StayIn(Room room, bool discount = false)
        {
            Guest guest = game.GuestAtTable;
            game.WelcomeBack();
            if (discount) game.SetMothersDiscount(true);
            Assert.IsTrue(game.AssignRoom(room));
            Assert.IsTrue(game.CollectPayment());
            game.GuestReachesRoom(guest);
            Stay saved = game.ToSave().stays.Last();
            Assert.IsTrue(saved.withMother);
            game.GuestFinishesStay(guest);
            return guest.Stay;
        }
    }
}
