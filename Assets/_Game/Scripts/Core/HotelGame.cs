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

        private readonly EconomyValues values;
        private readonly Func<double> random;
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Guest> guests = new List<Guest>();

        public Wallet Wallet { get; }
        public bool OwnsPlot { get; private set; }
        public bool IsOpen { get; private set; }

        /// <summary>True once the first guest has paid.</summary>
        public bool HadPayingGuest { get; private set; }

        /// <summary>What the player still owes for the plot.</summary>
        public long LandDebt { get; private set; }
        public long LandPaid => OwnsPlot ? values.PlotPrice - LandDebt : 0;

        public IReadOnlyList<Room> Rooms => rooms;
        public IReadOnlyList<Guest> Guests => guests;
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

        /// <param name="save">A saved game to continue, or null for a new game.</param>
        /// <param name="random">Returns a number from 0 up to 1. Tests pass their own to get a known result.</param>
        public HotelGame(EconomyValues values, Func<double> random, SaveData save = null)
        {
            this.values = values ?? throw new ArgumentNullException(nameof(values));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            for (int number = 1; number <= RoomCount; number++) rooms.Add(new Room(number));
            Wallet = save == null ? new Wallet(values.StartingCash) : new Wallet(save.balance, "Saved game");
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
            for (int i = 0; i < rooms.Count && i < save.rooms.Count; i++)
            {
                rooms[i].State = save.rooms[i].state;
                rooms[i].HasBetterMattress = save.rooms[i].hasBetterMattress;
                if (rooms[i].State == RoomState.Occupied)
                {
                    guests.Add(new Guest(false) { State = GuestState.Staying, HasAgreed = true, Room = rooms[i] });
                }
            }
        }

        // Land and rooms

        public bool CanBuyPlot => !OwnsPlot && Wallet.Balance >= values.DownPayment;

        /// <summary>Pays the down payment. The rest of the price becomes the land debt.</summary>
        public bool BuyPlot()
        {
            if (OwnsPlot || !Wallet.TrySpend(values.DownPayment, "Down payment for the plot")) return false;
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
            if (!IsForSale(room) || !Wallet.TrySpend(BuildCost(room), "Build room " + room.Number)) return false;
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

        public long RoomPrice(Room room) => room.HasBetterMattress ? values.RoomPriceWithMattress : values.RoomPrice;

        /// <summary>True if the mattress can be replaced now, even if the player can't pay for it yet.</summary>
        public bool IsMattressForSale(Room room)
        {
            return IsOpen && !room.HasBetterMattress && (room.State == RoomState.Ready || room.State == RoomState.Dirty);
        }

        public bool CanBuyMattress(Room room) => IsMattressForSale(room) && Wallet.Balance >= values.MattressCost;

        public bool BuyMattress(Room room)
        {
            if (!IsMattressForSale(room) || !Wallet.TrySpend(values.MattressCost, "Mattress room " + room.Number)) return false;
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
            var guest = new Guest(HadPayingGuest && random() < values.BargainChance);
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

        /// <summary>What the guest at the table will pay.</summary>
        public long AmountDue(Guest guest) => RoomPrice(guest.Room) + guest.PriceChange;

        public bool CollectPayment()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.Room == null) return false;

            long amount = AmountDue(guest);
            long instalment = Math.Min(LandDebt, amount * values.InstalmentPercent / 100);
            Wallet.Earn(amount, "Guest in room " + guest.Room.Number);
            if (instalment > 0)
            {
                Wallet.TrySpend(instalment, "Land instalment");
                LandDebt -= instalment;
            }
            HadPayingGuest = true;
            guest.State = GuestState.WalkingToRoom;
            GuestPaid?.Invoke(amount, instalment);
            return Done();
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
            return Move(guest, GuestState.Staying, GuestState.Leaving);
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
