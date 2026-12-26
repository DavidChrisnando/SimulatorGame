using System;

namespace HotelJuragan.Core
{
    // The part of the rules about Bu Sri's warung: small jobs in the evening, and soap or paper when it can't wait.
    public sealed partial class HotelGame
    {
        /// <summary>The people who order something: at Pak RT's house, at the workshop in the east and at the pink house in the west.</summary>
        public const int OrderPlaces = 3;
        private const int FirstFarPlace = 2;

        public const int WarungOpens = 6 * 60;
        public const int WarungCloses = 21 * 60;
        private const int OrdersStart = 16 * 60;
        /// <summary>One order is only ready after dinner, so the evening has something to do until it gets late.</summary>
        public const int LastOrderStarts = 19 * 60;

        private int warungDay;
        private int warungOrdersToday;

        /// <summary>Bu Sri has orders for today. True the first time ever.</summary>
        public event Action<bool> WarungOrdersReady;

        /// <summary>Someone got their order. Gives what the owner earned.</summary>
        public event Action<long> WarungOrderDelivered;

        /// <summary>It got too late, so the order went back to Bu Sri.</summary>
        public event Action WarungOrderReturned;

        /// <summary>The place the owner carries an order to, counted from 1, or 0.</summary>
        public int CarriesOrderTo { get; private set; }

        /// <summary>Where the owner just brought an order, for the thanks of that person.</summary>
        public int LastOrderPlace { get; private set; }

        /// <summary>How often the owner helped Bu Sri. She pays a little more after a while.</summary>
        public int WarungOrdersDelivered { get; private set; }

        private bool KnowsWarung => values.WarungOrdersPerDay > 0 && IsOpen && stays.Count >= GuestsBeforeDemand;

        public bool IsWarungOpen => KnowsWarung && Clock.MinuteOfDay >= WarungOpens && Clock.MinuteOfDay < WarungCloses;

        private int WarungOrdersTaken => warungDay == Clock.Day ? warungOrdersToday : 0;

        /// <summary>How many orders the owner can still bring today.</summary>
        public int WarungOrdersLeft => Math.Max(0, values.WarungOrdersPerDay - WarungOrdersTaken);

        public bool CanTakeOrder => IsWarungOpen && Clock.MinuteOfDay >= NextOrderStarts && CarriesOrderTo == 0 && WarungOrdersLeft > 0;

        private int NextOrderStarts => WarungOrdersLeft == 1 && values.WarungOrdersPerDay > 1 ? LastOrderStarts : OrdersStart;

        /// <summary>The early orders are done, and the last one of today comes after dinner.</summary>
        public bool IsLastOrderLater => WarungOrdersLeft == 1 && WarungOrdersTaken > 0 && Clock.MinuteOfDay < LastOrderStarts;

        /// <summary>Where the next order goes. Another place each time, and another first place each day.</summary>
        public int NextOrderPlace => (Clock.Day + WarungOrdersTaken) % OrderPlaces + 1;

        public bool IsRegularHelper => WarungOrdersDelivered >= values.WarungOrdersForBonus;

        /// <summary>True for a place past the gateways, which takes longer and pays more.</summary>
        public static bool IsFarPlace(int place) => place >= FirstFarPlace;

        /// <summary>What Bu Sri pays for the order the owner carries, or else for the next one.</summary>
        public long WarungOrderPay => PayFor(CarriesOrderTo > 0 ? CarriesOrderTo : NextOrderPlace);

        private long PayFor(int place) => values.WarungOrderPay + (IsFarPlace(place) ? values.WarungFarBonus : 0) + (IsRegularHelper ? values.WarungBonus : 0);

        public bool TakeOrder()
        {
            if (!CanTakeOrder) return false;
            int place = NextOrderPlace;
            warungOrdersToday = WarungOrdersTaken + 1;
            warungDay = Clock.Day;
            CarriesOrderTo = place;
            return Done();
        }

        /// <summary>Gives the order to the person at this place, if it is theirs.</summary>
        public bool DeliverOrder(int place)
        {
            if (place <= 0 || CarriesOrderTo != place) return false;
            long pay = PayFor(place);
            CarriesOrderTo = 0;
            LastOrderPlace = place;
            WarungOrdersDelivered++;
            if (pay > 0) Wallet.EarnForJob(pay);
            WarungOrderDelivered?.Invoke(pay);
            return Done();
        }

        /// <summary>One soap or one roll of paper costs more here than from a supplier, but it is there at once.</summary>
        public long WarungPrice(StockItem item) => item == StockItem.Soap ? values.WarungSoapPrice : item == StockItem.Paper ? values.WarungPaperPrice : 0;

        public bool CanBuyAtWarung(StockItem item) =>
            IsWarungOpen && UsesStock && WarungPrice(item) > 0 && Owned(item) + Stock.OnTheWay(item) < StorageSpace && Wallet.Balance >= WarungPrice(item);

        public bool BuyAtWarung(StockItem item)
        {
            if (!CanBuyAtWarung(item) || !Wallet.TrySpend(WarungPrice(item), TransactionKind.Supplies)) return false;
            Stock.Put(item, 1);
            return Done();
        }

        private void RunWarung()
        {
            if (!KnowsWarung) return;
            if (Clock.MinuteOfDay == NightStarts && CarriesOrderTo > 0)
            {
                CarriesOrderTo = 0;
                WarungOrderReturned?.Invoke();
                Done();
            }
            bool isLastReady = Clock.MinuteOfDay == LastOrderStarts && WarungOrdersTaken > 0 && WarungOrdersLeft == 1 && CanTakeOrder;
            if (Clock.MinuteOfDay != OrdersStart && !isLastReady) return;
            bool isFirstTime = WarungOrdersDelivered == 0 && warungDay == 0;
            if (isFirstTime) IsSkipping = false; // Otherwise the player would never notice it.
            WarungOrdersReady?.Invoke(isFirstTime);
            Done();
        }

        private void SaveWarung(SaveData save)
        {
            save.warungDay = warungDay;
            save.warungOrdersToday = warungOrdersToday;
            save.carriesOrderTo = CarriesOrderTo;
            save.warungOrdersDelivered = WarungOrdersDelivered;
        }

        private void RestoreWarung(SaveData save)
        {
            warungDay = save.warungDay;
            warungOrdersToday = save.warungOrdersToday;
            CarriesOrderTo = Math.Min(OrderPlaces, save.carriesOrderTo);
            WarungOrdersDelivered = save.warungOrdersDelivered;
        }
    }
}
