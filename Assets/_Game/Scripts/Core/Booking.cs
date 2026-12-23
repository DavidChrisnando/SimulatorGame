using System;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum BookingState
    {
        /// <summary>The guest asked, and the player hasn't answered yet.</summary>
        Asked,
        /// <summary>A room is held until the guest comes.</summary>
        Accepted,
        /// <summary>The player said no, or didn't answer that day. It costs nothing.</summary>
        Declined,
        /// <summary>The guest came, got a room and paid.</summary>
        Kept,
        /// <summary>No room was ready, so the guest left and gave one star.</summary>
        Broken
    }

    /// <summary>One room for one night, asked for by phone the day before. Only HotelGame changes it.</summary>
    [Serializable]
    public sealed class Booking
    {
        /// <summary>The day the guest comes. 0 in a save without a booking.</summary>
        public int day;
        public int guestNumber;
        public BookingState state;
        /// <summary>The room that is held, or the room the guest got. 0 until the player says yes.</summary>
        public int roomNumber;
        /// <summary>What they agreed on. The guest never pays more than this. Afterwards it is what they paid.</summary>
        public long price;
        /// <summary>The part of the price on top of the usual one, because the room is kept. 0 in older saves.</summary>
        public long extra;

        internal Booking Copy() => (Booking)MemberwiseClone();
    }
}
