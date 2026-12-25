namespace HotelJuragan.Core
{
    /// <summary>A part of the property that has to belong to the hotel before its rooms can be built.</summary>
    public enum Site { Plot, SideLand, WestLand, Upstairs, UpstairsWest }

    /// <summary>
    /// Where each room stands. To add a room: a line here, its steps in EconomyConfig ("More rooms"), its place in
    /// NeighbourhoodGenerator, and for new land or another floor a rule in HotelGame.Rooms.cs or HotelGame.Floors.cs.
    /// </summary>
    public sealed class RoomPlan
    {
        private const int MinutesForOneRoom = 4; // How long Sari needs to walk past one room.
        private const int MinutesForStairs = 6;

        // The rooms stand in a row along the terrace. From the east: 2, 1, 3, 4. The toilet is between Kamar 1 and Kamar 3.
        // Upstairs, Kamar 5, 6, 7 and 8 are above Kamar 1, 2, 3 and 4. The stairs are at the east end.
        private static readonly RoomPlan[] Plans =
        {
            new RoomPlan(Site.Plot, 1, true),
            new RoomPlan(Site.Plot, 0, false),
            new RoomPlan(Site.SideLand, 2, true),
            new RoomPlan(Site.WestLand, 3, false),
            new RoomPlan(Site.Upstairs, 1, false, 1),
            new RoomPlan(Site.Upstairs, 0, false, 1),
            new RoomPlan(Site.UpstairsWest, 2, false, 1),
            new RoomPlan(Site.UpstairsWest, 3, false, 1)
        };

        public static int Count => Plans.Length;

        public Site Site { get; }
        /// <summary>Close enough for a mother who needs the shared toilet at night.</summary>
        public bool IsNearToilet { get; }

        /// <summary>0 is the ground, and 1 is upstairs.</summary>
        public int Floor { get; }

        private readonly int place; // Counted from the east end of the terrace.

        private RoomPlan(Site site, int place, bool isNearToilet, int floor = 0)
        {
            Site = site;
            this.place = place;
            IsNearToilet = isNearToilet;
            Floor = floor;
        }

        public static RoomPlan Of(int roomNumber) => Plans[roomNumber - 1];

        /// <summary>The number of the room that is planned on top of this one, or 0.</summary>
        public static int RoomAbove(int roomNumber) => System.Array.FindIndex(Plans, plan => plan.Floor == Of(roomNumber).Floor + 1 && plan.place == Of(roomNumber).place) + 1;

        /// <summary>The first two rooms are as close as it gets, and each one west of them is further from the gate.</summary>
        public static int ExtraMinutesTo(int roomNumber) => System.Math.Max(0, Of(roomNumber).place - 1) * MinutesForOneRoom + Of(roomNumber).Floor * MinutesForStairs;

        /// <summary>From one door to another, on top of the walk to the next door.</summary>
        public static int ExtraMinutesBetween(int from, int to)
        {
            RoomPlan start = Of(from);
            RoomPlan end = Of(to);
            // To another floor the way goes past the stairs, at place 0.
            int rooms = start.Floor == end.Floor ? System.Math.Abs(start.place - end.place) : start.place + end.place;
            return System.Math.Max(0, rooms - 1) * MinutesForOneRoom + System.Math.Abs(start.Floor - end.Floor) * MinutesForStairs;
        }
    }
}
