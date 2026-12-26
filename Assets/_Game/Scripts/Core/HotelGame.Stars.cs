using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    public enum StarNeed { Mattresses, Cooling, Facilities, Rating, Rooms, Bathrooms, Comfort, Restaurant, Parking }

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

    // The part of the rules about hotel stars. A star needs a good hotel, and money alone can't buy it.
    // The first one is the goal after Kamar 2, and opens the land for Kamar 3. The second one brings guests whose office pays, and the third one tourists.
    // A new need also gets its words in Texts.txt (star.goal and goal.star).
    public sealed partial class HotelGame
    {
        private const int LastStar = 3; // More stars need more rooms than this version has.
        private const double RatingForFirstStar = 4.0;
        private const double RatingForSecondStar = 4.3;
        private const int RoomsForFirstStar = 2;
        private const int RoomsForSecondStar = 4;
        private const int BathroomsForSecondStar = 2;
        private const double RatingForThirdStar = 4.5;
        private const int RoomsForThirdStar = 8;
        private const int RestaurantForThirdStar = 2;

        /// <summary>Gives the number of stars the hotel has now.</summary>
        public event Action<int> StarEarned;

        /// <summary>Once earned, a star stays, also when the rating goes down later.</summary>
        public int Stars { get; private set; }

        /// <summary>The empty land west of the hotel belongs to it from the first star.</summary>
        public bool HasSideLand => Stars > 0;

        public long StarPriceExtra => values.StarPriceExtra;

        /// <summary>True while the player can work on the next star: the first one from Kamar 2, the second one from Kamar 3 and the third one from Kamar 7.</summary>
        public bool IsStarAvailable => IsOpen && Stars < LastStar && BuiltRooms >= RoomsBeforeNextStar && rooms.Count >= RoomsForNextStar;

        private int RoomsForNextStar => Stars == 0 ? RoomsForFirstStar : Stars == 1 ? RoomsForSecondStar : RoomsForThirdStar;
        private int RoomsBeforeNextStar => Stars == 0 ? RoomsForFirstStar : RoomsForNextStar - 1;

        /// <summary>The average the reviews need for the next star.</summary>
        public double RatingForNextStar => Stars == 0 ? RatingForFirstStar : Stars == 1 ? RatingForSecondStar : RatingForThirdStar;

        /// <summary>What the next star needs. It only looks at how the hotel is now, so nothing extra is saved.</summary>
        public List<StarGoal> StarGoals()
        {
            if (Stars > 1) return GoalsForThirdStar();
            if (Stars > 0) return GoalsForSecondStar();
            return new List<StarGoal>
            {
                new StarGoal(StarNeed.Mattresses, rooms.Take(RoomsForFirstStar).Count(room => room.HasBetterMattress), RoomsForFirstStar),
                new StarGoal(StarNeed.Cooling, rooms.Take(RoomsForFirstStar).Count(room => room.HasFan), RoomsForFirstStar),
                new StarGoal(StarNeed.Facilities, (HasBreakfastDisplay ? 1 : 0) + (HasCanopy ? 1 : 0), 2),
                // Without enough reviews a rating says little.
                new StarGoal(StarNeed.Rating, ReviewCount < values.ReviewsBeforeRatingCounts ? 0 : Rating, RatingForFirstStar)
            };
        }

        private List<StarGoal> GoalsForSecondStar()
        {
            return new List<StarGoal>
            {
                new StarGoal(StarNeed.Rooms, BuiltRooms, RoomsForSecondStar),
                new StarGoal(StarNeed.Cooling, rooms.Count(room => room.IsBuilt && room.HasFan), Math.Max(RoomsForSecondStar, BuiltRooms)),
                new StarGoal(StarNeed.Bathrooms, rooms.Count(room => room.Has(RoomExtras.Bathroom)), BathroomsForSecondStar),
                new StarGoal(StarNeed.Rating, ReviewCount < values.ReviewsInRating ? 0 : Rating, RatingForSecondStar)
            };
        }

        private List<StarGoal> GoalsForThirdStar()
        {
            return new List<StarGoal>
            {
                new StarGoal(StarNeed.Rooms, BuiltRooms, RoomsForThirdStar),
                new StarGoal(StarNeed.Comfort, rooms.Count(room => room.IsBuilt && room.HasAc && room.Has(RoomExtras.Bathroom)), Math.Max(RoomsForThirdStar, BuiltRooms)),
                new StarGoal(StarNeed.Restaurant, RestaurantLevel, RestaurantForThirdStar),
                new StarGoal(StarNeed.Parking, StyleOf(DecorSlot.Parking) > 0 ? 1 : 0, 1),
                new StarGoal(StarNeed.Rating, ReviewCount < values.ReviewsInRating ? 0 : Rating, RatingForThirdStar)
            };
        }

        public bool CanAskForStar => IsStarAvailable && StarGoals().All(goal => goal.IsReached);

        /// <summary>The player asks for the inspection. It is free, and it can't fail once everything on the list is there.</summary>
        public bool AskForStar()
        {
            if (!CanAskForStar) return false;
            Stars++;
            StarEarned?.Invoke(Stars);
            OpenAreas(Stars);
            return Done();
        }

        /// <summary>Something to buy for a room for the next star, or null when that doesn't help now.</summary>
        public Upgrade? UpgradeForStar(out Room room)
        {
            room = null;
            if (Stars == 0 || !IsStarAvailable) return null;
            if (Stars > 1) return NextNeededUpgrade(out room);
            room = rooms.Find(one => one.IsBuilt && !one.HasFan);
            if (room != null) return room.HasBetterMattress ? FanUpgrade : MattressUpgrade;
            if (rooms.Count(one => one.Has(RoomExtras.Bathroom)) >= BathroomsForSecondStar || !IsExtraKnown(RoomExtras.Bathroom)) return null;
            room = rooms.Find(one => one.IsBuilt && !one.Has(RoomExtras.Bathroom));
            return room == null ? (Upgrade?)null : BathroomUpgrade;
        }

        // Guests from an office

        /// <summary>
        /// From the second star on, some guests are sent by their office. They want an AC and a bathroom, and pay more for that.
        /// They only come while the reviews are as good as they were for the star, so good care keeps paying.
        /// </summary>
        public bool DoOfficesSendGuests => Stars >= 2 && values.OfficeGuestChance > 0 && Rating >= RatingForSecondStar;

        public long OfficeExtra => values.OfficeExtra;
        public double RatingForOffices => RatingForSecondStar;

        private Guest NewOfficeGuest()
        {
            return new Guest(false) { Number = (int)(random() * 1000), IsFromOffice = true, Wishes = Facilities.Ac | Facilities.Bathroom };
        }
    }
}
