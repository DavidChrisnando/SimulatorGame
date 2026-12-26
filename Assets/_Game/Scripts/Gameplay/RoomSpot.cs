using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The place in front of a room's door, where the player builds, cleans and improves that room.</summary>
    public sealed class RoomSpot : ActionSpot
    {
        [SerializeField] private int roomNumber;

        private string cleaningWords = "";
        private string cleaningId;
        private int cleaningSeconds;
        private RoomGuest inside;
        private RoomSweeping sweeping; // The owner is inside, or null.
        private Vector3 cameFrom;

        private void Awake() => inside = GetComponentInParent<RoomGuest>();

        // While the owner cleans here, the body goes inside with the broom. It comes out by itself, or at once when the player walks.
        private void Update()
        {
            OwnerController owner = director.Owner;
            bool cleans = IsOwnerWorkingHere && !Game.IsOwnerRepairing;
            if (sweeping == null)
            {
                if (!cleans || owner.IsSettled || owner.IsWalking) return;
                cameFrom = owner.transform.position;
                owner.Settle(cameFrom, owner.transform.rotation, cameFrom);
                sweeping = new RoomSweeping(owner.transform, transform.parent);
            }
            if (owner.IsSettled)
            {
                if (cleans)
                {
                    sweeping.Work();
                    return;
                }
                if (!sweeping.Leave(cameFrom)) return;
                owner.StandUp();
            }
            sweeping.StopSweeping();
            sweeping = null;
        }

        private HotelGame Game => director.Game;
        public Room Room => Game.Rooms[roomNumber - 1];
        private Job Work => Game.JobIn(Room);
        // Sari already has the job while she still walks to the door.
        private bool IsHalfClean => Work != null && Work.done > 0;
        private bool LacksStock => Game.UsesStock && !Game.Stock.HasSet && (Work == null || !Work.hasSet);
        /// <summary>A dirty room is cleaned first, and a guest gets the towel first, because that takes only a moment.</summary>
        private bool NeedsRepair => Room.State != RoomState.Dirty && !NeedsTowel && Game.CanRepairFan(Room);

        private bool NeedsTowel => Game.IsWaitingForTowel(Game.GuestIn(Room));

        private bool NeedsSheet => Game.CanTidySheet(Room);

        /// <summary>The room, while its bed waits for a sheet. Otherwise null.</summary>
        public Room RoomToTidy => NeedsSheet ? Room : null;

        /// <summary>The room, while its fan or AC can be repaired with the mini-game. Otherwise null.</summary>
        public Room RoomToRepair => NeedsRepair ? Room : null;

        public override string ActionLabel
        {
            get
            {
                if (Game.IsForSale(Room)) return director.Texts.Get("action.build");
                if (NeedsSheet) return director.Texts.Get("action.sheet");
                if (IsOwnerWorkingHere || Room.State == RoomState.Dirty) return WorkLabel();
                if (NeedsTowel) return director.Texts.Get("action.towel");
                if (NeedsRepair) return director.Texts.Get("action.fan_check", director.Texts.Cooling(Room));
                if (Game.HasChoiceOfUpgrades(Room)) return director.Texts.Get("action.upgrade");
                if (Game.IsMattressForSale(Room)) return director.Texts.Get("action.mattress");
                if (Game.IsFanForSale(Room)) return director.Texts.Get("action.fan");
                if (Game.IsAcForSale(Room)) return director.Texts.Get("action.ac");
                if (Game.IsBathroomForSale(Room)) return director.Texts.Get("action.bathroom");
                if (!Game.IsBedForSale(Room)) return "";
                return director.Texts.Get(Room.Bed == RoomExtras.None ? "action.bed" : "action.modern");
            }
        }

        public override bool CanAct
        {
            get
            {
                if (Game.IsForSale(Room)) return Game.CanBuild(Room);
                if (IsOwnerWorkingHere) return false; // It goes on by itself, so there is nothing to press.
                if (Room.State != RoomState.Dirty && NeedsTowel) return Game.HasTowelForGuest;
                return Room.State == RoomState.Dirty || NeedsRepair || Game.CanBuyMattress(Room) || Game.CanBuyFan(Room)
                    || Game.CanBuyAc(Room) || Game.CanBuyBathroom(Room) || Game.CanBuyBed(Room) || Game.HasChoiceOfUpgrades(Room);
            }
        }

        // A dirty room can also be improved, but its button cleans, and cleaning never asks twice. A choice opens a panel first.
        public override bool IsPurchase => Game.IsForSale(Room)
            || (Room.State != RoomState.Dirty && !NeedsTowel && !NeedsRepair && !Game.HasChoiceOfUpgrades(Room)
                && (Game.IsMattressForSale(Room) || Game.IsFanForSale(Room) || Game.IsAcForSale(Room) || Game.IsBathroomForSale(Room) || Game.IsBedForSale(Room)));

        public override bool IsOwnerWorkingHere => Game.OwnerRoom == Room;
        public override float WorkProgress => IsOwnerWorkingHere ? (float)Game.OwnerProgress : 0f;
        public override void StopWork() => Game.PauseOwnerWork();

        public override void Act()
        {
            if (Game.IsForSale(Room)) director.Build(Room);
            else if (NeedsSheet) director.MakeBed();
            else if (Room.State == RoomState.Dirty) Game.StartCleaning(Room);
            else if (NeedsTowel) Game.BringTowel(Room);
            else if (NeedsRepair) director.CheckFan(Room);
            else if (Game.HasChoiceOfUpgrades(Room)) director.ChooseUpgrade(Room);
            else if (Game.IsMattressForSale(Room)) Game.BuyMattress(Room);
            else if (Game.IsFanForSale(Room)) Game.BuyFan(Room);
            else if (Game.IsAcForSale(Room)) Game.BuyAc(Room);
            else if (Game.IsBathroomForSale(Room)) Game.Buy(Room, UpgradeKind.Bathroom);
            else Game.BuyBed(Room);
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
                if (IsOwnerWorkingHere && Game.IsOwnerRepairing) return director.Texts.Get("room.repairing", director.Texts.ItsCooling(Room));
                if (Game.IsFanBroken(Room) && Room.State != RoomState.Dirty && !NeedsTowel) return BrokenFanWords();
                switch (Room.State)
                {
                    case RoomState.NotBuilt: return BuildOffer();
                    case RoomState.Building: return director.Texts.Get("room.building");
                    case RoomState.Dirty when Game.IsCleanerCleaning && Game.Cleaner.RoomNumber == roomNumber:
                        return director.Texts.Get(Game.IsCleanerOnTheWay ? "room.sari_coming" : "room.sari", GameClock.FormatTime(Game.CleanerDoneAt));
                    case RoomState.Dirty when NeedsSheet: return director.Texts.Get("room.needs_sheet");
                    case RoomState.Dirty when IsOwnerWorkingHere: return director.Texts.Get("room.cleaning");
                    case RoomState.Dirty when LacksStock: return director.Texts.Get("room.dirty_no_stock");
                    case RoomState.Dirty when IsHalfClean: return director.Texts.Get("room.half_clean", (int)(Work.done * 100));
                    case RoomState.Dirty: return director.Texts.Get("room.dirty");
                    case RoomState.Ready when Game.IsKeptForBooking(Room) && !IsPurchase:
                        return director.Texts.Get("booking.room", GameClock.FormatTime(Game.BookedArrival));
                    case RoomState.Ready:
                        string price = Rupiah.Format(Game.RoomPrice(Room));
                        if (Game.HasChoiceOfUpgrades(Room)) return director.Texts.Get("room.upgrades", price);
                        if (Room.HasFan && Game.IsBathroomForSale(Room)) return Offer("room.bathroom_offer", "room.bathroom_offer_short", Game.BathroomCost, price);
                        if (Game.IsAcForSale(Room)) return Offer("room.ac_offer", "room.ac_offer_short", Game.AcCost, price);
                        if (Game.IsBedForSale(Room))
                        {
                            bool isSpringBed = Room.Bed == RoomExtras.None;
                            return Offer(isSpringBed ? "room.spring_offer" : "room.premium_offer", isSpringBed ? "room.spring_offer_short" : "room.premium_offer_short", Game.BedCost(Room), price);
                        }
                        if (Room.HasFan) return director.Texts.Get(Room.Has(RoomExtras.Bathroom) ? "room.has_bathroom" : "room.has_cooling", price, director.Texts.Bed(Room), director.Texts.Cooling(Room));
                        if (Game.IsFanForSale(Room)) return Offer("room.fan_offer", "room.fan_offer_short", Game.FanCost, price);
                        return Room.HasBetterMattress
                            ? director.Texts.Get("room.best", price)
                            : Offer("room.offer", "room.offer_short", Game.MattressCost, price);
                    default: return TakenWords();
                }
            }
        }

        /// <summary>What the button does and how many seconds it takes. It is asked for in every frame, so it only makes new words when they change.</summary>
        private string WorkLabel()
        {
            string id = IsOwnerWorkingHere ? (Game.IsOwnerRepairing ? "action.repairing" : "action.cleaning") : IsHalfClean ? "action.clean_on" : "action.clean_room";
            int seconds = Mathf.CeilToInt((float)(IsOwnerWorkingHere ? Game.OwnerSecondsLeft : Game.CleaningSecondsLeft(Room)) - 0.001f);
            if (id == cleaningId && seconds == cleaningSeconds) return cleaningWords;
            cleaningId = id;
            cleaningSeconds = seconds;
            cleaningWords = director.Texts.Get(id, seconds);
            return cleaningWords;
        }

        private string BrokenFanWords()
        {
            string its = director.Texts.ItsCooling(Room);
            if (Game.Fans.TechnicianDoneAt > 0) return director.Texts.Get("room.technician", GameClock.FormatTime(Game.Fans.TechnicianDoneAt), its);
            string dueAt = GameClock.FormatTime(Game.Fans.DueAt);
            double done = Game.RepairProgress(Room);
            return done > 0
                ? director.Texts.Get("room.fan_half", (int)(done * 100), dueAt, its)
                : director.Texts.Get("room.fan_broken", dueAt, its);
        }

        private string BuildOffer()
        {
            int stages = Game.StageCount(Room);
            string offer = Offer("room.empty", "room.empty_short", Game.BuildCost(Room));
            if (stages == 1) return director.Texts.Get("room.first") + "\n" + offer;
            return director.Texts.Get("room.stage", Room.StagesPaid + 1, stages, director.Texts.StageName(Room)) + "\n" + offer;
        }

        private string TakenWords()
        {
            Guest guest = Game.GuestIn(Room);
            if (guest == null) return director.Texts.Get("room.taken");
            string name = director.Texts.GuestName(guest.Number);
            if (NeedsTowel && Game.WillStaffBringTowel(guest)) return director.Texts.Get("room.towel_staff", name);
            if (NeedsTowel) return director.Texts.Get(Game.HasTowelForGuest ? "room.towel" : "room.towel_fetch", name, GameClock.FormatTime(guest.Stay.towelDueAt));

            // So nobody wonders where a guest went.
            string where = inside.Outing != Outing.None ? "room.away." + (int)inside.Outing : inside.IsAsleep ? "room.asleep" : "room.taken_by";
            int lastDay = GameClock.DayOf(guest.Stay.checkOutAt);
            string time = GameClock.FormatTime(guest.Stay.checkOutAt);
            return director.Texts.Get(where, name) + "\n" + (lastDay > Game.Clock.Day + 1
                ? director.Texts.Get("room.check_out_day", director.Texts.DayName(lastDay), time)
                : director.Texts.Get("room.check_out", time));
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
