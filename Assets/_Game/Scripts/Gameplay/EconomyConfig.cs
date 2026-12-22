using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Balancing values, edited in the Inspector. docs/ECONOMY.md explains them.</summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Money, in whole rupiah")]
        public long startingCash = 5900000;
        public long plotPrice = 50000000;
        [Tooltip("Paid when buying the plot. The rest becomes a debt without interest.")]
        public long downPayment = 5000000;
        [Tooltip("The part of every guest's payment that goes to the debt.")]
        [Range(0, 100)] public int instalmentPercent = 20;
        public long firstRoomCost = 850000;
        public long secondRoomCost = 1000000;
        public long mattressCost = 350000;
        public long roomPrice = 75000;
        public long roomPriceWithMattress = 100000;

        [Header("Bargaining")]
        public long discountAmount = 10000;
        public long jokeBonus = 5000;
        [Range(0f, 1f)] public float bargainChance = 0.33f;
        [Range(0f, 1f)] public float keepPriceStayChance = 0.85f;
        [Range(0f, 1f)] public float jokeStayChance = 0.75f;

        [Header("Time, in seconds")]
        [Min(0)] public float buildSeconds = 4f;
        [Min(0)] public float secondsBeforeGuestArrives = 4f;
        [Min(0)] public float staySeconds = 25f;

        public EconomyValues ToValues()
        {
            return new EconomyValues
            {
                StartingCash = startingCash,
                PlotPrice = plotPrice,
                DownPayment = downPayment,
                InstalmentPercent = instalmentPercent,
                FirstRoomCost = firstRoomCost,
                SecondRoomCost = secondRoomCost,
                MattressCost = mattressCost,
                RoomPrice = roomPrice,
                RoomPriceWithMattress = roomPriceWithMattress,
                DiscountAmount = discountAmount,
                JokeBonus = jokeBonus,
                BargainChance = bargainChance,
                KeepPriceStayChance = keepPriceStayChance,
                JokeStayChance = jokeStayChance
            };
        }
    }
}
