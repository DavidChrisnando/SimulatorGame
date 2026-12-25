using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new kinds only at the end.
    // OldInstalment is only in saves from before 23 December 2026, when the land was paid in parts.
    public enum TransactionKind { OpeningBalance, Land, OldInstalment, BuildRoom, Mattress, RoomPayment, Tip, TestMoney, BreakfastDisplay, BreakfastSales, BreakfastFood, Supplies, Canopy, DrinkSales, DrinkCost, Wage, Fan, Technician, Ac, Storage, BankDeposit, BankWithdrawal, BankInterest, AdBonus, Tax, WestLand, Bathroom, Upstairs, ReceptionistWage, TechnicianWage, Utilities, Refund, Decoration, Restaurant, MealSales, MealCost, Bed, WarungJob, Furniture, FamilyHelp }

    /// <summary>One change of the player's money. Nothing changes it after it is recorded.</summary>
    [Serializable]
    public sealed class Transaction
    {
        /// <summary>Counts up from 1 and is never used twice.</summary>
        public int id;
        public long minute;
        /// <summary>Above zero for money coming in, below zero for money going out.</summary>
        public long amount;
        public TransactionKind kind;
        /// <summary>0 when it isn't about one room.</summary>
        public int roomNumber;
        /// <summary>The stay this belongs to, or 0.</summary>
        public int stayNumber;
    }

    /// <summary>The player's money. The list of transactions is the only truth: the balance is their sum.</summary>
    public sealed class Wallet
    {
        private readonly List<Transaction> transactions = new List<Transaction>();
        private readonly GameClock clock;

        public long Balance { get; private set; }
        public IReadOnlyList<Transaction> Transactions => transactions;

        public Wallet(long openingBalance, GameClock clock)
        {
            if (openingBalance < 0) throw new ArgumentOutOfRangeException(nameof(openingBalance));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Record(openingBalance, TransactionKind.OpeningBalance, 0, 0);
        }

        /// <summary>Continues with the transactions of a saved game.</summary>
        public Wallet(IEnumerable<Transaction> saved, GameClock clock)
        {
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
            transactions.AddRange(saved);
            Balance = transactions.Sum(item => item.amount);
        }

        /// <summary>
        /// Returns false and changes nothing when this stay has already paid for the same thing,
        /// so pressing twice or loading a saved game can never charge a guest again.
        /// </summary>
        public bool TryEarn(long amount, TransactionKind kind, int roomNumber, int stayNumber)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (stayNumber <= 0) throw new ArgumentOutOfRangeException(nameof(stayNumber));
            if (transactions.Any(item => item.stayNumber == stayNumber && item.kind == kind)) return false;
            Record(amount, kind, roomNumber, stayNumber);
            return true;
        }

        /// <summary>Records what was sold in one day. Returns false and changes nothing when that day already has an entry of this kind.</summary>
        public bool TryEarnForToday(long amount, TransactionKind kind)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (transactions.Any(item => item.kind == kind && GameClock.DayOf(item.minute) == clock.Day)) return false;
            Record(amount, kind, 0, 0);
            return true;
        }

        /// <summary>For a small job. The caller makes sure that each job is paid once.</summary>
        public void EarnForJob(long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Record(amount, TransactionKind.WarungJob, 0, 0);
        }

        /// <summary>The caller makes sure that it comes only once. It never counts as income.</summary>
        public void ReceiveFamilyHelp(long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Record(amount, TransactionKind.FamilyHelp, 0, 0);
        }

        /// <summary>Returns false and changes nothing when there isn't enough money.</summary>
        public bool TrySpend(long amount, TransactionKind kind, int roomNumber = 0, int stayNumber = 0)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Balance) return false;
            Record(-amount, kind, roomNumber, stayNumber);
            return true;
        }

        /// <summary>What is in the bank. It is still the player's money, but it can't be spent before it is taken out.</summary>
        public long Savings => -transactions.Where(IsBankTransfer).Sum(item => item.amount);

        private static bool IsBankTransfer(Transaction item) => item.kind == TransactionKind.BankDeposit || item.kind == TransactionKind.BankWithdrawal;

        /// <summary>The savings that stayed in the bank for the whole day: the least that was there at any time.</summary>
        public long SavingsAllDay(int day)
        {
            long now = -transactions.Where(item => IsBankTransfer(item) && GameClock.DayOf(item.minute) < day).Sum(item => item.amount);
            long least = now;
            foreach (Transaction item in transactions.Where(item => IsBankTransfer(item) && GameClock.DayOf(item.minute) == day))
            {
                now -= item.amount;
                least = Math.Min(least, now);
            }
            return least;
        }

        /// <summary>Takes money out of the bank. Returns false and changes nothing when there is less in it.</summary>
        public bool TryWithdraw(long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Savings) return false;
            Record(amount, TransactionKind.BankWithdrawal, 0, 0);
            return true;
        }

        /// <summary>Only for testing in the Editor. It never counts as income.</summary>
        public void AddTestMoney(long amount) => Record(amount, TransactionKind.TestMoney, 0, 0);

        private void Record(long amount, TransactionKind kind, int roomNumber, int stayNumber)
        {
            Balance += amount;
            transactions.Add(new Transaction
            {
                id = transactions.Count == 0 ? 1 : transactions[transactions.Count - 1].id + 1,
                minute = clock.Minute,
                amount = amount,
                kind = kind,
                roomNumber = roomNumber,
                stayNumber = stayNumber
            });
        }
    }
}
