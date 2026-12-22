namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new states only at the end.
    public enum RoomState { NotBuilt, Building, Ready, Reserved, Occupied, Dirty }

    public sealed class Room
    {
        /// <summary>Kamar 1 is next to the shared toilet.</summary>
        public const int NearToilet = 1;

        public int Number { get; }
        public RoomState State { get; internal set; } = RoomState.NotBuilt;
        public bool HasBetterMattress { get; internal set; }

        public bool HasFan { get; internal set; }

        /// <summary>How many steps of the building work are paid for.</summary>
        public int StagesPaid { get; internal set; }

        /// <summary>True if it was last cleaned without clean sheets and soap.</summary>
        public bool HasOldSheets { get; internal set; }

        public bool IsBuilt => State != RoomState.NotBuilt && State != RoomState.Building;

        internal Room(int number)
        {
            Number = number;
        }
    }
}
