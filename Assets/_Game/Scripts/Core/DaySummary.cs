using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>One day in numbers, added up from the transactions and the stays.</summary>
    public sealed class DaySummary
    {
        public int Day { get; }

        /// <summary>What guests paid that day, tips included. Loans, purchases and starting money don't count.</summary>
        public long Income { get; }
        public long Tips { get; }

        /// <summary>What went to the seller of the land that day, without the down payment. Never below zero.</summary>
        public long Instalments { get; }

        /// <summary>What was spent on the plot, rooms and mattresses. Never below zero.</summary>
        public long Purchases { get; }

        /// <summary>How much the balance changed.</summary>
        public long MoneyChange => Income - Instalments - Purchases;

        public int GuestsPaid { get; }

        public DaySummary(int day, IEnumerable<Transaction> transactions, IEnumerable<Stay> stays)
        {
            Day = day;
            foreach (Transaction item in transactions.Where(item => GameClock.DayOf(item.minute) == day))
            {
                switch (item.kind)
                {
                    case TransactionKind.OpeningBalance:
                    case TransactionKind.TestMoney:
                        break;
                    case TransactionKind.RoomPayment:
                        Income += item.amount;
                        break;
                    case TransactionKind.Tip:
                        Income += item.amount;
                        Tips += item.amount;
                        break;
                    case TransactionKind.Instalment:
                        Instalments -= item.amount;
                        break;
                    default:
                        Purchases -= item.amount;
                        break;
                }
            }
            GuestsPaid = stays.Count(stay => GameClock.DayOf(stay.paidAt) == day);
        }
    }
}
