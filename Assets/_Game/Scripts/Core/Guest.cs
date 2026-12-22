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

        /// <summary>True if this guest read the poor reviews. Then the guest bargains, and wants a bigger discount.</summary>
        public bool MindsRating { get; }

        /// <summary>The good stay this guest remembers, or null for someone who is new here.</summary>
        public Stay LastStay { get; internal set; }

        /// <summary>True if this returning guest brings their mother, who needs the room next to the toilet.</summary>
        public bool BringsMother { get; internal set; }

        /// <summary>True if this guest asks for a room with a fan.</summary>
        public bool WantsFan { get; internal set; }

        /// <summary>True once the player has answered and the guest wants to stay.</summary>
        public bool HasAgreed { get; internal set; }

        /// <summary>What the conversation added to the room price, or took off it.</summary>
        public long PriceChange { get; internal set; }

        /// <summary>The room the player gave this guest, or null.</summary>
        public Room Room { get; internal set; }

        /// <summary>A minute on the game clock.</summary>
        public long ArrivedAt { get; internal set; }

        /// <summary>Picks a name from Texts.txt.</summary>
        public int Number { get; internal set; }

        /// <summary>The record of the stay and its receipt. Null until the guest has paid.</summary>
        public Stay Stay { get; internal set; }

        internal bool HasPaid => State == GuestState.WalkingToRoom || State == GuestState.Staying;

        internal Guest(bool bargains, bool mindsRating = false)
        {
            Bargains = bargains || mindsRating;
            MindsRating = mindsRating;
        }
    }
}
