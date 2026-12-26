using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the small jobs the staff take over: sweeping the yard and bringing towels.
    public sealed partial class HotelGame
    {
        /// <summary>From this level of cleaning, Sari sweeps the yard when no room needs her.</summary>
        public const int LevelForSweeping = 2;

        /// <summary>From this level of cleaning, Sari also brings towels. The receptionist does that from the first day.</summary>
        public const int LevelForTowels = 3;

        // In game minutes. The owner is quicker with a towel, but this is still in time.
        private const int MinutesForStaffTowel = 25;
        private const int MinutesForLeaves = 20; // Long enough to see her walk there and sweep.

        /// <summary>Someone of the staff brought this guest a towel. No role means that it was Sari.</summary>
        public event Action<Guest, HelperRole?> TowelBrought;

        /// <summary>Sari swept away the last leaves of today.</summary>
        public event Action CleanerSwept;

        /// <summary>The pile of leaves that Sari sweeps now, counted from 0, or -1.</summary>
        public int PileOfCleaner
        {
            get
            {
                // Her body asks this in every frame, so the quick questions come first.
                int pile = Array.IndexOf(leaves, true);
                bool canSweep = pile >= 0 && IsCleanerAtWork && !IsCleanerCleaning && SkillLevel(Worker.Sari, Skill.Cleaning) >= LevelForSweeping;
                return canSweep && !CanCleanerStart ? pile : -1;
            }
        }

        private bool CanCleanerStart => NextRoomForCleaner != null && CanCleanerFinish(NextRoomForCleaner);

        /// <summary>True if the owner can leave this request to the staff.</summary>
        public bool WillStaffBringTowel(Guest guest)
        {
            if (!IsWaitingForTowel(guest)) return false;
            long broughtAt = Math.Max(Clock.Minute, guest.Stay.towelAskedAt + MinutesForStaffTowel);
            return broughtAt < guest.Stay.checkOutAt && IsSomeoneFreeForTowels(Clock.Minute) && IsSomeoneFreeForTowels(broughtAt);
        }

        private bool IsSomeoneFreeForTowels(long minute) => BringsReceptionistTowels(minute) || BringsCleanerTowels(minute);

        private bool BringsCleanerTowels(long minute) => Cleaner.IsAtWork(minute) && SkillLevel(Worker.Sari, Skill.Cleaning) >= LevelForTowels;

        private bool BringsReceptionistTowels(long minute)
        {
            int time = GameClock.MinuteOfDayOf(minute);
            return Find(HelperRole.Receptionist).paidDay == GameClock.DayOf(minute) && time >= HelpersStart && time < HelpersEnd;
        }

        private void LetStaffBringTowels()
        {
            if (!IsSomeoneFreeForTowels(Clock.Minute)) return;
            foreach (Guest guest in guests.Where(IsWaitingForTowel).ToList())
            {
                if (Clock.Minute < guest.Stay.towelAskedAt + MinutesForStaffTowel) continue;
                GiveTowel(guest);
                TowelBrought?.Invoke(guest, BringsReceptionistTowels(Clock.Minute) ? HelperRole.Receptionist : (HelperRole?)null);
            }
        }

        // The body walks to each pile, but the rules only count the minutes, as with the rooms.
        private void LetCleanerSweep()
        {
            int pile = PileOfCleaner;
            if (pile < 0 || Clock.MinuteOfDay < Cleaner.StartsWork + 2 * MinutesForLeaves || Clock.MinuteOfDay % MinutesForLeaves != 0) return;
            leaves[pile] = false;
            Done();
            if (IsYardTidy) CleanerSwept?.Invoke();
        }
    }
}
