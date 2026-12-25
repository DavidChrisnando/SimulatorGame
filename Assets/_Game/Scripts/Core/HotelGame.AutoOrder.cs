using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about supplies that order themselves. Off until the player turns it on.
    public sealed partial class HotelGame
    {
        // After the last meals are sold, so the count is right, and early enough for the delivery of the next morning.
        private const int AutoOrderTime = 20 * 60 + 30;

        /// <summary>One day of breakfast or drinks. More would often not fit in the small storage.</summary>
        private const int PortionsForADay = 10;

        /// <summary>Supplies were ordered automatically. Gives the number of orders and what they cost together.</summary>
        public event Action<int, long> SuppliesAutoOrdered;

        /// <summary>Something is nearly gone, but the money is needed for the wages of tomorrow.</summary>
        public event Action AutoOrderWaits;

        public bool OrdersAutomatically { get; private set; }

        /// <summary>Together with the first staff, when there are enough other things to think about.</summary>
        public bool CanOrderAutomatically => OffersRegular;

        public bool SetAutoOrder(bool on)
        {
            if (!CanOrderAutomatically || on == OrdersAutomatically) return false;
            OrdersAutomatically = on;
            return Done();
        }

        /// <summary>With fewer than this, more is ordered. Nothing is bought that the hotel doesn't sell yet.</summary>
        private int WantedInStock(StockItem item)
        {
            int built = rooms.Count(room => room.IsBuilt);
            switch (item)
            {
                case StockItem.Sheet: return built + 1; // They come back from the laundry.
                case StockItem.Soap: return built + 2;
                case StockItem.Paper: return 2;
                case StockItem.Food: return HasBreakfastDisplay ? PortionsForADay : 0;
                default: return HasCanopy ? PortionsForADay : 0;
            }
        }

        /// <summary>The supplier with the lowest price for one, of those whose boxes still fit, or -1.</summary>
        private int CheapestSupplierFor(StockItem item)
        {
            return Enumerable.Range(0, Stock.Suppliers.Count)
                .Where(supplier => Stock.Suppliers[supplier].Sells(item) && HasSpaceFor(item, supplier))
                .OrderBy(supplier => Stock.PriceOf(item, supplier))
                .DefaultIfEmpty(-1).First();
        }

        /// <summary>Once each evening, at most one order for each item. The wages of tomorrow stay in the wallet.</summary>
        private void OrderForTomorrow()
        {
            if (Clock.MinuteOfDay != AutoOrderTime || !OrdersAutomatically || !CanOrderAutomatically) return;
            int count = 0;
            long cost = 0;
            bool waits = false;
            foreach (StockItem item in Enum.GetValues(typeof(StockItem)))
            {
                if (Owned(item) + Stock.OnTheWay(item) >= WantedInStock(item)) continue;
                int supplier = CheapestSupplierFor(item);
                if (supplier < 0) continue;
                long price = Stock.OrderCost(item, supplier);
                if (Wallet.Balance - price < DailyWages) waits = true;
                else if (OrderSupplies(item, supplier))
                {
                    count++;
                    cost += price;
                }
            }
            if (count > 0) SuppliesAutoOrdered?.Invoke(count, cost);
            else if (waits) AutoOrderWaits?.Invoke();
        }
    }
}
