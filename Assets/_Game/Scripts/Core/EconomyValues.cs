using System.Collections.Generic;
namespace HotelJuragan.Core
{
    /// <summary>The numbers the rules need. In Unity they come from the EconomyConfig asset.</summary>
    public sealed class EconomyValues
    {
        public long StartingCash;
        public long FirstRoomCost;
        /// <summary>What an older saved game gets once. 0 gives nothing.</summary>
        public long FamilyHelp;
        /// <summary>Kamar 2 is built and paid for in steps, so the player sees it grow while saving.</summary>
        public long[] SecondRoomStages;
        public long[] ThirdRoomStages;
        /// <summary>The steps of Kamar 4 and every room after it. The game has as many rooms as there are steps for.</summary>
        public List<long[]> MoreRoomStages;
        public long WestLandCost;
        /// <summary>The steps of the second floor: a stronger building, then the stairs and the floor. Null or empty means there is none.</summary>
        public long[] UpstairsStages;
        /// <summary>What can be added to a room, such as a bathroom. Null means nothing.</summary>
        public IReadOnlyList<RoomExtraValues> RoomExtras;
        public IReadOnlyList<FurnitureValues> Furniture;
        /// <summary>Who the player can hire next to Sari. Null means nobody.</summary>
        public IReadOnlyList<HelperValues> Helpers;
        /// <summary>The levels of the food stall. Null means there is none.</summary>
        public IReadOnlyList<RestaurantValues> Restaurant;
        public long MealPrice;
        public long MealCost;
        /// <summary>With enough stars someone books a room every so many days. 0 means only before a wedding.</summary>
        public int DaysBetweenBookings;

        /// <summary>The places for decoration. Null means there are none.</summary>
        public IReadOnlyList<DecorValues> Decor;
        /// <summary>What another style costs later, as a part of the first price.</summary>
        public int NewStylePercent;
        /// <summary>Null means that nothing ever bothers the whole hotel.</summary>
        public TroubleValues Troubles;
        public long MattressCost;
        public long RoomPrice;
        public long RoomPriceWithMattress;
        public long DiscountAmount;

        // Prices the player sets. The highest tolerance of 0 means that nobody minds a price.
        public long PriceStep;
        public long LowestPriceChange;
        public long HighestPriceChange;
        public long HighestTolerance;
        /// <summary>The chance that a guest who minds the price a little stays without a lower one.</summary>
        public double ExpensiveStayChance;

        // Short and long stays. In percent of the price of as many single nights.
        public double RestChance;
        public double LongStayChance;
        public int RestPercent;
        public int LongStayPercent;
        public int RestMinutes;

        // Wishes, apart from the fan
        public double WishChance;
        public double InsistChance;
        public int StaysBeforeWishes;

        /// <summary>How many people from the street the player can ask each day. 0 also means no leaves in the yard.</summary>
        public int InvitesPerDay;
        public double InviteChance;
        /// <summary>The chance after the player swept the yard.</summary>
        public double InviteChanceWhenTidy;
        /// <summary>The time runs fast by itself at night, unless there is work.</summary>
        public bool NightsAreQuick;

        /// <summary>Someone books a room by phone the day before a wedding.</summary>
        public bool TakesBookings;
        /// <summary>How much more than usual a booked guest pays.</summary>
        public int BookingExtraPercent;

        /// <summary>After the owner cleaned a room, the player puts the sheet on the bed.</summary>
        public bool BedsAreMadeByHand;
        /// <summary>The owner carries towels, toilet paper and dirty sheets. Otherwise they are simply there.</summary>
        public bool CarriesByHand;

        /// <summary>How many orders of the warung the owner can bring to neighbours each evening. 0 closes the warung for the owner.</summary>
        public int WarungOrdersPerDay;
        public long WarungOrderPay;
        /// <summary>On top for an order that goes past a gateway of the street.</summary>
        public long WarungFarBonus;
        /// <summary>Portions of ingredients from one harvest in the garden behind the hotel. 0 leaves the garden out.</summary>
        public int GardenPortions;
        public int GardenDays;
        /// <summary>After this many orders, Bu Sri pays the bonus on top of each one.</summary>
        public int WarungOrdersForBonus;
        public long WarungBonus;
        public long WarungSoapPrice;
        public long WarungPaperPrice;

        /// <summary>The chance of rain on a day, from 0 to 1.</summary>
        public double RainChance;
        /// <summary>The chance that someone who waits under the roof takes a free room.</summary>
        public double InviteChanceInRain;
        /// <summary>A cat visits the yard in the afternoon.</summary>
        public bool CatVisits;

        /// <summary>Whether neighbours have side quests, and whether the street has its gatherings. Tests of other rules leave them out.</summary>
        public bool NeighboursHaveQuests;
        public bool StreetGathers;
        /// <summary>Pak RT asks for one thing from the storage on some evenings.</summary>
        public bool PakRtAsksFavours;
        /// <summary>On the other evenings a guest may ask for tea.</summary>
        public bool GuestsAskForTea;

        /// <summary>Boxes wait at the gate this long for the owner. 0 means that orders go straight into the stock.</summary>
        public int MinutesToFetchBoxes;

        // Times, in minutes of the game clock.
        public int MinutesBeforeGuestArrives;
        public int FirstStayMinutes;

