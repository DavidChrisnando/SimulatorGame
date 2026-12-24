using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class ToiletTests
    {
        private EconomyValues values;
        private double luck;
        private HotelGame game;

        private Room Room1 => game.Rooms[0];
        private int Papers => game.Stock.AmountOf(StockItem.Paper);

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.FewestDaysBetweenToiletProblems = 3;
            values.MostDaysBetweenToiletProblems = 6;
            values.StartingStock = 50; // So old sheets never cost a star here.
            luck = 0; // The shortest wait, and always paper.
            Start(null);
            game.TidyLand();
            game.StartBuilding(Room1);
            game.FinishBuilding(Room1);
            game.OpenBusiness();
        }

        private void Start(SaveData save) => game = new HotelGame(values, () => luck, save);

        /// <summary>One minute of an owner who serves and cleans at once, but leaves the toilet to the test.</summary>
        private void PassMinute()
        {
            game.PassTime(1);
            if (game.IsGuestDue)
            {
                Guest guest = game.GuestArrives();
                game.GuestReachesTable(guest);
                game.AnswerQuestion();
                game.AssignRoom(Room1);
                game.CollectPayment();
                game.GuestReachesRoom(guest);
            }
            foreach (Guest guest in game.Guests.Where(guest => guest.State == GuestState.Leaving).ToList()) game.GuestIsGone(guest);
            game.CleanRoom(Room1);
        }

        private void PassUntilProblem()
        {
            for (int i = 0; game.Toilet.Problem == ToiletProblem.None; i++)
            {
                Assert.Less(i, 40 * GameClock.MinutesPerDay, "Nothing ever went wrong.");
                PassMinute();
            }
        }

        [Test]
        public void NothingGoesWrongDuringTheFirstStays()
        {
            int calls = 0;
            game.ToiletNeedsCare += guest => calls++;
            while (Loop.Goes(game.Stays.Count < 6)) PassMinute();
            int learnedOn = game.Clock.Day;
            Assert.AreEqual(ToiletProblem.None, game.Toilet.Problem);
            Assert.IsFalse(game.FixToilet());

            PassUntilProblem();
            Assert.GreaterOrEqual(game.Clock.Day, learnedOn + 3);
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void FixingInTimeCostsNoStarsAndGivesDaysOfPeace()
        {
            PassUntilProblem();
            long startedAt = game.Clock.Minute;
            Assert.AreEqual(ToiletProblem.NoPaper, game.Toilet.Problem);
            for (int i = 0; i < 120; i++) PassMinute();
            Assert.IsFalse(game.IsToiletLate);
            Assert.IsTrue(game.FixToilet());
            Assert.AreEqual(1, Papers);
            Assert.IsTrue(game.Stays.All(stay => stay.toiletProblem == ToiletProblem.None));

            PassUntilProblem();
            Assert.GreaterOrEqual(game.Clock.Minute - startedAt, 3 * GameClock.MinutesPerDay);
        }

        [Test]
        public void ANeglectedProblemCostsEachGuestOneStarAndNamesTheCause()
        {
            PassUntilProblem();
            Guest guest = game.Guests.First(item => item.State == GuestState.Staying);
            while (Loop.Goes(!guest.Stay.HasLeft)) PassMinute();
            Assert.AreEqual(ToiletProblem.NoPaper, guest.Stay.toiletProblem);
            Assert.AreEqual(Complaint.NoPaper, guest.Stay.complaint);
            Assert.AreEqual(2, guest.Stay.stars);
            Assert.AreEqual(3, game.Stays[0].stars, "Older reviews stay as they were.");
        }

        [Test]
        public void ADirtyToiletNeedsNoPaper()
        {
            luck = 0.9;
            PassUntilProblem();
            Assert.AreEqual(ToiletProblem.Dirty, game.Toilet.Problem);
            game.FixToilet();
            Assert.AreEqual(2, Papers);
        }

        [Test]
        public void WithoutPaperOrMoneyTheToiletCanStillBeFixed()
        {
            PassUntilProblem();
            SaveData save = game.ToSave();
            save.papers = 0;
            save.balance = 0;
            save.transactions.Clear();
            Start(save);
            Assert.AreEqual(ToiletProblem.NoPaper, game.Toilet.Problem);
            Assert.IsTrue(game.FixToilet());
            Assert.AreEqual(0, Papers);
            Assert.AreEqual(0, game.Wallet.Balance);
        }

        [Test]
        public void OnlyTheNeighbourSellsPaper()
        {
            while (Loop.Goes(game.Stays.Count < 6)) PassMinute();
            Assert.IsFalse(game.OrderSupplies(StockItem.Paper, 1));
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.OrderSupplies(StockItem.Paper, 0));
            Assert.AreEqual(before - 8000, game.Wallet.Balance);
            for (int i = 0; i < 60; i++) PassMinute();
            Assert.AreEqual(4, Papers);
        }

        [Test]
        public void SavingKeepsTheProblemAndOlderSavesStartFine()
        {
            PassUntilProblem();
            long dueAt = game.Toilet.DueAt;
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            Start(save);
            Assert.AreEqual(dueAt, game.Toilet.DueAt);
            game.FixToilet();
            long fixedAt = game.Clock.Minute;
            Start(game.ToSave());
            PassUntilProblem();
            Assert.GreaterOrEqual(game.Clock.Minute - fixedAt, 3 * GameClock.MinutesPerDay, "Loading doesn't bring the next problem closer.");

            SaveData old = game.ToSave();
            old.hasToilet = false;
            old.papers = 0;
            old.toiletProblem = ToiletProblem.None;
            old.toiletStartedAt = old.toiletNextAt = 0;
            Start(old);
            Assert.AreEqual(2, Papers);
            long loadedAt = game.Clock.Minute;
            PassUntilProblem();
            Assert.GreaterOrEqual(game.Clock.Minute - loadedAt, 3 * GameClock.MinutesPerDay);
        }
    }
}
