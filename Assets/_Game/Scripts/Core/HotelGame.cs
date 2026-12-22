using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// The rules of version 0.1, from buying the plot to running two rooms.
    /// Actions return true if they were allowed, or false if they changed nothing.
    /// </summary>
    public sealed class HotelGame
    {
        private const int RoomCount = 2;

        // Guests arrive between these times, and leave in the morning.
        private const int FirstArrival = 8 * 60;
        private const int LastArrival = 21 * 60;
        private const int FirstCheckOut = 7 * 60;
        private const int LastCheckOut = 10 * 60;

        // Guests ask for a towel this many minutes after paying, and never at night.
        private const int EarliestTowel = 30;
        private const int LatestTowel = 150;
        private const int LastTowelRequest = 22 * 60;

        private const int ReviewsInRating = 20;

        private readonly EconomyValues values;
        private readonly Func<double> random;
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Guest> guests = new List<Guest>();
        private readonly List<Stay> stays = new List<Stay>();

        private double partOfMinute;
        private long guestDueAt = -1;

        public Wallet Wallet { get; }
        public GameClock Clock { get; }
        public bool OwnsPlot { get; private set; }
        public bool IsOpen { get; private set; }

        /// <summary>True once the first guest has paid.</summary>
        public bool HadPayingGuest { get; private set; }

        /// <summary>What the player still owes for the plot.</summary>
        public long LandDebt { get; private set; }
        public long LandPaid => OwnsPlot ? values.PlotPrice - LandDebt : 0;

        public IReadOnlyList<Room> Rooms => rooms;
        public IReadOnlyList<Guest> Guests => guests;

        /// <summary>Every paid stay, the oldest first.</summary>
        public IReadOnlyList<Stay> Stays => stays;
        public long PlotPrice => values.PlotPrice;
        public long DownPayment => values.DownPayment;
        public int InstalmentPercent => values.InstalmentPercent;
        public long MattressCost => values.MattressCost;
        public long DiscountAmount => values.DiscountAmount;

        /// <summary>The guest standing at the reception table, or null.</summary>
        public Guest GuestAtTable => guests.FirstOrDefault(guest => guest.State == GuestState.AtTable);

        /// <summary>Raised after every successful action, so the scene and the screen can update.</summary>
        public event Action Changed;

        /// <summary>A guest paid: the full amount, and the part of it that went to the land debt.</summary>
        public event Action<long, long> GuestPaid;

        /// <summary>A guest in a room asks for a towel.</summary>
        public event Action<Guest> TowelRequested;

        /// <summary>A guest left a tip.</summary>
        public event Action<Stay> TipGiven;

        /// <summary>It is midnight. Gives the day that ended, and true if the player was skipping the waiting.</summary>
        public event Action<DaySummary, bool> DayEnded;

        /// <param name="save">A saved game to continue, or null for a new game.</param>
        /// <param name="random">Returns a number from 0 up to 1. Tests pass their own to get a known result.</param>
        public HotelGame(EconomyValues values, Func<double> random, SaveData save = null)
        {
            this.values = values ?? throw new ArgumentNullException(nameof(values));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            for (int number = 1; number <= RoomCount; number++) rooms.Add(new Room(number));
            Clock = new GameClock(save == null ? GameClock.StartMinute : save.minute);
            if (save == null) Wallet = new Wallet(values.StartingCash, Clock);
            else if (save.transactions.Count == 0) Wallet = new Wallet(save.balance, Clock);
            else Wallet = new Wallet(save.transactions, Clock);
            if (save != null) Restore(save);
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
                ownsPlot = OwnsPlot,
                landDebt = LandDebt,
                isOpen = IsOpen,
                hadPayingGuest = HadPayingGuest
            };
            foreach (Room room in rooms)
            {
                save.rooms.Add(new RoomSave { state = StateToSave(room), hasBetterMattress = room.HasBetterMattress });
            }
            save.transactions.AddRange(Wallet.Transactions);
            save.stays.AddRange(stays.Select(stay => stay.Copy()));
            return save;
        }

        private RoomState StateToSave(Room room)
        {
            if (room.State == RoomState.Building) return RoomState.Ready; // It is already paid for.
            if (room.State != RoomState.Reserved) return room.State;
            return guests.Any(guest => guest.Room == room && guest.HasPaid) ? RoomState.Occupied : RoomState.Ready;
        }

        private void Restore(SaveData save)
        {
            OwnsPlot = save.ownsPlot;
            LandDebt = save.landDebt;
            IsOpen = save.isOpen;
            HadPayingGuest = save.hadPayingGuest;
            stays.AddRange(save.stays.Select(stay => stay.Copy()));
            for (int i = 0; i < rooms.Count && i < save.rooms.Count; i++)
            {
                rooms[i].State = save.rooms[i].state;
                rooms[i].HasBetterMattress = save.rooms[i].hasBetterMattress;
                if (rooms[i].State == RoomState.Occupied) guests.Add(RestoreGuest(rooms[i], save));
            }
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
            && !rooms.Any(room => room.State == RoomState.Building)
            && guests.All(guest => guest.State == GuestState.Staying || guest.State == GuestState.Leaving)
            && !guests.Any(guest => IsWaitingForTowel(guest) && Clock.Minute <= guest.Stay.towelDueAt)
            && (guests.Any(guest => guest.State == GuestState.Staying) || rooms.Any(room => room.State == RoomState.Ready));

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
                    IsSkipping = false;
                    GuestFinishesStay(guest);
                }
                else if (guest.Stay.towelAskedAt == Clock.Minute)
                {
                    IsSkipping = false;
                    TowelRequested?.Invoke(guest);
                    Done();
                }
                else if (IsWaitingForTowel(guest) && guest.Stay.towelDueAt + 1 == Clock.Minute)
                {
                    Done(); // Too late now, so the screen changes.
                }
            }

            if (!CanGuestArrive) guestDueAt = -1;
            else if (guestDueAt < 0) guestDueAt = Clock.Minute + values.MinutesBeforeGuestArrives;
            if (IsGuestDue) IsSkipping = false;

            if (Clock.MinuteOfDay != 0) return;
            bool wasSkipping = IsSkipping;
            IsSkipping = false;
            DayEnded?.Invoke(SummaryOf(Clock.Day - 1), wasSkipping);
            Done();
        }

        public DaySummary SummaryOf(int day) => new DaySummary(day, Wallet.Transactions, stays);

        /// <summary>True when it is time for the next guest to appear on the street.</summary>
        public bool IsGuestDue =>
            CanGuestArrive && guestDueAt >= 0 && Clock.Minute >= guestDueAt
            && Clock.MinuteOfDay >= FirstArrival && Clock.MinuteOfDay < LastArrival;

        /// <summary>The first guest only rests for a while, so a new player soon sees a whole visit. Others stay until the next morning.</summary>
        private long ChooseCheckOut(bool isFirstGuest)
        {
            if (isFirstGuest) return Clock.Minute + values.FirstStayMinutes;
            return GameClock.StartOfDay(Clock.Day + 1) + FirstCheckOut + (long)(random() * (LastCheckOut - FirstCheckOut));
        }

        /// <summary>Only for testing in the Editor.</summary>
        public void AddTestMoney(long amount)
        {
            Wallet.AddTestMoney(amount);
            Done();
        }

        // Land and rooms

        public bool CanBuyPlot => !OwnsPlot && Wallet.Balance >= values.DownPayment;

        /// <summary>Pays the down payment. The rest of the price becomes the land debt.</summary>
        public bool BuyPlot()
        {
            if (OwnsPlot || !Wallet.TrySpend(values.DownPayment, TransactionKind.DownPayment)) return false;
            OwnsPlot = true;
            LandDebt = values.PlotPrice - values.DownPayment;
            return Done();
        }

        public long BuildCost(Room room) => room.Number == 1 ? values.FirstRoomCost : values.SecondRoomCost;

        /// <summary>True if this room is for sale, even if the player can't pay for it yet.</summary>
        public bool IsForSale(Room room)
        {
            // Kamar 2 waits until the business is open, so the player can't run out of money before that.
            return room.State == RoomState.NotBuilt && (room.Number == 1 ? OwnsPlot : IsOpen);
        }

        public bool CanBuild(Room room) => IsForSale(room) && Wallet.Balance >= BuildCost(room);

        public bool StartBuilding(Room room)
        {
            if (!IsForSale(room) || !Wallet.TrySpend(BuildCost(room), TransactionKind.BuildRoom, room.Number)) return false;
            room.State = RoomState.Building;
            return Done();
        }

        public bool FinishBuilding(Room room)
        {
            if (room.State != RoomState.Building) return false;
            room.State = RoomState.Ready;
            return Done();
        }

        public bool CanOpenBusiness => !IsOpen && rooms[0].IsBuilt;

        public bool OpenBusiness()
        {
            if (!CanOpenBusiness) return false;
            IsOpen = true;
            return Done();
        }

        // Service during a stay

        /// <summary>The guest staying in this room, or null.</summary>
        public Guest GuestIn(Room room) => guests.FirstOrDefault(guest => guest.State == GuestState.Staying && guest.Room == room);

        /// <summary>True from the moment the guest asks until they get a towel or leave.</summary>
        public bool IsWaitingForTowel(Guest guest)
        {
            return guest != null && guest.State == GuestState.Staying
                && guest.Stay.Towel == TowelState.Waiting && Clock.Minute >= guest.Stay.towelAskedAt;
        }

        public bool BringTowel(Room room)
        {
            Guest guest = GuestIn(room);
            if (!IsWaitingForTowel(guest)) return false;
            guest.Stay.towelGivenAt = Clock.Minute;
            return Done();
        }

        // Reviews

        public int ReviewCount => stays.Count(stay => stay.stars > 0);

        /// <summary>The average of the last 20 reviews, or 0 without any.</summary>
        public double Rating
        {
            get
            {
                var latest = stays.Where(stay => stay.stars > 0).Reverse().Take(ReviewsInRating).ToList();
                return latest.Count == 0 ? 0 : latest.Average(stay => stay.stars);
            }
        }

        public long RoomPrice(Room room) => room.HasBetterMattress ? values.RoomPriceWithMattress : values.RoomPrice;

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

        public bool CleanRoom(Room room)
        {
            if (room.State != RoomState.Dirty) return false;
            room.State = RoomState.Ready;
            return Done();
        }

        // Guests

        /// <summary>Guests come one at a time, and only when a room is ready for them.</summary>
        public bool CanGuestArrive =>
            IsOpen
            && rooms.Any(room => room.State == RoomState.Ready)
            && !guests.Any(guest => guest.State == GuestState.Arriving || guest.State == GuestState.AtTable);

        /// <summary>Returns the new guest, or null if nobody can come now.</summary>
        public Guest GuestArrives()
        {
            if (!CanGuestArrive) return null;
            // The first guest is always easy.
            var guest = new Guest(HadPayingGuest && random() < values.BargainChance)
            {
                ArrivedAt = Clock.Minute,
                Number = (int)(random() * 1000)
            };
            guestDueAt = -1;
            guests.Add(guest);
            Done();
            return guest;
        }

        public bool GuestReachesTable(Guest guest) => Move(guest, GuestState.Arriving, GuestState.AtTable);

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
                guest.PriceChange = -values.DiscountAmount;
            }
            else if (answer == BargainAnswer.KeepPrice)
            {
                stayChance = values.KeepPriceStayChance;
            }
            else
            {
                stayChance = values.JokeStayChance;
                guest.PriceChange = values.JokeBonus;
            }

            if (random() < stayChance) guest.HasAgreed = true;
            else guest.State = GuestState.Leaving;
            return Done();
        }

        /// <summary>Gives the guest at the table a room. The player can still change it before payment.</summary>
        public bool AssignRoom(Room room)
        {
            Guest guest = GuestAtTable;
            if (guest == null || !guest.HasAgreed || room.State != RoomState.Ready) return false;
            if (guest.Room != null) guest.Room.State = RoomState.Ready;
            guest.Room = room;
            room.State = RoomState.Reserved;
            return Done();
        }

        private int NextStayNumber => stays.Count == 0 ? 1 : stays[stays.Count - 1].number + 1;

        /// <summary>What the guest at the table will pay.</summary>
        public long AmountDue(Guest guest) => RoomPrice(guest.Room) + guest.PriceChange;

        public bool CollectPayment()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.Room == null) return false;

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
                checkOutAt = ChooseCheckOut(!HadPayingGuest),
                roomPrice = RoomPrice(guest.Room),
                priceChange = guest.PriceChange,
                hadBetterMattress = guest.Room.HasBetterMattress
            };
            if (HadPayingGuest) PlanTowelRequest(guest.Stay);
            stays.Add(guest.Stay);

            long instalment = Math.Min(LandDebt, amount * values.InstalmentPercent / 100);
            if (instalment > 0)
            {
                Wallet.TrySpend(instalment, TransactionKind.Instalment, 0, number);
                LandDebt -= instalment;
            }
            HadPayingGuest = true;
            guest.State = GuestState.WalkingToRoom;
            GuestPaid?.Invoke(amount, instalment);
            return Done();
        }

        private void PlanTowelRequest(Stay stay)
        {
            if (random() >= values.TowelChance) return;
            long askAt = Clock.Minute + EarliestTowel + (long)(random() * (LatestTowel - EarliestTowel));
            if (askAt >= GameClock.StartOfDay(Clock.Day) + LastTowelRequest) return;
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
            GuestOpinion.Decide(stay, values, random);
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
            Changed?.Invoke();
            return true;
        }
    }
}
