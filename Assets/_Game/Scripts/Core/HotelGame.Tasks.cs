using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    public enum TaskKind { Serve, BookedGuest, Towel, Repair, Toilet, MakeBed, Clean, Trouble }

    /// <summary>Something in the hotel that waits for the player.</summary>
    public readonly struct HotelTask
    {
        public TaskKind Kind { get; }
        /// <summary>0 when it isn't about one room.</summary>
        public int RoomNumber { get; }
        /// <summary>Until this minute nobody minds. A task without a limit has NoLimit.</summary>
        public long DueAt { get; }
        public bool IsLate { get; }

        public const long NoLimit = long.MaxValue;

        internal HotelTask(TaskKind kind, int roomNumber, long dueAt, long now)
        {
            Kind = kind;
            RoomNumber = roomNumber;
            DueAt = dueAt;
            IsLate = now > dueAt;
        }
    }

    // The part of the rules that puts everything that waits for the player in one list, for any number of rooms.
    public sealed partial class HotelGame
    {
        /// <summary>The last minute at which this guest can pay without finding the service slow.</summary>
        public long ServeBefore(Guest guest) => guest.ArrivedAt + GuestOpinion.SlowServiceMinutes + PatienceFromDecor;

        /// <summary>
        /// The most urgent first: what can still be done in time, the nearest limit before the others. Then the people who
        /// already wait too long, the rooms to clean, and last what a guest has already complained about.
        /// </summary>
        public List<HotelTask> Tasks()
        {
            long now = Clock.Minute;
            var tasks = new List<HotelTask>();
            void Add(TaskKind kind, int roomNumber, long dueAt) => tasks.Add(new HotelTask(kind, roomNumber, dueAt, now));

            if (GuestAtTable != null) Add(TaskKind.Serve, 0, ServeBefore(GuestAtTable));
            if (IsBookedGuestWaiting) Add(TaskKind.BookedGuest, Booking.roomNumber, BookedGuestLeavesAt);
            foreach (Guest guest in guests.Where(guest => IsWaitingForTowel(guest) && !WillStaffBringTowel(guest))) Add(TaskKind.Towel, guest.Room.Number, guest.Stay.towelDueAt);
            if (Fans.BrokenRoom > 0 && Fans.TechnicianDoneAt == 0 && rooms[Fans.BrokenRoom - 1].State == RoomState.Occupied) Add(TaskKind.Repair, Fans.BrokenRoom, Fans.DueAt);
            if (Toilet.Problem != ToiletProblem.None) Add(TaskKind.Toilet, 0, Toilet.DueAt);
            if (DoesTroubleNeedOwner) Add(TaskKind.Trouble, Trouble.RoomNumber, Trouble.DueAt);
            foreach (Room room in rooms.Where(room => room.State == RoomState.Dirty))
            {
                long needed = IsKeptForBooking(room) && now <= BookedArrival ? BookedArrival : HotelTask.NoLimit;
                if (CanTidySheet(room)) Add(TaskKind.MakeBed, room.Number, needed);
                else if (!WillCleanerClean) Add(TaskKind.Clean, room.Number, needed);
            }
            return tasks.OrderBy(Urgency).ThenBy(task => task.DueAt).ToList(); // Equal ones keep the order from above.
        }

        private static int Urgency(HotelTask task)
        {
            if (task.DueAt == HotelTask.NoLimit) return 2;
            if (!task.IsLate) return 0;
            return task.Kind == TaskKind.Serve || task.Kind == TaskKind.Towel ? 1 : 3;
        }
    }
}
