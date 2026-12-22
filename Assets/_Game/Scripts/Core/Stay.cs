using System;

namespace HotelJuragan.Core
{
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

        /// <summary>The normal price of the room that night.</summary>
        public long roomPrice;
        /// <summary>What the conversation added to the price, or took off it.</summary>
        public long priceChange;

        public long Total => roomPrice + priceChange;
        public bool HasLeft => leftAt > 0;

        /// <summary>The number on the receipt, such as HJ-00042.</summary>
        public string ReceiptNumber => $"HJ-{number:00000}";

        internal Stay Copy() => (Stay)MemberwiseClone();
    }
}
