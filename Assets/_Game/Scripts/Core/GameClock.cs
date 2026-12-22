using System;

namespace HotelJuragan.Core
{
    /// <summary>The one clock of the game. Everything that happens is recorded as a minute on it.</summary>
    public sealed class GameClock
    {
        public const int MinutesPerDay = 24 * 60;

        /// <summary>The minute of the day at which a night is over. Someone who comes after midnight still sleeps that night.</summary>
        public const int NightEnds = 6 * 60;

        /// <summary>A new game starts on day 1 at 08.00.</summary>
        public const long StartMinute = 8 * 60;

        /// <summary>Minutes since midnight at the start of day 1. It never goes back.</summary>
        public long Minute { get; private set; }

        public int Day => DayOf(Minute);
        public int MinuteOfDay => MinuteOfDayOf(Minute);

        public GameClock(long minute)
        {
            if (minute < 0) throw new ArgumentOutOfRangeException(nameof(minute));
            Minute = minute;
        }

        internal void AddMinute() => Minute++;

        public static int DayOf(long minute) => (int)(minute / MinutesPerDay) + 1;

        public static int MinuteOfDayOf(long minute) => (int)(minute % MinutesPerDay);

        /// <summary>The first minute of a day. Day 1 starts at 0.</summary>
        public static long StartOfDay(int day) => (day - 1) * (long)MinutesPerDay;

        /// <summary>The Indonesian way to write a time, such as 16.20.</summary>
        public static string FormatTime(long minute)
        {
            int ofDay = MinuteOfDayOf(minute);
            return $"{ofDay / 60:00}.{ofDay % 60:00}";
        }
    }
}
