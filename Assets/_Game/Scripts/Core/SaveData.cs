using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// Everything a saved game contains. When its meaning changes, raise CurrentVersion
    /// and convert older saves in SaveFile, so nobody loses their hotel.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public long minute = GameClock.StartMinute; // Saves from before the clock continue on the first morning.
        public long balance;
        public string hotelName = ""; // Missing in older saves. Then the game asks for a name.
        public OwnerLook ownerLook; // Missing in older saves. Then the game asks once.
        public bool ownsPlot; // Now means that the land is tidy. In older saves the player bought it at that moment.
        public int signStyle;
        public bool isOpen;
        public bool hadPayingGuest;
        public List<RoomSave> rooms = new List<RoomSave>();

        // Empty in saves from before receipts. Then only the balance is known.
        public List<Transaction> transactions = new List<Transaction>();
        public List<Stay> stays = new List<Stay>();

        // Missing in saves from before version 0.2. Then guests are planned for the current day.
        public bool hasBreakfastDisplay;
        public int demandSeed;
        public int plannedDay;
        public List<long> visitors = new List<long>();
        public bool hasEarlyGuests; // False in older saves, where the first visitor of a day could come late.
        public List<MissedGuest> missed = new List<MissedGuest>();
        public List<Morning> mornings = new List<Morning>();

        public int tidySheets;
        // The yard and the people in the street. Older saves have 0.
        public int leavesDay;
        public List<int> leaves = new List<int>(); // The piles that still lie there, counted from 0.
        public int invitesDay;
        public int invitesToday;
        public int invitedGuests;
        public int breakfastOrders;
        public int ordersDay;
        public int cookedDay; // The last day the owner cooked breakfast.
        public bool hasCanopy;
        public Street street;
        public bool hasStock;
        public int sheets;
        public int soaps;
        public List<SupplyOrder> orders = new List<SupplyOrder>();

        // Missing in saves from before the toilet.
        public bool hasToilet;
        public int papers;
        public ToiletProblem toiletProblem;
        public long toiletStartedAt;
        public long toiletNextAt;

        // Missing in saves from before the fans. Then nobody has one.
        public int brokenFanRoom;
        public long fanBrokenAt;
        public long nextFanFaultAt;
        public long technicianDoneAt;

        // Missing in saves from before the laundry. Then nothing is dirty and the storage is small.
        public bool hasLaundry;
        public int foods;
        public int drinks;
        public int dirtySheets;
        public int sheetsInMachine;
        public long machineDoneAt;
        public int loadsWashed;
        public bool hasBigStorage;

        // Missing in saves from before regular customers. 1 is the first supplier, and 0 is nobody.
        public int regularSupplier;
        public int regularSince;

        public Booking booking = new Booking(); // Day 0 means that there is none, also in older saves.

        public int firstTaxDay; // 0 while no tax is planned, also in older saves.
        public bool hasWestLand; // The land beyond Kamar 3. Nobody has it in older saves.
        public int upstairsStages; // 0 in older saves.
        public bool hasUpstairs; // All of its steps are paid for, however many there were.
        public int stars; // The stars of the hotel, not of a review. 0 in older saves.

        // Missing in saves from before the ads.
        public int adSpeedUpDay;
        public int adSpeedUps;

        // Missing in saves from before Sari. Then nobody is hired.
        public bool cleanerHired;
        public int cleanerPaidDay;
        public int cleanerAbsentDay;
        public int cleanerDeclinedDay;
        public int cleanerAskedDay;
        public int cleanerRoom;
        public int cleanerFirstRoom; // 0 in older saves: then she chooses herself.
        public long cleanerArrivesAt; // 0 in saves from before her walks: then she is already at the door.
        public long cleanerLeftRoomAt;
        public int cleanerLeftRoom; // 0 in saves from before Kamar 4.
        public int cleanerRoomsCleaned;
        public int cleanerRoomsLeft;

        public List<Helper> helpers = new List<Helper>(); // Nobody in saves from before phase 6.
        public bool ordersAutomatically; // Off in older saves.
        public List<PhoneApp> apps = new List<PhoneApp>(); // Empty in older saves: every app is there.
        public List<PhoneApp> unseenApps = new List<PhoneApp>();

        // Nothing in saves from before the owner carried things.
        public int towelsInHands;
        public int papersInHands;
        public int sheetsInHands;
        public int warungDay;
        public int warungOrdersToday;
        public int carriesOrderTo;
        public int warungOrdersDelivered;
        public int shelterAnsweredDay; // The last day the owner talked to someone who waited for the rain to stop. 0 in older saves.
        public int shelterTookRoomDay;
        public int catPets; // On how many days the owner petted the cat. 0 in older saves: it never came.
        public int catPettedDay;
        public int catName; // Counted from 1, or 0 without a name.
        public int momentsTried; // One bit for each Moment. 0 in older saves.
        public int gatheringsJoined; // On how many days the owner joined the people in the street. 0 in older saves.
        public int gatheringJoinedDay;
        public int harvestDay; // The last day the owner picked vegetables on the path behind the hotel. 0 in older saves.
        public int favourDay; // The last day Pak RT asked for something. 0 in older saves.
        public int favourAnsweredDay;
        public int favourGivenDay;
        public int questsDone; // The stories of the neighbours. 0 in older saves.
        public int questSteps;
        public int questDay;
        public int questPostponedDay;
        public int questsTold;
        public int towelsCarried; // Over the whole game, so the arrow knows when the player understands it.

        public List<FurnitureKind> storedFurniture = new List<FurnitureKind>(); // Bought, but not in a room. Empty in older saves.
        public int restaurantLevel; // 0 in older saves: no food stall yet.
        public List<int> decor = new List<int>(); // The style in each place. Empty in saves from before the decoration.

        public TroubleSave trouble = new TroubleSave(); // Nothing is wrong in older saves.

        // Missing in saves from before the skills. Then everyone starts with no experience, and no work is half done.
        public List<Job> jobs = new List<Job>();
        public List<WorkerSkills> workers = new List<WorkerSkills>();

        /// <summary>
        /// Says what is wrong with this save, or null if it can be played. A damaged file can still look like
        /// a save, for example with no rooms or no money, and playing it would lose the hotel.
        /// </summary>
        public string FindProblem()
        {
            if (version != CurrentVersion) return "it has version " + version;
            if (rooms == null || rooms.Count == 0) return "it has no rooms";
            if (rooms.Any(room => !Enum.IsDefined(typeof(RoomState), room.state))) return "a room has an unknown state";
            if (!Enum.IsDefined(typeof(ToiletProblem), toiletProblem)) return "the toilet has an unknown problem";
            if (minute < 0 || balance < 0 || sheets < 0 || soaps < 0 || papers < 0 || foods < 0 || drinks < 0 || dirtySheets < 0 || sheetsInMachine < 0 || machineDoneAt < 0 || tidySheets < 0 || breakfastOrders < 0 || stars < 0 || invitesToday < 0 || invitedGuests < 0 || restaurantLevel < 0 || towelsInHands < 0 || papersInHands < 0 || sheetsInHands < 0 || towelsCarried < 0 || warungOrdersToday < 0 || carriesOrderTo < 0 || warungOrdersDelivered < 0 || favourDay < 0 || favourAnsweredDay < 0 || favourGivenDay < 0 || catPets < 0 || catPettedDay < 0 || catName < 0 || momentsTried < 0 || shelterAnsweredDay < 0 || shelterTookRoomDay < 0 || gatheringsJoined < 0 || gatheringJoinedDay < 0 || harvestDay < 0) return "a number is below zero";
            if (!IsQuestPossible()) return "the story of a neighbour doesn't fit";
            if (transactions.Count > 0 && transactions.Sum(item => item.amount) != balance) return "the transactions don't add up to the balance";
            if (transactions.Select(item => item.id).Distinct().Count() != transactions.Count) return "a transaction is in it twice";
            if (stays.Select(stay => stay.number).Distinct().Count() != stays.Count) return "a stay is in it twice";
            if (orders.Select(order => order.number).Distinct().Count() != orders.Count) return "an order is in it twice";
            if (jobs.Any(job => job.roomNumber < (job.kind == JobKind.Breakfast || job.kind == JobKind.Laundry ? 0 : 1) || job.roomNumber > rooms.Count || !job.IsPossible())) return "half-done work doesn't fit";
            if (jobs.Select(job => (job.roomNumber, job.kind)).Distinct().Count() != jobs.Count) return "a room has the same job twice";
            if (cleanerFirstRoom < 0 || cleanerFirstRoom > rooms.Count) return "the cleaner should start in a room that doesn't exist";
            if (cleanerLeftRoom < 0 || cleanerLeftRoom > rooms.Count) return "the cleaner left a room that doesn't exist";
            if (helpers != null && helpers.Select(helper => helper.role).Distinct().Count() != helpers.Count) return "a helper is in it twice";
            if (decor != null && decor.Any(style => style < 0)) return "a decoration has an unknown style";
            if (storedFurniture != null && storedFurniture.Any(kind => kind == FurnitureKind.None || !Enum.IsDefined(typeof(FurnitureKind), kind))) return "the storage has unknown furniture";
            if (rooms.Any(room => room.furniture != null && room.furniture.Any(kind => !Enum.IsDefined(typeof(FurnitureKind), kind)))) return "a room has unknown furniture";
            if (!IsTroublePossible()) return "the trouble doesn't fit";
            if (technicianDoneAt != 0 && brokenFanRoom == 0) return "a technician is coming for nothing";
            if (brokenFanRoom != 0 && (brokenFanRoom < 0 || brokenFanRoom > rooms.Count || !rooms[brokenFanRoom - 1].hasFan)) return "a fan is broken where none is";
            if (!hasWestLand && HasRoomAt(Site.WestLand)) return "a room stands on land that isn't bought";
            if (!hasUpstairs && HasRoomAt(Site.Upstairs)) return "a room is upstairs without a floor below it";
            if (HasRoomAt(Site.UpstairsWest) && (!hasUpstairs || upstairsStages < StepsToLongFloor)) return "a room is upstairs where the floor doesn't reach";
            if (upstairsStages < 0) return "the second floor has impossible steps";
            if (rooms.Any(room => room.hasAc && !room.hasFan)) return "a room has an AC in place of a fan it never had";
            if (!IsBookingPossible()) return "the booking doesn't fit";
            if (workers.Any(worker => worker.xp == null || worker.xp.Any(xp => xp < 0))) return "a worker has impossible experience";
            return null;
        }

        private const int StepsToLongFloor = 3;

        private bool HasRoomAt(Site site) => rooms.Where((room, i) => i < RoomPlan.Count && RoomPlan.Of(i + 1).Site == site).Any(room => room.stagesPaid > 0 || room.state != RoomState.NotBuilt);

        private bool IsTroublePossible()
        {
            if (trouble == null) return true;
            if (!Enum.IsDefined(typeof(TroubleKind), trouble.kind) || !Enum.IsDefined(typeof(TroubleKind), trouble.nextKind)) return false;
            bool isNoise = trouble.kind == TroubleKind.Noise;
            return !isNoise || (trouble.roomNumber >= 1 && trouble.roomNumber <= rooms.Count && trouble.noisyRoom >= 1 && trouble.noisyRoom <= rooms.Count && trouble.roomNumber != trouble.noisyRoom);
        }

        private bool IsQuestPossible()
        {
            if (questsDone < 0 || questSteps < 0 || questDay < 0 || questPostponedDay < 0 || questsTold < 0 || questsDone > Quest.All.Count || questsTold > Quest.All.Count) return false;
            if (questSteps > 0 && (questsDone == Quest.All.Count || questSteps >= Quest.All[questsDone].Steps.Count)) return false;
            return questDay > 0 || (questsDone == 0 && questSteps == 0);
        }

        private bool IsBookingPossible()
        {
            if (booking == null || booking.day == 0) return true;
            if (booking.day < 0 || booking.price < 0 || booking.extra < 0 || booking.extra > booking.price || !Enum.IsDefined(typeof(BookingState), booking.state)) return false;
            if (booking.state != BookingState.Accepted) return true;
            return booking.roomNumber >= 1 && booking.roomNumber <= rooms.Count && rooms[booking.roomNumber - 1].state != RoomState.NotBuilt;
        }
    }

    [Serializable]
    public sealed class RoomSave
    {
        public RoomState state;
        public bool hasBetterMattress;
        public long priceChange; // 0 in older saves: the usual price.
        public bool hasFan;
        public bool hasAc; // Instead of the fan, so only with hasFan.
        public RoomExtras extras; // None in older saves.
        public List<FurnitureKind> furniture = new List<FurnitureKind>(); // One for each place. Empty in older saves.
        public bool hasOldSheets;
        public int stagesPaid; // Only matters until the room is built.
    }
}
