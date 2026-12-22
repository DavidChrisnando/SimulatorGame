namespace HotelJuragan.Core
{
    /// <summary>The numbers the rules need. In Unity they come from the EconomyConfig asset.</summary>
    public sealed class EconomyValues
    {
        public long StartingCash;
        public long PlotPrice;
        public long DownPayment;
        public int InstalmentPercent;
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
    }
}
