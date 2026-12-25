using System;

namespace HotelJuragan.Core
{
    public enum GuestState { Arriving, AtTable, WalkingToRoom, Staying, Leaving }

    // Saved games store the length of a stay as a number, so add new ones only at the end.
    public enum StayLength { Night, Rest, TwoNights, ThreeNights }

    /// <summary>What a guest can ask for. One guest can ask for two things.</summary>
    [Flags]
    public enum Facilities { None = 0, Fan = 1, SoftMattress = 2, Ac = 4, Breakfast = 8, Bathroom = 16 }

    public enum BargainAnswer { GiveDiscount, KeepPrice }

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

        /// <summary>What this guest asks for.</summary>
        public Facilities Wishes { get; internal set; }

        /// <summary>True if this guest would rather leave than do without it.</summary>
        public bool Insists { get; internal set; }

        public bool WantsFan => (Wishes & Facilities.Fan) != 0;

        /// <summary>This guest booked by phone, and already agreed to the price.</summary>
        public bool IsBooked { get; internal set; }

        /// <summary>An office pays for this guest, with something extra for a room that has everything they ask for.</summary>
        public bool IsFromOffice { get; internal set; }

        public StayLength Length { get; internal set; }

        /// <summary>The guest said so at the table, and sleeps longer at first. It is only for show, so it isn't saved.</summary>
        public bool IsTired { get; set; }

        /// <summary>How much above the usual price this guest pays for a night without a word.</summary>
        public long Tolerance { get; internal set; } = long.MaxValue;

        /// <summary>The player gave this guest the usual price, because theirs was too high.</summary>
        public bool PaysUsualPrice { get; internal set; }

        /// <summary>The guest and the player have talked about the price, so it isn't brought up again.</summary>
        internal bool HasTalkedAboutPrice { get; set; }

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

        /// <summary>Why this guest didn't stay, or null.</summary>
        public MissedReason? LeftBecause { get; internal set; }

        internal bool HasPaid => State == GuestState.WalkingToRoom || State == GuestState.Staying;

        internal Guest(bool bargains, bool mindsRating = false)
        {
            Bargains = bargains || mindsRating;
            MindsRating = mindsRating;
        }
    }
}
