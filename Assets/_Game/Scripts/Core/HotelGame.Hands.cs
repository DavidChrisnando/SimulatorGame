using System;

namespace HotelJuragan.Core
{
    public enum HandItem { Towel, Paper, DirtySheet }

    /// <summary>What one press at the storage does, besides washing.</summary>
    public enum StorageAction { None, PutSheets, TakeTowels, TakePaper, PrepareTowels }

    /// <summary>How much is left of one thing in the storage. The screens give each its own colour.</summary>
    public enum SupplyLevel { Enough, Low, Empty }

    // The part of the rules about what the owner carries. Staff bring and take their own things.
    public sealed partial class HotelGame
    {
        /// <summary>The most towels and rolls of paper at once. Dirty sheets hang over an arm, so they never block the way.</summary>
        public const int HandSpace = 3;

        private const int LessonsInCarrying = 3;

        private int towelsInHands;
        private int papersInHands;
        private int sheetsInHands;
        private int towelsCarried;

        /// <summary>False during the first stays, when there is no storage yet. Then a towel is simply there.</summary>
        public bool CarriesByHand => values.CarriesByHand && UsesStock;

        public int InHands(HandItem item) => item == HandItem.Towel ? towelsInHands : item == HandItem.Paper ? papersInHands : sheetsInHands;

        public bool HasTowelForGuest => !CarriesByHand || towelsInHands > 0;

        /// <summary>Without any paper left, the owner asks for some at the warung, so the toilet can always be fixed.</summary>
        public bool HasPaperForToilet => !CarriesByHand || papersInHands > 0 || Stock.AmountOf(StockItem.Paper) == 0;

        /// <summary>True while a guest or the toilet waits for something that is still in the storage.</summary>
        public bool MustVisitStorage => CarriesByHand && (MissesPaper || TowelsMissing > 0);

        /// <summary>The same, for a player who hasn't done it a few times yet.</summary>
        public bool IsLearningToCarry => towelsCarried < LessonsInCarrying && MustVisitStorage;

        /// <summary>The dirty sheets in the owner's hands are needed in the machine.</summary>
        public bool MustPutSheets => sheetsInHands > 0 && !Laundry.IsRunning && HasSoapToWash
            && (Stock.AmountOf(StockItem.Sheet) == 0 || (Laundry.LoadsWashed == 0 && Laundry.Dirty + sheetsInHands >= 2));

        private bool MissesPaper => Toilet.Problem == ToiletProblem.NoPaper && papersInHands == 0 && Stock.AmountOf(StockItem.Paper) > 0;

        /// <summary>How many more towels the owner can and should take. A roll that the toilet needs keeps its place.</summary>
        private int TowelsMissing
        {
            get
            {
                // The screen asks this in every frame, so it makes no new objects.
                int waiting = 0;
                foreach (Guest guest in guests)
                {
                    if (IsWaitingForTowel(guest) && !WillStaffBringTowel(guest)) waiting++;
                }
                return Math.Max(0, Math.Min(waiting, SpaceForTowels) - towelsInHands);
            }
        }

        private int SpaceForTowels => HandSpace - papersInHands - (MissesPaper ? 1 : 0);

        /// <summary>What the owner does at the storage now. Washing goes before preparing towels for later.</summary>
        public StorageAction NextAtStorage
        {
            get
            {
                if (!CarriesByHand) return StorageAction.None;
                if (sheetsInHands > 0) return StorageAction.PutSheets;
                if (TowelsMissing > 0) return StorageAction.TakeTowels;
                if (MissesPaper) return StorageAction.TakePaper;
                return !CanWash && towelsInHands < Math.Min(BuiltRooms, SpaceForTowels) ? StorageAction.PrepareTowels : StorageAction.None;
            }
        }

        /// <summary>One press does everything that is needed: the dirty sheets go into the basket, and towels and paper come along.</summary>
        public bool UseStorage()
        {
            StorageAction action = NextAtStorage;
            if (action == StorageAction.None) return false;
            Laundry.Dirty += sheetsInHands;
            sheetsInHands = 0;
            if (action == StorageAction.PrepareTowels) towelsInHands = Math.Min(BuiltRooms, SpaceForTowels);
            bool takesPaper = MissesPaper;
            towelsInHands = Math.Min(towelsInHands + TowelsMissing, SpaceForTowels); // More than fit go back on the shelf.
            if (takesPaper) papersInHands += Stock.UseUpTo(StockItem.Paper, 1);
            return Done();
        }

        /// <summary>The bed has its fresh sheet, and the old one goes with whoever made it.</summary>
        private void TakeOldSheet(Worker worker)
        {
            if (worker == Worker.Owner && CarriesByHand) sheetsInHands++;
            else Laundry.Dirty++;
        }

        private void RestoreHands(SaveData save)
        {
            towelsInHands = Math.Min(HandSpace, save.towelsInHands);
            papersInHands = save.papersInHands;
            sheetsInHands = save.sheetsInHands;
            towelsCarried = save.towelsCarried;
        }

        private void SaveHands(SaveData save)
        {
            save.towelsInHands = towelsInHands;
            save.papersInHands = papersInHands;
            save.sheetsInHands = sheetsInHands;
            save.towelsCarried = towelsCarried;
        }
    }
}
