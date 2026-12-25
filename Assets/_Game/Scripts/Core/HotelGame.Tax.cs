using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the weekly tax. It makes the game a little harder, long after the start.
    public sealed partial class HotelGame
    {
        private const int DaysInWeek = 7;
        private const int TaxNewsTime = 9 * 60 + 30; // After Pak RT's other news and the breakfast sale.
        private const int TaxTime = 10 * 60; // After Sari got her wage.

        /// <summary>Pak RT tells about the first tax. Gives the days until then: 7 or 1.</summary>
        public event Action<int> TaxAnnounced;

        /// <summary>Gives the amount that was paid.</summary>
        public event Action<long> TaxPaid;

        /// <summary>A Monday, or 0 while no tax is planned.</summary>
        public int FirstTaxDay { get; private set; }

        public int TaxPercent => values.TaxPercent;

        /// <summary>The day of the next payment, or 0 while no tax is planned.</summary>
        public int NextTaxDay
        {
            get
            {
                if (values.TaxPercent <= 0 || FirstTaxDay == 0) return 0;
                int from = Clock.MinuteOfDay < TaxTime ? Clock.Day : Clock.Day + 1;
                if (from <= FirstTaxDay) return FirstTaxDay;
                return from + (DaysInWeek - (from - FirstTaxDay) % DaysInWeek) % DaysInWeek;
            }
        }

        /// <summary>The next tax, for the rooms that are paid so far.</summary>
        public long ExpectedTax => NextTaxDay == 0 ? 0 : TaxOn(NextTaxDay);

        /// <summary>The tax of a Monday is for the rooms of the seven days before. Whole thousands are easier to read.</summary>
        private long TaxOn(int day)
        {
            long income = Wallet.Transactions
                .Where(item => item.kind == TransactionKind.RoomPayment && GameClock.DayOf(item.minute) >= day - DaysInWeek && GameClock.DayOf(item.minute) < day)
                .Sum(item => item.amount);
            return income * values.TaxPercent / 100 / 1000 * 1000;
        }

        /// <summary>
        /// At midnight. The first tax is planned when Kamar 2 is there, so a saved game that already had it also hears
        /// about it in time. Turning the tax off forgets the plan.
        /// </summary>
        private void PlanTax()
        {
            if (values.TaxPercent <= 0) FirstTaxDay = 0;
            else if (FirstTaxDay == 0 && rooms.Skip(1).Any(room => room.IsBuilt))
            {
                int earliest = Clock.Day + Math.Max(DaysInWeek + 1, values.DaysBeforeTax);
                FirstTaxDay = earliest + (DaysInWeek - (earliest - 1) % DaysInWeek) % DaysInWeek; // Day 1 is a Monday.
            }
        }

        private void TellAboutTax()
        {
            int days = FirstTaxDay - Clock.Day;
            if (days != DaysInWeek && days != 1) return;
            IsSkipping = false;
            TaxAnnounced?.Invoke(days);
            Done();
        }

        /// <summary>Every Monday, for the rooms of the seven days before. Someone with too little money only pays what is there.</summary>
        private void PayTax()
        {
            if (values.TaxPercent <= 0 || FirstTaxDay == 0 || Clock.Day < FirstTaxDay || (Clock.Day - FirstTaxDay) % DaysInWeek != 0) return;
            long tax = Math.Min(Wallet.Balance, TaxOn(Clock.Day));
            if (tax <= 0 || !Wallet.TrySpend(tax, TransactionKind.Tax)) return;
            TaxPaid?.Invoke(tax);
            Done();
        }
    }
}
