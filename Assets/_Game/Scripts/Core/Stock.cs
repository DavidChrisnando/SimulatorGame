using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum StockItem { Sheet, Soap }

    /// <summary>Someone who sells supplies. The numbers come from the EconomyConfig asset.</summary>
    [Serializable]
    public sealed class SupplierValues
    {
        public long sheetPrice;
        public long soapPrice;
        /// <summary>One order is always this many.</summary>
        public int orderSize;
        /// <summary>Delivery on the same day takes this many minutes. 0 means the next morning.</summary>
        public int deliveryMinutes;

        public long PriceOf(StockItem item) => item == StockItem.Sheet ? sheetPrice : soapPrice;
        public long OrderCost(StockItem item) => PriceOf(item) * orderSize;
    }

    /// <summary>One paid order. It enters the stock once, and arrivedAt remembers that.</summary>
    [Serializable]
    public sealed class SupplyOrder
    {
        public int number;
        public StockItem item;
        public int quantity;
        /// <summary>The place in the list of suppliers, from 0.</summary>
        public int supplier;
        public long orderedAt;
        public long dueAt;
        /// <summary>0 while it is on the way.</summary>
        public long arrivedAt;

        public bool HasArrived => arrivedAt > 0;

        internal SupplyOrder Copy() => (SupplyOrder)MemberwiseClone();
    }

    /// <summary>
    /// Clean sheets and soap. Every cleaning uses one of each. Without them the room can still be cleaned,
    /// so an empty wallet never stops the hotel, but the next guest notices.
    /// </summary>
    public sealed class Stock
    {
        private const int MorningDelivery = 10 * 60;

        private readonly EconomyValues values;
        private readonly int[] amounts = new int[2];
        private readonly List<SupplyOrder> orders = new List<SupplyOrder>();

        public IReadOnlyList<SupplyOrder> Orders => orders;
        public IReadOnlyList<SupplierValues> Suppliers => values.Suppliers;
        public int AmountOf(StockItem item) => amounts[(int)item];
        public bool HasSet => amounts.All(amount => amount > 0);

        public int OnTheWay(StockItem item) => orders.Where(order => order.item == item && !order.HasArrived).Sum(order => order.quantity);

        internal Stock(EconomyValues values)
        {
            this.values = values;
            for (int i = 0; i < amounts.Length; i++) amounts[i] = values.StartingStock;
        }

        internal void Restore(SaveData save)
        {
            // Saves from before stock keep the starting amount.
            if (!save.hasStock) return;
            amounts[(int)StockItem.Sheet] = save.sheets;
            amounts[(int)StockItem.Soap] = save.soaps;
            orders.AddRange(save.orders.Select(order => order.Copy()));
        }

        internal void Save(SaveData save)
        {
            save.hasStock = true;
            save.sheets = AmountOf(StockItem.Sheet);
            save.soaps = AmountOf(StockItem.Soap);
            save.orders.AddRange(orders.Select(order => order.Copy()));
        }

        /// <summary>Takes one of each, or nothing if either is missing.</summary>
        internal bool TryUseSet()
        {
            if (!HasSet) return false;
            for (int i = 0; i < amounts.Length; i++) amounts[i]--;
            return true;
        }

        public long DueAt(int supplier, long now)
        {
            int minutes = values.Suppliers[supplier].deliveryMinutes;
            return minutes > 0 ? now + minutes : GameClock.StartOfDay(GameClock.DayOf(now) + 1) + MorningDelivery;
        }

        internal void Add(StockItem item, int supplier, long now)
        {
            orders.Add(new SupplyOrder
            {
                number = orders.Count == 0 ? 1 : orders[orders.Count - 1].number + 1,
                item = item,
                quantity = values.Suppliers[supplier].orderSize,
                supplier = supplier,
                orderedAt = now,
                dueAt = DueAt(supplier, now)
            });
        }

        /// <summary>Puts everything that is due in the stock, and returns those orders.</summary>
        internal List<SupplyOrder> Receive(long now)
        {
            var arrived = orders.Where(order => !order.HasArrived && order.dueAt <= now).ToList();
            foreach (SupplyOrder order in arrived)
            {
                order.arrivedAt = now;
                amounts[(int)order.item] += order.quantity;
            }
            return arrived;
        }
    }
}
