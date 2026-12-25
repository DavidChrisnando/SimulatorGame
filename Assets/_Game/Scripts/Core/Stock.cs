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

        // What a regular customer gets. 0 means no difference.
        public int regularDiscountPercent;
        public int regularDeliveryMinutes;
        /// <summary>What the supplier asks a regular for each portion of breakfast that is ready to sell.</summary>
        public long regularPortionCost;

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
        public bool RewardsRegulars => regularDiscountPercent > 0 || regularDeliveryMinutes > 0 || regularPortionCost > 0;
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
        /// <summary>When the boxes came to the gate, or 0. Older saves only know arrivedAt.</summary>
        public long deliveredAt;
        /// <summary>When it went into the stock, or 0 before that.</summary>
        public long arrivedAt;

        public bool HasArrived => arrivedAt > 0;
        public bool IsAtGate => deliveredAt > 0 && !HasArrived;
        public bool IsUnderway => deliveredAt == 0 && !HasArrived;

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
            if (save.regularSupplier > 0 && save.regularSupplier <= Suppliers.Count) BecomeRegular(save.regularSupplier - 1, save.regularSince);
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
            save.regularSupplier = Regular + 1;
            save.regularSince = RegularSince;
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

        /// <summary>The place in the list of the supplier where the player is a regular, or -1.</summary>
        public int Regular { get; private set; } = -1;

        /// <summary>The day on which the player became a regular there.</summary>
        public int RegularSince { get; private set; }

        internal void BecomeRegular(int supplier, int day)
        {
            Regular = supplier;
            RegularSince = day;
        }

        /// <summary>What one costs there now, with the discount for a regular.</summary>
        public long PriceOf(StockItem item, int supplier)
        {
            SupplierValues seller = Suppliers[supplier];
            int discount = supplier == Regular ? seller.regularDiscountPercent : 0;
            return seller.PriceOf(item) * (100 - discount) / 100;
        }

        public long OrderCost(StockItem item, int supplier) => PriceOf(item, supplier) * Suppliers[supplier].SizeOf(item);

        /// <summary>What one costs at the cheapest supplier, or 0 if nobody sells it.</summary>
        public long LowestPriceOf(StockItem item) => Enumerable.Range(0, Suppliers.Count).Where(i => Suppliers[i].Sells(item)).Select(i => PriceOf(item, i)).DefaultIfEmpty(0).Min();

        public long DueAt(int supplier, long now)
        {
            SupplierValues seller = values.Suppliers[supplier];
            int minutes = supplier == Regular && seller.regularDeliveryMinutes > 0 ? seller.regularDeliveryMinutes : seller.deliveryMinutes;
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
            foreach (SupplyOrder order in orders.Where(order => order.IsUnderway)) order.dueAt = Math.Min(order.dueAt, now);
        }

        /// <summary>When the next order comes, or 0 if none is underway.</summary>
        public long NextDueAt => orders.Where(order => order.IsUnderway).Select(order => order.dueAt).DefaultIfEmpty(0).Min();

        public bool HasBoxesAtGate
        {
            get
            {
                // The screen asks this in every frame, so it makes no new objects.
                foreach (SupplyOrder order in orders)
                {
                    if (order.IsAtGate) return true;
                }
                return false;
            }
        }

        /// <summary>Brings everything that is due to the gate, and returns those orders.</summary>
        internal List<SupplyOrder> Deliver(long now)
        {
            var delivered = orders.Where(order => order.IsUnderway && order.dueAt <= now).ToList();
            foreach (SupplyOrder order in delivered) order.deliveredAt = now;
            return delivered;
        }

        /// <summary>Puts the boxes that stand at the gate for this long in the stock, and returns those orders.</summary>
        internal List<SupplyOrder> TakeIn(long now, int minutesAtGate)
        {
            var arrived = orders.Where(order => order.IsAtGate && order.deliveredAt + minutesAtGate <= now).ToList();
            foreach (SupplyOrder order in arrived)
            {
                order.arrivedAt = now;
                amounts[(int)order.item] += order.quantity;
            }
            return arrived;
        }
    }
}
