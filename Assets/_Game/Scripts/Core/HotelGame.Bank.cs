using System;

namespace HotelJuragan.Core
{
    // The part of the rules about the bank account.
    public sealed partial class HotelGame
    {
        public bool HasBank => Level >= LevelGoal.BankLevel;
        public long Savings => Wallet.Savings;

        /// <summary>The most the bank takes, so saving never earns more than running the hotel.</summary>
        public long MostSavings => values.MostSavings;

        /// <summary>One tap puts in or takes out this much.</summary>
        public long SavingsStep => values.SavingsStep;

        /// <summary>For each whole day in the bank, in percent.</summary>
        public int InterestPercent => values.InterestPercent;

        /// <summary>What the bank pays at midnight if nothing is taken out.</summary>
        public long NextInterest => InterestOn(Wallet.SavingsAllDay(Clock.Day));

        public bool CanDeposit => HasBank && Wallet.Balance >= SavingsStep && Savings + SavingsStep <= MostSavings;
        public bool CanWithdraw => Savings > 0;

        public bool Deposit()
        {
            return CanDeposit && Wallet.TrySpend(SavingsStep, TransactionKind.BankDeposit) && Done();
        }

        /// <summary>Takes out one step, or everything. The money can be used at once.</summary>
        public bool Withdraw(bool everything)
        {
            return CanWithdraw && Wallet.TryWithdraw(everything ? Savings : Math.Min(SavingsStep, Savings)) && Done();
        }

        private long InterestOn(long amount) => amount * InterestPercent / 100;

        /// <summary>At midnight, for the day that just ended.</summary>
        private void PayInterest()
        {
            long interest = InterestOn(Wallet.SavingsAllDay(Clock.Day - 1));
            if (interest > 0) Wallet.TryEarnForToday(interest, TransactionKind.BankInterest);
        }
    }
}
