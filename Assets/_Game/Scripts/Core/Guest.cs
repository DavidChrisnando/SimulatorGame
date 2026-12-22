namespace HotelJuragan.Core
{
    public enum GuestState { Arriving, AtTable, WalkingToRoom, Staying, Leaving }

    public enum BargainAnswer { GiveDiscount, KeepPrice, Joke }

    /// <summary>One visit. The guest is removed from the game after leaving.</summary>
    public sealed class Guest
    {
        public GuestState State { get; internal set; } = GuestState.Arriving;

        /// <summary>True if this guest asks for a lower price.</summary>
        public bool Bargains { get; }

        /// <summary>True once the player has answered and the guest wants to stay.</summary>
        public bool HasAgreed { get; internal set; }

        /// <summary>What the conversation added to the room price, or took off it.</summary>
        public long PriceChange { get; internal set; }

        /// <summary>The room the player gave this guest, or null.</summary>
        public Room Room { get; internal set; }

        // Minutes on the game clock.
        public long ArrivedAt { get; internal set; }
        public long PaidAt { get; internal set; }

        /// <summary>When the guest wants to leave. Known once they have paid.</summary>
        public long CheckOutAt { get; internal set; }

        internal bool HasPaid => State == GuestState.WalkingToRoom || State == GuestState.Staying;

        internal Guest(bool bargains)
        {
            Bargains = bargains;
        }
    }
}
