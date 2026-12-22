using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new reasons only at the end.
    public enum MissedReason { Full, NotClean, Price }

    /// <summary>A guest who wanted a room but didn't stay.</summary>
    [Serializable]
    public sealed class MissedGuest
    {
        public long minute;
        public int guestNumber;
        public MissedReason reason;
    }

    /// <summary>How many people passed by to buy breakfast on one morning, also when there was nothing to buy.</summary>
    [Serializable]
    public sealed class Morning
    {
        public int day;
        public int buyers;
    }

    /// <summary>
    /// Decides how many people come each day. Each game has one number (the seed) that fixes this for every day, so
    /// loading a saved game doesn't change it, and different choices can be compared with the same people.
    /// </summary>
    internal static class Demand
    {
        // Guests look for a room between these times.
        private const int FirstVisitor = 10 * 60;
        private const int LastVisitor = 20 * 60;

        private const int ReviewsBeforeRatingCounts = 3;
        private const double GoodRating = 4;

        /// <summary>Saturday and Sunday, because day 1 is a Monday.</summary>
        public static bool IsWeekend(int day) => (day - 1) % 7 >= 5;

        /// <summary>The minutes when guests come looking for a room that day, the earliest first.</summary>
        public static List<long> PlanVisitors(int day, double rating, int reviews, EconomyValues values, int seed)
        {
            var random = new Random(seed + day * 2);
            int count = IsWeekend(day) ? values.VisitorsAtWeekend : values.VisitorsOnWeekday;
            if (random.NextDouble() < values.ExtraVisitorChance) count++;
            if (reviews >= ReviewsBeforeRatingCounts && rating >= GoodRating) count++;

            var minutes = new List<long>();
            for (int i = 0; i < count; i++)
            {
                minutes.Add(GameClock.StartOfDay(day) + FirstVisitor + (long)(random.NextDouble() * (LastVisitor - FirstVisitor)));
            }
            minutes.Sort();
            return minutes;
        }

        public static int MorningBuyers(int day, EconomyValues values, int seed)
        {
            var random = new Random(seed + day * 2 + 1);
            int fewest = values.FewestMorningBuyers + (IsWeekend(day) ? values.ExtraWeekendBuyers : 0);
            int spread = values.MostMorningBuyers - values.FewestMorningBuyers + 1;
            return fewest + random.Next(spread);
        }
    }
}
