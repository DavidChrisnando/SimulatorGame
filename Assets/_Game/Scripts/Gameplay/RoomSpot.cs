using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The place in front of a room's door, where the player builds, cleans and improves that room.</summary>
    public sealed class RoomSpot : ActionSpot
    {
        private const float CleanSeconds = 3f;
        private const float CleanSecondsWithoutStock = 6f;

        [SerializeField] private int roomNumber;

        private HotelGame Game => director.Game;
        private Room Room => Game.Rooms[roomNumber - 1];
        private bool LacksStock => Game.UsesStock && !Game.Stock.HasSet;
        private bool NeedsTowel => Game.IsWaitingForTowel(Game.GuestIn(Room));

        /// <summary>The room, while its bed can be made with the mini-game. Otherwise null.</summary>
        public Room RoomToTidy => Game.CanTidySheet(Room) ? Room : null;

        public override string ActionLabel
        {
            get
            {
                if (Game.IsForSale(Room)) return director.Texts.Get("action.build");
                if (Room.State == RoomState.Dirty) return director.Texts.Get("action.clean");
                if (NeedsTowel) return director.Texts.Get("action.towel");
                return Game.IsMattressForSale(Room) ? director.Texts.Get("action.mattress") : "";
            }
        }

        public override bool CanAct
        {
            get
            {
                if (Game.IsForSale(Room)) return Game.CanBuild(Room);
                return Room.State == RoomState.Dirty || NeedsTowel || Game.CanBuyMattress(Room);
            }
        }

        public override bool IsPurchase => Game.IsForSale(Room) || (!NeedsTowel && Game.IsMattressForSale(Room));

        public override float HoldSeconds => Room.State != RoomState.Dirty ? 0f : LacksStock ? CleanSecondsWithoutStock : CleanSeconds;

        public override void Act()
        {
            if (Game.IsForSale(Room)) director.Build(Room);
            else if (Room.State == RoomState.Dirty) Game.CleanRoom(Room);
            else if (NeedsTowel) Game.BringTowel(Room);
            else Game.BuyMattress(Room);
        }

        public override string InfoTitle
        {
            get
            {
                bool nothingToShow = Room.State == RoomState.NotBuilt && !Game.IsForSale(Room);
                return nothingToShow ? "" : director.Texts.Get("room.name", roomNumber);
            }
        }

        public override string InfoBody
        {
            get
            {
                switch (Room.State)
                {
                    case RoomState.NotBuilt: return BuildOffer();
                    case RoomState.Building: return director.Texts.Get("room.building");
                    case RoomState.Dirty when Game.IsCleanerCleaning && Game.Cleaner.RoomNumber == roomNumber:
                        return director.Texts.Get("room.sari", GameClock.FormatTime(Game.Cleaner.DoneAt));
                    case RoomState.Dirty: return director.Texts.Get(LacksStock ? "room.hold_no_stock" : "room.hold");
                    case RoomState.Ready:
                        string price = Rupiah.Format(Game.RoomPrice(Room));
                        return Room.HasBetterMattress
                            ? director.Texts.Get("room.best", price)
                            : Offer("room.offer", "room.offer_short", Game.MattressCost, price);
                    default: return TakenWords();
                }
            }
        }

        private string BuildOffer()
        {
            int stages = Game.StageCount(Room);
            string offer = Offer("room.empty", "room.empty_short", Game.BuildCost(Room));
            return stages == 1 ? offer : director.Texts.Get("room.stage", Room.StagesPaid + 1, stages, director.Texts.Get("stage." + (Room.StagesPaid + 1))) + "\n" + offer;
        }

        private string TakenWords()
        {
            Guest guest = Game.GuestIn(Room);
            if (guest == null) return director.Texts.Get("room.taken");
            string name = director.Texts.GuestName(guest.Number);
            return NeedsTowel
                ? director.Texts.Get("room.towel", name, GameClock.FormatTime(guest.Stay.towelDueAt))
                : director.Texts.Get("room.taken_by", name, GameClock.FormatTime(guest.Stay.checkOutAt));
        }

        /// <summary>Words for something for sale. The "short" version also says how much money is missing.</summary>
        private string Offer(string id, string shortId, long cost, string roomPrice = null)
        {
            long missing = cost - Game.Wallet.Balance;
            string costText = Rupiah.Format(cost);
            string missingText = Rupiah.Format(missing);
            if (roomPrice != null)
            {
                return missing > 0
                    ? director.Texts.Get(shortId, roomPrice, costText, missingText)
                    : director.Texts.Get(id, roomPrice, costText);
            }
            return missing > 0 ? director.Texts.Get(shortId, costText, missingText) : director.Texts.Get(id, costText);
        }
    }
}
