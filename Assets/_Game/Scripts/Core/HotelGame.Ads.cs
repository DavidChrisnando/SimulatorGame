using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about rewarded ads. An ad is always a choice, and nothing in the game needs one.
    // These rules only know that an ad was watched. UI/AdScreen.cs shows it.
    public sealed partial class HotelGame
    {
        private int adSpeedUpDay;
        private int adSpeedUps;

        /// <summary>What an ad adds to the profit of the day that just ended, or 0 if there is no offer (any more).</summary>
        public long AdBonus
        {
            get
            {
                if (!values.OffersAds || Wallet.Transactions.Any(item => item.kind == TransactionKind.AdBonus && GameClock.DayOf(item.minute) == Clock.Day)) return 0;
                long bonus = SummaryOf(Clock.Day - 1).Profit * values.AdBonusPercent / 100;
                return Math.Max(0, Math.Min(bonus, values.HighestAdBonus)) / 1000 * 1000; // Whole thousands are easier to read.
            }
        }

        /// <summary>After watching the ad. It works once for each day.</summary>
        public bool ClaimAdBonus()
        {
            long bonus = AdBonus;
            return bonus > 0 && Wallet.TryEarnForToday(bonus, TransactionKind.AdBonus) && Done();
        }

        public int AdSpeedUpsLeft => !values.OffersAds ? 0 : adSpeedUpDay == Clock.Day ? Math.Max(0, values.AdSpeedUpsPerDay - adSpeedUps) : values.AdSpeedUpsPerDay;

        /// <summary>True while there is a delivery or a load of laundry to wait for.</summary>
        public bool CanSpeedUp => AdSpeedUpsLeft > 0 && (Laundry.IsRunning || Stock.Orders.Any(order => !order.HasArrived));

        /// <summary>After watching the ad: every order arrives now, and the washing machine is done.</summary>
        public bool SpeedUp()
        {
            if (!CanSpeedUp) return false;
            if (adSpeedUpDay != Clock.Day) adSpeedUps = 0;
            adSpeedUpDay = Clock.Day;
            adSpeedUps++;
            Stock.HurryOrders(Clock.Minute);
            Laundry.Hurry(Clock.Minute);
            ReceiveSupplies();
            EmptyTheMachine();
            return Done();
        }
    }
}
