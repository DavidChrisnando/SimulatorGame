using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about land and building rooms.
    public sealed partial class HotelGame
    {
        private const int RoomsForWestLand = 3;
        private const int FirstRoomWithOwnList = 4; // The steps of Kamar 1, 2 and 3 have names of their own in the values.

        /// <summary>The player bought the land beyond Kamar 3.</summary>
        public event Action LandBought;

        /// <summary>True once the player bought the land beyond Kamar 3.</summary>
        public bool HasWestLand { get; private set; }

        /// <summary>How many rooms this version of the game has, built or not.</summary>
        private int RoomCount => Math.Min(RoomPlan.Count, FirstRoomWithOwnList - 1 + (values.MoreRoomStages?.Count ?? 0));

        // Land

        public bool CanBuyPlot => !OwnsPlot && Wallet.Balance >= values.PlotPrice;

        /// <summary>Pays for the whole plot at once.</summary>
        public bool BuyPlot()
        {
            if (OwnsPlot || !Wallet.TrySpend(values.PlotPrice, TransactionKind.Land)) return false;
            OwnsPlot = true;
            return Done();
        }

        public bool HasSite(Site site)
        {
            switch (site)
            {
                case Site.Plot: return OwnsPlot;
                case Site.SideLand: return HasSideLand;
                case Site.WestLand: return HasWestLand;
                case Site.UpstairsWest: return HasLongFloor;
                default: return HasUpstairs;
            }
        }

        /// <summary>True if the floor for the next room up lies on top of this room, also while that room isn't built.</summary>
        public bool HasFloorAbove(int roomNumber)
        {
            int above = RoomPlan.RoomAbove(roomNumber);
            return above > 0 && HasSite(RoomPlan.Of(above).Site);
        }

        public bool HasSiteOf(Room room) => HasSite(RoomPlan.Of(room.Number).Site);

        public int BuiltRooms => rooms.Count(room => room.IsBuilt);

        public long WestLandCost => values.WestLandCost;

        /// <summary>True once three rooms are open, even if the player can't pay for the land yet.</summary>
        public bool IsWestLandForSale => !HasWestLand && BuiltRooms >= RoomsForWestLand && rooms.Any(room => RoomPlan.Of(room.Number).Site == Site.WestLand);

        public bool CanBuyWestLand => IsWestLandForSale && Wallet.Balance >= WestLandCost;

        public bool BuyWestLand()
        {
            if (!IsWestLandForSale || !Wallet.TrySpend(WestLandCost, TransactionKind.WestLand)) return false;
            HasWestLand = true;
            LandBought?.Invoke();
            return Done();
        }

        // Rooms

        // Kamar 1 is built in one step, and the others in several.
        private long[] StageCosts(Room room)
        {
            switch (room.Number)
            {
                case 1: return new[] { values.FirstRoomCost };
                case 2: return values.SecondRoomStages;
                case 3: return values.ThirdRoomStages;
                default: return values.MoreRoomStages[room.Number - FirstRoomWithOwnList];
            }
        }

        public int StageCount(Room room) => StageCosts(room).Length;

        /// <summary>The price of the next step.</summary>
        public long BuildCost(Room room) => StageCosts(room)[Math.Min(room.StagesPaid, StageCount(room) - 1)];

        /// <summary>What a room still costs until guests can use it, with the land or the floor it needs.</summary>
        public long BuildCostLeft(Room room)
        {
            Site site = RoomPlan.Of(room.Number).Site;
            long before = site == Site.WestLand && !HasWestLand ? WestLandCost
                : site == Site.Upstairs ? CostUntilStep(UpstairsStepsToFloor)
                : site == Site.UpstairsWest ? CostUntilStep(UpstairsStageCount) : 0;
            return before + StageCosts(room).Skip(room.StagesPaid).Sum();
        }

        private RoomState StateAfterBuilding(Room room) => room.StagesPaid >= StageCount(room) ? RoomState.Ready : RoomState.NotBuilt;

        /// <summary>True if this room is for sale, even if the player can't pay for it yet.</summary>
        public bool IsForSale(Room room)
        {
            // Kamar 2 waits until the business is open, so the player can't run out of money before that.
            return room.State == RoomState.NotBuilt && HasSiteOf(room) && (room.Number == 1 || IsOpen);
        }

        /// <summary>The room to compare with other investments: the next one that is possible, or else the last one that was.</summary>
        internal Room NextRoom
        {
            get
            {
                var possible = rooms.Skip(1).Where(room => RoomPlan.Of(room.Number).Site == Site.Plot || HasSiteOf(room) || IsSiteForSale(RoomPlan.Of(room.Number).Site)).ToList();
                return possible.FirstOrDefault(room => !room.IsBuilt) ?? possible.Last();
            }
        }

        private bool IsSiteForSale(Site site) => (site == Site.WestLand && IsWestLandForSale)
            || (site == (IsLongFloorNext ? Site.UpstairsWest : Site.Upstairs) && IsUpstairsForSale);

        public bool CanBuild(Room room) => IsForSale(room) && Wallet.Balance >= BuildCost(room);

        /// <summary>Pays for the next step. The player can wait as long as they like between two steps.</summary>
        public bool StartBuilding(Room room)
        {
            if (!IsForSale(room) || !Wallet.TrySpend(BuildCost(room), TransactionKind.BuildRoom, room.Number)) return false;
            room.StagesPaid++;
            room.State = RoomState.Building;
            IsSkipping = false; // Otherwise hours would pass while the workers are busy.
            return Done();
        }

        /// <summary>The workers finish one step. After the last one the room is ready for guests.</summary>
        public bool FinishBuilding(Room room)
        {
            if (room.State != RoomState.Building) return false;
            room.State = StateAfterBuilding(room);
            return Done();
        }
    }
}
