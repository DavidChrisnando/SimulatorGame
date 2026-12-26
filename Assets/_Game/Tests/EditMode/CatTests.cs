using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The cat that visits the yard: when it is there, petting it, its name, and moving in.</summary>
    public sealed class CatTests
    {
        private EconomyValues values;
        private HotelGame game;
        private int came;
        private int movedIn;
        private int asked; // For chances.

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.CatVisits = true;
        }

        /// <summary>A quiet hotel at this time.</summary>
        private void Open(int day, int hour, int minute = 0, int stays = 2, int pets = 0, int pettedDay = 0, int name = 0, RoomState room = RoomState.Dirty)
        {
            var save = new SaveData { minute = GameClock.StartOfDay(day) + hour * 60 + minute, balance = 100000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = day, hasEarlyGuests = true, catPets = pets, catPettedDay = pettedDay, catName = name };
            for (int i = 1; i <= stays; i++)
            {
                save.stays.Add(new Stay { number = i, guestNumber = i, roomNumber = 1, stars = 4, arrivedAt = 1, paidAt = 2, checkOutAt = 3, leftAt = 3, roomPrice = 75000 });
            }
            save.rooms.Add(new RoomSave { state = room }); // Nobody comes on a day that is already planned.
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () =>
            {
                asked++;
                return 0.5;
            }, save);
            came = movedIn = 0;
            game.CatCame += () => came++;
            game.CatMovedIn += () => movedIn++;
        }

        private void PassUntil(int day, int hour, int minute = 0)
        {
            while (Loop.Goes(game.Clock.Minute < GameClock.StartOfDay(day) + hour * 60 + minute)) game.PassTime(1);
        }

        [Test]
        public void ItComesEveryAfternoonAndSaysSoOnlyOnce()
        {
            Open(2, 12, 59);
            Assert.IsFalse(game.IsCatHere);
            PassUntil(2, 13);
            Assert.IsTrue(game.IsCatHere);
            Assert.AreEqual(1, came);
            PassUntil(2, 16, 59);
            Assert.IsTrue(game.IsCatHere);
            PassUntil(2, 17);
            Assert.IsFalse(game.IsCatHere);
            Assert.IsFalse(game.PetCat());

            Use(game.ToSave()); // Nobody petted it, and it still isn't new after loading.
            PassUntil(3, 13);
            Assert.IsTrue(game.IsCatHere);
            Assert.IsTrue(game.CanPetCat);
            Assert.AreEqual(0, came);
        }

        [Test]
        public void ItWaitsForTheSecondStay()
        {
            Open(2, 12, 59, 1);
            PassUntil(2, 13, 30);
            Assert.IsFalse(game.IsCatHere);
            game.AddTestStays(1);
            PassUntil(2, 13, 31);
            Assert.IsTrue(game.IsCatHere);
            Assert.AreEqual(1, came, "Also in the middle of the afternoon.");
        }

        [Test]
        public void ItNeverComesWhenItIsSwitchedOff()
        {
            values.CatVisits = false;
            Open(2, 12, 59, pets: 5, pettedDay: 1, name: 1);
            PassUntil(2, 13, 5);
            Assert.IsFalse(game.IsCatHere);
            Assert.IsFalse(game.PetCat());
        }

        [Test]
        public void ComingDoesNotStopLewati()
        {
            Open(2, 12, 50, room: RoomState.Ready);
            game.StartSkipping();
            Assert.IsTrue(game.IsSkipping);
            PassUntil(2, 13, 10);
            Assert.AreEqual(1, came);
            Assert.IsTrue(game.IsSkipping);
        }

        [Test]
        public void TheOwnerPetsItOnceADayAndNothingElseChanges()
        {
            Open(2, 13, 5);
            SaveData before = game.ToSave();
            int chances = asked;
            Assert.IsTrue(game.PetCat());
            Assert.AreEqual(1, game.CatPets);
            Assert.IsTrue(game.IsCatPettedToday);
            Assert.IsFalse(game.CanPetCat);
            Assert.IsFalse(game.PetCat());
            Assert.AreEqual(1, game.CatPets);

            SaveData after = game.ToSave();
            Assert.AreEqual(before.balance, after.balance);
            Assert.AreEqual(before.transactions.Count, after.transactions.Count);
            Assert.AreEqual(before.stays.Select(stay => stay.stars), after.stays.Select(stay => stay.stars));
            Assert.AreEqual(before.visitors, after.visitors);
            Assert.AreEqual(chances, asked, "No chance is worked out for it.");

            PassUntil(3, 13);
            Assert.IsTrue(game.CanPetCat);
        }

        [Test]
        public void IgnoringItCostsNothing()
        {
            Open(2, 13, 5, pets: 2, pettedDay: 1);
            PassUntil(6, 14);
            Assert.AreEqual(2, game.CatPets);
            Assert.IsTrue(game.CanPetCat);
        }

        [Test]
        public void FromTheThirdPettingItCanGetAName()
        {
            Open(3, 13, 5, pets: 1, pettedDay: 1);
            int named = 0;
            game.CatNamed += () => named++;
            Assert.IsTrue(game.PetCat());
            Assert.IsFalse(game.CanNameCat);
            Assert.IsFalse(game.NameCat(1));
            PassUntil(4, 13);
            Assert.IsTrue(game.PetCat());
            Assert.IsTrue(game.CanNameCat);

            // The player closes the question, and is asked again the next time.
            PassUntil(5, 13);
            Assert.IsTrue(game.PetCat());
            Assert.IsTrue(game.CanNameCat);
            Assert.IsFalse(game.NameCat(0));
            Assert.IsFalse(game.NameCat(HotelGame.CatNames + 1));
            Assert.IsTrue(game.NameCat(3));
            Assert.AreEqual(3, game.CatName);
            Assert.AreEqual(1, named);
            Assert.IsFalse(game.CanNameCat);
            Assert.IsFalse(game.NameCat(2), "A name stays.");
            Assert.AreEqual(0, movedIn);
        }

        [Test]
        public void WithANameAndFivePettingsItLivesHere()
        {
            Open(6, 13, 5, pets: 4, pettedDay: 5, name: 2);
            Assert.IsFalse(game.DoesCatLiveHere);
            Assert.IsTrue(game.PetCat());
            Assert.IsTrue(game.DoesCatLiveHere);
            Assert.AreEqual(1, movedIn);

            PassUntil(6, 20, 59);
            Assert.IsTrue(game.IsCatHere);
            PassUntil(6, 21);
            Assert.IsFalse(game.IsCatHere, "It sleeps somewhere else.");
            PassUntil(7, 5, 59);
            Assert.IsFalse(game.IsCatHere);
            PassUntil(7, 6);
            Assert.IsTrue(game.IsCatHere);
            Assert.IsTrue(game.PetCat());
            Assert.AreEqual(1, movedIn);
        }

        [Test]
        public void WithoutANameItOnlyMovesInOnceItHasOne()
        {
            Open(9, 13, 5, pets: 6, pettedDay: 8);
            Assert.IsTrue(game.PetCat());
            Assert.IsFalse(game.DoesCatLiveHere);
            Assert.AreEqual(0, movedIn);
            Assert.IsTrue(game.NameCat(1));
            Assert.IsTrue(game.DoesCatLiveHere);
            Assert.AreEqual(1, movedIn);
        }

        [Test]
        public void ASavedGameKeepsTheCat()
        {
            Open(6, 13, 5, pets: 4, pettedDay: 5, name: 2);
            game.PetCat();
            Use(game.ToSave());
            Assert.AreEqual(5, game.CatPets);
            Assert.AreEqual(2, game.CatName);
            Assert.IsTrue(game.DoesCatLiveHere);
            Assert.IsFalse(game.CanPetCat, "Already petted today.");
            PassUntil(7, 13);
            Assert.AreEqual(0, came + movedIn);
        }

        [Test]
        public void InAnOlderSaveItSimplyComesForTheFirstTime()
        {
            Open(40, 14, 0, 30);
            PassUntil(40, 14, 1);
            Assert.IsTrue(game.IsCatHere);
            Assert.AreEqual(1, came);
            Assert.IsFalse(game.HasCatName);
        }
    }
}
