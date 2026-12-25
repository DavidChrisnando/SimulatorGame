using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the second floor: first a stronger building, then the stairs and the floor itself, and much later a longer
    // floor to the west. Its rooms follow the same rules as every other room.
    public sealed partial class HotelGame
    {
        private const int StepsToFloor = 2; // Every step after these makes the floor longer.
        private const int RoomsForUpstairs = 4;
        private const int RoomsForLongFloor = 6;
        private const int StarsForLongFloor = 2;
        private const double RatingForUpstairs = 4.0;

        /// <summary>The workers finished one step. The number counts from 1.</summary>
        public event Action<int> UpstairsGrew;

        /// <summary>How many steps are paid for.</summary>
        public int UpstairsStagesPaid { get; private set; }

        /// <summary>True while the workers are busy with a step.</summary>
        public bool IsUpstairsBeingBuilt { get; private set; }

        public int UpstairsStageCount => values.UpstairsStages?.Length ?? 0;

        /// <summary>The steps that can be seen, without the one the workers are busy with.</summary>
        public int UpstairsStagesDone => UpstairsStagesPaid - (IsUpstairsBeingBuilt ? 1 : 0);

        /// <summary>True once people can walk up the stairs.</summary>
        public bool HasUpstairs => UpstairsStageCount > 0 && UpstairsStagesDone >= UpstairsStepsToFloor;

        /// <summary>True once the floor goes on above Kamar 3 and Kamar 4.</summary>
        public bool HasLongFloor => UpstairsStagesDone > StepsToFloor;

        /// <summary>How many steps it takes until people can walk upstairs.</summary>
        public int UpstairsStepsToFloor => Math.Min(StepsToFloor, UpstairsStageCount);

        /// <summary>True if the next step only makes the floor longer.</summary>
        public bool IsLongFloorNext => UpstairsStagesPaid >= StepsToFloor;

        /// <summary>
        /// True from four rooms on, also while the guests aren't happy enough yet, so the player can see what is still needed.
        /// The longer floor comes with six rooms and two stars. Without rooms for it there is no reason to build one.
        /// </summary>
        public bool IsUpstairsOffered => UpstairsStagesPaid < UpstairsStageCount && !IsUpstairsBeingBuilt
            && (IsLongFloorNext ? BuiltRooms >= RoomsForLongFloor && Stars >= StarsForLongFloor : BuiltRooms >= RoomsForUpstairs)
            && rooms.Any(room => RoomPlan.Of(room.Number).Site == (IsLongFloorNext ? Site.UpstairsWest : Site.Upstairs));

        /// <summary>The bank and the neighbours only trust a hotel that guests like. Once the work has started, that no longer matters.</summary>
        public bool IsLikedEnoughForUpstairs => UpstairsStagesPaid > 0 || (ReviewCount >= values.ReviewsBeforeRatingCounts && Rating >= RatingForUpstairs);

        public double RatingNeededForUpstairs => RatingForUpstairs;

        /// <summary>True if the next step is for sale, even if the player can't pay for it yet.</summary>
        public bool IsUpstairsForSale => IsUpstairsOffered && IsLikedEnoughForUpstairs;

        /// <summary>The price of the next step.</summary>
        public long UpstairsCost => UpstairsStageCount == 0 ? 0 : values.UpstairsStages[Math.Min(UpstairsStagesPaid, UpstairsStageCount - 1)];

        private long CostUntilStep(int step) => values.UpstairsStages?.Take(step).Skip(UpstairsStagesPaid).Sum() ?? 0;

        public bool CanBuildUpstairs => IsUpstairsForSale && Wallet.Balance >= UpstairsCost;

        public bool StartUpstairs()
        {
            if (!IsUpstairsForSale || !Wallet.TrySpend(UpstairsCost, TransactionKind.Upstairs)) return false;
            UpstairsStagesPaid++;
            IsUpstairsBeingBuilt = true;
            IsSkipping = false; // Otherwise hours would pass while the workers are busy.
            return Done();
        }

        public bool FinishUpstairs()
        {
            if (!IsUpstairsBeingBuilt) return false;
            IsUpstairsBeingBuilt = false;
            UpstairsGrew?.Invoke(UpstairsStagesPaid);
            return Done();
        }

        // A step the workers are busy with is already paid for, so it is finished after loading.
        private void SaveUpstairs(SaveData save)
        {
            save.upstairsStages = UpstairsStagesPaid;
            save.hasUpstairs = UpstairsStageCount > 0 && UpstairsStagesPaid >= UpstairsStepsToFloor;
        }

        // A later version may have more or fewer steps. Someone who had the floor keeps it.
        private void RestoreUpstairs(SaveData save)
        {
            UpstairsStagesPaid = save.hasUpstairs
                ? Math.Max(UpstairsStepsToFloor, Math.Min(save.upstairsStages, UpstairsStageCount))
                : Math.Max(0, Math.Min(save.upstairsStages, UpstairsStepsToFloor - 1));
        }
    }
}
