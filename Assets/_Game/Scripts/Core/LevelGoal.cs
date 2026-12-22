using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    public enum GoalKind { Stays, Requests }

    /// <summary>
    /// One thing the business must have done to reach a level. Goals only count what has already happened, and those
    /// numbers never go down. So a level is never lost, nothing extra is saved, and older saves get what they earned.
    /// </summary>
    public sealed class LevelGoal
    {
        /// <summary>The highest level in this version of the game.</summary>
        public const int LastLevel = 3;

        public GoalKind Kind { get; }
        public int Done { get; }
        public int Needed { get; }
        public bool IsReached => Done >= Needed;

        private LevelGoal(GoalKind kind, int done, int needed)
        {
            Kind = kind;
            Done = done;
            Needed = needed;
        }

        /// <summary>What is needed for a level. Level 1 only needs the business to be open.</summary>
        internal static List<LevelGoal> For(int level, IReadOnlyList<Stay> stays)
        {
            int finished = stays.Count(stay => stay.HasLeft);
            int requests = stays.Count(stay => stay.towelGivenAt > 0);
            var goals = new List<LevelGoal>();
            if (level == 2) goals.Add(new LevelGoal(GoalKind.Stays, finished, 3));
            if (level == 3)
            {
                goals.Add(new LevelGoal(GoalKind.Stays, finished, 8));
                goals.Add(new LevelGoal(GoalKind.Requests, requests, 1));
            }
            return goals;
        }
    }
}
