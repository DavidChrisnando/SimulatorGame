using System;
using System.Linq;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>What each step of building one room costs.</summary>
    [Serializable]
    public sealed class RoomSteps
    {
        public long[] costs;
    }

    /// <summary>Balancing values, edited in the Inspector. docs/ECONOMY.md explains them.</summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Money, in whole rupiah")]
        public long startingCash = 5000000;
        [Tooltip("With the toilet, the reception table and the sign.")]
        public long firstRoomCost = 4000000;
        [Tooltip("Once, for a saved game with one room that began with less money. 0 gives nothing.")]
        public long familyHelp = 950000;
        [Tooltip("Foundation, walls, then roof and furniture. Each step needs a name in Texts.txt and a look in the scene.")]
        public long[] secondRoomStages = { 800000, 500000, 500000 };
        [Tooltip("The steps of Kamar 3, which is offered after the first star.")]
        public long[] thirdRoomStages = { 700000, 700000, 700000 };
        [Tooltip("The land beyond Kamar 3, for sale once three rooms are open.")]
        public long westLandCost = 1200000;
        [Tooltip("Kamar 4 and every room after it. Each one also needs a line in RoomPlan and a place in the scene.")]
        public RoomSteps[] moreRooms =
        {
            new RoomSteps { costs = new long[] { 800000, 800000, 800000 } },
            new RoomSteps { costs = new long[] { 1200000, 1400000 } },
            new RoomSteps { costs = new long[] { 1200000, 1400000 } },
            new RoomSteps { costs = new long[] { 1400000, 1600000 } },
            new RoomSteps { costs = new long[] { 1400000, 1600000 } }
        };
        [Tooltip("The second floor: first a stronger building, then the stairs and the floor. The third step makes the floor longer, for Kamar 7 and 8.")]
        public long[] upstairsStages = { 1500000, 2500000, 3000000 };
        public long mattressCost = 350000;
        public long roomPrice = 75000;
        public long roomPriceWithMattress = 100000;

        [Header("Bargaining")]
        public long discountAmount = 10000;
        [Range(0f, 1f)] public float bargainChance = 0.33f;
        [Range(0f, 1f)] public float keepPriceStayChance = 0.85f;

        [Header("Service")]
        [Tooltip("How often a guest asks for a towel. The first guest never does.")]
        [Range(0f, 1f)] public float towelChance = 0.6f;
        [Tooltip("In game minutes. Later than this counts as late.")]
        [Min(1)] public int minutesToBringTowel = 60;
        [Range(0f, 1f)] public float tipChance = 0.05f;
        [Range(0f, 1f)] public float extraTipChanceForFastTowel = 0.1f;
        [Range(0f, 1f)] public float extraTipChanceForBreakfast = 0.1f;
        [Range(0f, 1f)] public float extraTipChanceForChat = 0.15f;
        [Range(0f, 1f)] public float extraTipChanceForPremiumBed = 0.1f;
        public long highestTip = 25000;

        [Header("Guests who come back")]
        [Tooltip("How often someone who comes is an earlier guest who gave 4 or 5 stars. They never bargain, and they don't add extra visitors.")]
        [Range(0f, 1f)] public float returnChance = 0.35f;
        [Min(1)] public int fewestDaysAway = 5;
        [Min(1)] public int mostDaysAway = 30;
        [Tooltip("Sometimes such a guest brings their mother, who needs Kamar 1. At least this many days apart.")]
        [Min(1)] public int daysBetweenMothers = 7;

        [Header("Guests looking for a room, each day")]
        [Min(0)] public int visitorsOnWeekday = 2;
        [Min(0)] public int visitorsAtWeekend = 3;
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

        [Header("Bank")]
        [Tooltip("One tap in the bank app puts in or takes out this much.")]
        [Min(1)] public long savingsStep = 100000;
        [Tooltip("The most the bank takes. It keeps saving from earning more than the hotel.")]
        [Min(0)] public long mostSavings = 2000000;
        [Tooltip("For each whole day in the bank, in percent.")]
        [Min(0)] public int interestPercent = 1;

        [Header("Weekly tax, late in the game")]
        [Tooltip("The part of the room income of the last seven days, in percent. 0 turns the tax off.")]
        [Range(0, 50)] public int taxPercent = 5;
        [Tooltip("The first tax comes on a Monday, at least this many days after Kamar 2 was finished. Pak RT tells about it a week ahead.")]
        [Min(8)] public int daysBeforeTax = 14;

        [Header("Hotel stars, the goal after Kamar 2")]
        [Tooltip("What each guest pays more for a night when the hotel has a star.")]
        [Min(0)] public int starPriceExtra = 10000;
        [Tooltip("From the second star on: the part of the guests that an office sends. They want an AC and a bathroom.")]
        [Range(0f, 1f)] public float officeGuestChance = 0.3f;
        [Tooltip("What an office pays on top of the price for such a room, once for each stay.")]
        [Min(0)] public int officeExtra = 30000;

        [Header("Rewarded ads (only simulated for now)")]
        [Tooltip("Off hides every offer to watch an ad.")]
        public bool offersAds = true;
        [Tooltip("Extra money after a day with profit, in percent of that profit.")]
        [Min(0)] public int adBonusPercent = 50;
        [Min(0)] public long highestAdBonus = 100000;
        [Tooltip("How often a day an ad can finish the deliveries and the laundry.")]
        [Min(0)] public int adSpeedUpsPerDay = 3;

        [Header("Storage, suppliers and laundry")]
        [Tooltip("Cleaning needs nothing until this many guests have paid.")]
        [Min(0)] public int staysBeforeStock = 2;
        [Min(0)] public int startingStock = 4;
        [Tooltip("The most of each item that fits, before and after buying the big storage.")]
        [Min(1)] public int smallStorage = 15;
        [Min(1)] public int bigStorage = 40;
        [Min(0)] public long storageCost = 250000;
        [Tooltip("Sheets in one load of the machine. Doubles with the big storage.")]
        [Min(1)] public int sheetsPerWash = 4;
        [Tooltip("After someone loaded it, the machine runs this long by itself, in game minutes.")]
        [Min(1)] public int machineMinutes = 30;
        [Tooltip("Ingredients that come with the breakfast display, so the first cooking needs no order. With a full order it must still fit in the small storage.")]
        [Min(0)] public int starterFood = 5;
        [Tooltip("From level 4 the player can be a regular of one supplier. The choice can change after this many days.")]
        [Min(1)] public int daysAsRegular = 7;
        [Tooltip("In the same order as supplier.1, supplier.2 and delivery.1, delivery.2 in Texts.txt: courier, standard, express. A price of 0 means they don't sell it. Delivery Minutes 0 means the next morning at 10.00.")]
        public SupplierValues[] suppliers =
        {
            new SupplierValues { sheetPrice = 30000, soapPrice = 2000, paperPrice = 4000, foodPrice = 7500, drinkPrice = 1800, orderSize = 2, sheetOrderSize = 2, deliveryMinutes = 60, regularDeliveryMinutes = 20, regularPortionCost = 8000 },
            new SupplierValues { sheetPrice = 22000, soapPrice = 1200, paperPrice = 2500, foodPrice = 5500, drinkPrice = 1200, orderSize = 10, sheetOrderSize = 4, deliveryMinutes = 0, regularDiscountPercent = 20 },
            new SupplierValues { sheetPrice = 26000, soapPrice = 1600, paperPrice = 3200, foodPrice = 6500, drinkPrice = 1500, orderSize = 5, sheetOrderSize = 3, deliveryMinutes = 180 }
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

        [Header("Other helpers, hired with the phone")]
        [Tooltip("The wage is paid each morning at 08.00. They work until 20.00. The technician then repairs without a fee for each visit.")]
        public HelperValues[] helpers =
        {
            new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 4 },
            new HelperValues { role = HelperRole.Technician, wage = 10000, roomsNeeded = 3 }
        };

        [Header("The food stall behind the canopy")]
        [Tooltip("Each level needs its models in NeighbourhoodGenerator. The cook does the work, so the player only pays for the next level.")]
        public RestaurantValues[] restaurant =
        {
            new RestaurantValues { cost = 1500000, starsNeeded = 2, guestChance = 0.5f, otherDiners = 4 },
            new RestaurantValues { cost = 2200000, starsNeeded = 2, guestChance = 0.7f, otherDiners = 8 },
            new RestaurantValues { cost = 3200000, starsNeeded = 3, guestChance = 0.9f, otherDiners = 14 }
        };
        public long mealPrice = 25000;
        public long mealCost = 12000;

        [Header("Decoration in fixed places, chosen with the phone")]
        [Tooltip("A new place also needs its models in NeighbourhoodGenerator and its words in Texts.txt. The styles only differ in how they look.")]
        public DecorValues[] decor =
        {
            new DecorValues { slot = DecorSlot.Garden, cost = 300000, styles = 3, starsNeeded = 1, priceExtra = 5000 },
            new DecorValues { slot = DecorSlot.Bench, cost = 150000, styles = 3, starsNeeded = 1, patienceMinutes = 30 },
            new DecorValues { slot = DecorSlot.Lights, cost = 250000, styles = 3, starsNeeded = 1, tipChance = 0.3f },
            new DecorValues { slot = DecorSlot.Paint, cost = 800000, styles = 4, oldStyles = 1, starsNeeded = 1, priceExtra = 10000 },
            new DecorValues { slot = DecorSlot.Terrace, cost = 400000, styles = 3, starsNeeded = 1, drinkers = 4 },
            new DecorValues { slot = DecorSlot.RoadSign, cost = 350000, styles = 3, starsNeeded = 1, visitorChance = 0.3f, drinkers = 3 },
            new DecorValues { slot = DecorSlot.Curtains, cost = 600000, styles = 3, starsNeeded = 2, isQuiet = true },
            new DecorValues { slot = DecorSlot.Parking, cost = 1200000, styles = 3, starsNeeded = 2, priceExtra = 10000 },
            new DecorValues { slot = DecorSlot.Yard, styles = 2, starsNeeded = 1 },
            new DecorValues { slot = DecorSlot.Pots, styles = 2, starsNeeded = 1 },
            new DecorValues { slot = DecorSlot.Doorway, styles = 1, starsNeeded = 1 },
            new DecorValues { slot = DecorSlot.Entrance, styles = 1, starsNeeded = 2 },
            new DecorValues { slot = DecorSlot.Uniform, styles = 1, starsNeeded = 2 },
            new DecorValues { slot = DecorSlot.Reception, styles = 1, starsNeeded = 3 },
            new DecorValues { slot = DecorSlot.LongDisplay, styles = 1, starsNeeded = 3 }
        };
        [Tooltip("What another style costs later, as a part of the first price.")]
        [Range(0, 100)] public int newStylePercent = 25;

        [Header("No electricity, water or WiFi, and noisy guests")]
        [Tooltip("One of these happens now and then, counted in days from the last one. A receptionist or a technician at work solves most of them.")]
        public TroubleValues troubles = new TroubleValues
        {
            roomsNeeded = 3, fewestDays = 3f, mostDays = 6f, minutesToFix = 90, powerCost = 30000, waterCost = 25000, refund = 15000, quietChance = 0.65f
        };

        [Header("Skills (Keahlian)")]
        [Tooltip("The experience at which level 1, 2, 3, 4 and 5 start.")]
        public int[] skillLevels = { 0, 30, 100, 250, 500 };
        [Tooltip("Real seconds at normal speed, for level 1 up to 5. Minor Repair isn't used yet.")]
        public JobTime[] jobs =
        {
            new JobTime { kind = JobKind.CleanRoom, skill = Skill.Cleaning, seconds = new[] { 7, 6, 5, 4, 3 }, xp = 10 },
            new JobTime { kind = JobKind.MinorRepair, skill = Skill.Repair, seconds = new[] { 10, 9, 7, 6, 4 }, xp = 10 },
            new JobTime { kind = JobKind.StandardRepair, skill = Skill.Repair, seconds = new[] { 20, 17, 14, 11, 8 }, xp = 20 },
            new JobTime { kind = JobKind.MajorRepair, skill = Skill.Repair, seconds = new[] { 30, 26, 21, 17, 12 }, xp = 30 },
            new JobTime { kind = JobKind.Breakfast, skill = Skill.Cooking, seconds = new[] { 8, 7, 6, 4, 3 }, xp = 10 },
            new JobTime { kind = JobKind.Laundry, skill = Skill.Laundry, seconds = new[] { 6, 5, 4, 3, 2 }, xp = 10 }
        };
        [Tooltip("Without a fresh sheet and soap, cleaning takes this many times as long.")]
        [Min(1f)] public float cleaningTimeWithoutStock = 1.5f;

        [Header("Shared toilet")]
        [Tooltip("Nothing goes wrong until this many guests have paid.")]
        [Min(0)] public int staysBeforeToilet = 6;
        [Min(0)] public int startingPaper = 2;
        [Tooltip("Counted from the last repair. Never less than one day.")]
        [Min(1)] public float fewestDaysBetweenToiletProblems = 3f;
        [Min(1)] public float mostDaysBetweenToiletProblems = 6f;
        [Tooltip("Guests only mind a problem that lasts longer than this, in game minutes.")]
        [Min(0)] public int minutesToFixToilet = 120;

        [Header("Fans, for rooms that have the better mattress")]
        [Min(0)] public long fanCost = 200000;
        [Tooltip("What every guest pays more for a room with a fan that works.")]
        [Min(0)] public long fanPriceExtra = 10000;
        [Tooltip("The chance that a new guest asks for a fan.")]
        [Range(0f, 1f)] public float fanWishChance = 0.5f;
        [Tooltip("Counted from the first fan, and then from the last repair, for all fans together.")]
        [Min(1)] public float fewestDaysBetweenFanFaults = 4f;
        [Min(1)] public float mostDaysBetweenFanFaults = 9f;
        [Tooltip("The guest only minds a fan that stays broken for longer than this, in game minutes.")]
        [Min(0)] public int minutesToRepairFan = 120;
        [Min(0)] public long technicianCost = 25000;
        [Tooltip("In game minutes, from the call until the fan works again.")]
        [Min(1)] public int technicianMinutes = 60;

        [Header("AC, in the place of the fan")]
        [Tooltip("What can be added to a room that has a fan or an AC.")]
        public RoomExtraValues[] roomExtras =
        {
            new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, priceExtra = 25000, starsNeeded = 1 },
            new RoomExtraValues { kind = RoomExtras.SpringBed, cost = 750000, priceExtra = 20000, starsNeeded = 1 },
            new RoomExtraValues { kind = RoomExtras.PremiumBed, cost = 1500000, priceExtra = 35000, starsNeeded = 2 }
        };
        [Min(0)] public long acCost = 600000;
        [Tooltip("What every guest pays more for a room with an AC that works, instead of the extra for the fan.")]
        [Min(0)] public long acPriceExtra = 30000;
        [Min(0)] public long acTechnicianCost = 50000;
        [Tooltip("In game minutes, from the call until the AC works again.")]
        [Min(1)] public int acTechnicianMinutes = 90;

        [Header("Prices the player sets, for each night")]
        [Tooltip("One tap makes a room this much dearer or cheaper. 0 means that the player can't change prices.")]
        [Min(0)] public long priceStep = 5000;
        public long lowestPriceChange = -20000;
        [Min(0)] public long highestPriceChange = 50000;
        [Tooltip("Each guest accepts a random amount above the usual price, from 0 up to this. 0 means that nobody minds.")]
        [Min(0)] public long highestTolerance = 30000;
        [Tooltip("The chance that a guest who finds it a little too expensive stays without a lower price.")]
        [Range(0f, 1f)] public float expensiveStayChance = 0.35f;

        [Header("How long guests stay")]
        [Range(0f, 1f)] public float restChance = 0.35f;
        [Tooltip("Two or three nights.")]
        [Range(0f, 1f)] public float longStayChance = 0.15f;
        [Tooltip("What a few hours cost, in percent of one night.")]
        [Range(0, 100)] public int restPercent = 60;
        [Tooltip("What each night of a longer stay costs, in percent of one night.")]
        [Range(0, 100)] public int longStayPercent = 90;
        [Min(1)] public int restMinutes = 180;

        [Header("Wishes, apart from the fan")]
        [Range(0f, 1f)] public float wishChance = 0.2f;
        [Tooltip("How many of the guests with a wish leave when it can't come true.")]
        [Range(0f, 1f)] public float insistChance = 0.35f;
        [Min(0)] public int staysBeforeWishes = 4;

        [Header("People in the street, and the night")]
        [Tooltip("0 turns inviting and the leaves in the yard off.")]
        [Min(0)] public int invitesPerDay = 3;
        [Range(0f, 1f)] public float inviteChance = 0.5f;
        [Range(0f, 1f)] public float inviteChanceWhenTidy = 0.85f;
        [Tooltip("The time runs fast by itself from 22.00 to 06.00, unless there is work.")]
        public bool nightsAreQuick = true;
        [Tooltip("Someone books a room by phone the day before a wedding in the neighbourhood.")]
        public bool takesBookings = true;
        [Tooltip("How much more than usual a booked guest pays, because the room is kept free. Rounded to Rp5.000.")]
        [Min(0)] public int bookingExtraPercent = 20;
        [Tooltip("From the second star on, someone also books a room every so many days, for a trip. 0 means only before a wedding.")]
        public int daysBetweenBookings = 4;
        [Tooltip("After cleaning a room, the player puts the sheet on the bed.")]
        public bool bedsAreMadeByHand = true;
        [Tooltip("The owner takes towels and toilet paper from the storage, and brings the dirty sheets there.")]
        public bool carriesByHand = true;

        [Header("Furniture")]
        [Tooltip("What the player can put in the marked places of a room.")]
        public FurnitureValues[] furniture =
        {
            new FurnitureValues { kind = FurnitureKind.Plant, cost = 60000, priceExtra = 2000 },
            new FurnitureValues { kind = FurnitureKind.Desk, cost = 120000, priceExtra = 3000 },
            new FurnitureValues { kind = FurnitureKind.Wardrobe, cost = 250000, priceExtra = 6000 },
            new FurnitureValues { kind = FurnitureKind.Television, cost = 600000, priceExtra = 15000, starsNeeded = 1 },
            new FurnitureValues { kind = FurnitureKind.Fridge, cost = 800000, priceExtra = 18000, starsNeeded = 1 }
        };

        [Header("Warung Bu Sri")]
        [Tooltip("Orders the owner can bring to neighbours each evening. 0 turns talking to Bu Sri off.")]
        [Min(0)] public int warungOrdersPerDay = 3;
        [Min(0)] public long warungOrderPay = 15000;
        [Tooltip("On top for the workshop and the pink house, past the gateways of the street.")]
        [Min(0)] public long warungFarBonus = 5000;
        [Tooltip("The garden on the path behind the hotel: portions of breakfast ingredients from one harvest, and days until the next one. All side jobs together stay under Rp70.000 a day.")]
        [Min(0)] public int gardenPortions = 2;
        [Min(1)] public int gardenDays = 3;
        [Tooltip("After this many orders, each one pays the bonus on top.")]
        [Min(0)] public int warungOrdersForBonus = 10;
        [Min(0)] public long warungBonus = 5000;
        [Tooltip("One piece, there at once. Dearer than every supplier.")]
        [Min(0)] public long warungSoapPrice = 3000;
        [Min(0)] public long warungPaperPrice = 5000;

        [Header("Afternoons")]
        [Tooltip("A cat visits the yard. Who pets it often enough may name it, and it stays. It changes no money.")]
        public bool catVisits = true;

        [Tooltip("Bu Sri and Pak RT have small side quests.")]
        public bool neighboursHaveQuests = true;

        [Tooltip("Exercise on Sunday morning and a singer on Friday evening.")]
        public bool streetGathers = true;
        [Tooltip("How many days have rain, in the afternoon or early evening. Someone then waits under the hotel's roof.")]
        [Range(0f, 1f)] public float rainChance = 0.35f;
        [Tooltip("How often that person takes a free room when the owner talks to them. It doesn't count as an invitation.")]
        [Range(0f, 1f)] public float inviteChanceInRain = 0.7f;

        [Header("Evenings")]
        [Tooltip("On Tuesday, Thursday and Saturday evening Pak RT asks for soap or paper. Who helps him gets a sure guest from the street the next day.")]
        public bool pakRtAsksFavours = true;
        [Tooltip("On the other evenings a guest may ask for tea.")]
        public bool guestsAskForTea = true;
        [Range(0f, 1f)] public float extraTipChanceForTea = 0.1f;

        [Header("Boxes at the gate")]
        [Tooltip("Boxes wait at the gate this many game minutes. Then they come in by themselves. 0 means that orders go straight into the stock.")]
        [Min(0)] public int minutesToFetchBoxes = 120;

        [Header("Time, in real seconds")]
        [Min(0)] public float buildSeconds = 4f;

        [Header("Game clock, in game minutes")]
        [Min(0)] public float minutesPerSecond = 2f;
        [Tooltip("While the player skips the waiting.")]
        [Min(0)] public float minutesPerSecondWhenSkipping = 60f;
        [Tooltip("The clock's speed while the owner is past a gateway or brings an order there. Below 1, so no guest waits too long because of it.")]
        [Range(0.1f, 1f)] public float clockShareOutside = 0.5f;
        [Tooltip("From the moment a room is ready.")]
        [Min(0)] public int minutesBeforeGuestArrives = 8;
        [Tooltip("The first guest only rests for a while. Others stay until the next morning.")]
        [Min(1)] public int firstStayMinutes = 50;

        public EconomyValues ToValues()
        {
            return new EconomyValues
            {
                StartingCash = startingCash,
                FirstRoomCost = firstRoomCost,
                FamilyHelp = familyHelp,
                SecondRoomStages = secondRoomStages,
                ThirdRoomStages = thirdRoomStages,
                WestLandCost = westLandCost,
                UpstairsStages = upstairsStages,
                MoreRoomStages = moreRooms.Select(room => room.costs).ToList(),
                MattressCost = mattressCost,
                RoomPrice = roomPrice,
                RoomPriceWithMattress = roomPriceWithMattress,
                DiscountAmount = discountAmount,
                PriceStep = priceStep,
                LowestPriceChange = lowestPriceChange,
                HighestPriceChange = highestPriceChange,
                HighestTolerance = highestTolerance,
                ExpensiveStayChance = expensiveStayChance,
                RestChance = restChance,
                LongStayChance = longStayChance,
                RestPercent = restPercent,
                LongStayPercent = longStayPercent,
                RestMinutes = restMinutes,
                WishChance = wishChance,
                InsistChance = insistChance,
                StaysBeforeWishes = staysBeforeWishes,
                InvitesPerDay = invitesPerDay,
                InviteChance = inviteChance,
                InviteChanceWhenTidy = inviteChanceWhenTidy,
                NightsAreQuick = nightsAreQuick,
                TakesBookings = takesBookings,
                BookingExtraPercent = bookingExtraPercent,
                BedsAreMadeByHand = bedsAreMadeByHand,
                CarriesByHand = carriesByHand,
                CatVisits = catVisits,
                NeighboursHaveQuests = neighboursHaveQuests,
                StreetGathers = streetGathers,
                RainChance = rainChance,
                InviteChanceInRain = inviteChanceInRain,
                PakRtAsksFavours = pakRtAsksFavours,
                GuestsAskForTea = guestsAskForTea,
                ExtraTipChanceForTea = extraTipChanceForTea,
                WarungOrdersPerDay = warungOrdersPerDay,
                WarungOrderPay = warungOrderPay,
                WarungFarBonus = warungFarBonus,
                GardenPortions = gardenPortions,
                GardenDays = gardenDays,
                WarungOrdersForBonus = warungOrdersForBonus,
                WarungBonus = warungBonus,
                WarungSoapPrice = warungSoapPrice,
                WarungPaperPrice = warungPaperPrice,
                MinutesToFetchBoxes = minutesToFetchBoxes,
                MinutesBeforeGuestArrives = minutesBeforeGuestArrives,
                FirstStayMinutes = firstStayMinutes,
                TowelChance = towelChance,
                MinutesToBringTowel = minutesToBringTowel,
                TipChance = tipChance,
                ExtraTipChanceForFastTowel = extraTipChanceForFastTowel,
                ExtraTipChanceForBreakfast = extraTipChanceForBreakfast,
                ExtraTipChanceForChat = extraTipChanceForChat,
                ExtraTipChanceForPremiumBed = extraTipChanceForPremiumBed,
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
                SmallStorage = smallStorage,
                BigStorage = bigStorage,
                StorageCost = storageCost,
                SheetsPerWash = sheetsPerWash,
                MachineMinutes = machineMinutes,
                StarterFood = starterFood,
                DaysAsRegular = daysAsRegular,
                SavingsStep = savingsStep,
                MostSavings = mostSavings,
                InterestPercent = interestPercent,
                TaxPercent = taxPercent,
                DaysBeforeTax = daysBeforeTax,
                StarPriceExtra = starPriceExtra,
                OfficeGuestChance = officeGuestChance,
                OfficeExtra = officeExtra,
                OffersAds = offersAds,
                AdBonusPercent = adBonusPercent,
                HighestAdBonus = highestAdBonus,
                AdSpeedUpsPerDay = adSpeedUpsPerDay,
                Suppliers = suppliers,
                ReviewsInRating = reviewsInRating,
                ReviewsBeforeRatingCounts = reviewsBeforeRatingCounts,
                PoorRatingDiscount = poorRatingDiscount,
                PoorRatingStayChance = poorRatingStayChance,
                CleanerWage = cleanerWage,
                Jobs = jobs,
                SkillLevels = skillLevels,
                CleaningTimeWithoutStock = cleaningTimeWithoutStock,
                MinutesPerSecond = minutesPerSecond,
                StaysBeforeToilet = staysBeforeToilet,
                StartingPaper = startingPaper,
                FewestDaysBetweenToiletProblems = fewestDaysBetweenToiletProblems,
                MostDaysBetweenToiletProblems = mostDaysBetweenToiletProblems,
                MinutesToFixToilet = minutesToFixToilet,
                FanCost = fanCost,
                FanPriceExtra = fanPriceExtra,
                FanWishChance = fanWishChance,
                FewestDaysBetweenFanFaults = fewestDaysBetweenFanFaults,
                MostDaysBetweenFanFaults = mostDaysBetweenFanFaults,
                MinutesToRepairFan = minutesToRepairFan,
                TechnicianCost = technicianCost,
                TechnicianMinutes = technicianMinutes,
                RoomExtras = roomExtras,
                Furniture = furniture,
                Helpers = helpers,
                Restaurant = restaurant,
                MealPrice = mealPrice,
                MealCost = mealCost,
                DaysBetweenBookings = daysBetweenBookings,
                Decor = decor,
                NewStylePercent = newStylePercent,
                Troubles = troubles,
                AcCost = acCost,
                AcPriceExtra = acPriceExtra,
                AcTechnicianCost = acTechnicianCost,
                AcTechnicianMinutes = acTechnicianMinutes,
                BargainChance = bargainChance,
                KeepPriceStayChance = keepPriceStayChance,
            };
        }
    }
}
