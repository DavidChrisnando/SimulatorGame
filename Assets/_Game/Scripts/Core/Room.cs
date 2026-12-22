namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new states only at the end.
    public enum RoomState { NotBuilt, Building, Ready, Reserved, Occupied, Dirty }

    public sealed class Room
    {
        public int Number { get; }
        public RoomState State { get; internal set; } = RoomState.NotBuilt;
        public bool HasBetterMattress { get; internal set; }

        public bool IsBuilt => State != RoomState.NotBuilt && State != RoomState.Building;

        internal Room(int number)
        {
            Number = number;
        }
    }
}
