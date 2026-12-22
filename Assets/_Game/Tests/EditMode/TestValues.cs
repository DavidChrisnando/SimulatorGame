using HotelJuragan.Core;

namespace HotelJuragan.Tests
{
    internal static class TestValues
    {
        /// <summary>The table of the design brief.</summary>
        public static readonly int[] SkillLevels = { 0, 30, 100, 250, 500 };
        public static readonly JobTime[] Jobs =
        {
            new JobTime { kind = JobKind.CleanRoom, skill = Skill.Cleaning, seconds = new[] { 8, 7, 6, 4, 3 }, xp = 10 },
            new JobTime { kind = JobKind.MinorRepair, skill = Skill.Repair, seconds = new[] { 10, 9, 7, 6, 4 }, xp = 10 },
            new JobTime { kind = JobKind.StandardRepair, skill = Skill.Repair, seconds = new[] { 20, 17, 14, 11, 8 }, xp = 20 },
            new JobTime { kind = JobKind.MajorRepair, skill = Skill.Repair, seconds = new[] { 30, 26, 21, 17, 12 }, xp = 30 },
            new JobTime { kind = JobKind.Breakfast, skill = Skill.Cooking, seconds = new[] { 8, 7, 6, 4, 3 }, xp = 10 },
            new JobTime { kind = JobKind.Laundry, skill = Skill.Laundry, seconds = new[] { 6, 5, 4, 3, 2 }, xp = 10 }
        };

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
                CookedBreakfastCost = 6000,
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
                SkillLevels = SkillLevels,
                Jobs = Jobs,
                CleaningTimeWithoutStock = 1.5,
                MinutesPerSecond = 2,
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
