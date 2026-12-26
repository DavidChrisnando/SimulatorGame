using System;

namespace HotelJuragan.Core
{
    public enum TowelState { NotAsked, Waiting, OnTime, Late, Never }

    /// <summary>One paid stay, kept after the guest has left. It holds everything on the receipt. Only HotelGame changes it.</summary>
    [Serializable]
    public sealed class Stay
    {
        /// <summary>Counts up from 1 and is never used twice.</summary>
        public int number;
        public int roomNumber;
        /// <summary>Picks a name from Texts.txt.</summary>
        public int guestNumber;

        // Minutes on the game clock.
        public long arrivedAt;
        public long paidAt;
        /// <summary>When the guest wants to leave.</summary>
        public long checkOutAt;
        /// <summary>When the guest really left, or 0 while they are here.</summary>
        public long leftAt;

        /// <summary>How much longer than others this guest was willing to wait, because there was a bench.</summary>
        public int extraPatience;

        public StayLength length;

        /// <summary>The price for the whole stay, before anything was added or taken off.</summary>
        public long roomPrice;
        /// <summary>What the conversation added to the price, or took off it.</summary>
        public long priceChange;
        public bool hadBetterMattress;
        /// <summary>The better bed of the room, on top of the soft mattress. None in older saves.</summary>
        public RoomExtras bed;
        public bool hadOldSheets;
        /// <summary>The room had its own bathroom, so this guest never needed the shared toilet.</summary>
        public bool hadBathroom;
        /// <summary>The toilet problem this guest had to live with for too long.</summary>
        public ToiletProblem toiletProblem;

        /// <summary>What bothered this guest for too long: no electricity, no water, no WiFi or noise.</summary>
        public TroubleKind trouble;

        // The towel request. Minutes on the game clock, or 0 when it doesn't happen.
        public long towelAskedAt;
        public long towelDueAt;
        public long towelGivenAt;

        /// <summary>When the owner had a chat with this guest, or 0.</summary>
        public long chattedAt;

        /// <summary>In that chat they went on with their story, because nothing much bothered them.</summary>
        public bool toldStory;

        // A cup of tea in the evening. Minutes on the game clock, or 0 when it didn't happen.
        public long teaAskedAt;
        public long teaGivenAt;

        /// <summary>How the hotel was when this guest paid, so they can notice later what is new. 0 rooms in stays from before this was kept.</summary>
        public int hotelRooms;
        public int hotelStars;

        /// <summary>The player put this guest's breakfast on the tray.</summary>
        public bool servedBreakfast;

        /// <summary>The guest came back with their mother, who doesn't want to walk far to the toilet.</summary>
        public bool withMother;

        /// <summary>The mother slept far from the toilet, and the player gave no discount for it.</summary>
        public bool IgnoredMother => withMother && !Room.IsNearToilet(roomNumber) && !hadBathroom && priceChange >= 0;

        /// <summary>How much more than usual the player asked for each night. Below 0 it was cheap.</summary>
        public long aboveUsual;
        /// <summary>What the guest asked for and didn't get, apart from the fan.</summary>
        public Facilities missing;

        /// <summary>The guest missed something and got no discount for it.</summary>
        public bool IgnoredWish => missing != Facilities.None && priceChange >= 0;

        /// <summary>The guest asked for a fan before paying.</summary>
        public bool wantedFan;
        /// <summary>There was a fan that worked when the guest paid.</summary>
        public bool hadFan;
        /// <summary>The room had an AC instead of the fan.</summary>
        public bool hadAc;
        /// <summary>It broke, and the guest had to live with that for too long.</summary>
        public bool fanFailed;

        /// <summary>The guest asked for a fan, didn't get one and paid the normal price.</summary>
        public bool IgnoredFan => wantedFan && !hadFan && priceChange >= 0;

        /// <summary>
        /// Did this guest sleep here in the night before that morning? Paying after midnight counts too.
        /// It is true for each morning of a longer stay, and never for someone who only rested during the day.
        /// </summary>
        public bool SleptUntil(int day)
        {
            long nightEnds = GameClock.StartOfDay(day) + GameClock.NightEnds;
            return paidAt < nightEnds && checkOutAt >= nightEnds && (GameClock.DayOf(checkOutAt) == day || length == StayLength.TwoNights || length == StayLength.ThreeNights);
        }

        // Decided once, when the guest leaves.
        public long tip;
        /// <summary>1 to 5, or 0 before the review.</summary>
        public int stars;
        public Praise praise;
        public Complaint complaint;

        public long Total => roomPrice + priceChange;
        public bool HasLeft => leftAt > 0;

        /// <summary>How the towel request went. It is planned when the guest pays, so it is Waiting a little before they ask.</summary>
        public TowelState Towel
        {
            get
            {
                if (towelAskedAt == 0) return TowelState.NotAsked;
                if (towelGivenAt > 0) return towelGivenAt <= towelDueAt ? TowelState.OnTime : TowelState.Late;
                return HasLeft ? TowelState.Never : TowelState.Waiting;
            }
        }

        /// <summary>The number on the receipt, such as HJ-00042.</summary>
        public string ReceiptNumber => $"HJ-{number:00000}";

        internal Stay Copy() => (Stay)MemberwiseClone();
    }
}
