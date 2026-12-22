using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Balancing values, edited in the Inspector. docs/ECONOMY.md explains them.</summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Money, in whole rupiah")]
        public long startingCash = 5900000;
        public long plotPrice = 50000000;
        [Tooltip("Paid when buying the plot. The rest becomes a debt without interest.")]
        public long downPayment = 5000000;
        [Tooltip("The part of every guest's payment that goes to the debt.")]
        [Range(0, 100)] public int instalmentPercent = 20;
        [Tooltip("Pak RT brings a pot of jasmine each time this much more has been paid in instalments.")]
        [Min(1)] public long landMilestone = 150000;
        public long firstRoomCost = 850000;
        [Tooltip("Foundation, walls, then roof and furniture. Each step needs a name in Texts.txt and a look in the scene.")]
        public long[] secondRoomStages = { 300000, 350000, 350000 };
        public long mattressCost = 350000;
        public long roomPrice = 75000;
        public long roomPriceWithMattress = 100000;

        [Header("Bargaining")]
        public long discountAmount = 10000;
        public long jokeBonus = 5000;
        [Range(0f, 1f)] public float bargainChance = 0.33f;
        [Range(0f, 1f)] public float keepPriceStayChance = 0.85f;
        [Range(0f, 1f)] public float jokeStayChance = 0.75f;

        [Header("Service")]
        [Tooltip("How often a guest asks for a towel. The first guest never does.")]
        [Range(0f, 1f)] public float towelChance = 0.6f;
        [Tooltip("In game minutes. Later than this counts as late.")]
        [Min(1)] public int minutesToBringTowel = 60;
        [Range(0f, 1f)] public float tipChance = 0.05f;
        [Range(0f, 1f)] public float extraTipChanceForFastTowel = 0.1f;
        [Range(0f, 1f)] public float extraTipChanceForBreakfast = 0.1f;
        public long highestTip = 25000;

        [Header("Guests who come back")]
        [Tooltip("How often someone who comes is an earlier guest who gave 4 or 5 stars. They never bargain, and they don't add extra visitors.")]
        [Range(0f, 1f)] public float returnChance = 0.35f;
        [Min(1)] public int fewestDaysAway = 5;
        [Min(1)] public int mostDaysAway = 30;
        [Tooltip("Sometimes such a guest brings their mother, who needs Kamar 1. At least this many days apart.")]
        [Min(1)] public int daysBetweenMothers = 7;

        [Header("Guests looking for a room, each day")]
        [Min(0)] public int visitorsOnWeekday = 1;
        [Min(0)] public int visitorsAtWeekend = 2;
        [Range(0f, 1f)] public float extraVisitorChance = 0.4f;

        [Header("Breakfast display")]
        public long breakfastDisplayCost = 180000;
        public long breakfastPrice = 15000;
        [Tooltip("Paid to the warung for each portion that is sold.")]
        public long breakfastCost = 9000;
        [Min(1)] public int breakfastPortions = 10;
        [Min(0)] public int fewestMorningBuyers = 1;
        [Min(0)] public int mostMorningBuyers = 4;
        [Min(0)] public int extraWeekendBuyers = 2;

        [Header("Terrace canopy, where neighbours buy drinks")]
        public long canopyCost = 450000;
        public long drinkPrice = 5000;
        [Tooltip("Paid to the warung for each drink.")]
        public long drinkCost = 2000;
        [Min(0)] public int fewestDrinkers = 5;
        [Min(0)] public int mostDrinkers = 9;
        [Tooltip("How long a guest waits there for a dirty room, in game minutes.")]
        [Min(0)] public int minutesOnBench = 120;

        [Header("Celebrations and streets")]
        [Tooltip("Day 13 is a Saturday. Pak RT announces it three days before.")]
        [Min(1)] public int firstEventDay = 13;
        [Min(1)] public int daysBetweenEvents = 14;
        [Min(0)] public int eventVisitors = 2;
        [Min(0)] public int eventDrinkers = 12;
        [Tooltip("Gives each new game its own kind of street, so the best first investment differs.")]
        public bool streetsDiffer = true;

        [Header("Sheets and soap")]
        [Tooltip("Cleaning needs nothing until this many guests have paid.")]
        [Min(0)] public int staysBeforeStock = 4;
        [Min(0)] public int startingStock = 4;
        [Tooltip("In the same order as supplier.1, supplier.2 in Texts.txt. A price of 0 means they don't sell it. Delivery Minutes 0 means the next morning at 10.00.")]
        public SupplierValues[] suppliers =
        {
            new SupplierValues { sheetPrice = 6000, soapPrice = 2000, paperPrice = 4000, orderSize = 2, deliveryMinutes = 60 },
            new SupplierValues { sheetPrice = 4000, soapPrice = 1200, orderSize = 10, deliveryMinutes = 0 }
        };

        [Header("What the rating does")]
        [Tooltip("The rating is the average of this many of the latest reviews.")]
        [Min(1)] public int reviewsInRating = 10;
        [Tooltip("Before this many reviews, the rating changes nothing.")]
        [Min(1)] public int reviewsBeforeRatingCounts = 5;
        [Tooltip("With a rating below 3, every guest asks for this discount.")]
        [Min(0)] public long poorRatingDiscount = 20000;
        [Tooltip("The chance that such a guest stays without the discount.")]
        [Range(0f, 1f)] public float poorRatingStayChance = 0.7f;

        [Header("Sari, the cleaner, from level 4")]
        [Tooltip("Paid each morning at 08.00. She works until 16.00.")]
        [Min(1)] public long cleanerWage = 15000;
        [Tooltip("In game minutes.")]
        [Min(1)] public int cleanerMinutesPerRoom = 30;

        [Header("Shared toilet")]
        [Tooltip("Nothing goes wrong until this many guests have paid.")]
        [Min(0)] public int staysBeforeToilet = 6;
        [Min(0)] public int startingPaper = 2;
        [Tooltip("Counted from the last repair. Never less than one day.")]
        [Min(1)] public float fewestDaysBetweenToiletProblems = 3f;
        [Min(1)] public float mostDaysBetweenToiletProblems = 6f;
        [Tooltip("Guests only mind a problem that lasts longer than this, in game minutes.")]
        [Min(0)] public int minutesToFixToilet = 120;

        [Header("Time, in real seconds")]
        [Min(0)] public float buildSeconds = 4f;

        [Header("Game clock, in game minutes")]
        [Min(0)] public float minutesPerSecond = 2f;
        [Tooltip("While the player skips the waiting.")]
        [Min(0)] public float minutesPerSecondWhenSkipping = 60f;
        [Tooltip("From the moment a room is ready.")]
        [Min(0)] public int minutesBeforeGuestArrives = 8;
        [Tooltip("The first guest only rests for a while. Others stay until the next morning.")]
        [Min(1)] public int firstStayMinutes = 50;

        public EconomyValues ToValues()
        {
            return new EconomyValues
            {
                StartingCash = startingCash,
                PlotPrice = plotPrice,
                DownPayment = downPayment,
                InstalmentPercent = instalmentPercent,
                LandMilestone = landMilestone,
                FirstRoomCost = firstRoomCost,
                SecondRoomStages = secondRoomStages,
                MattressCost = mattressCost,
                RoomPrice = roomPrice,
                RoomPriceWithMattress = roomPriceWithMattress,
                DiscountAmount = discountAmount,
                JokeBonus = jokeBonus,
                MinutesBeforeGuestArrives = minutesBeforeGuestArrives,
                FirstStayMinutes = firstStayMinutes,
                TowelChance = towelChance,
                MinutesToBringTowel = minutesToBringTowel,
                TipChance = tipChance,
                ExtraTipChanceForFastTowel = extraTipChanceForFastTowel,
                ExtraTipChanceForBreakfast = extraTipChanceForBreakfast,
                HighestTip = highestTip,
                ReturnChance = returnChance,
                FewestDaysAway = fewestDaysAway,
                MostDaysAway = mostDaysAway,
                DaysBetweenMothers = daysBetweenMothers,
                VisitorsOnWeekday = visitorsOnWeekday,
                VisitorsAtWeekend = visitorsAtWeekend,
                ExtraVisitorChance = extraVisitorChance,
                BreakfastDisplayCost = breakfastDisplayCost,
                BreakfastPrice = breakfastPrice,
                BreakfastCost = breakfastCost,
                BreakfastPortions = breakfastPortions,
                FewestMorningBuyers = fewestMorningBuyers,
                MostMorningBuyers = mostMorningBuyers,
                ExtraWeekendBuyers = extraWeekendBuyers,
                CanopyCost = canopyCost,
                DrinkPrice = drinkPrice,
                DrinkCost = drinkCost,
                FewestDrinkers = fewestDrinkers,
                MostDrinkers = mostDrinkers,
                MinutesOnBench = minutesOnBench,
                FirstEventDay = firstEventDay,
                DaysBetweenEvents = daysBetweenEvents,
                EventVisitors = eventVisitors,
                EventDrinkers = eventDrinkers,
                StreetsDiffer = streetsDiffer,
                StaysBeforeStock = staysBeforeStock,
                StartingStock = startingStock,
                Suppliers = suppliers,
                ReviewsInRating = reviewsInRating,
                ReviewsBeforeRatingCounts = reviewsBeforeRatingCounts,
                PoorRatingDiscount = poorRatingDiscount,
                PoorRatingStayChance = poorRatingStayChance,
                CleanerWage = cleanerWage,
                CleanerMinutesPerRoom = cleanerMinutesPerRoom,
                StaysBeforeToilet = staysBeforeToilet,
                StartingPaper = startingPaper,
                FewestDaysBetweenToiletProblems = fewestDaysBetweenToiletProblems,
                MostDaysBetweenToiletProblems = mostDaysBetweenToiletProblems,
                MinutesToFixToilet = minutesToFixToilet,
                BargainChance = bargainChance,
                KeepPriceStayChance = keepPriceStayChance,
                JokeStayChance = jokeStayChance
            };
        }
    }
}
