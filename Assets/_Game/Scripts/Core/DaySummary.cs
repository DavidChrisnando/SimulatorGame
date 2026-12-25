using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>One day or several days in numbers, added up from the transactions and the stays.</summary>
    public sealed class DaySummary
    {
        /// <summary>The last day of the period.</summary>
        public int Day { get; }

        /// <summary>What came in that day: rooms, tips, food, drinks and interest. Loans, purchases and starting money don't count.</summary>
        public long Income { get; }
        public long Tips { get; }

        /// <summary>The part of the income from breakfast and drinks.</summary>
        public long FoodSales { get; }

        /// <summary>The part of the income from the bank.</summary>
        public long Interest { get; }

        /// <summary>The part of the income from small jobs for neighbours.</summary>
        public long JobIncome { get; }
        public long RoomIncome => Income - Tips - FoodSales - Interest - JobIncome;

        /// <summary>What the warung got for the breakfast and drinks that were sold. Never below zero.</summary>
        public long FoodCost { get; }

        /// <summary>What was ordered for the hotel, with electricity and water. Never below zero.</summary>
        public long SupplyCost { get; }

        /// <summary>What Sari and the other helpers got. Never below zero.</summary>
        public long WageCost { get; }

        /// <summary>What the technician got. Never below zero.</summary>
        public long RepairCost { get; }

        /// <summary>The weekly tax. Never below zero.</summary>
        public long TaxCost { get; }

        /// <summary>What was spent to make the hotel better, such as rooms, mattresses and fans. Never below zero.</summary>
        public long Purchases { get; }

        /// <summary>What the day itself earned. Buying something for the hotel doesn't make it a bad day.</summary>
        public long Profit => Income - FoodCost - SupplyCost - WageCost - RepairCost - TaxCost;

        /// <summary>The thanks for watching an ad about the day before. It isn't earned by the hotel, so it isn't profit.</summary>
        public long AdBonus { get; }

        /// <summary>All costs of the days themselves apart from the wages. Never below zero.</summary>
        public long OtherCosts => FoodCost + SupplyCost + RepairCost + TaxCost;

        /// <summary>How much the balance changed. Moving money to or from the bank doesn't count.</summary>
        public long MoneyChange => Profit + AdBonus - Purchases;

        public int GuestsPaid { get; }
        public int GuestsMissed { get; }

        /// <summary>The reviews of guests who left that day, and their average number of stars.</summary>
        public int Reviews { get; }
        public double Stars { get; }

        public DaySummary(int day, IEnumerable<Transaction> transactions, IEnumerable<Stay> stays, IEnumerable<MissedGuest> missed)
            : this(day, day, transactions, stays, missed) { }

        public DaySummary(int firstDay, int lastDay, IEnumerable<Transaction> transactions, IEnumerable<Stay> stays, IEnumerable<MissedGuest> missed)
        {
            bool IsInside(long minute) => GameClock.DayOf(minute) >= firstDay && GameClock.DayOf(minute) <= lastDay;
            Day = lastDay;
            foreach (Transaction item in transactions.Where(item => IsInside(item.minute)))
            {
                switch (item.kind)
                {
                    case TransactionKind.OpeningBalance:
                    case TransactionKind.TestMoney:
                    case TransactionKind.FamilyHelp: // A gift, so the hotel didn't earn it.
                    case TransactionKind.BankDeposit: // Still the player's own money.
                    case TransactionKind.BankWithdrawal:
                        break;
                    case TransactionKind.RoomPayment:
                    case TransactionKind.Refund: // Below zero: a part of the price that went back.
                        Income += item.amount;
                        break;
                    case TransactionKind.Tip:
                        Income += item.amount;
                        Tips += item.amount;
                        break;
                    case TransactionKind.BreakfastSales:
                    case TransactionKind.DrinkSales:
                    case TransactionKind.MealSales:
                        Income += item.amount;
                        FoodSales += item.amount;
                        break;
                    case TransactionKind.WarungJob:
                        Income += item.amount;
                        JobIncome += item.amount;
                        break;
                    case TransactionKind.BankInterest:
                        Income += item.amount;
                        Interest += item.amount;
                        break;
                    case TransactionKind.AdBonus:
                        AdBonus += item.amount;
                        break;
                    case TransactionKind.BreakfastFood:
                    case TransactionKind.DrinkCost:
                    case TransactionKind.MealCost:
                        FoodCost -= item.amount;
                        break;
                    case TransactionKind.Supplies:
                    case TransactionKind.Utilities:
                        SupplyCost -= item.amount;
                        break;
                    case TransactionKind.Wage:
                    case TransactionKind.ReceptionistWage:
                    case TransactionKind.TechnicianWage:
                        WageCost -= item.amount;
                        break;
                    case TransactionKind.Tax:
                        TaxCost -= item.amount;
                        break;
                    case TransactionKind.Technician:
                        RepairCost -= item.amount;
                        break;
                    default:
                        Purchases -= item.amount;
                        break;
                }
            }
            GuestsMissed = missed.Count(guest => IsInside(guest.minute));
            GuestsPaid = stays.Count(stay => IsInside(stay.paidAt));
            List<Stay> reviewed = stays.Where(stay => stay.stars > 0 && IsInside(stay.leftAt)).ToList();
            Reviews = reviewed.Count;
            Stars = Reviews == 0 ? 0 : reviewed.Average(stay => stay.stars);
        }
    }
}
