using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>What the player can look forward to. The words are in Texts.txt under "locked." with the same number, counted from 1.</summary>
    public enum LockedKind { Bank, Sari, RegularSupplier, SariSweeps, SariBringsTowels, WestLand, Room3, Bathroom, SpringBed, Decoration, Receptionist, Technician, Upstairs, Restaurant, PremiumBed }

    /// <summary>What is still needed. SariSkill is Sari's level in cleaning.</summary>
    public enum LockedNeed { Level, Star, Rooms, SariSkill }

    public readonly struct LockedThing
    {
        public LockedKind Kind { get; }
        public LockedNeed Need { get; }
        public int Has { get; }
        public int Needed { get; }

        internal LockedThing(LockedKind kind, LockedNeed need, int has, int needed)
        {
            Kind = kind;
            Need = need;
            Has = has;
            Needed = needed;
        }
    }

    // The part of the rules that tells what opens later, and how. It only reads the rules of the other parts and opens nothing itself.
    public sealed partial class HotelGame
    {
        /// <summary>Everything that isn't open yet. It is in the order in which a player usually gets there.</summary>
        public IReadOnlyList<LockedThing> LockedThings()
        {
            var found = new List<LockedThing>();
            void Add(LockedKind kind, LockedNeed need, int has, int needed)
            {
                if (has < needed) found.Add(new LockedThing(kind, need, has, needed));
            }

            Add(LockedKind.Bank, LockedNeed.Level, Level, LevelGoal.BankLevel);
            Add(LockedKind.Sari, LockedNeed.Level, Level, LevelGoal.CleanerLevel);
            Add(LockedKind.RegularSupplier, LockedNeed.Level, Level, LevelGoal.RegularLevel);
            if (Cleaner.IsHired)
            {
                int skill = SkillLevel(Worker.Sari, Skill.Cleaning);
                Add(LockedKind.SariSweeps, LockedNeed.SariSkill, skill, LevelForSweeping);
                Add(LockedKind.SariBringsTowels, LockedNeed.SariSkill, skill, LevelForTowels);
            }
            if (rooms.Count >= 3) Add(LockedKind.Room3, LockedNeed.Star, Stars, 1);
            AddExtra(LockedKind.Bathroom, RoomExtras.Bathroom);
            AddExtra(LockedKind.SpringBed, RoomExtras.SpringBed);
            if (Decor.Count > 0) Add(LockedKind.Decoration, LockedNeed.Star, Stars, Decor.Min(item => item.starsNeeded));
            if (!HasWestLand && HasPlaceAt(Site.WestLand)) Add(LockedKind.WestLand, LockedNeed.Rooms, BuiltRooms, RoomsForWestLand);
            if (HasHelper(HelperRole.Receptionist)) Add(LockedKind.Receptionist, LockedNeed.Rooms, BuiltRooms, RoomsNeededFor(HelperRole.Receptionist));
            if (HasHelper(HelperRole.Technician)) Add(LockedKind.Technician, LockedNeed.Rooms, BuiltRooms, RoomsNeededFor(HelperRole.Technician));
            if (UpstairsStagesPaid == 0 && UpstairsStageCount > 0 && HasPlaceAt(Site.Upstairs)) Add(LockedKind.Upstairs, LockedNeed.Rooms, BuiltRooms, RoomsForUpstairs);
            if (RestaurantLevel == 0 && RestaurantLevels.Count > 0) Add(LockedKind.Restaurant, LockedNeed.Star, Stars, RestaurantLevels[0].starsNeeded);
            AddExtra(LockedKind.PremiumBed, RoomExtras.PremiumBed);
            return found;

            void AddExtra(LockedKind kind, RoomExtras extra)
            {
                RoomExtraValues item = ValuesOf(extra);
                if (item != null && item.cost > 0) Add(kind, LockedNeed.Star, Stars, item.starsNeeded);
            }
        }

        private bool HasPlaceAt(Site site) => rooms.Any(room => RoomPlan.Of(room.Number).Site == site);
    }
}
