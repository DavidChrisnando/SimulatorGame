using System;

namespace HotelJuragan.Core
{
    // The part of the rules about rain. It is fixed for every day of a game, like the visitors, so loading a saved game doesn't change it.
    public sealed partial class HotelGame
    {
        private const int FirstRainyDay = 3;
        private const int EarliestAfternoonRain = 13 * 60 + 30;
        private const int EarliestEveningRain = 17 * 60 + 30;
        private const int LatestAfter = 90; // Minutes after the earliest.
        private const double EveningShare = 0.35;
        private const int ShortestRain = 80;
        private const int LongestRain = 120;
        private const int GetsHeavier = 10;
        private const int GetsLighter = 15;
        private const int RunsForShelterAfter = 5;

        private int plannedRainDay;
        private int rainFrom;
        private int rainUntil;
        private int shelterAnsweredDay;
        private int shelterTookRoomDay;

        public event Action RainStarted;

        public event Action RainStopped;

        /// <summary>Someone from the street stands under the hotel's roof until the rain stops.</summary>
        public event Action StrangerSheltered;

        public bool IsRaining
        {
            get
            {
                PlanRain();
                return Clock.MinuteOfDay >= rainFrom && Clock.MinuteOfDay < rainUntil;
            }
        }

        /// <summary>From 0, dry, to 1, the heaviest. It begins and ends softly.</summary>
        public double RainStrength =>
            !IsRaining ? 0 : Math.Min(1, Math.Min((Clock.MinuteOfDay - rainFrom + 1) / (double)GetsHeavier, (rainUntil - Clock.MinuteOfDay) / (double)GetsLighter));

        /// <summary>Someone stands under the roof. After a talk they stay there until it is dry, unless they take a room.</summary>
        public bool HasShelteringStranger => IsRaining && CanStrangersShelter && shelterTookRoomDay != Clock.Day && Clock.MinuteOfDay >= rainFrom + RunsForShelterAfter;

        /// <summary>The owner hasn't talked to them yet.</summary>
        public bool CanTalkToStranger => HasShelteringStranger && shelterAnsweredDay != Clock.Day;

        /// <summary>The player never talked to someone who shelters, so the game shows where.</summary>
        public bool IsFirstStranger => CanTalkToStranger && shelterAnsweredDay == 0;

        private bool CanStrangersShelter => IsOpen && values.InvitesPerDay > 0 && stays.Count >= GuestsBeforeDemand;

        /// <summary>
        /// Offers the stranger a room. Returns true if they take it, and then IsGuestDue is true straight away.
        /// This doesn't count as one of today's invitations. Without a free room they are just thankful for the roof.
        /// </summary>
        public bool TalkToStranger()
        {
            if (!CanTalkToStranger) return false;
            shelterAnsweredDay = Clock.Day;
            bool comes = HasRoomForStranger && random() < values.InviteChanceInRain;
            if (comes)
            {
                shelterTookRoomDay = Clock.Day;
                TakeStranger();
            }
            Done();
            return comes;
        }

        private void PlanRain()
        {
            if (plannedRainDay == Clock.Day) return;
            plannedRainDay = Clock.Day;
            rainFrom = rainUntil = 0;
            var chances = new Random(demandSeed + Clock.Day * 7919); // Another number than the visitors use, so the two have nothing to do with each other.
            if (Clock.Day < FirstRainyDay || Demand.IsEvent(Clock.Day, values) || chances.NextDouble() >= values.RainChance) return;
            rainFrom = (chances.NextDouble() < EveningShare ? EarliestEveningRain : EarliestAfternoonRain) + (int)(chances.NextDouble() * LatestAfter);
            rainUntil = rainFrom + ShortestRain + (int)(chances.NextDouble() * (LongestRain - ShortestRain));
        }

        private void RunRain()
        {
            PlanRain();
            if (rainUntil == 0) return;
            if (Clock.MinuteOfDay == rainFrom) RainStarted?.Invoke();
            else if (Clock.MinuteOfDay == rainFrom + RunsForShelterAfter && CanStrangersShelter) StrangerSheltered?.Invoke();
            else if (Clock.MinuteOfDay == rainUntil) RainStopped?.Invoke();
            else return;
            Done();
        }
    }
}
