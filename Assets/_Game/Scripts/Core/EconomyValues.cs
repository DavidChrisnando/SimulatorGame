namespace HotelJuragan.Core
{
    /// <summary>The numbers the rules need. In Unity they come from the EconomyConfig asset.</summary>
    public sealed class EconomyValues
    {
        public long StartingCash;
        public long PlotPrice;
        public long DownPayment;
        public int InstalmentPercent;
        public long LandMilestone;
        public long FirstRoomCost;
        public long SecondRoomCost;
        public long MattressCost;
        public long RoomPrice;
        public long RoomPriceWithMattress;
        public long DiscountAmount;
        public long JokeBonus;

        // Times, in minutes of the game clock.
        public int MinutesBeforeGuestArrives;
        public int FirstStayMinutes;

        // Chances from 0 to 1.
        public double BargainChance;
        public double KeepPriceStayChance;
        public double JokeStayChance;
        public double TowelChance;
        public double TipChance;
        public double ExtraTipChanceForFastTowel;

        public int MinutesToBringTowel;
        public long HighestTip;

        // Guests looking for a room, each day.
        public int VisitorsOnWeekday;
        public int VisitorsAtWeekend;
        public double ExtraVisitorChance;

        // Breakfast, sold for the warung next door. Only sold portions are paid for.
        public long BreakfastDisplayCost;
        public long BreakfastPrice;
        public long BreakfastCost;
        public int BreakfastPortions;
        public int FewestMorningBuyers;
        public int MostMorningBuyers;
        public int ExtraWeekendBuyers;

        // Sheets and soap. They only matter after the first stays, so the start of the game stays simple.
        public int StaysBeforeStock;
        public int StartingStock;
        public SupplierValues[] Suppliers;
    }
}
