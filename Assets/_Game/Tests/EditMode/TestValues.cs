using HotelJuragan.Core;

namespace HotelJuragan.Tests
{
    internal static class TestValues
    {
        /// <summary>The same numbers as Data/EconomyConfig, but nobody bargains, asks for a towel or tips.</summary>
        public static EconomyValues LikeTheGame()
        {
            return new EconomyValues
            {
                StartingCash = 5900000,
                PlotPrice = 50000000,
                DownPayment = 5000000,
                InstalmentPercent = 20,
                FirstRoomCost = 850000,
                SecondRoomCost = 1000000,
                MattressCost = 350000,
                RoomPrice = 75000,
                RoomPriceWithMattress = 100000,
                DiscountAmount = 10000,
                JokeBonus = 5000,
                MinutesBeforeGuestArrives = 8,
                FirstStayMinutes = 50,
                MinutesToBringTowel = 60,
                HighestTip = 25000,
                VisitorsOnWeekday = 1,
                VisitorsAtWeekend = 2,
                ExtraVisitorChance = 0.4,
                BreakfastDisplayCost = 180000,
                BreakfastPrice = 15000,
                BreakfastCost = 9000,
                BreakfastPortions = 10,
                FewestMorningBuyers = 1,
                MostMorningBuyers = 4,
                ExtraWeekendBuyers = 2
            };
        }
    }
}