        // Chances from 0 to 1.
        public double BargainChance;
        public double KeepPriceStayChance;
        public double TowelChance;
        public double TipChance;
        public double ExtraTipChanceForFastTowel;
        public double ExtraTipChanceForBreakfast;
        public double ExtraTipChanceForChat;
        public double ExtraTipChanceForTea;
        public double ExtraTipChanceForPremiumBed;

        /// <summary>How often someone who comes for a room is a guest with a good last stay, if there is one.</summary>
        public double ReturnChance;
        public int FewestDaysAway;
        public int MostDaysAway;
        public int DaysBetweenMothers;

        public int MinutesToBringTowel;
        public long HighestTip;

        // Guests looking for a room, each day.
        public int VisitorsOnWeekday;
        public int VisitorsAtWeekend;
        public double ExtraVisitorChance;

        /// <summary>The rating is the average of this many of the latest reviews.</summary>
        public int ReviewsInRating;
        /// <summary>Before this many reviews, the rating doesn't change the number of visitors.</summary>
        public int ReviewsBeforeRatingCounts;
        /// <summary>With a poor rating every guest asks for this discount.</summary>
        public long PoorRatingDiscount;
        /// <summary>The chance that such a guest stays without the discount.</summary>
        public double PoorRatingStayChance;

        // Breakfast, sold for the warung next door. Only sold portions are paid for.
        public long BreakfastDisplayCost;
        public long BreakfastPrice;
        public long BreakfastCost;
        public int BreakfastPortions;
        public int FewestMorningBuyers;
        public int MostMorningBuyers;
        public int ExtraWeekendBuyers;

        // The terrace canopy with a bench. Neighbours wait there for their travel bus and buy drinks.
        public long CanopyCost;
        public long DrinkPrice;
        public long DrinkCost;
        public int FewestDrinkers;
        public int MostDrinkers;
        /// <summary>How long a guest waits on the bench for a dirty room, in game minutes.</summary>
        public int MinutesOnBench;

        // A celebration in the neighbourhood, always announced a few days before.
        public int FirstEventDay;
        public int DaysBetweenEvents;
        public int EventVisitors;
        public int EventDrinkers;

        /// <summary>Gives each new game its own kind of street, so the best first investment differs.</summary>
        public bool StreetsDiffer;

        // Sheets and soap. They only matter after the first stays, so the start of the game stays simple.
        public int StaysBeforeStock;
        public int StartingStock;
        /// <summary>The most of each item that fits in the storage, before and after it is made bigger.</summary>
        public int SmallStorage;
        public int BigStorage;
        public long StorageCost;
        /// <summary>Doubles with the big storage.</summary>
        public int SheetsPerWash;
        /// <summary>How long the machine runs by itself, in game minutes.</summary>
        public int MachineMinutes;
        /// <summary>Ingredients that come with the breakfast display.</summary>
        public int StarterFood;
        /// <summary>A regular customer can choose the other supplier after this many days.</summary>
        public int DaysAsRegular;

        // The bank
        public long SavingsStep;
        public long MostSavings;
        public int InterestPercent;

        /// <summary>The part of the room income that the weekly tax takes. 0 means there is no tax.</summary>
        public int TaxPercent;
        /// <summary>The first tax comes on a Monday, at least this many days after Kamar 2 was finished.</summary>
        public int DaysBeforeTax;

        /// <summary>What each guest pays more for a night when the hotel has a star.</summary>
        public long StarPriceExtra;
        /// <summary>From the second star on: the part of the guests that an office sends. 0 means nobody.</summary>
        public double OfficeGuestChance;
        /// <summary>What an office pays on top for a room with an AC and a bathroom.</summary>
        public long OfficeExtra;

        // Rewarded ads
        public bool OffersAds;
        public int AdBonusPercent;
        public long HighestAdBonus;
        public int AdSpeedUpsPerDay;
        public SupplierValues[] Suppliers;

        // Sari, who may clean the rooms from level 4.
        public long CleanerWage;

        // The shared toilet. 0 for the most days means that nothing ever goes wrong.
        public int StaysBeforeToilet;
        public int StartingPaper;
        public double FewestDaysBetweenToiletProblems;
        public double MostDaysBetweenToiletProblems;
        public int MinutesToFixToilet;

        // Fans. A cost of 0 means that there are none.
        public long FanCost;
        /// <summary>What every guest pays more for a room with a fan.</summary>
        public long FanPriceExtra;
        public double FanWishChance;
        public double FewestDaysBetweenFanFaults;
        public double MostDaysBetweenFanFaults;
        public int MinutesToRepairFan;
        public long TechnicianCost;
        public int TechnicianMinutes;

        // An AC takes the place of the fan and breaks in the same way. A cost of 0 means that there are none.
        public long AcCost;
        /// <summary>What every guest pays more for a room with an AC, instead of the extra for the fan.</summary>
        public long AcPriceExtra;
        public long AcTechnicianCost;
        public int AcTechnicianMinutes;

        // Work that takes time, and the skills that make it faster.
        public JobTime[] Jobs;
        /// <summary>The experience at which level 1, 2 and so on start.</summary>
        public int[] SkillLevels;
        /// <summary>Cleaning without a fresh sheet and soap takes this many times as long.</summary>
        public double CleaningTimeWithoutStock;
        /// <summary>Game minutes in one real second at normal speed.</summary>
        public double MinutesPerSecond;
    }
}
