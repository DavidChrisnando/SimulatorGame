using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    public enum StarNeed { Mattresses, Cooling, Facilities, Rating }

    /// <summary>One line of the checklist for a star.</summary>
    public sealed class StarGoal
    {
        public StarNeed Need { get; }
        public double Done { get; }
        public double Needed { get; }
        public bool IsReached => Done >= Needed;

        internal StarGoal(StarNeed need, double done, double needed)
        {
            Need = need;
            Done = done;
            Needed = needed;
        }
    }

    // The part of the rules about hotel stars: the goal after Kamar 2, which opens the land for Kamar 3. A star needs a good hotel, and money alone can't buy it.
    public sealed partial class HotelGame
    {
        private const int LastStar = 1; // More stars need more rooms than this version has.
        private const int RoomsForStar = 2;
        private const double RatingForStar = 4.0;

        /// <summary>Gives the number of stars the hotel has now.</summary>
        public event Action<int> StarEarned;

        /// <summary>Once earned, a star stays, also when the rating goes down later.</summary>
        public int Stars { get; private set; }

        /// <summary>The empty land west of the hotel belongs to it from the first star.</summary>
        public bool HasSideLand => Stars > 0;

        public long StarPriceExtra => values.StarPriceExtra;

        /// <summary>True from Kamar 2 until the last star of this version.</summary>
        public bool IsStarAvailable => IsOpen && Stars < LastStar && rooms[RoomsForStar - 1].IsBuilt;

        /// <summary>What the next star needs. It only looks at how the hotel is now, so nothing extra is saved.</summary>
        public List<StarGoal> StarGoals()
        {
            return new List<StarGoal>
            {
                new StarGoal(StarNeed.Mattresses, rooms.Take(RoomsForStar).Count(room => room.HasBetterMattress), RoomsForStar),
                new StarGoal(StarNeed.Cooling, rooms.Take(RoomsForStar).Count(room => room.HasFan), RoomsForStar),
                new StarGoal(StarNeed.Facilities, (HasBreakfastDisplay ? 1 : 0) + (HasCanopy ? 1 : 0), 2),
                // Without enough reviews a rating says little.
                new StarGoal(StarNeed.Rating, ReviewCount < values.ReviewsBeforeRatingCounts ? 0 : Rating, RatingForStar)
            };
        }

        public bool CanAskForStar => IsStarAvailable && StarGoals().All(goal => goal.IsReached);

        /// <summary>The player asks for the inspection. It is free, and it can't fail once everything on the list is there.</summary>
        public bool AskForStar()
        {
            if (!CanAskForStar) return false;
            Stars++;
            StarEarned?.Invoke(Stars);
            return Done();
        }
    }
}
