using System;

namespace HotelJuragan.Core
{
    public enum RoomState { Ready, Reserved, Occupied, Dirty }

    public enum GuestState { Gone, Arriving, WaitingAtReception, WalkingToRoom, Staying, CheckingOut }

    /// <summary>
    /// The rules of the prototype: one room, one guest at a time and one upgrade.
    /// Each action returns true if it was allowed, or false if it changed nothing.
    /// </summary>
    public sealed class HotelGame
    {
        private readonly EconomyValues values;

        public Wallet Wallet { get; }
        public RoomState Room { get; private set; } = RoomState.Ready;
        public GuestState Guest { get; private set; } = GuestState.Gone;
        public bool UpgradeOwned { get; private set; }

        /// <summary>True once a guest who is checking out has walked back to the desk.</summary>
        public bool GuestReadyToCheckOut { get; private set; }

        public long RoomPrice => UpgradeOwned ? values.RoomPriceAfterUpgrade : values.RoomPrice;
        public long UpgradeCost => values.UpgradeCost;
        public long RoomPriceAfterUpgrade => values.RoomPriceAfterUpgrade;

        public bool CanAcceptBooking => Guest == GuestState.WaitingAtReception && Room == RoomState.Ready;
        public bool CanBuyUpgrade => !UpgradeOwned && Wallet.Balance >= values.UpgradeCost;

        /// <summary>Raised after every successful action, so the scene and the screen can update.</summary>
        public event Action Changed;

        public HotelGame(EconomyValues values)
        {
            this.values = values ?? throw new ArgumentNullException(nameof(values));
            Wallet = new Wallet(values.StartingCash);
        }

        // Things the guest does

        public bool GuestArrives()
        {
            if (Guest != GuestState.Gone) return false;
            Guest = GuestState.Arriving;
            return Done();
        }

        public bool GuestReachesReception()
        {
            if (Guest == GuestState.Arriving) Guest = GuestState.WaitingAtReception;
            else if (Guest == GuestState.CheckingOut && !GuestReadyToCheckOut) GuestReadyToCheckOut = true;
            else return false;
            return Done();
        }

        public bool GuestReachesRoom()
        {
            if (Guest != GuestState.WalkingToRoom) return false;
            Guest = GuestState.Staying;
            Room = RoomState.Occupied;
            return Done();
        }

        public bool GuestFinishesStay()
        {
            if (Guest != GuestState.Staying) return false;
            Guest = GuestState.CheckingOut;
            return Done();
        }

        // Things the player does

        public bool AcceptBooking()
        {
            if (!CanAcceptBooking) return false;
            Wallet.Earn(RoomPrice, "Room payment");
            Room = RoomState.Reserved;
            Guest = GuestState.WalkingToRoom;
            return Done();
        }

        public bool RejectBooking()
        {
            if (Guest != GuestState.WaitingAtReception) return false;
            Guest = GuestState.Gone;
            return Done();
        }

        public bool CompleteCheckout()
        {
            if (!GuestReadyToCheckOut) return false;
            GuestReadyToCheckOut = false;
            Guest = GuestState.Gone;
            Room = RoomState.Dirty;
            return Done();
        }

        public bool CleanRoom()
        {
            if (Room != RoomState.Dirty) return false;
            Room = RoomState.Ready;
            return Done();
        }

        public bool BuyUpgrade()
        {
            if (UpgradeOwned || !Wallet.TrySpend(values.UpgradeCost, "Upgrade: new fan")) return false;
            UpgradeOwned = true;
            return Done();
        }

        private bool Done()
        {
            Changed?.Invoke();
            return true;
        }
    }
}
