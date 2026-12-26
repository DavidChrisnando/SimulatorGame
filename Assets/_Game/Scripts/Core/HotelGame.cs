using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// The rules of version 0.1, from buying the plot to running two rooms.
    /// Actions return true if they were allowed, or false if they changed nothing.
    /// </summary>
    public sealed partial class HotelGame
    {
        private const int TimesToLearn = 3;
        private const int HappyStars = 4;

        private int knownLevel;

        // Guests arrive between these times, and leave in the morning.
        private const int FirstArrival = 8 * 60;
        private const int LastArrival = 21 * 60;
        private const int FirstCheckOut = 7 * 60;
        private const int LastCheckOut = 10 * 60;

        // Guests ask for a towel this many minutes after paying, and never at night.
        private const int EarliestTowel = 30;
        private const int LatestTowel = 150;
        private const int LastTowelRequest = 22 * 60;

        // The first guests come as soon as a room is ready. After them, the day decides.
        private const int GuestsBeforeDemand = 2;
        private const int MinutesToWaitInLine = 10;
        private const int BreakfastEnds = 9 * 60;
        private const int DrinksStart = 15 * 60;
        private const int DrinksEnd = 17 * 60;
        private const int NewsTime = 8 * 60;
        private const int DaysOfNotice = 3;
        private const int MinutesBetweenLooks = 10;

        private const int MinutesUntilEarlyGuest = 10;

        private readonly EconomyValues values;
        private readonly Func<double> random;
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Guest> guests = new List<Guest>();
        private readonly List<Stay> stays = new List<Stay>();
        private readonly List<MissedGuest> missed = new List<MissedGuest>();
        private readonly List<Morning> mornings = new List<Morning>();
        private readonly List<Job> jobs = new List<Job>();
        private readonly List<WorkerSkills> skills = new List<WorkerSkills>();
        private List<long> visitors = new List<long>();
        private int plannedDay;
        private int ordersDay;
        private int cookedDay;
        private readonly int demandSeed;
        private long benchUntil = -1;

        private double partOfMinute;
        private long guestDueAt = -1;

        public Wallet Wallet { get; }
        public GameClock Clock { get; }
        public Stock Stock { get; }
        public Toilet Toilet { get; }
        public Fans Fans { get; }
        public Cleaner Cleaner { get; } = new Cleaner();
        public const int LongestName = 24;

        /// <summary>The name the player gave the hotel, or empty if there is none yet.</summary>
        public string HotelName { get; private set; } = "";
        public OwnerLook OwnerLook { get; private set; }
        /// <summary>The family's land is the player's from the start. Building begins after the rubbish on it is gone.</summary>
        public bool IsLandTidy { get; private set; }
        public bool IsOpen { get; private set; }

        /// <summary>How many looks the sign at the gate has. They only differ in taste.</summary>
        public const int SignStyles = 3;

        /// <summary>The sign the player chose at the opening, counted from 0. Older saves have the first one.</summary>
        public int SignStyle { get; private set; }

        /// <summary>True once the first guest has paid.</summary>
        public bool HadPayingGuest { get; private set; }

        public IReadOnlyList<Room> Rooms => rooms;
        public IReadOnlyList<Guest> Guests => guests;

        /// <summary>Every paid stay, the oldest first.</summary>
        public IReadOnlyList<Stay> Stays => stays;

        /// <summary>Everyone who wanted a room and didn't stay, the oldest first.</summary>
        public IReadOnlyList<MissedGuest> Missed => missed;
        public IReadOnlyList<Morning> Mornings => mornings;
        public bool HasBreakfastDisplay { get; private set; }

        /// <summary>From midnight until the morning's sale. After that the display is empty.</summary>
        public bool IsBreakfastOut => HasBreakfastDisplay && Clock.MinuteOfDay < BreakfastEnds;


        public long MattressCost => values.MattressCost;
        /// <summary>What the guest at the table asks for.</summary>
        public long DiscountAmount => GuestAtTable != null && GuestAtTable.MindsRating ? values.PoorRatingDiscount : values.DiscountAmount;

        /// <summary>The guest standing at the reception table, or null.</summary>
        public Guest GuestAtTable => guests.FirstOrDefault(guest => guest.State == GuestState.AtTable);

        /// <summary>Raised after every successful action, so the scene and the screen can update.</summary>
        public event Action Changed;

        /// <summary>A guest paid for the room. Gives the amount.</summary>
        public event Action<long> GuestPaid;

        /// <summary>The business reached level 2 or higher. Gives the new level.</summary>
        public event Action<int> LevelReached;

        /// <summary>A guest in a room asks for a towel.</summary>
        public event Action<Guest> TowelRequested;

        /// <summary>Something is wrong with the toilet. Gives the guest who says so.</summary>
        public event Action<Guest> ToiletNeedsCare;

        /// <summary>A fan broke. Gives the guest in that room.</summary>
        public event Action<Guest> FanBroke;

        /// <summary>The technician repaired the fan in this room.</summary>
        public event Action<Room> TechnicianFinished;

        /// <summary>Sari stays home today, because there isn't enough money for her wage.</summary>
        public event Action CleanerStayedHome;

        /// <summary>The player doesn't need Sari now, so she goes home.</summary>
        public event Action CleanerDeclined;

        /// <summary>Sari can't clean, because there is no sheet or no soap.</summary>
        public event Action CleanerNeedsStock;

        /// <summary>The owner has cleaned this room, and only the bed is left.</summary>
        public event Action<Room> BedNeedsSheet;

        /// <summary>A job is finished, and this worker learned from it.</summary>
        public event Action<SkillGain> SkillGained;

        /// <summary>A guest left a tip.</summary>
        public event Action<Stay> TipGiven;

        /// <summary>Someone wanted a room, but there was none to give.</summary>
        public event Action<MissedGuest> GuestMissed;

        /// <summary>The morning is over: portions sold, and what the player keeps.</summary>
        public event Action<int, long> BreakfastSold;

        /// <summary>Ordered sheets or soap are now in the stock.</summary>
        public event Action<SupplyOrder> SuppliesArrived;

        /// <summary>The drinks under the canopy were sold: how many, and what they earned.</summary>
        public event Action<int, long> DrinksSold;

        /// <summary>A celebration is coming. Gives the number of days until then, or 0 on the day itself.</summary>
        public event Action<int> EventAnnounced;

        /// <summary>The business has just opened.</summary>
        public event Action Opened;

        /// <summary>A guest stands at the reception desk and wants to be served.</summary>
        public event Action GuestCameToTable;

        /// <summary>A guest waits on the bench until a dirty room is clean.</summary>
        public event Action GuestSatDown;

        /// <summary>It is midnight. Gives the day that ended, and true if the player was skipping the waiting.</summary>
        public event Action<DaySummary, bool> DayEnded;

        /// <param name="save">A saved game to continue, or null for a new game.</param>
        /// <param name="random">Returns a number from 0 up to 1. Tests pass their own to get a known result.</param>
        public HotelGame(EconomyValues values, Func<double> random, SaveData save = null)
        {
            this.values = values ?? throw new ArgumentNullException(nameof(values));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            for (int number = 1; number <= RoomCount; number++) rooms.Add(new Room(number));
            foreach (Worker worker in Enum.GetValues(typeof(Worker))) skills.Add(new WorkerSkills { worker = worker });
            Clock = new GameClock(save == null ? GameClock.StartMinute : save.minute);
            // Before the land is tidy nothing can be earned or spent. In older saves the money for buying the land is still there then.
            if (save == null || !save.ownsPlot) Wallet = new Wallet(values.StartingCash, Clock);
            else if (save.transactions.Count == 0) Wallet = new Wallet(save.balance, Clock);
            else Wallet = new Wallet(save.transactions, Clock);
            Stock = new Stock(values);
            Laundry = new Laundry(values);
            Toilet = new Toilet(values, random);
            Fans = new Fans(values, random);
            Trouble = new Trouble(values.Troubles, random);
            demandSeed = save != null && save.demandSeed > 0 ? save.demandSeed : 1 + (int)(random() * 1000000);
            Street = save != null ? save.street : values.StreetsDiffer ? (Street)(1 + demandSeed % 3) : Street.Ordinary;
            if (save != null) Restore(save);
            knownLevel = Level = LevelNow;
            StartApps(save);
        }

        // Saving

        /// <summary>
        /// Describes the game so it can continue later. Guests on their way are simplified:
        /// one who has paid is in the room, and one who hasn't is gone.
        /// </summary>
        public SaveData ToSave()
        {
            var save = new SaveData
            {
                minute = Clock.Minute,
                balance = Wallet.Balance,
                hotelName = HotelName,
                ownerLook = OwnerLook,
                ownsPlot = IsLandTidy,
                signStyle = SignStyle,
                isOpen = IsOpen,
                hadPayingGuest = HadPayingGuest
            };
            foreach (Room room in rooms)
            {
                save.rooms.Add(new RoomSave { state = StateToSave(room), priceChange = room.PriceChange, hasBetterMattress = room.HasBetterMattress, hasFan = room.HasFan, hasAc = room.HasAc, extras = room.Extras, hasOldSheets = room.HasOldSheets, stagesPaid = room.StagesPaid, furniture = Enumerable.Range(0, FurniturePlaces).Select(room.FurnitureAt).ToList() });
            }
            Stock.Save(save);
            Laundry.Save(save);
            save.hasBigStorage = HasBigStorage;
            save.firstTaxDay = FirstTaxDay;
            save.stars = Stars;
            save.hasWestLand = HasWestLand;
            SaveUpstairs(save);
            SaveFurniture(save);
            SaveTeam(save);
            SaveApps(save);
            save.ordersAutomatically = OrdersAutomatically;
            save.trouble = Trouble.ToSave();
            save.decor.AddRange(decorStyles);
            save.restaurantLevel = RestaurantLevel;
            save.adSpeedUpDay = adSpeedUpDay;
            save.adSpeedUps = adSpeedUps;
            save.hasToilet = true;
            Toilet.Save(save);
            Fans.Save(save);
            Cleaner.Save(save);
            save.jobs.AddRange(jobs.Select(job => job.Copy()));
            save.workers.AddRange(skills.Select(worker => worker.Copy()));
            save.hasBreakfastDisplay = HasBreakfastDisplay;
            save.tidySheets = TidySheets;
            SaveHands(save);
            SaveWarung(save);
            SaveFavour(save);
            SaveCat(save);
            SaveMoments(save);
            SaveQuests(save);
            SaveGatherings(save);
            SaveVillage(save);
            SaveYard(save);
            SaveBooking(save);
            save.breakfastOrders = OrdersServed;
            save.ordersDay = ordersDay;
            save.cookedDay = cookedDay;
            save.hasCanopy = HasCanopy;
            save.street = Street;
            save.demandSeed = demandSeed;
            save.plannedDay = plannedDay;
            save.hasEarlyGuests = true;
            // Someone who hasn't paid yet comes again after loading.
            bool isSomeoneComing = guestDueAt >= 0 || guests.Any(guest => !guest.IsBooked && (guest.State == GuestState.Arriving || guest.State == GuestState.AtTable));
            if (isSomeoneComing) save.visitors.Add(Clock.Minute + 1);
            save.visitors.AddRange(visitors);
            save.missed.AddRange(missed);
            save.mornings.AddRange(mornings);
            save.transactions.AddRange(Wallet.Transactions);
            save.stays.AddRange(stays.Select(stay => stay.Copy()));
            return save;
        }

        private RoomState StateToSave(Room room)
        {
            if (room.State == RoomState.Building) return StateAfterBuilding(room); // It is already paid for.
            if (room.State != RoomState.Reserved) return room.State;
            return guests.Any(guest => guest.Room == room && guest.HasPaid) ? RoomState.Occupied : RoomState.Ready;
        }

        private void Restore(SaveData save)
        {
            HotelName = CleanName(save.hotelName);
            OwnerLook = Enum.IsDefined(typeof(OwnerLook), save.ownerLook) ? save.ownerLook : OwnerLook.NotChosen;
            IsLandTidy = save.ownsPlot;
            SignStyle = Math.Max(0, Math.Min(SignStyles - 1, save.signStyle));
            IsOpen = save.isOpen;
            HadPayingGuest = save.hadPayingGuest;
            stays.AddRange(save.stays.Select(stay => stay.Copy()));
            Stock.Restore(save);
            Laundry.Restore(save);
            HasBigStorage = save.hasBigStorage;
            FirstTaxDay = save.firstTaxDay;
            Stars = Math.Min(LastStar, save.stars);
            HasWestLand = save.hasWestLand;
            RestoreUpstairs(save);
            RestoreTeam(save);
            OrdersAutomatically = save.ordersAutomatically;
            Trouble.Restore(save.trouble);
            RestoreDecor(save);
            RestaurantLevel = Math.Min(save.restaurantLevel, RestaurantLevels.Count);
            adSpeedUpDay = save.adSpeedUpDay;
            adSpeedUps = save.adSpeedUps;
            Toilet.Restore(save);
            Fans.Restore(save);
            Cleaner.Restore(save);
            BreakfastsSold = (int)(Wallet.Transactions.Where(item => item.kind == TransactionKind.BreakfastSales).Sum(item => item.amount) / Math.Max(1, values.BreakfastPrice));
            HasBreakfastDisplay = save.hasBreakfastDisplay;
            TidySheets = save.tidySheets;
            RestoreHands(save);
            RestoreWarung(save);
            RestoreFavour(save);
            RestoreCat(save);
            RestoreMoments(save);
            RestoreQuests(save);
            RestoreGatherings(save);
            RestoreVillage(save);
            RestoreYard(save);
            RestoreBooking(save);
            OrdersServed = save.breakfastOrders;
            ordersDay = save.ordersDay;
            cookedDay = save.cookedDay;
            HasCanopy = save.hasCanopy;
            plannedDay = save.plannedDay;
            visitors.AddRange(save.visitors);
            missed.AddRange(save.missed);
            mornings.AddRange(save.mornings);
            for (int i = 0; i < rooms.Count && i < save.rooms.Count; i++)
            {
                rooms[i].State = save.rooms[i].state;
                rooms[i].HasBetterMattress = save.rooms[i].hasBetterMattress;
                rooms[i].PriceChange = Math.Max(values.LowestPriceChange, Math.Min(values.HighestPriceChange, save.rooms[i].priceChange));
                rooms[i].HasFan = save.rooms[i].hasFan;
                rooms[i].HasAc = save.rooms[i].hasAc;
                rooms[i].Extras = save.rooms[i].extras;
                rooms[i].HasOldSheets = save.rooms[i].hasOldSheets;
                // At least one step is left while a room isn't built.
                if (!rooms[i].IsBuilt) rooms[i].StagesPaid = Math.Max(0, Math.Min(save.rooms[i].stagesPaid, StageCount(rooms[i]) - 1));
                if (rooms[i].State == RoomState.Occupied) guests.Add(RestoreGuest(rooms[i], save));
            }
            RestoreFurniture(save);
            RestoreWork(save);
            if (!save.hasEarlyGuests) BringNextVisitorForward();
        }

        /// <summary>
        /// Once, for a day that an older version planned: with a free room the next visitor comes soon after loading. If nobody else
        /// was coming today, someone still does.
        /// </summary>
        private void BringNextVisitorForward()
        {
            if (stays.Count < GuestsBeforeDemand || plannedDay != Clock.Day || !CanGuestArrive) return;
            long today = GameClock.StartOfDay(Clock.Day);
            long soon = Math.Max(Clock.Minute + MinutesUntilEarlyGuest, today + Demand.EarliestFirst);
            if (soon >= today + Demand.LastVisitor || visitors.Any(minute => minute <= soon)) return;
            if (visitors.Count > 0) visitors.RemoveAt(0);
            visitors.Insert(0, soon);
        }

        private Guest RestoreGuest(Room room, SaveData save)
        {
            Stay stay = stays.Find(item => item.roomNumber == room.Number && !item.HasLeft);
            if (stay == null)
            {
                // Saves from before receipts don't say who is in the room. That guest leaves soon.
                stay = new Stay
                {
                    number = NextStayNumber,
                    roomNumber = room.Number,
                    arrivedAt = save.minute,
                    paidAt = save.minute,
                    checkOutAt = save.minute + values.FirstStayMinutes,
                    roomPrice = RoomPrice(room),
                    hadBetterMattress = room.HasBetterMattress
                };
                stays.Add(stay);
            }
            return new Guest(false)
            {
                State = GuestState.Staying,
                HasAgreed = true,
                Room = room,
                ArrivedAt = stay.arrivedAt,
                Number = stay.guestNumber,
                Stay = stay
            };
        }

        // Time

        /// <summary>True while the clock runs fast, until something needs the player.</summary>
        public bool IsSkipping { get; private set; }

        /// <summary>True if there is only waiting to do: nobody is on their way to the table or to a room.</summary>
        public bool CanSkip =>
            IsOpen
            && !IsOwnerWorking
            && !rooms.Any(room => room.State == RoomState.Building)
            && !IsUpstairsBeingBuilt
            && guests.All(guest => guest.State == GuestState.Staying || guest.State == GuestState.Leaving)
            && !guests.Any(guest => IsWaitingForTowel(guest) && Clock.Minute <= guest.Stay.towelDueAt && !WillStaffBringTowel(guest))
            && (guests.Any(guest => guest.State == GuestState.Staying) || rooms.Any(room => room.State == RoomState.Ready) || WillCleanerClean);

        public bool StartSkipping()
        {
            if (!CanSkip) return false;
            IsSkipping = true;
            return Done();
        }

        /// <summary>
        /// Moves the clock forward and lets everything happen that is due. The clock stands still until the business is open.
        /// Each minute is handled on its own, so a slow frame can't jump over anything.
        /// </summary>
        public void PassTime(double minutes)
        {
            if (!IsOpen || minutes <= 0) return;
            WorkAsOwner(minutes);
            partOfMinute += minutes;
            while (partOfMinute >= 1)
            {
                partOfMinute -= 1;
                bool wasSkipping = IsSkipping;
                PassOneMinute();
                if (!wasSkipping || IsSkipping) continue;
                partOfMinute = 0; // Something needs the player, so the rest of the fast time is dropped.
                return;
            }
        }

        private void PassOneMinute()
        {
            Clock.AddMinute();
            foreach (Guest guest in guests.Where(guest => guest.State == GuestState.Staying).ToList())
            {
                if (Clock.Minute >= guest.Stay.checkOutAt)
                {
                    if (!WillCleanerClean) IsSkipping = false;
                    GuestFinishesStay(guest);
                }
                else if (guest.Stay.towelAskedAt == Clock.Minute)
                {
                    if (!WillStaffBringTowel(guest)) IsSkipping = false;
                    TowelRequested?.Invoke(guest);
                    Done();
                }
                else if (IsWaitingForTowel(guest) && guest.Stay.towelDueAt + 1 == Clock.Minute)
                {
                    Done(); // Too late now, so the screen changes.
                }
            }

            CheckToilet();
            CheckFans();
            CheckTrouble();
            if (Clock.MinuteOfDay == NewsTime) TellAboutEvent();
            if (Clock.MinuteOfDay == TaxNewsTime) TellAboutTax();
            if (Clock.MinuteOfDay == TaxTime) PayTax();
            if (Clock.MinuteOfDay == BreakfastEnds) SellBreakfast();
            if (Clock.MinuteOfDay == DrinksEnd) SellDrinks();
            if (Clock.MinuteOfDay == DinnerEnds) SellMeals();
            ReceiveSupplies();
            EmptyTheMachine();
            OrderForTomorrow();
            LetCleanerWork();
            LetHelpersWork();
            LetStaffBringTowels();
            if (stays.Count < GuestsBeforeDemand) PlanNextGuest();
            else ReceiveVisitors();
            CheckBooking();
            if (IsGuestDue) IsSkipping = false;
            RunWarung();
            RunFavour();
            RunTea();
            RunCat();
            RunQuests();
            RunGatherings();
            RunRain();
            DropLeaves();
            PassTheNight();

            if (Clock.MinuteOfDay != 0) return;
            bool wasSkipping = IsSkipping;
            IsSkipping = false;
            PayInterest();
            PlanTax();
            DayEnded?.Invoke(SummaryOf(Clock.Day - 1), wasSkipping);
            Done();
        }

        private void PlanNextGuest()
        {
            if (!CanGuestArrive) guestDueAt = -1;
            else if (guestDueAt < 0) guestDueAt = Clock.Minute + values.MinutesBeforeGuestArrives;
        }

        /// <summary>Handles the people who come looking for a room at this minute. The game decides once a day when they come.</summary>
        private void ReceiveVisitors()
        {
            if (plannedDay != Clock.Day)
            {
                plannedDay = Clock.Day;
                benchUntil = -1; // Yesterday's visitors have gone home.
                visitors = Demand.PlanVisitors(Clock.Day, RatingEffect, values, demandSeed, Street, ExtraChanceFromPrices + VisitorChanceFromDecor, Stars);
                // Someone whose time has already passed today never came.
                visitors.RemoveAll(minute => minute <= Clock.Minute);
            }
            if (visitors.Count == 0 || visitors[0] > Clock.Minute || IsGuestDue) return;

            visitors.RemoveAt(0);
            if (CanGuestArrive)
            {
                benchUntil = -1;
                guestDueAt = Clock.Minute;
            }
            else if (IsCleanerCleaning || IsOwnerWorking || guests.Any(guest => guest.State == GuestState.Arriving || guest.State == GuestState.AtTable))
            {
                // Someone else is being served, or a room is nearly clean, so this visitor waits a little.
                visitors.Insert(0, Clock.Minute + MinutesToWaitInLine);
                visitors.Sort();
            }
            else if (WaitsOnBench())
            {
                visitors.Insert(0, Clock.Minute + MinutesBetweenLooks);
                visitors.Sort();
            }
            else
            {
                bool isDirty = rooms.Any(room => room.State == RoomState.Dirty && !IsKeptForBooking(room));
                Miss((int)(random() * 1000), isDirty ? MissedReason.NotClean : MissedReason.Full);
                Done();
            }
        }

        /// <summary>With the canopy, one guest at a time waits for a dirty room instead of leaving straight away.</summary>
        private bool WaitsOnBench()
        {
            // Nobody waits into the night. The last look comes just before the reception closes.
            long lastLook = GameClock.StartOfDay(Clock.Day) + LastArrival - MinutesBetweenLooks;
            bool canWait = HasCanopy && Clock.Minute < lastLook && rooms.Any(room => room.State == RoomState.Dirty && !IsKeptForBooking(room));
            if (canWait && !IsSomeoneOnBench)
            {
                benchUntil = Clock.Minute + values.MinutesOnBench;
                IsSkipping = false;
                GuestSatDown?.Invoke();
                return Done();
            }
            if (canWait && Clock.Minute < benchUntil) return true;
            benchUntil = -1;
            return false;
        }

        private void Miss(int guestNumber, MissedReason reason)
        {
            var guest = new MissedGuest { minute = Clock.Minute, guestNumber = guestNumber, reason = reason };
            missed.Add(guest);
            GuestMissed?.Invoke(guest);
        }

        public DaySummary SummaryOf(int day) => new DaySummary(day, Wallet.Transactions, stays, missed);

        /// <summary>The last days together, with today as far as it is.</summary>
        public DaySummary LastDays(int days) => new DaySummary(Math.Max(1, Clock.Day - days + 1), Clock.Day, Wallet.Transactions, stays, missed);

        /// <summary>What everyone who is hired costs on a day.</summary>
        public long DailyWages => (Cleaner.IsHired ? CleanerWage : 0) + helpers.Where(helper => helper.isHired).Sum(helper => WageOf(helper.role));

        /// <summary>True when it is time for the next guest to appear on the street.</summary>
        public bool IsGuestDue =>
            IsBookedGuestDue
            || (CanGuestArrive && guestDueAt >= 0 && Clock.Minute >= guestDueAt
                && Clock.MinuteOfDay >= FirstArrival && Clock.MinuteOfDay < LastArrival);

        /// <summary>The first guest only rests for a while, so a new player soon sees a whole visit. Others stay until a morning.</summary>
        private long ChooseCheckOut(bool isFirstGuest, StayLength length)
        {
            if (length == StayLength.Rest) return Clock.Minute + values.RestMinutes;
            if (isFirstGuest) return Clock.Minute + values.FirstStayMinutes;
            return GameClock.StartOfDay(LeavingDay(length)) + FirstCheckOut + (long)(random() * (LastCheckOut - FirstCheckOut));
        }

        private int LeavingDay(StayLength length)
        {
            // Someone who had to wait at the table until after midnight still pays for one night only.
            int firstMorning = Clock.MinuteOfDay < GameClock.NightEnds ? Clock.Day : Clock.Day + 1;
            return firstMorning + NightsOf(length) - 1;
        }

        /// <summary>Only for testing in the Editor.</summary>
        public void AddTestMoney(long amount)
        {
            Wallet.AddTestMoney(amount);
            Done();
        }

        /// <summary>Only for testing in the Editor: happy guests who came and left just now, to reach a level quickly. They pay nothing.</summary>
        public void AddTestStays(int count)
        {
            for (int i = 0; i < count; i++)
            {
                long now = Clock.Minute;
                stays.Add(new Stay
                {
                    number = NextStayNumber, roomNumber = 1, guestNumber = i, arrivedAt = now, paidAt = now, checkOutAt = now, leftAt = now,
                    towelAskedAt = now, towelDueAt = now, towelGivenAt = now, stars = 4
                });
            }
            HadPayingGuest = true;
            Done();
        }

        // The name

        /// <summary>What a typed name looks like on the banner: without extra spaces, and not too long.</summary>
        public static string CleanName(string typed)
        {
            string name = string.Join(" ", (typed ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            return name.Length > LongestName ? name.Substring(0, LongestName).TrimEnd() : name;
        }

        /// <summary>Returns false only for an empty name. Keeping the same name is fine.</summary>
        public bool Rename(string typed)
        {
            string name = CleanName(typed);
            if (name == "") return false;
            if (name == HotelName) return true;
            HotelName = name;
            return Done();
        }

        /// <summary>Who the player wants to be. It only changes how the owner looks.</summary>
        public bool ChooseOwner(OwnerLook look)
        {
            if (look == OwnerLook.NotChosen || !Enum.IsDefined(typeof(OwnerLook), look)) return false;
            OwnerLook = look;
            return Done();
        }

        public bool CanOpenBusiness => !IsOpen && rooms[0].IsBuilt;

        /// <param name="signStyle">The look of the sign at the gate, counted from 0.</param>
        public bool OpenBusiness(int signStyle = 0)
        {
            if (!CanOpenBusiness || signStyle < 0 || signStyle >= SignStyles) return false;
            SignStyle = signStyle;
            IsOpen = true;
            Opened?.Invoke();
            return Done();
        }

        // Breakfast

        public long BreakfastDisplayCost => values.BreakfastDisplayCost;
        public long BreakfastGain => values.BreakfastPrice - BreakfastCost;

        /// <summary>What Bu Sri asks for a portion. She asks less from a regular customer.</summary>
        private long BreakfastCost
        {
            get
            {
                long forRegular = Stock.Regular < 0 ? 0 : Stock.Suppliers[Stock.Regular].regularPortionCost;
                return forRegular > 0 ? forRegular : values.BreakfastCost;
            }
        }

        /// <summary>True if the display is for sale, even if the player can't pay for it yet.</summary>
        public bool IsBreakfastForSale => HadPayingGuest && !HasBreakfastDisplay;
        public bool CanBuyBreakfast => IsBreakfastForSale && Wallet.Balance >= values.BreakfastDisplayCost;

        public bool BuyBreakfastDisplay()
        {
            if (!IsBreakfastForSale || !Wallet.TrySpend(values.BreakfastDisplayCost, TransactionKind.BreakfastDisplay)) return false;
            HasBreakfastDisplay = true;
            Stock.Put(StockItem.Food, values.StarterFood); // So the first cooking needs no order.
            return Done();
        }

        /// <summary>
        /// Everyone who slept here and some neighbours want breakfast. They are counted without a display too,
        /// so the player can see what it would bring.
        /// </summary>
        private void SellBreakfast()
        {
            // What isn't ready by now is too late, and Bu Sri's food is sold as usual.
            if (jobs.RemoveAll(job => job.kind == JobKind.Breakfast) > 0) Done();

            int today = Clock.Day;
            int sleptHere = stays.Count(stay => stay.SleptUntil(today));
            int buyers = Math.Min(values.BreakfastPortions, sleptHere + Demand.MorningBuyers(today, values, demandSeed, Street));
            mornings.Add(new Morning { day = today, buyers = buyers });
            if (mornings.Count > InvestmentAdvice.Days) mornings.RemoveAt(0);

            if (!HasBreakfastDisplay || buyers == 0) return;
            if (!Wallet.TryEarnForToday(buyers * values.BreakfastPrice, TransactionKind.BreakfastSales)) return;
            // Cooked portions use the ingredients that are already paid for. Bu Sri brings the rest.
            int own = IsBreakfastCooked ? Stock.UseUpTo(StockItem.Food, buyers) : 0;
            if (buyers > own) Wallet.TrySpend((buyers - own) * BreakfastCost, TransactionKind.BreakfastFood);
            BreakfastsSold += buyers;
            BreakfastSold?.Invoke(buyers, own * CookedBreakfastGain + (buyers - own) * BreakfastGain);
            Done();
        }

        /// <summary>What a portion earns when the owner cooked it from ingredients in the storage.</summary>
        public long CookedBreakfastGain => values.BreakfastPrice - Stock.LowestPriceOf(StockItem.Food);
        public bool IsBreakfastCooked => cookedDay == Clock.Day;

        /// <summary>Once a day, before the sale. Without it Bu Sri's food is sold, so nobody has to cook.</summary>
        public bool CanCookBreakfast => IsBreakfastOut && !IsBreakfastCooked && Stock.AmountOf(StockItem.Food) > 0 && HasTimeToCook;

        /// <summary>Nobody should start something that the sale would interrupt.</summary>
        private bool HasTimeToCook => IsOwnerCooking || Clock.MinuteOfDay + CookingSecondsLeft * values.MinutesPerSecond < BreakfastEnds;

        /// <summary>The owner could cook now if there were ingredients.</summary>
        public bool LacksIngredients => UsesStock && IsBreakfastOut && !IsBreakfastCooked && Stock.AmountOf(StockItem.Food) == 0;

        private Job CookingJob => jobs.Find(job => job.kind == JobKind.Breakfast);
        public double CookingProgress => CookingJob?.done ?? 0;
        public double CookingSecondsLeft => (1.0 - CookingProgress) * CookingSeconds;
        private double CookingSeconds => SecondsAtLevel(JobKind.Breakfast, SkillLevel(Worker.Owner, Skill.Cooking));

        /// <summary>The owner starts or continues cooking at the display.</summary>
        public bool StartCooking()
        {
            if (!CanCookBreakfast || IsOwnerCooking) return false;
            StartAwayFromRooms(JobKind.Breakfast);
            return Done();
        }

        /// <summary>The owner starts or continues work that isn't in a room.</summary>
        private Job StartAwayFromRooms(JobKind kind)
        {
            OwnerJob?.Pause();
            Job job = jobs.Find(item => item.kind == kind);
            if (job == null)
            {
                job = new Job { kind = kind };
                jobs.Add(job);
            }
            job.Start(Worker.Owner);
            IsSkipping = false;
            return job;
        }

        private void FinishCooking(Job job)
        {
            jobs.Remove(job);
            cookedDay = Clock.Day;
            Learn(job);
            Done();
        }

        /// <summary>All portions sold so far.</summary>
        public int BreakfastsSold { get; private set; }

        /// <summary>How often the player put the orders on the trays with the mini-game.</summary>
        public int OrdersServed { get; private set; }

        /// <summary>After enough practice the player may skip the matching.</summary>
        public bool CanServeOrdersQuickly => OrdersServed >= TimesToLearn;

        // Guests who slept here.
        private List<Guest> GuestsForBreakfast =>
            guests.Where(guest => guest.State == GuestState.Staying && guest.Stay.SleptUntil(Clock.Day)).Take(BreakfastOrders.Trays).ToList();

        /// <summary>Once a day, before breakfast is sold. It starts at level 2, so a new player learns one mini-game at a time.</summary>
        public bool CanServeOrders => IsBreakfastOut && Level >= 2 && ordersDay != Clock.Day && GuestsForBreakfast.Count > 0;

        public BreakfastOrders TodaysOrders() => new BreakfastOrders(GuestsForBreakfast, demandSeed + Clock.Day);

        /// <summary>Finishes the orders of today. Guests are more likely to tip if the player served them personally.</summary>
        public bool ServeOrders(bool personally)
        {
            if (!CanServeOrders) return false;
            if (personally)
            {
                foreach (Guest guest in GuestsForBreakfast) guest.Stay.servedBreakfast = true;
                OrdersServed++;
            }
            ordersDay = Clock.Day;
            return Done();
        }

        // The canopy and events

        /// <summary>What kind of street this is. It is chosen once for each new game.</summary>
        public Street Street { get; }
        public bool HasCanopy { get; private set; }
        public long CanopyCost => values.CanopyCost;
        public long DrinkGain => values.DrinkPrice - values.DrinkCost;
        public bool IsSomeoneOnBench => benchUntil >= 0;
        public bool AreNeighboursOnBench => HasCanopy && Clock.MinuteOfDay >= DrinksStart && Clock.MinuteOfDay < DrinksEnd;

        /// <summary>The canopy is offered from level 2, when the start of the game is behind the player.</summary>
        public bool IsCanopyForSale => Level >= 2 && !HasCanopy;
        public bool CanBuyCanopy => IsCanopyForSale && Wallet.Balance >= values.CanopyCost;

        public bool BuyCanopy()
        {
            if (!IsCanopyForSale || !Wallet.TrySpend(values.CanopyCost, TransactionKind.Canopy)) return false;
            HasCanopy = true;
            return Done();
        }

        /// <summary>Counts the celebrations from 1. Texts.txt has a name for each number.</summary>
        public int NextEventNumber => 1 + (NextEventDay - values.FirstEventDay) / values.DaysBetweenEvents;

        /// <summary>True from a few days before a celebration, today included.</summary>
        public bool IsEventNear => values.DaysBetweenEvents > 0 && NextEventDay - Clock.Day <= DaysOfNotice;

        private void TellAboutEvent()
        {
            if (values.DaysBetweenEvents <= 0) return;
            int days = NextEventDay - Clock.Day;
            if (days != 0 && days != DaysOfNotice) return;
            // Stops the waiting, because the player may want to prepare something.
            IsSkipping = false;
            EventAnnounced?.Invoke(days);
            Done();
        }

        /// <summary>The next celebration in the neighbourhood, today included.</summary>
        public int NextEventDay
        {
            get
            {
                if (Clock.Day <= values.FirstEventDay) return values.FirstEventDay;
                int daysSinceLast = (Clock.Day - values.FirstEventDay) % values.DaysBetweenEvents;
                return daysSinceLast == 0 ? Clock.Day : Clock.Day + values.DaysBetweenEvents - daysSinceLast;
            }
        }

        private void SellDrinks()
        {
            int sold = HasCanopy ? Demand.Drinkers(Clock.Day, values, demandSeed, Street) + DrinkersFromDecor : 0;
            if (sold == 0 || !Wallet.TryEarnForToday(sold * values.DrinkPrice, TransactionKind.DrinkSales)) return;
            // Drinks from the storage are already paid for. The warung brings the rest.
            int own = Stock.UseUpTo(StockItem.Drink, sold);
            if (sold > own) Wallet.TrySpend((sold - own) * values.DrinkCost, TransactionKind.DrinkCost);
            DrinksSold?.Invoke(sold, own * (values.DrinkPrice - Stock.LowestPriceOf(StockItem.Drink)) + (sold - own) * DrinkGain);
            Done();
        }

        /// <summary>Neighbours who would have sat under the canopy in the last days, today included once it is evening.</summary>
        internal int DrinkersInLastDays(int days)
        {
            int last = Clock.MinuteOfDay >= DrinksEnd ? Clock.Day : Clock.Day - 1;
            int count = 0;
            for (int day = Math.Max(1, last - days + 1); day <= last; day++) count += Demand.Drinkers(day, values, demandSeed, Street);
            return count;
        }

        /// <summary>The mattress, the breakfast display, the canopy and Kamar 2, compared over the last seven days.</summary>
        public List<InvestmentAdvice> CompareInvestments() => InvestmentAdvice.Compare(this, values);

        // Service during a stay

        /// <summary>The guest staying in this room, or null.</summary>
        public Guest GuestIn(Room room)
        {
            foreach (Guest guest in guests)
            {
                if (guest.State == GuestState.Staying && guest.Room == room) return guest;
            }
            return null;
        }

        /// <summary>True from the moment the guest asks until they get a towel or leave.</summary>
        public bool IsWaitingForTowel(Guest guest)
        {
            return guest != null && guest.State == GuestState.Staying
                && guest.Stay.Towel == TowelState.Waiting && Clock.Minute >= guest.Stay.towelAskedAt;
        }

        /// <summary>The owner gives the guest a towel. From the first stock on, they have to carry one.</summary>
        public bool BringTowel(Room room)
        {
            Guest guest = GuestIn(room);
            if (!IsWaitingForTowel(guest) || !HasTowelForGuest) return false;
            if (CarriesByHand)
            {
                towelsInHands--;
                towelsCarried++;
            }
            return GiveTowel(guest);
        }

        private bool GiveTowel(Guest guest)
        {
            guest.Stay.towelGivenAt = Clock.Minute;
            return Done();
        }

        /// <summary>The owner can have one chat with each guest, while they stay.</summary>
        public bool CanChatWith(Guest guest) => guest.State == GuestState.Staying && guest.Stay.chattedAt == 0;

        /// <summary>
        /// A friendly word, which makes a tip more likely. The guest tells what bothers them so far, or None. That is the
        /// same as what the review will say, so the player can still do something about it.
        /// </summary>
        public Complaint ChatWith(Guest guest)
        {
            if (!CanChatWith(guest)) return Complaint.None;
            guest.Stay.chattedAt = Clock.Minute;
            Done();
            Complaint complaint = GuestOpinion.PointsOf(guest.Stay).Where(point => !point.IsPraise).Select(point => point.Complaint).FirstOrDefault();
            // Every guest in a simple room minds the thin mattress a little. That doesn't stop anyone from telling their story.
            guest.Stay.toldStory = complaint == Complaint.None || complaint == Complaint.ThinMattress;
            return complaint;
        }

        // The toilet

        /// <summary>True when guests have started to mind the problem with the toilet.</summary>
        public bool IsToiletLate => Toilet.IsLate(Clock.Minute);

        private void CheckToilet()
        {
            // Guests with a bathroom of their own never notice.
            var staying = guests.Where(guest => guest.State == GuestState.Staying && !guest.Stay.hadBathroom).ToList();
            if (Toilet.Check(Clock.Minute, stays.Count, staying.Count > 0))
            {
                IsSkipping = false;
                ToiletNeedsCare?.Invoke(staying[0]);
                Done();
            }
            if (!IsToiletLate) return;
            // Each guest minds one problem at most, however long it lasts.
            var annoyed = staying.Where(guest => guest.Stay.toiletProblem == ToiletProblem.None).ToList();
            foreach (Guest guest in annoyed) guest.Stay.toiletProblem = Toilet.Problem;
            if (annoyed.Count > 0) Done();
        }

        /// <summary>Cleans the toilet or puts in new paper. Without paper in stock this still works, so it never costs money the player doesn't have.</summary>
        public bool FixToilet()
        {
            if (Toilet.Problem == ToiletProblem.None) return false;
            if (Toilet.Problem == ToiletProblem.NoPaper)
            {
                if (!HasPaperForToilet) return false;
                if (papersInHands > 0) papersInHands--;
                else Stock.UseUpTo(StockItem.Paper, 1);
            }
            Toilet.Fix(Clock.Minute);
            return Done();
        }

        // Fans

        public long FanCost => values.FanCost;
        public long FanPriceExtra => values.FanPriceExtra;
        public long TechnicianCost(Room room) => room.HasAc ? values.AcTechnicianCost : values.TechnicianCost;
        public int TechnicianMinutes(Room room) => room.HasAc ? values.AcTechnicianMinutes : values.TechnicianMinutes;

        /// <summary>The fan, or the AC that took its place, doesn't work.</summary>
        public bool IsFanBroken(Room room) => Fans.BrokenRoom == room.Number;

        /// <summary>The room has a fan or an AC, and it works.</summary>
        public bool HasWorkingFan(Room room) => room.HasFan && !IsFanBroken(room);

        /// <summary>The fan comes after the mattress, so the door offers one thing at a time.</summary>
        public bool IsFanForSale(Room room)
        {
            return IsOpen && values.FanCost > 0 && room.HasBetterMattress && !room.HasFan && (room.State == RoomState.Ready || room.State == RoomState.Dirty);
        }

        public bool CanBuyFan(Room room) => IsFanForSale(room) && Wallet.Balance >= values.FanCost;

        public bool BuyFan(Room room)
        {
            if (!IsFanForSale(room) || !Wallet.TrySpend(values.FanCost, TransactionKind.Fan, room.Number)) return false;
            room.HasFan = true;
            Fans.StartCounting(Clock.Minute);
            return Done();
        }

        public long AcCost => values.AcCost;

        /// <summary>The AC comes after the fan and takes its place. A broken fan has to be repaired first.</summary>
        public bool IsAcForSale(Room room)
        {
            return IsOpen && values.AcCost > 0 && HasWorkingFan(room) && !room.HasAc && (room.State == RoomState.Ready || room.State == RoomState.Dirty);
        }

        public bool CanBuyAc(Room room) => IsAcForSale(room) && Wallet.Balance >= values.AcCost;

        public bool BuyAc(Room room)
        {
            if (!IsAcForSale(room) || !Wallet.TrySpend(values.AcCost, TransactionKind.Ac, room.Number)) return false;
            room.HasAc = true;
            return Done();
        }

        /// <summary>True when the guest has started to mind the broken fan.</summary>
        public bool IsFanLate => Fans.BrokenRoom > 0 && Clock.Minute > Fans.DueAt;

        private void CheckFans()
        {
            if (Fans.IsTimeToBreak(Clock.Minute))
            {
                var inUse = guests.Where(guest => guest.State == GuestState.Staying && guest.Room.HasFan).ToList();
                if (inUse.Count > 0)
                {
                    Guest guest = inUse[(int)(random() * inUse.Count)];
                    Fans.Break(guest.Room.Number, Clock.Minute);
                    if (!IsAtWork(HelperRole.Technician)) IsSkipping = false;
                    FanBroke?.Invoke(guest);
                    Done();
                }
            }
            if (Fans.TechnicianDoneAt > 0 && Clock.Minute >= Fans.TechnicianDoneAt)
            {
                Room room = rooms[Fans.BrokenRoom - 1];
                Fans.Fix(Clock.Minute);
                TechnicianFinished?.Invoke(room);
                Done();
            }
            if (!IsFanLate) return;
            // Only someone who paid for a room with a fan minds that it doesn't work.
            Guest hot = GuestIn(rooms[Fans.BrokenRoom - 1]);
            if (hot == null || !hot.Stay.hadFan || hot.Stay.fanFailed) return;
            hot.Stay.fanFailed = true;
            Done();
        }

        /// <summary>True while someone still has to choose who repairs it.</summary>
        public bool CanRepairFan(Room room) => IsFanBroken(room) && Fans.TechnicianDoneAt == 0;

        public double RepairSecondsLeft(Room room) => (1.0 - (JobIn(room, room.RepairKind)?.done ?? 0)) * RepairSeconds(room);

        /// <summary>How far the repair is, from 0 to 1.</summary>
        public double RepairProgress(Room room) => JobIn(room, room.RepairKind)?.done ?? 0;

        private double RepairSeconds(Room room) => SecondsAtLevel(room.RepairKind, SkillLevel(Worker.Owner, Skill.Repair));

        /// <summary>The owner starts or continues the repair, outside the door.</summary>
        public bool StartRepair(Room room)
        {
            if (!CanRepairFan(room) || IsOwnerBusyWith(room, room.RepairKind)) return false;
            TakeOver(room, Worker.Owner, room.RepairKind);
            IsSkipping = false;
            return Done();
        }

        /// <summary>At the last level the player may skip the wires.</summary>
        public bool CanRepairQuickly => SkillLevel(Worker.Owner, Skill.Repair) >= LastSkillLevel;

        /// <summary>Repairs it with the mini-game. The result is the same as the normal repair.</summary>
        public bool RepairNow(Room room)
        {
            if (!CanRepairFan(room)) return false;
            Job job = TakeOver(room, Worker.Owner, room.RepairKind);
            job.Work(1, 0);
            FinishRepair(job);
            return true;
        }

        public bool CanCallTechnician(Room room) => CanRepairFan(room) && Wallet.Balance >= TechnicianCost(room);

        /// <summary>Costs money instead of time, and teaches nobody anything. The fee is paid once.</summary>
        public bool CallTechnician(Room room)
        {
            if (!CanRepairFan(room) || !Wallet.TrySpend(TechnicianCost(room), TransactionKind.Technician, room.Number)) return false;
            jobs.Remove(JobIn(room, room.RepairKind));
            Fans.CallTechnician(Clock.Minute, TechnicianMinutes(room));
            return Done();
        }

        // Levels

        /// <summary>0 before opening, then 1 to LevelGoal.LastLevel. It never goes down, and is separate from the reviews.</summary>
        public int Level { get; private set; }

        // Everything that counts for the level goes through Done, so it is only worked out there.
        private int LevelNow
        {
            get
            {
                if (!IsOpen) return 0;
                int level = 1;
                while (level < LevelGoal.LastLevel && GoalsFor(level + 1).All(goal => goal.IsReached)) level++;
                return level;
            }
        }

        public List<LevelGoal> GoalsFor(int level) => LevelGoal.For(level, stays, rooms.Count(room => room.IsBuilt), BreakfastsSold);

        // Reviews

        public int ReviewCount => AllStars().Count();

        /// <summary>What the rating does to the number of visitors, from the next day on.</summary>
        public RatingEffect RatingEffect => Demand.EffectOf(Rating, ReviewCount, values);

        /// <summary>The average of the latest reviews, or 0 without any.</summary>
        public double Rating
        {
            get
            {
                var latest = AllStars().Reverse().Take(values.ReviewsInRating).ToList();
                return latest.Count == 0 ? 0 : latest.Average();
            }
        }

        /// <summary>What the guests in the rating mind most often, and how many of them. None if nobody minds anything.</summary>
        public Complaint CommonComplaint(out int count)
        {
            var most = stays.Where(stay => stay.stars > 0).Reverse().Take(values.ReviewsInRating)
                .SelectMany(GuestOpinion.PointsOf).Where(point => !point.IsPraise)
                .GroupBy(point => point.Complaint).OrderByDescending(group => group.Count()).FirstOrDefault();
            count = most?.Count() ?? 0;
            return most?.Key ?? Complaint.None;
        }

        /// <summary>What the guests who left in these last days minded. What lowered the reviews most comes first.</summary>
        public List<ComplaintCount> Complaints(int days)
        {
            return stays.Where(stay => stay.stars > 0 && GameClock.DayOf(stay.leftAt) > Clock.Day - days)
                .SelectMany(stay => GuestOpinion.PointsOf(stay).Where(point => !point.IsPraise).Select(point => (point, stay.roomNumber)))
                .GroupBy(item => item.point.Complaint)
                .Select(group => new ComplaintCount(group.Key, group.Count(), -group.Sum(item => item.point.Stars),
                    GuestOpinion.IsAboutRoom(group.Key) ? group.Select(item => item.roomNumber).Distinct().OrderBy(number => number).ToArray() : new int[0]))
                .OrderByDescending(item => item.StarsLost).ThenByDescending(item => item.Guests).ToList();
        }

        /// <summary>What the player asks for one night.</summary>
        public long RoomPrice(Room room) => UsualPrice(room) + room.PriceChange;

        /// <summary>What a room like this normally costs for one night.</summary>
        public long UsualPrice(Room room)
        {
            return (room.HasBetterMattress ? values.RoomPriceWithMattress : values.RoomPrice)
                + (!HasWorkingFan(room) ? 0 : room.HasAc ? values.AcPriceExtra : values.FanPriceExtra)
                + PriceOfExtras(room)
                + PriceOfFurniture(room)
                + PriceOfDecor
                + Stars * values.StarPriceExtra;
        }

        /// <summary>True if the mattress can be replaced now, even if the player can't pay for it yet.</summary>
        public bool IsMattressForSale(Room room)
        {
            return IsOpen && !room.HasBetterMattress && (room.State == RoomState.Ready || room.State == RoomState.Dirty);
        }

        public bool CanBuyMattress(Room room) => IsMattressForSale(room) && Wallet.Balance >= values.MattressCost;

        public bool BuyMattress(Room room)
        {
            if (!IsMattressForSale(room) || !Wallet.TrySpend(values.MattressCost, TransactionKind.Mattress, room.Number)) return false;
            room.HasBetterMattress = true;
            return Done();
        }

        // Work that takes time, and what the workers learn from it

        /// <summary>The unfinished work of this kind in this room, or null.</summary>
        public Job JobIn(Room room, JobKind kind = JobKind.CleanRoom)
        {
            // The screen asks this in every frame, so it makes no new objects.
            foreach (Job job in jobs)
            {
                if (job.roomNumber == room.Number && job.kind == kind) return job;
            }
            return null;
        }

        private Job OwnerJob => jobs.Find(job => job.IsBusy(Worker.Owner));
        public bool IsOwnerWorking => OwnerJob != null;

        /// <summary>The room where the owner is busy, or null. Cooking and washing aren't in a room.</summary>
        public Room OwnerRoom => IsOwnerWorking && OwnerJob.roomNumber > 0 ? rooms[OwnerJob.roomNumber - 1] : null;

        public bool IsOwnerCooking => IsOwnerWorking && OwnerJob.kind == JobKind.Breakfast;
        public bool IsOwnerWashing => IsOwnerWorking && OwnerJob.kind == JobKind.Laundry;

        /// <summary>A busy owner who doesn't cook or repair is cleaning.</summary>
        public bool IsOwnerRepairing => IsOwnerWorking && IsRepair(OwnerJob);

        private static bool IsRepair(Job job) => job.kind == JobKind.StandardRepair || job.kind == JobKind.MajorRepair;

        /// <summary>How far the owner is with the work, from 0 to 1.</summary>
        public double OwnerProgress => OwnerJob?.done ?? 0;

        /// <summary>The seconds until the owner is done, or 0 without work.</summary>
        public double OwnerSecondsLeft => !IsOwnerWorking ? 0 : IsOwnerCooking ? CookingSecondsLeft : IsOwnerWashing ? WashingSecondsLeft : IsOwnerRepairing ? RepairSecondsLeft(OwnerRoom) : CleaningSecondsLeft(OwnerRoom);

        /// <summary>The job that shows how fast a worker is in this skill, or null for a skill without work so far.</summary>
        public static JobKind? UsualJob(Skill skill)
        {
            switch (skill)
            {
                case Skill.Cleaning: return JobKind.CleanRoom;
                case Skill.Repair: return JobKind.StandardRepair;
                case Skill.Cooking: return JobKind.Breakfast;
                case Skill.Laundry: return JobKind.Laundry;
                default: return null;
            }
        }

        public int XpOf(Worker worker, Skill skill) => skills[(int)worker].XpOf(skill);
        public int LastSkillLevel => values.SkillLevels.Length;

        /// <summary>From 1 up to LastSkillLevel.</summary>
        public int SkillLevel(Worker worker, Skill skill)
        {
            int xp = XpOf(worker, skill);
            int level = 0;
            while (level < values.SkillLevels.Length && xp >= values.SkillLevels[level]) level++;
            return level;
        }

        /// <summary>The experience at which this level starts.</summary>
        public int XpForLevel(int level) => values.SkillLevels[level - 1];

        private JobTime TimeOf(JobKind kind)
        {
            foreach (JobTime time in values.Jobs)
            {
                if (time.kind == kind) return time;
            }
            throw new InvalidOperationException("The table of jobs has no row for " + kind);
        }

        /// <summary>How long a whole job of this kind takes at a level, in real seconds at normal speed.</summary>
        public int SecondsAtLevel(JobKind kind, int level)
        {
            int[] seconds = TimeOf(kind).seconds;
            return seconds[Math.Min(level, seconds.Length) - 1];
        }

        private double CleaningSeconds(Worker worker, bool hasSet)
        {
            return SecondsAtLevel(JobKind.CleanRoom, SkillLevel(worker, Skill.Cleaning)) * (hasSet ? 1.0 : values.CleaningTimeWithoutStock);
        }

        private bool HasSetFor(Room room) => HasCleaningSupplies || (JobIn(room)?.hasSet ?? false);

        /// <summary>From 0 to 1. Between two game minutes it already moves on, so a ring fills smoothly.</summary>
        public double CleaningProgress(Room room)
        {
            Job job = JobIn(room);
            if (job == null) return 0;
            if (!job.IsBusy(Worker.Sari) || Clock.Minute < Cleaner.ArrivesAt) return job.done;
            return Math.Min(1.0, job.done + partOfMinute / values.MinutesPerSecond / CleaningSeconds(Worker.Sari, true));
        }

        /// <summary>How many seconds the owner needs to finish this room, from now.</summary>
        public double CleaningSecondsLeft(Room room) => (1.0 - (JobIn(room)?.done ?? 0)) * CleaningSeconds(Worker.Owner, HasSetFor(room));

        private double CleanerMinutesLeft(Room room)
        {
            return (1.0 - (JobIn(room)?.done ?? 0)) * CleaningSeconds(Worker.Sari, true) * values.MinutesPerSecond;
        }

        /// <summary>When Sari is done with the room she is in, on the game clock.</summary>
        public long CleanerDoneAt =>
            Math.Max(Clock.Minute, Cleaner.ArrivesAt) + (long)Math.Ceiling(CleanerMinutesLeft(rooms[Math.Max(1, Cleaner.RoomNumber) - 1]) - 0.001);

        /// <summary>The owner starts or continues cleaning. One press is enough, and pressing again changes nothing.</summary>
        public bool StartCleaning(Room room)
        {
            if (room.State != RoomState.Dirty || CanTidySheet(room) || IsOwnerBusyWith(room, JobKind.CleanRoom)) return false;
            TakeOver(room, Worker.Owner);
            IsSkipping = false;
            return Done();
        }

        private bool IsOwnerBusyWith(Room room, JobKind kind) => JobIn(room, kind)?.IsBusy(Worker.Owner) ?? false;

        /// <summary>The owner walks away. What is done stays done.</summary>
        public bool PauseOwnerWork()
        {
            if (!IsOwnerWorking) return false;
            OwnerJob.Pause();
            return Done();
        }

        /// <summary>One worker has one job, and one job has one worker. The sheet and soap are taken once for each job.</summary>
        private Job TakeOver(Room room, Worker worker, JobKind kind = JobKind.CleanRoom)
        {
            jobs.Find(job => job.IsBusy(worker))?.Pause();
            Job here = JobIn(room, kind);
            if (here == null)
            {
                here = new Job { kind = kind, roomNumber = room.Number };
                jobs.Add(here);
            }
            if (worker == Worker.Sari) Cleaner.StartRoom(room.Number, Clock.Minute);
            else if (Cleaner.RoomNumber == room.Number) Cleaner.LeaveRoom(Clock.Minute);
            here.Start(worker);
            if (kind == JobKind.CleanRoom && !here.hasSet)
            {
                here.tookSheet = UsesStock && Stock.TryUseSet();
                here.hasSet = !UsesStock || here.tookSheet;
            }
            return here;
        }

        private void WorkAsOwner(double minutes)
        {
            Job job = OwnerJob;
            if (job == null) return;
            double seconds = job.kind == JobKind.Breakfast ? CookingSeconds
                : job.kind == JobKind.Laundry ? WashingSeconds
                : IsRepair(job) ? RepairSeconds(rooms[job.roomNumber - 1]) : CleaningSeconds(Worker.Owner, job.hasSet);
            job.Work(minutes / values.MinutesPerSecond, seconds);
            if (!job.IsDone) return;
            if (job.kind == JobKind.Breakfast) FinishCooking(job);
            else if (job.kind == JobKind.Laundry) FinishWashing(job);
            else if (IsRepair(job)) FinishRepair(job);
            else if (values.BedsAreMadeByHand && job.hasSet) LeaveBedToThePlayer(job);
            else FinishCleaning(job);
        }

        // The room stays dirty until the bed is made. Sari does that as part of her work.
        private void LeaveBedToThePlayer(Job job)
        {
            job.Pause();
            Done();
            BedNeedsSheet?.Invoke(rooms[job.roomNumber - 1]);
        }

        /// <summary>The owner finishes the room at once.</summary>
        public bool CleanRoom(Room room)
        {
            if (room.State != RoomState.Dirty) return false;
            Job job = TakeOver(room, Worker.Owner);
            job.Work(1, 0);
            return FinishCleaning(job);
        }

        // The only place where a room becomes clean. The job is gone afterwards, so nothing can be counted twice.
        private bool FinishCleaning(Job job)
        {
            jobs.Remove(job);
            Room room = rooms[job.roomNumber - 1];
            if (job.worker == Worker.Sari) Cleaner.FinishRoom(Clock.Minute);
            room.HasOldSheets = !job.hasSet;
            // The sheet that was on the bed. In the first stays nothing is counted yet.
            if (job.tookSheet) TakeOldSheet(job.worker);
            room.State = RoomState.Ready;
            Learn(job);
            return Done();
        }

        private void FinishRepair(Job job)
        {
            jobs.Remove(job);
            Fans.Fix(Clock.Minute);
            Learn(job);
            Done();
        }

        private void Learn(Job job)
        {
            JobTime time = TimeOf(job.kind);
            int[] points = job.Divide(time.xp);
            for (int i = 0; i < points.Length; i++)
            {
                if (points[i] <= 0) continue;
                var worker = (Worker)i;
                int before = SkillLevel(worker, time.skill);
                skills[i].Add(time.skill, points[i], XpForLevel(LastSkillLevel));
                int level = SkillLevel(worker, time.skill);
                SkillGained?.Invoke(new SkillGain(worker, time.skill, points[i], level, level > before, job.kind));
            }
        }

        private void RestoreWork(SaveData save)
        {
            foreach (WorkerSkills saved in save.workers.Where(item => Enum.IsDefined(typeof(Worker), item.worker))) skills[(int)saved.worker] = saved.Copy();
            foreach (Job saved in save.jobs.Where(item => item.roomNumber <= rooms.Count && IsStillNeeded(item)))
            {
                Job job = saved.Copy();
                // The owner starts the day at the gate, so they have to walk back to the door first.
                if (job.worker != Worker.Sari || Cleaner.RoomNumber != job.roomNumber) job.Pause();
                jobs.Add(job);
            }
            // In saves from before the jobs, she starts that room again.
            if (!jobs.Any(job => job.IsBusy(Worker.Sari))) Cleaner.LeaveRoom(Clock.Minute);
        }

        private bool IsStillNeeded(Job job)
        {
            if (job.kind == JobKind.Breakfast) return CanCookBreakfast;
            if (job.kind == JobKind.Laundry) return CanWash;
            Room room = rooms[job.roomNumber - 1];
            return job.kind == JobKind.CleanRoom ? room.State == RoomState.Dirty : job.kind == room.RepairKind && CanRepairFan(room);
        }

        /// <summary>How often the player made a bed with the "Seprai rapi" mini-game.</summary>
        public int TidySheets { get; private set; }

        /// <summary>From this level of cleaning, after about 25 rooms, the player may skip the pulling.</summary>
        private const int LevelForQuickSheets = 4;

        public bool CanFinishSheetQuickly => SkillLevel(Worker.Owner, Skill.Cleaning) >= LevelForQuickSheets;

        /// <summary>The room is clean, and the bed waits for its fresh sheet.</summary>
        public bool CanTidySheet(Room room) => room.State == RoomState.Dirty && (JobIn(room)?.IsDone ?? false);

        /// <summary>The player made the bed, so the room is ready. The old sheet goes to the laundry.</summary>
        public bool TidySheet(Room room)
        {
            if (!CanTidySheet(room)) return false;
            TidySheets++;
            return CleanRoom(room);
        }

        // Sari, the cleaner

        public long CleanerWage => values.CleanerWage;
        public bool CanHireCleaner => Level >= LevelGoal.CleanerLevel && !Cleaner.IsHired;
        public bool IsCleanerAtWork => Cleaner.IsAtWork(Clock.Minute);

        /// <summary>She waits in the yard for an answer. After a no she stays away for a week, and the phone can still hire her.</summary>
        public bool IsCleanerLookingForWork => CanHireCleaner && (Cleaner.DeclinedDay == 0 || Clock.Day >= Cleaner.DeclinedDay + Cleaner.DaysUntilSheAsksAgain);
        private bool HasCleaningSupplies => !UsesStock || Stock.HasSet;

        public bool IsCleanerCleaning => Cleaner.RoomNumber > 0;

        /// <summary>True while she still walks to that room. The work starts at the door.</summary>
        public bool IsCleanerOnTheWay => IsCleanerCleaning && Clock.Minute < Cleaner.ArrivesAt;

        /// <summary>True if she wants to clean but has no sheet or no soap.</summary>
        public bool IsCleanerWithoutStock => IsCleanerAtWork && !IsCleanerCleaning && NextRoomForCleaner != null && !HasSetFor(NextRoomForCleaner);

        // A room she can finish comes first: without stock, only one that already has its sheet and soap.
        // Then the player's choice, and then the room that has waited longest.
        private Room NextRoomForCleaner => rooms.Where(room => room.State == RoomState.Dirty && room != OwnerRoom)
            .OrderByDescending(HasSetFor)
            .ThenByDescending(room => room.Number == Cleaner.FirstRoom)
            .ThenBy(DirtySince)
            .FirstOrDefault();

        // Very old saves don't say who was in the room. Then it comes last.
        private long DirtySince(Room room) => stays.FindLast(stay => stay.roomNumber == room.Number)?.leftAt ?? long.MaxValue;

        /// <summary>With one room there is no order to choose.</summary>
        public bool CanChooseCleanersOrder => rooms.Count(room => room.IsBuilt) > 1;

        /// <summary>
        /// The room Sari cleans first from now on, or 0 to let her choose. If that room is dirty she goes there at once,
        /// and what she did in the other room stays done.
        /// </summary>
        public bool PutRoomFirst(int roomNumber)
        {
            if (roomNumber < 0 || roomNumber > rooms.Count || (roomNumber > 0 && !rooms[roomNumber - 1].IsBuilt)) return false;
            Cleaner.FirstRoom = roomNumber;
            if (IsCleanerCleaning && roomNumber > 0 && roomNumber != Cleaner.RoomNumber)
            {
                Room first = rooms[roomNumber - 1];
                if (first.State == RoomState.Dirty && first != OwnerRoom && HasSetFor(first) && CanCleanerFinish(first)) TakeOver(first, Worker.Sari);
            }
            return Done();
        }

        /// <summary>True if the player can leave a dirty room to her today.</summary>
        public bool WillCleanerClean
        {
            get
            {
                if (IsCleanerCleaning) return true;
                Room next = NextRoomForCleaner;
                if (next == null ? !HasCleaningSupplies : !HasSetFor(next)) return false;
                if (IsCleanerAtWork && CanCleanerFinish(next)) return true;
                return Cleaner.IsHired && Clock.MinuteOfDay < Cleaner.StartsWork && Wallet.Balance >= values.CleanerWage;
            }
        }

        private bool CanCleanerFinish(Room room) => Clock.MinuteOfDay + Cleaner.WalkMinutes(Clock.Minute, (room ?? rooms[0]).Number) + CleanerMinutesLeft(room ?? rooms[0]) < Cleaner.EndsWork;

        /// <summary>The first day she would come if the player hired her now.</summary>
        public int CleanerStartDay => Clock.MinuteOfDay < Cleaner.StartsWork || Cleaner.PaidDay == Clock.Day ? Clock.Day : Clock.Day + 1;

        /// <summary>She comes every day from the next morning at 08.00, until the player ends it. Hiring itself costs nothing.</summary>
        public bool HireCleaner()
        {
            if (!CanHireCleaner) return false;
            Cleaner.IsHired = true;
            Cleaner.DeclinedDay = 0;
            return Done();
        }

        /// <summary>Not now. It costs nothing.</summary>
        public bool DeclineCleaner()
        {
            if (!IsCleanerLookingForWork) return false;
            Cleaner.DeclinedDay = Clock.Day;
            CleanerDeclined?.Invoke();
            return Done();
        }

        /// <summary>Ends the work. If today is already paid, she stays until the end of the day.</summary>
        public bool DismissCleaner()
        {
            if (!Cleaner.IsHired) return false;
            Cleaner.IsHired = false;
            Cleaner.DeclinedDay = Clock.Day;
            return Done();
        }

        /// <summary>What the hotel kept on an average day, without purchases, over the last few whole days.</summary>
        public long AverageDailyGain(int days)
        {
            int first = Math.Max(1, Clock.Day - days);
            if (first >= Clock.Day) return 0;
            var whole = Enumerable.Range(first, Clock.Day - first).Select(SummaryOf).ToList();
            return whole.Sum(day => day.Profit) / whole.Count;
        }

        private void LetCleanerWork()
        {
            if (Clock.MinuteOfDay == Cleaner.StartsWork && Cleaner.IsHired) StartCleanersDay();
            if (Clock.MinuteOfDay == Cleaner.EndsWork && Cleaner.PaidDay == Clock.Day)
            {
                Cleaner.RoomsLeft = HasCleaningSupplies ? 0 : rooms.Count(room => room.State == RoomState.Dirty);
                jobs.Find(job => job.IsBusy(Worker.Sari))?.Pause();
                Cleaner.LeaveRoom(Clock.Minute);
                if (WashForTheNight()) CleanerWashed?.Invoke();
                Done();
            }
            if (!IsCleanerAtWork) return;

            Job job = jobs.Find(item => item.IsBusy(Worker.Sari));
            if (job != null)
            {
                if (Clock.Minute == Cleaner.ArrivesAt) Done(); // The words at the door change.
                if (Clock.Minute <= Cleaner.ArrivesAt) return;
                job.Work(1.0 / values.MinutesPerSecond, CleaningSeconds(Worker.Sari, true));
                if (!job.IsDone) return;
                FinishCleaning(job);
            }
            Room next = NextRoomForCleaner;
            if (next == null || !CanCleanerFinish(next))
            {
                LetCleanerSweep();
                return;
            }
            if (!HasSetFor(next))
            {
                AskForStock();
                return;
            }
            TakeOver(next, Worker.Sari);
            Done();
        }

        private void StartCleanersDay()
        {
            if (Cleaner.PaidDay == Clock.Day) return;
            if (Wallet.TrySpend(values.CleanerWage, TransactionKind.Wage)) Cleaner.StartDay(Clock.Day);
            else
            {
                Cleaner.AbsentDay = Clock.Day;
                IsSkipping = false;
                CleanerStayedHome?.Invoke();
            }
            Done();
        }

        private void AskForStock()
        {
            if (Cleaner.AskedDay == Clock.Day) return;
            Cleaner.AskedDay = Clock.Day;
            IsSkipping = false;
            CleanerNeedsStock?.Invoke();
            Done();
        }

        // Guests

        /// <summary>Guests come one at a time, and only when a room is ready for them.</summary>
        public bool CanGuestArrive =>
            IsOpen
            && rooms.Any(room => room.State == RoomState.Ready && !IsKeptForBooking(room))
            && IsReceptionFree;

        /// <summary>Returns the new guest, or null if nobody can come now.</summary>
        public Guest GuestArrives()
        {
            bool isBooked = IsBookedGuestDue;
            if (!isBooked && !CanGuestArrive) return null;
            Guest guest = isBooked ? NewBookedGuest() : ReturningGuest() ?? NewGuest();
            guest.ArrivedAt = Clock.Minute;
            if (!isBooked) guestDueAt = -1; // Someone else who is due comes after the booked guest.
            guests.Add(guest);
            Done();
            return guest;
        }

        private Guest NewGuest()
        {
            if (DoOfficesSendGuests && random() < values.OfficeGuestChance) return NewOfficeGuest();
            // The first guest is always easy.
            var guest = new Guest(HadPayingGuest && random() < values.BargainChance, RatingEffect == RatingEffect.Fewer) { Number = (int)(random() * 1000) };
            // Nobody asks for a fan before the player can buy one.
            bool canHaveFan = values.FanWishChance > 0 && rooms.Any(room => room.HasBetterMattress);
            if (canHaveFan && !guest.Bargains && random() < values.FanWishChance) guest.Wishes = Facilities.Fan;
            PlanVisit(guest);
            return guest;
        }

        /// <summary>
        /// Sometimes an earlier guest comes instead of a new one, or null. Only a guest whose last stay went well comes back,
        /// and nothing else happens to the others. What they remember is in that stay, so nothing extra is saved.
        /// </summary>
        private Guest ReturningGuest()
        {
            if (values.ReturnChance <= 0) return null;
            var happy = stays.Where(stay => stay.stars >= HappyStars
                && Clock.Day - GameClock.DayOf(stay.leftAt) >= values.FewestDaysAway
                && Clock.Day - GameClock.DayOf(stay.leftAt) <= values.MostDaysAway
                && IsLastStay(stay)
                && !(HasBookedGuest && Booking.guestNumber == stay.guestNumber)).ToList(); // They come on their own day.
            if (happy.Count == 0 || random() >= values.ReturnChance) return null;

            Stay last = happy[(int)(random() * happy.Count)];
            bool isTimeForMother = rooms[1].IsBuilt && !last.withMother
                && !stays.Any(stay => stay.withMother && Clock.Day - GameClock.DayOf(stay.paidAt) < values.DaysBetweenMothers);
            var guest = new Guest(false) { Number = last.guestNumber, LastStay = last, BringsMother = isTimeForMother };
            guest.Tolerance = ChooseTolerance();
            return guest;
        }

        /// <summary>Gives a new guest the next number that fits. False for someone who has been here or booked, because their name is known.</summary>
        public bool Rename(Guest guest, Func<int, bool> fits)
        {
            const int numbers = 1000;
            if (guest.LastStay != null || guest.IsBooked) return false;
            for (int i = 0; i < numbers; i++)
            {
                int number = (guest.Number + i) % numbers;
                if (!fits(number)) continue;
                guest.Number = number;
                return true;
            }
            return false;
        }

        private bool IsLastStay(Stay stay) => !stays.Any(other => other.number > stay.number && other.guestNumber == stay.guestNumber);

        /// <summary>A returning guest agrees to the normal price without asking anything.</summary>
        public bool WelcomeBack()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.LastStay == null || guest.HasAgreed) return false;
            guest.HasAgreed = true;
            return Done();
        }

        /// <summary>True if the guest at the table brings their mother while no room near the toilet is free.</summary>
        public bool IsMothersRoomMissing =>
            GuestAtTable != null && GuestAtTable.BringsMother
            && !RoomsFor(GuestAtTable).Any(HasToiletNear);

        /// <summary>A discount because something is missing. Then the guest doesn't complain about it.</summary>
        public bool SetWishDiscount(bool given)
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.Wishes == Facilities.None || !guest.HasAgreed) return false;
            guest.PriceChange = given ? -values.DiscountAmount : 0;
            return Done();
        }

        /// <summary>A discount because the mother has to walk to the toilet. Then nobody minds the other room.</summary>
        public bool SetMothersDiscount(bool given)
        {
            Guest guest = GuestAtTable;
            if (guest == null || !guest.BringsMother || !guest.HasAgreed) return false;
            guest.PriceChange = given ? -values.DiscountAmount : 0;
            return Done();
        }

        public bool GuestReachesTable(Guest guest)
        {
            if (!Move(guest, GuestState.Arriving, GuestState.AtTable)) return false;
            GuestCameToTable?.Invoke();
            return true;
        }

        /// <summary>Answers a guest who only asked a question. They always agree to the normal price.</summary>
        public bool AnswerQuestion()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.Bargains || guest.HasAgreed) return false;
            guest.HasAgreed = true;
            return Done();
        }

        /// <summary>Answers a guest who bargains. Afterwards the guest has either agreed or is leaving.</summary>
        public bool AnswerBargain(BargainAnswer answer)
        {
            Guest guest = GuestAtTable;
            if (guest == null || !guest.Bargains || guest.HasAgreed) return false;

            double stayChance = 1;
            if (answer == BargainAnswer.GiveDiscount)
            {
                guest.PriceChange = -DiscountAmount;
            }
            else
            {
                stayChance = guest.MindsRating ? values.PoorRatingStayChance : values.KeepPriceStayChance;
            }

            if (random() < stayChance) guest.HasAgreed = true;
            else SendAway(guest, MissedReason.Price);
            return Done();
        }

        /// <summary>Gives the guest at the table a room. The player can still change it before payment.</summary>
        public bool AssignRoom(Room room)
        {
            Guest guest = GuestAtTable;
            if (guest == null || !guest.HasAgreed || !IsFreeFor(guest, room)) return false;
            if (guest.Room != null) guest.Room.State = RoomState.Ready;
            guest.Room = room;
            room.State = RoomState.Reserved;
            return Done();
        }

        private int NextStayNumber => stays.Count == 0 ? 1 : stays[stays.Count - 1].number + 1;

        /// <summary>What the guest at the table will pay.</summary>
        public long AmountDue(Guest guest) => PriceFor(guest, guest.Room);

        /// <summary>What this guest pays for a room, with the discount or extra they agreed to.</summary>
        public long PriceFor(Guest guest, Room room) => PriceForStay(RoomPrice(room), guest.Length) + PriceChangeFor(guest, room);

        // A discount for something that is missing only counts in a room where it is missing.
        private long PriceChangeFor(Guest guest, Room room)
        {
            if (guest.IsBooked) return PriceChangeForBooking(room);
            bool nothingMissing = (guest.BringsMother && HasToiletNear(room)) || (guest.Wishes != Facilities.None && MissingFor(guest, room) == Facilities.None);
            long change = nothingMissing ? (guest.IsFromOffice ? values.OfficeExtra : 0) : guest.PriceChange;
            if (guest.PaysUsualPrice && room.PriceChange > 0) change += PriceForStay(UsualPrice(room), guest.Length) - PriceForStay(RoomPrice(room), guest.Length);
            return change;
        }

        public bool CollectPayment()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.Room == null) return false;
            if (!guest.IsBooked && IsHeld(guest.Room) && !LeavesInTime(guest.Length))
            {
                // The night went by at the table, so this guest would now still be there when the booked one comes.
                guest.Room.State = RoomState.Ready;
                guest.Room = null;
                Done();
                return false;
            }

            long amount = AmountDue(guest);
            int number = NextStayNumber;
            if (!Wallet.TryEarn(amount, TransactionKind.RoomPayment, guest.Room.Number, number)) return false;
            guest.Stay = new Stay
            {
                number = number,
                roomNumber = guest.Room.Number,
                guestNumber = guest.Number,
                arrivedAt = guest.ArrivedAt,
                paidAt = Clock.Minute,
                checkOutAt = ChooseCheckOut(!HadPayingGuest, guest.Length),
                extraPatience = PatienceFromDecor,
                length = guest.Length,
                roomPrice = PriceForStay(RoomPrice(guest.Room), guest.Length),
                aboveUsual = guest.PaysUsualPrice || guest.IsBooked ? 0 : guest.Room.PriceChange,
                missing = MissingFor(guest, guest.Room) & ~Facilities.Fan,
                priceChange = PriceChangeFor(guest, guest.Room),
                withMother = guest.BringsMother,
                wantedFan = guest.WantsFan,
                hadFan = HasWorkingFan(guest.Room),
                hadAc = guest.Room.HasAc,
                hadBetterMattress = guest.Room.HasBetterMattress,
                bed = guest.Room.Bed,
                hadOldSheets = guest.Room.HasOldSheets,
                hotelRooms = BuiltRooms,
                hotelStars = Stars,
                hadBathroom = guest.Room.Has(RoomExtras.Bathroom)
            };
            if (HadPayingGuest) PlanTowelRequest(guest.Stay);
            stays.Add(guest.Stay);
            if (guest.IsBooked) KeepBooking(guest.Stay);

            HadPayingGuest = true;
            guest.State = GuestState.WalkingToRoom;
            GuestPaid?.Invoke(amount);
            return Done();
        }

        private void PlanTowelRequest(Stay stay)
        {
            if (random() >= values.TowelChance) return;
            long askAt = Clock.Minute + EarliestTowel + (long)(random() * (LatestTowel - EarliestTowel));
            long today = GameClock.StartOfDay(Clock.Day);
            if (askAt < today + FirstArrival || askAt >= today + LastTowelRequest) return;
            stay.towelAskedAt = askAt;
            stay.towelDueAt = askAt + values.MinutesToBringTowel;
        }

        public bool GuestReachesRoom(Guest guest)
        {
            if (guest.State != GuestState.WalkingToRoom) return false;
            guest.Room.State = RoomState.Occupied;
            return Move(guest, GuestState.WalkingToRoom, GuestState.Staying);
        }

        public bool GuestFinishesStay(Guest guest)
        {
            if (guest.State != GuestState.Staying) return false;
            guest.Room.State = RoomState.Dirty;
            Stay stay = guest.Stay;
            stay.leftAt = Clock.Minute;
            GuestOpinion.Decide(stay, values, random, TipChanceFromDecor);
            Move(guest, GuestState.Staying, GuestState.Leaving);
            if (stay.tip > 0 && Wallet.TryEarn(stay.tip, TransactionKind.Tip, stay.roomNumber, stay.number))
            {
                TipGiven?.Invoke(stay);
                Done();
            }
            return true;
        }

        public bool GuestIsGone(Guest guest)
        {
            if (guest.State != GuestState.Leaving || !guests.Remove(guest)) return false;
            return Done();
        }

        private bool Move(Guest guest, GuestState from, GuestState to)
        {
            if (guest.State != from) return false;
            guest.State = to;
            return Done();
        }

        private bool Done()
        {
            Level = LevelNow;
            Changed?.Invoke();
            int level = Level;
            if (level > knownLevel)
            {
                knownLevel = level;
                if (level > 1) LevelReached?.Invoke(level);
            }
            AddApps();
            return true;
        }
    }
}
