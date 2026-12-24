using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about troubles in the whole hotel. The player solves them with the phone, or has helpers who do.
    public sealed partial class HotelGame
    {
        // Helpers need a moment to notice, so the player sees what they do.
        private const int MinutesBeforeHelp = 10;
        private const int MinutesToRepairTrouble = 45;

        public Trouble Trouble { get; private set; }

        /// <summary>Something bothers the guests from now on. Gives the guest who says so.</summary>
        public event Action<Guest> TroubleStarted;

        /// <summary>It is over. Gives what it was, and the helper who took care of it, or null.</summary>
        public event Action<TroubleKind, HelperRole?> TroubleEnded;

        /// <summary>A guest was given another room. Gives the number of the old one.</summary>
        public event Action<Guest, int> GuestMoved;

        /// <summary>True while the player still has to decide something.</summary>
        public bool HasTroubleToSolve => Trouble.Kind != TroubleKind.None && Trouble.RepairedAt == 0;

        /// <summary>No helper can do it, or the one who tried couldn't.</summary>
        public bool DoesTroubleNeedOwner => HasTroubleToSolve
            && (HelperFor(Trouble.Kind) == null || (Trouble.Kind == TroubleKind.Noise ? Trouble.WasAskedForQuiet : Wallet.Balance < TroubleCost));

        public bool IsTroubleLate => Trouble.IsLate(Clock.Minute);

        /// <summary>What it costs to solve it now. The WiFi only needs to be switched off and on.</summary>
        public long TroubleCost =>
            Trouble.Kind == TroubleKind.Power ? values.Troubles.powerCost
            : Trouble.Kind == TroubleKind.Water ? values.Troubles.waterCost : 0;

        public bool CanSolveTrouble => HasTroubleToSolve && Trouble.Kind != TroubleKind.Noise && Wallet.Balance >= TroubleCost;

        /// <summary>Buys electricity or water, or starts the WiFi again.</summary>
        public bool SolveTrouble() => SolveTrouble(null);

        private bool SolveTrouble(HelperRole? helper)
        {
            if (!CanSolveTrouble) return false;
            long cost = TroubleCost;
            if (cost > 0 && !Wallet.TrySpend(cost, TransactionKind.Utilities)) return false;
            return EndTrouble(helper);
        }

        // Noise

        /// <summary>The guest who can't sleep, or null.</summary>
        public Guest DisturbedGuest => Trouble.Kind == TroubleKind.Noise ? GuestIn(rooms[Trouble.RoomNumber - 1]) : null;
        public Guest NoisyGuest => Trouble.Kind == TroubleKind.Noise ? GuestIn(rooms[Trouble.NoisyRoom - 1]) : null;

        public bool CanAskForQuiet => Trouble.Kind == TroubleKind.Noise && !Trouble.WasAskedForQuiet;

        /// <summary>Costs nothing, but not everybody listens. The player can only ask once. Returns true if it is quiet now.</summary>
        public bool AskForQuiet() => AskForQuiet(null);

        private bool AskForQuiet(HelperRole? helper)
        {
            if (!CanAskForQuiet) return false;
            // Someone who had a chat with the owner listens more easily.
            bool isFriendly = NoisyGuest != null && NoisyGuest.Stay.chattedAt > 0;
            if (isFriendly || random() < values.Troubles.quietChance) return EndTrouble(helper);
            Trouble.WasAskedForQuiet = true;
            Done();
            return false;
        }

        public long Refund => values.Troubles?.refund ?? 0;
        public bool CanGiveRefund => DisturbedGuest != null && Wallet.Balance >= Refund;

        /// <summary>The guest gets some money back, and then doesn't mind.</summary>
        public bool GiveRefund()
        {
            Guest guest = DisturbedGuest;
            if (!CanGiveRefund || !Wallet.TrySpend(Refund, TransactionKind.Refund, guest.Room.Number)) return false;
            return EndTrouble(null);
        }

        /// <summary>The best free room for the guest who can't sleep, or null. A room that is promised to someone stays free.</summary>
        public Room RoomToMoveTo => DisturbedGuest == null ? null
            : rooms.Where(room => room.State == RoomState.Ready && !IsHeld(room)).OrderByDescending(UsualPrice).FirstOrDefault();

        /// <summary>The guest sleeps in another room from now on, for the same price. The old room has to be cleaned.</summary>
        public bool MoveDisturbedGuest()
        {
            Guest guest = DisturbedGuest;
            Room to = RoomToMoveTo;
            if (to == null) return false;
            Room from = guest.Room;
            from.State = RoomState.Dirty;
            to.State = RoomState.Occupied;
            guest.Room = to;
            Stay stay = guest.Stay;
            stay.roomNumber = to.Number;
            // The review is about the room where the guest really slept.
            stay.hadFan = HasWorkingFan(to);
            stay.hadAc = to.HasAc;
            stay.hadBetterMattress = to.HasBetterMattress;
            stay.bed = to.Bed;
            stay.hadOldSheets = to.HasOldSheets;
            stay.hadBathroom = to.Has(RoomExtras.Bathroom);
            stay.missing = Each(stay.missing).Where(one => !Offers(to, one)).Aggregate(Facilities.None, (all, one) => all | one);
            GuestMoved?.Invoke(guest, from.Number);
            return EndTrouble(null);
        }

        private bool EndTrouble(HelperRole? helper)
        {
            TroubleKind kind = Trouble.Kind;
            Trouble.End(Clock.Minute);
            if (helper.HasValue) Find(helper.Value).doneToday++;
            TroubleEnded?.Invoke(kind, helper);
            return Done();
        }

        // Every minute

        private void CheckTrouble()
        {
            if (values.Troubles == null) return;
            if (Trouble.Kind == TroubleKind.None) StartTrouble();
            if (Trouble.Kind == TroubleKind.None) return;

            bool isOver = Trouble.HasPassed(Clock.Minute) || (Trouble.RepairedAt > 0 && Clock.Minute >= Trouble.RepairedAt)
                || (Trouble.Kind == TroubleKind.Noise && (DisturbedGuest == null || NoisyGuest == null)); // One of them has left.
            if (isOver)
            {
                EndTrouble(Trouble.RepairedAt > 0 ? HelperRole.Technician : (HelperRole?)null);
                return;
            }
            LetHelpersSolveTrouble();
            if (!IsTroubleLate) return;
            // Each guest minds one trouble at most, however long it lasts.
            var annoyed = guests.Where(guest => guest.State == GuestState.Staying && guest.Stay.trouble == TroubleKind.None
                && (Trouble.Kind != TroubleKind.Noise || guest == DisturbedGuest)).ToList();
            foreach (Guest guest in annoyed) guest.Stay.trouble = Trouble.Kind;
            if (annoyed.Count > 0) Done();
        }

        private void StartTrouble()
        {
            if (rooms.Count(room => room.IsBuilt) < values.Troubles.roomsNeeded) return;
            TroubleKind kind = Trouble.DueNow(Clock.Minute);
            if (kind == TroubleKind.None) return;
            if (kind == TroubleKind.Noise && AreRoomsQuiet)
            {
                Trouble.End(Clock.Minute); // Nobody hears it. This only plans the next trouble.
                return;
            }
            List<Guest> inside = guests.Where(guest => guest.State == GuestState.Staying).ToList();
            if (inside.Count < (kind == TroubleKind.Noise ? 2 : 1)) return; // It waits until there is someone to notice.
            Guest teller = inside[(int)(random() * inside.Count)];
            Guest noisy = kind != TroubleKind.Noise ? null : inside.Where(guest => guest != teller)
                .OrderBy(guest => RoomPlan.ExtraMinutesBetween(guest.Room.Number, teller.Room.Number)).ThenBy(guest => Math.Abs(guest.Room.Number - teller.Room.Number)).First();
            Trouble.Start(kind, Clock.Minute, noisy == null ? 0 : teller.Room.Number, noisy?.Room.Number ?? 0);
            if (HelperFor(kind) == null) IsSkipping = false;
            TroubleStarted?.Invoke(teller);
            Done();
        }

        /// <summary>Who takes care of this without the player, or null if nobody who can is at work.</summary>
        private HelperRole? HelperFor(TroubleKind kind)
        {
            HelperRole role = kind == TroubleKind.Water || kind == TroubleKind.Wifi ? HelperRole.Technician : HelperRole.Receptionist;
            return IsAtWork(role) ? role : (HelperRole?)null;
        }

        private void LetHelpersSolveTrouble()
        {
            if (!HasTroubleToSolve || Clock.Minute < Trouble.DueAt - values.Troubles.minutesToFix + MinutesBeforeHelp) return;
            HelperRole? helper = HelperFor(Trouble.Kind);
            if (helper == null) return;
            if (helper == HelperRole.Technician)
            {
                Trouble.RepairedAt = Clock.Minute + MinutesToRepairTrouble;
                Done();
            }
            else if (Trouble.Kind == TroubleKind.Noise) AskForQuiet(helper);
            else SolveTrouble(helper);
        }
    }
}
