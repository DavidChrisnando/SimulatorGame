using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;

namespace HotelJuragan.Tests
{
    internal static class TestValues
    {
        /// <summary>The table of the design brief.</summary>
        public static readonly int[] SkillLevels = { 0, 30, 100, 250, 500 };
        public static readonly JobTime[] Jobs =
        {
            new JobTime { kind = JobKind.CleanRoom, skill = Skill.Cleaning, seconds = new[] { 6, 5, 4, 3, 2 }, xp = 10 },
            new JobTime { kind = JobKind.MinorRepair, skill = Skill.Repair, seconds = new[] { 10, 9, 7, 6, 4 }, xp = 10 },
            new JobTime { kind = JobKind.StandardRepair, skill = Skill.Repair, seconds = new[] { 20, 17, 14, 11, 8 }, xp = 20 },
            new JobTime { kind = JobKind.MajorRepair, skill = Skill.Repair, seconds = new[] { 30, 26, 21, 17, 12 }, xp = 30 },
            new JobTime { kind = JobKind.Breakfast, skill = Skill.Cooking, seconds = new[] { 8, 7, 6, 4, 3 }, xp = 10 },
            new JobTime { kind = JobKind.Laundry, skill = Skill.Laundry, seconds = new[] { 6, 5, 4, 3, 2 }, xp = 10 }
        };

        /// <summary>Cleaning in 8 seconds, which is 16 minutes in the game. For tests that follow the clock, so their times stay easy to read.</summary>
        public static JobTime[] JobsWithSlowCleaning => Jobs.Select(job => job.kind != JobKind.CleanRoom ? job
            : new JobTime { kind = job.kind, skill = job.skill, seconds = new[] { 8, 7, 6, 4, 3 }, xp = job.xp }).ToArray();

        /// <summary>The same numbers as Data/EconomyConfig, but nobody bargains, asks for a towel or tips, nobody comes back, nothing goes wrong with the toilet, and the first four stays need no stock instead of two.</summary>
        public static EconomyValues LikeTheGame()
        {
            return new EconomyValues
            {
                StartingCash = 5000000,
                FirstRoomCost = 4000000,
                SecondRoomStages = new long[] { 800000, 500000, 500000 },
                ThirdRoomStages = new long[] { 700000, 700000, 700000 },
                MoreRoomStages = new List<long[]> { new long[] { 800000, 800000, 800000 }, new long[] { 1200000, 1400000 }, new long[] { 1200000, 1400000 }, new long[] { 1400000, 1600000 }, new long[] { 1400000, 1600000 } },
                UpstairsStages = new long[] { 1500000, 2500000, 3000000 },
                WestLandCost = 1200000,
                MattressCost = 350000,
                RoomPrice = 75000,
                RoomPriceWithMattress = 100000,
                DiscountAmount = 10000,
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
                SmallStorage = 15,
                BigStorage = 40,
                StorageCost = 250000,
                SheetsPerWash = 4,
                MachineMinutes = 30,
                StarterFood = 5,
                DaysAsRegular = 7,
                SavingsStep = 100000,
                MostSavings = 2000000,
                InterestPercent = 1,
                TaxPercent = 5,
                DaysBeforeTax = 14,
                StarPriceExtra = 10000,
                OffersAds = true,
                AdBonusPercent = 50,
                HighestAdBonus = 100000,
                AdSpeedUpsPerDay = 3,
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
                    new SupplierValues { sheetPrice = 30000, soapPrice = 2000, paperPrice = 4000, orderSize = 2, sheetOrderSize = 2, deliveryMinutes = 60, regularDeliveryMinutes = 20, regularPortionCost = 8000 },
                    new SupplierValues { sheetPrice = 22000, soapPrice = 1200, foodPrice = 5500, drinkPrice = 1200, orderSize = 10, sheetOrderSize = 4, deliveryMinutes = 0, regularDiscountPercent = 20 }
                }
            };
        }
    }
}
