using System;

namespace HotelJuragan.Core
{
    /// <summary>What the street does together in front of the hotel.</summary>
    public enum Gathering { None, Exercise, Music }

    // The part of the rules about the gatherings in the street, such as the exercise on Sunday. They change no money, no rating and
    // no pace, never stop Lewati, and nobody has to join.
    public sealed partial class HotelGame
    {
        // Each lasts about 45 real seconds.
        public const int ExerciseStarts = 6 * 60 + 10;
        public const int ExerciseEnds = 7 * 60 + 40;
        public const int MusicStarts = 19 * 60 + 10;
        public const int MusicEnds = 20 * 60 + 40;

        /// <summary>So long before it, people set out. The walk from the end of the street takes about twenty real seconds.</summary>
        public const int MinutesToGather = 44;

        private Gathering lastGathering; // What the last minute had, to notice the start and the end.
        private int gatheringJoinedDay;

        /// <summary>People come together. For a saved game that goes on in the middle of it, this comes in its first minute.</summary>
        public event Action<Gathering> GatheringStarted;

        /// <summary>It is over, or it starts to rain.</summary>
        public event Action<Gathering> GatheringEnded;

        /// <summary>On how many days the owner joined.</summary>
        public int GatheringsJoined { get; private set; }

        /// <summary>Exercise on Sunday morning and music on Friday evening, but not while the street celebrates and not in the rain.</summary>
        public Gathering GatheringNow => GatheringWithin(0);

        /// <summary>The same, and also true while people are already on their way to it.</summary>
        public Gathering GatheringAhead => GatheringWithin(MinutesToGather);

        private Gathering GatheringWithin(int minutes)
        {
            if (!values.StreetGathers || !IsOpen || stays.Count < GuestsBeforeDemand || Demand.IsEvent(Clock.Day, values)) return Gathering.None;
            switch ((Clock.Day - 1) % 7) // Day 1 is a Monday.
            {
                case 4: return IsDryFor(MusicStarts, MusicEnds, minutes) ? Gathering.Music : Gathering.None;
                case 6: return IsDryFor(ExerciseStarts, ExerciseEnds, minutes) ? Gathering.Exercise : Gathering.None;
                default: return Gathering.None;
            }
        }

        /// <summary>True the first time on a day.</summary>
        public bool JoinGathering()
        {
            if (GatheringNow == Gathering.None || gatheringJoinedDay == Clock.Day) return false;
            gatheringJoinedDay = Clock.Day;
            GatheringsJoined++;
            return Done();
        }

        /// <summary>It is that time of the day, or so many minutes before it, and no rain sent everybody home. They don't come back after a shower.</summary>
        private bool IsDryFor(int start, int end, int before)
        {
            int now = Clock.MinuteOfDay;
            if (now < start - before || now >= end) return false;
            PlanRain();
            return now < rainFrom || rainUntil <= start;
        }

        private void RunGatherings()
        {
            Gathering now = GatheringNow;
            if (now == lastGathering) return;
            Gathering before = lastGathering;
            lastGathering = now;
            if (before != Gathering.None) GatheringEnded?.Invoke(before);
            if (now != Gathering.None) GatheringStarted?.Invoke(now);
            Done();
        }

        private void SaveGatherings(SaveData save)
        {
            save.gatheringsJoined = GatheringsJoined;
            save.gatheringJoinedDay = gatheringJoinedDay;
        }

        private void RestoreGatherings(SaveData save)
        {
            GatheringsJoined = save.gatheringsJoined;
            gatheringJoinedDay = save.gatheringJoinedDay;
        }
    }
}
