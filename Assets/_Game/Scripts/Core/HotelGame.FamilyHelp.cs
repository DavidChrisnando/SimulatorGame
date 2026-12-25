using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// "Bantuan keluarga": money that a game from before 23 December 2026 gets once. Those games had almost nothing left after
    /// Kamar 1, and a new game has more. docs/ECONOMY.md explains the amount.
    /// </summary>
    public sealed partial class HotelGame
    {
        public long FamilyHelp => values.FamilyHelp;

        /// <summary>True for an open hotel with only Kamar 1 that began with less than a new game does now, until it got the money.</summary>
        public bool IsFamilyHelpWaiting =>
            FamilyHelp > 0 && IsOpen && rooms[0].IsBuilt && rooms.Count(room => room.IsBuilt) == 1
            && Wallet.Transactions.Any(IsForFirstRoom) // Without it nobody knows how the game began.
            && Wallet.Transactions.All(item => item.kind != TransactionKind.FamilyHelp)
            && Wallet.Transactions.Where(IsPartOfStart).Sum(item => item.amount) + FamilyHelp <= values.StartingCash - values.FirstRoomCost;

        /// <summary>Returns false and changes nothing if this game doesn't get the money, or already has it.</summary>
        public bool ReceiveFamilyHelp()
        {
            if (!IsFamilyHelpWaiting) return false;
            Wallet.ReceiveFamilyHelp(FamilyHelp);
            return Done();
        }

        private static bool IsForFirstRoom(Transaction item) => item.kind == TransactionKind.BuildRoom && item.roomNumber == 1;

        private static bool IsPartOfStart(Transaction item) =>
            IsForFirstRoom(item) || item.kind == TransactionKind.OpeningBalance || item.kind == TransactionKind.Land || item.kind == TransactionKind.OldInstalment;
    }
}
