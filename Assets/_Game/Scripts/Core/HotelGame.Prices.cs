using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the prices the player sets, how long guests stay, what they ask for, and saying no.
    public sealed partial class HotelGame
    {
        private const long PriceRounding = 5000;
        private const int LastRestStart = 18 * 60;
        // Someone who finds the price this much too high doesn't even start to talk about it.
        private const long FarTooExpensive = 10000;
        private const long CheapEnoughToTell = -10000;
        private const long DearEnoughToTell = 20000;
        private const double ChanceFromPrices = 0.25;
        private const double SecondWishChance = 0.25;
        private const double InsistsButAcceptsDiscount = 0.5;

        // The price of a room

        public long PriceStep => values.PriceStep;

        /// <summary>True once the first guest has paid, so a new player doesn't have to think about it.</summary>
        public bool CanSetPrices => values.PriceStep > 0 && HadPayingGuest;

        public bool CanChangePrice(Room room, int steps)
        {
            long change = room.PriceChange + steps * values.PriceStep;
            return CanSetPrices && room.IsBuilt && steps != 0 && change >= values.LowestPriceChange && change <= values.HighestPriceChange;
        }

        /// <summary>Makes a room dearer or cheaper. Guests who have paid keep their old price.</summary>
        public bool ChangePrice(Room room, int steps)
        {
            if (!CanChangePrice(room, steps)) return false;
            room.PriceChange += steps * values.PriceStep;
            return Done();
        }

        /// <summary>Back to what a room like this normally costs.</summary>
        public bool UseUsualPrice(Room room)
        {
            if (!CanSetPrices || room.PriceChange == 0) return false;
            room.PriceChange = 0;
            return Done();
        }

        /// <summary>How guests will take this price. The phone shows it in words.</summary>
        public PriceFeeling FeelingAbout(Room room)
        {
            if (room.PriceChange <= -GuestOpinion.NoticedPrice) return PriceFeeling.Cheap;
            if (room.PriceChange <= 0) return PriceFeeling.Fine;
            return room.PriceChange < GuestOpinion.NoticedPrice ? PriceFeeling.SomeMind : PriceFeeling.ManyLeave;
        }

        /// <summary>Cheap rooms are talked about, and dear ones too.</summary>
        private double ExtraChanceFromPrices
        {
            get
            {
                var built = rooms.Where(room => room.IsBuilt).ToList();
                double average = built.Count == 0 ? 0 : built.Average(room => room.PriceChange);
                return average <= CheapEnoughToTell ? ChanceFromPrices : average >= DearEnoughToTell ? -ChanceFromPrices : 0;
            }
        }

        // How long guests stay

        public static int NightsOf(StayLength length) => length == StayLength.TwoNights ? 2 : length == StayLength.ThreeNights ? 3 : length == StayLength.Rest ? 0 : 1;

        /// <summary>What a whole stay costs if one night costs this much. A few hours are cheaper, and so is each night of a longer stay.</summary>
        public long PriceForStay(long onePrice, StayLength length)
        {
            if (length == StayLength.Night) return onePrice;
            long price = length == StayLength.Rest ? onePrice * values.RestPercent / 100 : onePrice * NightsOf(length) * values.LongStayPercent / 100;
            return price / PriceRounding * PriceRounding;
        }

        // What a new guest has in mind

        private long ChooseTolerance() => values.HighestTolerance <= 0 ? long.MaxValue : (long)(random() * (values.HighestTolerance + 1));

        /// <summary>Everything stays simple for the very first guest.</summary>
        private void PlanVisit(Guest guest)
        {
            if (!HadPayingGuest) return;
            guest.Tolerance = ChooseTolerance();
            if (guest.Bargains) return;
            if (guest.Wishes == Facilities.None && values.WishChance > 0 && stays.Count >= values.StaysBeforeWishes && random() < values.WishChance) guest.Wishes = ChooseWishes();
            if (guest.Wishes != Facilities.None && values.InsistChance > 0) guest.Insists = random() < values.InsistChance;
            if (values.RestChance <= 0 && values.LongStayChance <= 0) return;
            double luck = random();
            if (luck < values.RestChance)
            {
                // Nobody asks for breakfast who leaves before the evening.
                if (Clock.MinuteOfDay < LastRestStart && (guest.Wishes & Facilities.Breakfast) == 0) guest.Length = StayLength.Rest;
            }
            else if (luck < values.RestChance + values.LongStayChance)
            {
                StayLength length = random() < 0.65 ? StayLength.TwoNights : StayLength.ThreeNights;
                // Nobody asks for several nights if the only free room is promised to someone else.
                if (rooms.Any(room => room.State == RoomState.Ready && !IsHeld(room))) guest.Length = length;
            }
        }

        private Facilities ChooseWishes()
        {
            var possible = new List<Facilities> { Facilities.SoftMattress, Facilities.Breakfast };
            // An AC takes the place of a fan, so nobody expects one before the hotel has a fan.
            if (values.AcCost > 0 && rooms.Any(room => room.HasFan)) possible.Add(Facilities.Ac);
            if (IsExtraKnown(RoomExtras.Bathroom)) possible.Add(Facilities.Bathroom);
            Facilities wishes = possible[(int)(random() * possible.Count)];
            if (random() < SecondWishChance) wishes |= possible[(int)(random() * possible.Count)];
            return wishes;
        }

        // Wishes

        /// <summary>Does a guest in this room have that now? One facility at a time.</summary>
        public bool Offers(Room room, Facilities one)
        {
            switch (one)
            {
                case Facilities.Fan: return HasWorkingFan(room);
                case Facilities.Ac: return room.HasAc && HasWorkingFan(room);
                case Facilities.SoftMattress: return room.HasBetterMattress;
                case Facilities.Breakfast: return HasBreakfastDisplay;
                case Facilities.Bathroom: return room.Has(RoomExtras.Bathroom);
                default: return true;
            }
        }

        public static IEnumerable<Facilities> Each(Facilities all) => Enum.GetValues(typeof(Facilities)).Cast<Facilities>().Where(one => one != Facilities.None && (all & one) != 0);

        /// <summary>What this guest asked for and wouldn't get in this room.</summary>
        public Facilities MissingFor(Guest guest, Room room)
        {
            return Each(guest.Wishes).Where(one => !Offers(room, one)).Aggregate(Facilities.None, (all, one) => all | one);
        }

        private IEnumerable<Room> RoomsFor(Guest guest) => rooms.Where(room => IsFreeFor(guest, room) || room == guest.Room);

        /// <summary>True if the guest at the table asks for something that no free room has.</summary>
        public bool IsWishMissing =>
            GuestAtTable != null && GuestAtTable.Wishes != Facilities.None
            && RoomsFor(GuestAtTable).All(room => MissingFor(GuestAtTable, room) != Facilities.None);

        /// <summary>
        /// Answers a guest whose wish can't come true. Most of them stay, with a discount or a complaint.
        /// One who insists leaves without a discount, and half of the time also with one.
        /// </summary>
        public bool AnswerWish(bool withDiscount)
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.HasAgreed || !IsWishMissing) return false;
            if (guest.Insists && (!withDiscount || random() >= InsistsButAcceptsDiscount))
            {
                SendAway(guest, MissedReason.NoFacility);
                return Done();
            }
            guest.HasAgreed = true;
            return SetWishDiscount(withDiscount);
        }

        // Guests who mind the price, and guests the player doesn't want

        /// <summary>A guest who sees that even the cheapest free room costs far too much leaves straight away. Returns true if that happened.</summary>
        public bool LeavesBecauseOfPrice()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.HasTalkedAboutPrice || guest.Tolerance > values.HighestTolerance || guest.Room != null) return false;
            var free = RoomsFor(guest).ToList();
            if (free.Count == 0 || free.Min(room => room.PriceChange) <= guest.Tolerance + FarTooExpensive) return false;
            SendAway(guest, MissedReason.TooExpensive);
            return Done();
        }

        /// <summary>True if this guest first wants to talk about the price of that room. Someone who bargained already did.</summary>
        public bool MindsPriceOf(Room room)
        {
            Guest guest = GuestAtTable;
            return guest != null && !guest.Bargains && !guest.HasTalkedAboutPrice && room.PriceChange > guest.Tolerance;
        }

        /// <summary>Gives the usual price or keeps the higher one. Returns true if the guest stays.</summary>
        public bool AnswerPrice(bool usualPrice)
        {
            Guest guest = GuestAtTable;
            if (guest == null || !guest.HasAgreed || guest.HasTalkedAboutPrice) return false;
            guest.HasTalkedAboutPrice = true;
            guest.PaysUsualPrice = usualPrice;
            bool stays = usualPrice || random() < values.ExpensiveStayChance;
            if (!stays) SendAway(guest, MissedReason.TooExpensive);
            Done();
            return stays;
        }

        /// <summary>The player has no room for this guest, for example to keep it free for someone who stays longer. It costs no star.</summary>
        public bool DeclineGuest()
        {
            Guest guest = GuestAtTable;
            if (guest == null || guest.IsBooked) return false; // A promise is a promise.
            SendAway(guest, MissedReason.Declined);
            return Done();
        }

        private void SendAway(Guest guest, MissedReason reason)
        {
            if (guest.Room != null) guest.Room.State = RoomState.Ready;
            guest.Room = null;
            guest.State = GuestState.Leaving;
            guest.LeftBecause = reason;
            Miss(guest.Number, reason);
        }
    }

    /// <summary>How guests take the price of a room.</summary>
    public enum PriceFeeling { Cheap, Fine, SomeMind, ManyLeave }
}
