namespace HotelJuragan.Core
{
    /// <summary>A part of the property that has to belong to the hotel before its rooms can be built.</summary>
    public enum Site { Plot, SideLand, WestLand }

    /// <summary>
    /// Where each room stands. To add a room: a line here, its steps in EconomyConfig ("More rooms"), its place in
    /// NeighbourhoodGenerator, and for new land a rule in HotelGame.Rooms.cs.
    /// </summary>
    public sealed class RoomPlan
    {
        private const int MinutesForOneRoom = 4; // How long Sari needs to walk past one room.

        // The rooms stand in a row along the terrace. From the east: 2, 1, 3, 4. The toilet is between Kamar 1 and Kamar 3.
        private static readonly RoomPlan[] Plans =
        {
            new RoomPlan(Site.Plot, 1, true),
            new RoomPlan(Site.Plot, 0, false),
            new RoomPlan(Site.SideLand, 2, true),
            new RoomPlan(Site.WestLand, 3, false)
        };

        public static int Count => Plans.Length;

        public Site Site { get; }
        /// <summary>Close enough for a mother who needs the shared toilet at night.</summary>
        public bool IsNearToilet { get; }

        private readonly int place; // Counted from the east end of the terrace.

        private RoomPlan(Site site, int place, bool isNearToilet)
        {
            Site = site;
            this.place = place;
            IsNearToilet = isNearToilet;
        }

        public static RoomPlan Of(int roomNumber) => Plans[roomNumber - 1];

        /// <summary>The first two rooms are as close as it gets, and each one west of them is further from the gate.</summary>
        public static int ExtraMinutesTo(int roomNumber) => System.Math.Max(0, Of(roomNumber).place - 1) * MinutesForOneRoom;

        /// <summary>From one door to another, on top of the walk to the next door.</summary>
        public static int ExtraMinutesBetween(int from, int to) => System.Math.Max(0, System.Math.Abs(Of(from).place - Of(to).place) - 1) * MinutesForOneRoom;
    }
}
