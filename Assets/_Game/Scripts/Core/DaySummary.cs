using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>One day in numbers, added up from the transactions and the stays.</summary>
    public sealed class DaySummary
    {
        public int Day { get; }

        /// <summary>What guests paid that day, tips and breakfast included. Loans, purchases and starting money don't count.</summary>
        public long Income { get; }
        public long Tips { get; }

        /// <summary>What went to the seller of the land that day, without the down payment. Never below zero.</summary>
        public long Instalments { get; }

        /// <summary>What the warung got for the breakfast and drinks that were sold. Never below zero.</summary>
        public long FoodCost { get; }

        /// <summary>Sheets and soap that were ordered. Never below zero.</summary>
        public long SupplyCost { get; }

        /// <summary>What Sari got for cleaning. Never below zero.</summary>
        public long WageCost { get; }

        /// <summary>What was spent on the plot, rooms, mattresses, fans and their repair, and the breakfast display. Never below zero.</summary>
        public long Purchases { get; }

        /// <summary>How much the balance changed.</summary>
        public long MoneyChange => Income - FoodCost - SupplyCost - WageCost - Instalments - Purchases;

        public int GuestsPaid { get; }
        public int GuestsMissed { get; }

        public DaySummary(int day, IEnumerable<Transaction> transactions, IEnumerable<Stay> stays, IEnumerable<MissedGuest> missed)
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
                    case TransactionKind.BreakfastSales:
                    case TransactionKind.DrinkSales:
                        Income += item.amount;
                        break;
                    case TransactionKind.BreakfastFood:
                    case TransactionKind.DrinkCost:
                        FoodCost -= item.amount;
                        break;
                    case TransactionKind.Supplies:
                        SupplyCost -= item.amount;
                        break;
                    case TransactionKind.Wage:
                        WageCost -= item.amount;
                        break;
                    case TransactionKind.Instalment:
                        Instalments -= item.amount;
                        break;
                    default:
                        Purchases -= item.amount;
                        break;
                }
            }
            GuestsMissed = missed.Count(guest => GameClock.DayOf(guest.minute) == day);
            GuestsPaid = stays.Count(stay => GameClock.DayOf(stay.paidAt) == day);
        }
    }
}
