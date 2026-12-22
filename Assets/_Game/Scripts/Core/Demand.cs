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

    // Saved games store these as numbers, so add new ones only at the end.
    public enum Street
    {
        /// <summary>Games from before streets differed.</summary>
        Ordinary,
        /// <summary>Few people buy breakfast, so the mattress is a good start.</summary>
        QuietMornings,
        /// <summary>Many people buy breakfast.</summary>
        BusyMornings,
        /// <summary>Many travellers want a room, but few neighbours buy breakfast or drinks. Kamar 2 beats the canopy.</summary>
        ManyTravellers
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
        // Each of these brings one more visitor a day.
        private const double FairRating = 3.5;
        private const double GoodRating = 4;
        private const int ExtraTravellers = 1;
        private const int ExtraOnBusyMornings = 3;

        /// <summary>Saturday and Sunday, because day 1 is a Monday.</summary>
        public static bool IsWeekend(int day) => (day - 1) % 7 >= 5;

        /// <summary>The minutes when guests come looking for a room that day, the earliest first.</summary>
        public static List<long> PlanVisitors(int day, double rating, int reviews, EconomyValues values, int seed, Street street)
        {
            var random = new Random(seed + day * 2);
            int count = IsWeekend(day) ? values.VisitorsAtWeekend : values.VisitorsOnWeekday;
            if (random.NextDouble() < values.ExtraVisitorChance) count++;
            if (reviews >= ReviewsBeforeRatingCounts && rating >= FairRating) count++;
            if (reviews >= ReviewsBeforeRatingCounts && rating >= GoodRating) count++;
            if (street == Street.ManyTravellers) count += ExtraTravellers;
            if (IsEvent(day, values)) count += values.EventVisitors;

            var minutes = new List<long>();
            for (int i = 0; i < count; i++)
            {
                minutes.Add(GameClock.StartOfDay(day) + FirstVisitor + (long)(random.NextDouble() * (LastVisitor - FirstVisitor)));
            }
            minutes.Sort();
            return minutes;
        }

        public static int MorningBuyers(int day, EconomyValues values, int seed, Street street)
        {
            var random = new Random(seed + day * 2 + 1);
            int fewest = values.FewestMorningBuyers + (IsWeekend(day) ? values.ExtraWeekendBuyers : 0);
            int spread = values.MostMorningBuyers - values.FewestMorningBuyers + 1;
            int buyers = fewest + random.Next(spread);
            if (street == Street.BusyMornings) return buyers + ExtraOnBusyMornings;
            return street == Street.Ordinary ? buyers : 0;
        }

        public static bool IsEvent(int day, EconomyValues values)
        {
            return values.DaysBetweenEvents > 0 && day >= values.FirstEventDay && (day - values.FirstEventDay) % values.DaysBetweenEvents == 0;
        }

        /// <summary>How many neighbours sit under the canopy that day, also when there is no canopy yet.</summary>
        public static int Drinkers(int day, EconomyValues values, int seed, Street street)
        {
            var random = new Random(seed * 3 + day);
            int count = values.FewestDrinkers + random.Next(values.MostDrinkers - values.FewestDrinkers + 1);
            if (street == Street.ManyTravellers) count /= 3;
            return IsEvent(day, values) ? count + values.EventDrinkers : count;
        }
    }
}
