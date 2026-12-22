using HotelJuragan.Core;

namespace HotelJuragan.Tests
{
    internal static class TestValues
    {
        /// <summary>The same numbers as Data/EconomyConfig, but nobody bargains, asks for a towel or tips, nobody comes back, and nothing goes wrong with the toilet.</summary>
        public static EconomyValues LikeTheGame()
        {
            return new EconomyValues
            {
                StartingCash = 5900000,
                PlotPrice = 50000000,
                DownPayment = 5000000,
                InstalmentPercent = 20,
                LandMilestone = 150000,
                FirstRoomCost = 850000,
                SecondRoomStages = new long[] { 300000, 350000, 350000 },
                MattressCost = 350000,
                RoomPrice = 75000,
                RoomPriceWithMattress = 100000,
                DiscountAmount = 10000,
                JokeBonus = 5000,
                MinutesBeforeGuestArrives = 8,
                FirstStayMinutes = 50,
                MinutesToBringTowel = 60,
                HighestTip = 25000,
                FewestDaysAway = 5,
                MostDaysAway = 30,
                DaysBetweenMothers = 7,
                VisitorsOnWeekday = 1,
                VisitorsAtWeekend = 2,
                ExtraVisitorChance = 0.4,
                ReviewsInRating = 10,
                ReviewsBeforeRatingCounts = 5,
                PoorRatingDiscount = 20000,
                PoorRatingStayChance = 0.7,
                BreakfastDisplayCost = 180000,
                BreakfastPrice = 15000,
                BreakfastCost = 9000,
                BreakfastPortions = 10,
                FewestMorningBuyers = 1,
                MostMorningBuyers = 4,
                ExtraWeekendBuyers = 2,
                CanopyCost = 450000,
                DrinkPrice = 5000,
                DrinkCost = 2000,
                FewestDrinkers = 5,
                MostDrinkers = 9,
                MinutesOnBench = 120,
                FirstEventDay = 13,
                DaysBetweenEvents = 14,
                EventVisitors = 2,
                EventDrinkers = 12,
                StaysBeforeStock = 4,
                StartingStock = 4,
                CleanerWage = 15000,
                CleanerMinutesPerRoom = 30,
                StaysBeforeToilet = 6,
                StartingPaper = 2,
                MinutesToFixToilet = 120,
                Suppliers = new[]
                {
                    new SupplierValues { sheetPrice = 6000, soapPrice = 2000, paperPrice = 4000, orderSize = 2, deliveryMinutes = 60 },
                    new SupplierValues { sheetPrice = 4000, soapPrice = 1200, orderSize = 10, deliveryMinutes = 0 }
                }
            };
        }
    }
}
