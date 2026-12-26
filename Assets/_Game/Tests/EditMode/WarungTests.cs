using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Small jobs for Bu Sri, and what she sells.</summary>
    public sealed class WarungTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.StaysBeforeStock = 2;
            values.WarungOrdersPerDay = 3;
            values.WarungOrderPay = 8000;
            values.WarungOrdersForBonus = 10;
            values.WarungBonus = 2000;
            values.WarungSoapPrice = 3000;
            values.WarungPaperPrice = 5000;
        }

        /// <summary>A quiet hotel with one room on day 10, at this time.</summary>
        private void Open(int minuteOfDay, System.Action<SaveData> change = null)
        {
            long now = 9 * GameClock.MinutesPerDay + minuteOfDay;
            var save = new SaveData { minute = now, balance = 100000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = 10, hasStock = true, sheets = 3, soaps = 3, papers = 2, hasToilet = true };
            for (int i = 1; i <= 3; i++)
            {
                save.stays.Add(new Stay { number = i, guestNumber = i, roomNumber = 1, stars = 4, arrivedAt = now - 5000, paidAt = now - 4900, checkOutAt = now - 4000, leftAt = now - 4000, roomPrice = 75000 });
            }
            save.rooms.Add(new RoomSave { state = RoomState.Ready });
            change?.Invoke(save);
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private void PassUntil(int minuteOfDay)
        {
            while (Loop.Goes(game.Clock.MinuteOfDay != minuteOfDay)) game.PassTime(1);
        }

        [Test]
        public void ThreeOrdersAnEveningGoToThreePlaces()
        {
            Open(19 * 60);
            var places = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 3; i++)
            {
                int place = game.NextOrderPlace;
                Assert.IsTrue(game.TakeOrder());
                Assert.IsFalse(game.TakeOrder(), "One at a time.");
                Assert.AreEqual(place, game.CarriesOrderTo);
                Assert.IsFalse(game.DeliverOrder(place % HotelGame.OrderPlaces + 1), "That is someone else.");
                Assert.IsTrue(game.DeliverOrder(place));
                Assert.IsFalse(game.DeliverOrder(place), "It is paid once.");
                places.Add(place);
            }
            Assert.AreEqual(3, places.Count);
            Assert.AreEqual(124000, game.Wallet.Balance);
            Assert.IsFalse(game.TakeOrder(), "No more today.");

            DaySummary day = game.SummaryOf(10);
            Assert.AreEqual(24000, day.JobIncome);
            Assert.AreEqual(24000, day.Income);
            Assert.AreEqual(0, day.RoomIncome);
        }

        [Test]
        public void OrdersComeInTheEveningAndGoBackAtNight()
        {
            Open(15 * 60);
            Assert.IsTrue(game.IsWarungOpen);
            Assert.IsFalse(game.CanTakeOrder);
            int told = 0;
            bool wasFirst = false;
            game.WarungOrdersReady += isFirst => { told++; wasFirst = isFirst; };
            PassUntil(16 * 60);
            Assert.AreEqual(1, told);
            Assert.IsTrue(wasFirst);
            Assert.IsTrue(game.TakeOrder());

            bool wentBack = false;
            game.WarungOrderReturned += () => wentBack = true;
            PassUntil(21 * 60);
            Assert.IsFalse(game.IsWarungOpen);
            Assert.Greater(game.CarriesOrderTo, 0, "The neighbour still waits.");
            PassUntil(22 * 60);
            Assert.IsTrue(wentBack);
            Assert.AreEqual(0, game.CarriesOrderTo);
            Assert.IsFalse(game.Wallet.Transactions.Any(item => item.kind == TransactionKind.WarungJob));
        }

        [Test]
        public void TheLastOrderWaitsUntilAfterDinner()
        {
            Open(16 * 60);
            for (int i = 0; i < 2; i++)
            {
                Assert.IsTrue(game.TakeOrder());
                Assert.IsTrue(game.DeliverOrder(game.CarriesOrderTo));
            }
            Assert.IsFalse(game.TakeOrder());
            Assert.IsTrue(game.IsLastOrderLater);
            int told = 0;
            game.WarungOrdersReady += _ => told++;
            PassUntil(HotelGame.LastOrderStarts);
            Assert.AreEqual(1, told);
            Assert.IsFalse(game.IsLastOrderLater);
            Assert.IsTrue(game.TakeOrder());
            Assert.IsTrue(game.DeliverOrder(game.CarriesOrderTo));
            Assert.AreEqual(game.LastOrderPlace, (10 + 2) % HotelGame.OrderPlaces + 1);
            Assert.AreEqual(124000, game.Wallet.Balance, "The same pay as before.");
        }

        [Test]
        public void TheFarPlacesPayMore()
        {
            values.WarungFarBonus = 5000;
            Open(19 * 60, save => save.warungOrdersDelivered = 10);
            long earned = 0;
            for (int i = 0; i < 3; i++)
            {
                long offered = game.WarungOrderPay;
                Assert.AreEqual(HotelGame.IsFarPlace(game.NextOrderPlace) ? 15000 : 10000, offered);
                Assert.IsTrue(game.TakeOrder());
                Assert.AreEqual(offered, game.WarungOrderPay, "The next place doesn't change what she promised.");
                long before = game.Wallet.Balance;
                Assert.IsTrue(game.DeliverOrder(game.CarriesOrderTo));
                Assert.AreEqual(offered, game.Wallet.Balance - before);
                earned += offered;
            }
            Assert.AreEqual(40000, earned, "Pak RT's house is the only near one.");
            Assert.IsFalse(HotelGame.IsFarPlace(0), "The owner carries nothing.");
        }

        [Test]
        public void WhoTookNoOrderIsNotToldTwice()
        {
            Open(15 * 60);
            int told = 0;
            game.WarungOrdersReady += _ => told++;
            PassUntil(20 * 60);
            Assert.AreEqual(1, told);
            Assert.AreEqual(3, game.WarungOrdersLeft);
        }

        [Test]
        public void TheOrderAndTheHelpAreSaved()
        {
            Open(17 * 60, save => save.warungOrdersDelivered = 9);
            Assert.AreEqual(8000, game.WarungOrderPay);
            Assert.IsTrue(game.TakeOrder());
            int place = game.CarriesOrderTo;
            Use(game.ToSave());
            Assert.AreEqual(place, game.CarriesOrderTo);
            Assert.AreEqual(2, game.WarungOrdersLeft);
            Assert.IsTrue(game.DeliverOrder(place));
            Assert.AreEqual(10000, game.WarungOrderPay, "Bu Sri pays a regular helper more.");
            Use(game.ToSave());
            Assert.AreEqual(10, game.WarungOrdersDelivered);
        }

        [Test]
        public void SoapAndPaperAreThereAtOnce()
        {
            Open(9 * 60);
            Assert.IsTrue(game.BuyAtWarung(StockItem.Soap));
            Assert.IsTrue(game.BuyAtWarung(StockItem.Paper));
            Assert.AreEqual(4, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Paper));
            Assert.AreEqual(92000, game.Wallet.Balance);
            Assert.IsFalse(game.BuyAtWarung(StockItem.Sheet), "She has no sheets.");
            while (Loop.Goes(game.BuyAtWarung(StockItem.Soap))) { }
            Assert.AreEqual(game.StorageSpace, game.Stock.AmountOf(StockItem.Soap));

            Open(23 * 60);
            Assert.IsFalse(game.BuyAtWarung(StockItem.Soap), "She sleeps.");
            Open(9 * 60, save => save.balance = 2000);
            Assert.IsFalse(game.BuyAtWarung(StockItem.Soap));
        }

        [Test]
        public void WithoutOrdersInTheSettingsNothingChanges()
        {
            values.WarungOrdersPerDay = 0;
            Open(17 * 60);
            Assert.IsFalse(game.IsWarungOpen);
            Assert.IsFalse(game.TakeOrder());
        }
    }
}
