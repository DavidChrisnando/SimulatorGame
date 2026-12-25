using System;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum ToiletProblem { None, NoPaper, Dirty }

    /// <summary>
    /// The shared toilet. Now and then one thing is wrong with it, and never two at once. A guest who has to live with
    /// a problem that is left too long mentions it in the review.
    /// </summary>
    public sealed class Toilet
    {
        // Problems only start while the player and the guests are awake.
        private const int FirstHour = 8;
        private const int LastHour = 20;

        private readonly EconomyValues values;
        private readonly Func<double> random;
        private long startedAt;
        private long nextAt;

        public ToiletProblem Problem { get; private set; }

        /// <summary>Until this minute nobody minds.</summary>
        public long DueAt => startedAt + values.MinutesToFixToilet;

        internal Toilet(EconomyValues values, Func<double> random)
        {
            this.values = values;
            this.random = random;
        }

        internal void Restore(SaveData save)
        {
            Problem = save.toiletProblem;
            startedAt = save.toiletStartedAt;
            nextAt = save.toiletNextAt;
        }

        internal void Save(SaveData save)
        {
            save.toiletProblem = Problem;
            save.toiletStartedAt = startedAt;
            save.toiletNextAt = nextAt;
        }

        /// <summary>Looks once a minute if something goes wrong. Returns true when a new problem starts.</summary>
        internal bool Check(long now, int paidStays, bool isSomeoneStaying)
        {
            if (values.MostDaysBetweenToiletProblems <= 0 || Problem != ToiletProblem.None || paidStays < values.StaysBeforeToilet) return false;
            if (nextAt == 0) PlanNext(now);
            int hour = (int)(now % GameClock.MinutesPerDay) / 60;
            if (now < nextAt || hour < FirstHour || hour >= LastHour || !isSomeoneStaying) return false;
            Problem = random() < 0.5 ? ToiletProblem.NoPaper : ToiletProblem.Dirty;
            startedAt = now;
            return true;
        }

        internal bool IsLate(long now) => Problem != ToiletProblem.None && now > DueAt;

        internal void Fix(long now)
        {
            Problem = ToiletProblem.None;
            PlanNext(now);
        }

        private void PlanNext(long now)
        {
            double days = values.FewestDaysBetweenToiletProblems
                + random() * (values.MostDaysBetweenToiletProblems - values.FewestDaysBetweenToiletProblems);
            nextAt = now + (long)(days * GameClock.MinutesPerDay);
        }
    }
}
