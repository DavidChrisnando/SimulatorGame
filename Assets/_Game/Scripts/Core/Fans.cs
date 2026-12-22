using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// The fans, and the ACs that take their place. Now and then one breaks while a guest is in the room, and never two at once. The owner repairs it, or pays a technician.
    /// A guest who sleeps without the promised fan for too long says so in the review.
    /// </summary>
    public sealed class Fans
    {
        // They only break while the player and the guests are awake.
        private const int FirstHour = 9;
        private const int LastHour = 19;

        private readonly EconomyValues values;
        private readonly Func<double> random;
        private long brokenAt;
        private long nextAt;

        /// <summary>The number of the room with a broken fan, or 0.</summary>
        public int BrokenRoom { get; private set; }

        /// <summary>When the technician is done, or 0 if nobody was called.</summary>
        public long TechnicianDoneAt { get; private set; }

        /// <summary>Until this minute the guest doesn't mind.</summary>
        public long DueAt => brokenAt + values.MinutesToRepairFan;

        internal Fans(EconomyValues values, Func<double> random)
        {
            this.values = values;
            this.random = random;
        }

        internal void Restore(SaveData save)
        {
            BrokenRoom = save.brokenFanRoom;
            brokenAt = save.fanBrokenAt;
            nextAt = save.nextFanFaultAt;
            TechnicianDoneAt = save.technicianDoneAt;
        }

        internal void Save(SaveData save)
        {
            save.brokenFanRoom = BrokenRoom;
            save.fanBrokenAt = brokenAt;
            save.nextFanFaultAt = nextAt;
            save.technicianDoneAt = TechnicianDoneAt;
        }

        /// <summary>The first fan was bought, so from now on something can break.</summary>
        internal void StartCounting(long now)
        {
            if (nextAt == 0) PlanNext(now);
        }

        internal bool IsTimeToBreak(long now)
        {
            int hour = GameClock.MinuteOfDayOf(now) / 60;
            return BrokenRoom == 0 && nextAt > 0 && now >= nextAt && hour >= FirstHour && hour < LastHour;
        }

        internal void Break(int roomNumber, long now)
        {
            BrokenRoom = roomNumber;
            brokenAt = now;
        }

        internal void CallTechnician(long now, int minutes) => TechnicianDoneAt = now + minutes;

        internal void Fix(long now)
        {
            BrokenRoom = 0;
            TechnicianDoneAt = 0;
            PlanNext(now);
        }

        private void PlanNext(long now)
        {
            double days = values.FewestDaysBetweenFanFaults + random() * (values.MostDaysBetweenFanFaults - values.FewestDaysBetweenFanFaults);
            nextAt = now + Math.Max(1, (long)(days * GameClock.MinutesPerDay));
        }
    }
}
