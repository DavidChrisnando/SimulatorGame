using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum StockItem { Sheet, Soap, Paper, Food, Drink }

    /// <summary>Someone who sells supplies. The numbers come from the EconomyConfig asset.</summary>
    [Serializable]
    public sealed class SupplierValues
    {
        public long sheetPrice;
        public long soapPrice;
        /// <summary>For toilet paper. 0 means this supplier doesn't sell it.</summary>
        public long paperPrice;
        /// <summary>Ingredients for one breakfast.</summary>
        public long foodPrice;
        public long drinkPrice;
        /// <summary>One order is always this many, except for sheets.</summary>
        public int orderSize;
        public int sheetOrderSize;
        /// <summary>Delivery on the same day takes this many minutes. 0 means the next morning.</summary>
        public int deliveryMinutes;

        public long PriceOf(StockItem item)
        {
            switch (item)
            {
                case StockItem.Sheet: return sheetPrice;
                case StockItem.Soap: return soapPrice;
                case StockItem.Paper: return paperPrice;
                case StockItem.Food: return foodPrice;
                default: return drinkPrice;
            }
        }

        public int SizeOf(StockItem item) => item == StockItem.Sheet ? sheetOrderSize : orderSize;
        public bool Sells(StockItem item) => PriceOf(item) > 0;
        public long OrderCost(StockItem item) => PriceOf(item) * SizeOf(item);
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
    /// Clean sheets, soap, toilet paper, ingredients and drinks. Every cleaning of a room uses one sheet and one soap. Without them the room
    /// can still be cleaned, so an empty wallet never stops the hotel, but the next guest notices.
    /// </summary>
    public sealed class Stock
    {
        private const int MorningDelivery = 10 * 60;

        private readonly EconomyValues values;
        private readonly int[] amounts = new int[Enum.GetValues(typeof(StockItem)).Length];
        private readonly List<SupplyOrder> orders = new List<SupplyOrder>();

        public IReadOnlyList<SupplyOrder> Orders => orders;
        public IReadOnlyList<SupplierValues> Suppliers => values.Suppliers;
        public int AmountOf(StockItem item) => amounts[(int)item];
        public bool HasSet => AmountOf(StockItem.Sheet) > 0 && AmountOf(StockItem.Soap) > 0;

        public int OnTheWay(StockItem item) => orders.Where(order => order.item == item && !order.HasArrived).Sum(order => order.quantity);

        internal Stock(EconomyValues values)
        {
            this.values = values;
            amounts[(int)StockItem.Sheet] = amounts[(int)StockItem.Soap] = values.StartingStock;
            amounts[(int)StockItem.Paper] = values.StartingPaper;
        }

        internal void Restore(SaveData save)
        {
            // Saves from before stock keep the starting amount.
            if (!save.hasStock) return;
            amounts[(int)StockItem.Sheet] = save.sheets;
            amounts[(int)StockItem.Soap] = save.soaps;
            // Older saves with a breakfast display get the ingredients that come with it now.
            amounts[(int)StockItem.Food] = save.hasLaundry ? save.foods : save.hasBreakfastDisplay ? values.StarterFood : 0;
            amounts[(int)StockItem.Drink] = save.drinks;
            if (save.hasToilet) amounts[(int)StockItem.Paper] = save.papers; // Older saves start with some.
            orders.AddRange(save.orders.Select(order => order.Copy()));
        }

        internal void Save(SaveData save)
        {
            save.hasStock = true;
            save.sheets = AmountOf(StockItem.Sheet);
            save.soaps = AmountOf(StockItem.Soap);
            save.papers = AmountOf(StockItem.Paper);
            save.foods = AmountOf(StockItem.Food);
            save.drinks = AmountOf(StockItem.Drink);
            save.orders.AddRange(orders.Select(order => order.Copy()));
        }

        /// <summary>Takes one sheet and one soap, or nothing if either is missing.</summary>
        internal bool TryUseSet()
        {
            if (!HasSet) return false;
            amounts[(int)StockItem.Sheet]--;
            amounts[(int)StockItem.Soap]--;
            return true;
        }

        /// <summary>Takes this many, or as many as there are. Returns the number taken.</summary>
        internal int UseUpTo(StockItem item, int wanted)
        {
            int taken = Math.Min(wanted, AmountOf(item));
            amounts[(int)item] -= taken;
            return taken;
        }

        internal void Put(StockItem item, int count) => amounts[(int)item] += count;

        /// <summary>What one costs at the cheapest supplier, or 0 if nobody sells it.</summary>
        public long LowestPriceOf(StockItem item) => Suppliers.Where(supplier => supplier.Sells(item)).Select(supplier => supplier.PriceOf(item)).DefaultIfEmpty(0).Min();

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
                quantity = values.Suppliers[supplier].SizeOf(item),
                supplier = supplier,
                orderedAt = now,
                dueAt = DueAt(supplier, now)
            });
        }

        internal void HurryOrders(long now)
        {
            foreach (SupplyOrder order in orders.Where(order => !order.HasArrived)) order.dueAt = Math.Min(order.dueAt, now);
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
