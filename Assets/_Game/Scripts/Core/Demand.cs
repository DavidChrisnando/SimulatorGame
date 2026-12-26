using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new reasons only at the end.
    public enum MissedReason { Full, NotClean, Price, TooExpensive, NoFacility, Declined, BookingBroken }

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

    /// <summary>What the rating does to the number of visitors.</summary>
    public enum RatingEffect { Fewer, None, More, MostVisitors }

    /// <summary>
    /// Decides how many people come each day. Each game has one number (the seed) that fixes this for every day, so
    /// loading a saved game doesn't change it, and different choices can be compared with the same people.
    /// </summary>
    internal static class Demand
    {
        // Guests look for a room between these times.
        private const int FirstVisitor = 10 * 60;
        private const int LastVisitor = 20 * 60;

        // The first one of the day comes between these times, soon after the last guests have left, so the morning never gets long.
        private const int EarliestFirst = 10 * 60 + 30;
        private const int LatestFirst = 11 * 60 + 30;

        // Below the lowest one, only the usual visitors of a weekday come. Each of the others brings one more visitor a day.
        private const double PoorRating = 3;
        private const double FairRating = 3.5;
        private const double GoodRating = 4;
        private const int ExtraTravellers = 1;
        private const int ExtraOnBusyMornings = 3;

        /// <summary>Saturday and Sunday, because day 1 is a Monday.</summary>
        public static bool IsWeekend(int day) => (day - 1) % 7 >= 5;

        /// <summary>What the reviews do to the number of visitors. The first few reviews change nothing, so one bad start is no problem.</summary>
        public static RatingEffect EffectOf(double rating, int reviews, EconomyValues values)
        {
            if (reviews < values.ReviewsBeforeRatingCounts) return RatingEffect.None;
            if (rating < PoorRating) return RatingEffect.Fewer;
            if (rating < FairRating) return RatingEffect.None;
            return rating < GoodRating ? RatingEffect.More : RatingEffect.MostVisitors;
        }

        /// <summary>The minutes when guests come looking for a room that day, the earliest first.</summary>
        public static List<long> PlanVisitors(int day, RatingEffect effect, EconomyValues values, int seed, Street street, double extraChance = 0, int stars = 0)
        {
            var random = new Random(seed + day * 2);
            int count = IsWeekend(day) ? values.VisitorsAtWeekend : values.VisitorsOnWeekday;
            if (random.NextDouble() < values.ExtraVisitorChance + extraChance) count++;
            // Someone always comes, so good service can always repair a poor rating.
            if (effect == RatingEffect.Fewer) count = Math.Max(1, values.VisitorsOnWeekday);
            if (effect == RatingEffect.More) count += 1;
            if (effect == RatingEffect.MostVisitors) count += Math.Max(2, stars + 1); // From the second star on, travellers from other cities find the hotel too, and from the third one tourists.
            if (street == Street.ManyTravellers) count += ExtraTravellers;
            if (IsEvent(day, values)) count += values.EventVisitors;

            var minutes = new List<long>();
            for (int i = 0; i < count; i++)
            {
                minutes.Add(GameClock.StartOfDay(day) + FirstVisitor + (long)(random.NextDouble() * (LastVisitor - FirstVisitor)));
            }
            if (minutes.Count == 0) return minutes;
            minutes.Sort();
            long opening = GameClock.StartOfDay(day) + FirstVisitor;
            minutes[0] = opening + EarliestFirst - FirstVisitor + (minutes[0] - opening) * (LatestFirst - EarliestFirst) / (LastVisitor - FirstVisitor);
            minutes.Sort(); // Another one may come even earlier.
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

        /// <summary>How many neighbours and travellers eat at the food stall that evening, on top of the guests.</summary>
        public static int Diners(int day, int usual, EconomyValues values, int seed)
        {
            var random = new Random(seed * 5 + day);
            int count = usual + random.Next(-1, 2) + (IsWeekend(day) ? 1 : 0);
            return Math.Max(0, IsEvent(day, values) ? count + values.EventDrinkers : count);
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
