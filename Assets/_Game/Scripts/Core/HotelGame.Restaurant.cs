using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>One level of the food stall in the EconomyConfig. A new one also needs its models in NeighbourhoodGenerator and its words in Texts.txt.</summary>
    [Serializable]
    public sealed class RestaurantValues
    {
        public long cost;
        public int starsNeeded;
        /// <summary>The chance that a guest of the hotel eats here in the evening, from 0 to 1.</summary>
        public float guestChance;
        /// <summary>How many other people eat here on a usual evening.</summary>
        public int otherDiners;
    }

    // The part of the rules about the food stall behind the canopy. The cook buys, cooks and serves, so the player only decides how big it is.
    public sealed partial class HotelGame
    {
        private const int DinnerStarts = 18 * 60;
        private const int DinnerEnds = 20 * 60;

        /// <summary>The number of meals of this evening, and what is left of the money after the food.</summary>
        public event Action<int, long> MealsSold;

        /// <summary>The food stall has this level now.</summary>
        public event Action<int> RestaurantGrew;

        /// <summary>0 means there is no food stall yet.</summary>
        public int RestaurantLevel { get; private set; }

        public IReadOnlyList<RestaurantValues> RestaurantLevels => values.Restaurant ?? Array.Empty<RestaurantValues>();

        /// <summary>People who already eat breakfast here come for dinner too, once the hotel has enough stars.</summary>
        public bool IsRestaurantForSale => IsOpen && HasBreakfastDisplay && HasCanopy && RestaurantLevel < RestaurantLevels.Count && Stars >= RestaurantLevels[RestaurantLevel].starsNeeded;

        /// <summary>The price of the next level, or 0 after the last one.</summary>
        public long RestaurantCost => RestaurantLevel < RestaurantLevels.Count ? RestaurantLevels[RestaurantLevel].cost : 0;

        public bool CanBuyRestaurant => IsRestaurantForSale && Wallet.Balance >= RestaurantCost;
        public long MealGain => values.MealPrice - values.MealCost;

        /// <summary>True while people sit at the tables.</summary>
        public bool IsDinnerTime => RestaurantLevel > 0 && Clock.MinuteOfDay >= DinnerStarts && Clock.MinuteOfDay < DinnerEnds;

        public bool BuyRestaurant()
        {
            if (!IsRestaurantForSale || !Wallet.TrySpend(RestaurantCost, TransactionKind.Restaurant)) return false;
            RestaurantLevel++;
            RestaurantGrew?.Invoke(RestaurantLevel);
            return Done();
        }

        private void SellMeals()
        {
            if (RestaurantLevel == 0) return;
            RestaurantValues level = RestaurantLevels[RestaurantLevel - 1];
            int sold = Demand.Diners(Clock.Day, level.otherDiners, values, demandSeed);
            sold += rooms.Count(room => room.State == RoomState.Occupied && random() < level.guestChance);
            if (sold == 0 || !Wallet.TryEarnForToday(sold * values.MealPrice, TransactionKind.MealSales)) return;
            Wallet.TrySpend(sold * values.MealCost, TransactionKind.MealCost);
            MealsSold?.Invoke(sold, sold * MealGain);
            Done();
        }
    }
}
