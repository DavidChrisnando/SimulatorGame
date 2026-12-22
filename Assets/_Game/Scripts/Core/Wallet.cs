using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    public readonly struct WalletEntry
    {
        public readonly long Amount;
        public readonly string Reason;

        public WalletEntry(long amount, string reason)
        {
            Amount = amount;
            Reason = reason;
        }
    }

    /// <summary>The player's money. Every change is recorded with a reason.</summary>
    public sealed class Wallet
    {
        private readonly List<WalletEntry> entries = new List<WalletEntry>();

        public long Balance { get; private set; }
        public IReadOnlyList<WalletEntry> Entries => entries;

        public Wallet(long startingCash, string reason = "Starting cash")
        {
            if (startingCash < 0) throw new ArgumentOutOfRangeException(nameof(startingCash));
            Record(startingCash, reason);
        }

        public void Earn(long amount, string reason)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Record(amount, reason);
        }

        /// <summary>Returns false and changes nothing when there isn't enough money.</summary>
        public bool TrySpend(long amount, string reason)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Balance) return false;
            Record(-amount, reason);
            return true;
        }

        private void Record(long amount, string reason)
        {
            Balance += amount;
            entries.Add(new WalletEntry(amount, reason));
        }
    }
}
