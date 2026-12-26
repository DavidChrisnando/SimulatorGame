using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about a guest who sits outside in the evening and would like some tea.
    public sealed partial class HotelGame
    {
        public const int TeaAskedAt = 19 * 60 + 20;
        public const int TeaEnds = 21 * 60;

        /// <summary>A guest asks for tea.</summary>
        public event Action<Guest> TeaAsked;

        /// <summary>The guest who waits outside for tea, or null.</summary>
        public Guest GuestWantingTea
        {
            get
            {
                foreach (Guest guest in guests)
                {
                    if (guest.State == GuestState.Staying && guest.Stay.teaAskedAt > 0 && guest.Stay.teaGivenAt == 0 && IsTeaTime(guest.Stay)) return guest;
                }
                return null;
            }
        }

        /// <summary>A cup of tea costs nothing and makes a tip more likely. Nobody minds if it never comes.</summary>
        public bool GiveTea(Guest guest)
        {
            if (guest == null || guest != GuestWantingTea) return false;
            guest.Stay.teaGivenAt = Clock.Minute;
            return Done();
        }

        private bool IsTeaTime(Stay stay) => Clock.Day == GameClock.DayOf(stay.teaAskedAt) && Clock.MinuteOfDay < TeaEnds;

        /// <summary>Day 1 is a Monday. Tuesday, Thursday and Saturday belong to Pak RT.</summary>
        private bool IsTeaEvening => (Clock.Day - 1) % 7 % 2 == 0;

        private void RunTea()
        {
            if (!values.GuestsAskForTea) return;
            if (Clock.MinuteOfDay == TeaEnds && guests.Any(guest => WantedTeaToday(guest.Stay))) Done(); // The screen forgets it.
            if (Clock.MinuteOfDay != TeaAskedAt || !IsTeaEvening || stays.Count < GuestsBeforeDemand || Trouble.Kind != TroubleKind.None) return;
            var able = guests.Where(CanWantTea).ToList();
            if (able.Count == 0) return;
            Guest thirsty = able[(int)(random() * able.Count)];
            thirsty.Stay.teaAskedAt = Clock.Minute;
            IsSkipping = false; // Otherwise the player would never see it.
            TeaAsked?.Invoke(thirsty);
            Done();
        }

        private bool WantedTeaToday(Stay stay) => stay != null && stay.teaGivenAt == 0 && stay.teaAskedAt >= GameClock.StartOfDay(Clock.Day) + TeaAskedAt;

        /// <summary>Someone who stays the night, asks for it the first time and needs no towel until the tea is over.</summary>
        private bool CanWantTea(Guest guest)
        {
            if (guest.State != GuestState.Staying || guest.Stay.teaAskedAt > 0 || guest.Stay.checkOutAt < GameClock.StartOfDay(Clock.Day + 1)) return false;
            return guest.Stay.Towel != TowelState.Waiting || guest.Stay.towelAskedAt > Clock.Minute + TeaEnds - TeaAskedAt;
        }
    }
}
