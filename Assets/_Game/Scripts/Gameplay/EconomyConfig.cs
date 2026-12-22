using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Balancing values, edited in the Inspector. docs/ECONOMY.md explains them.</summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Money, in whole rupiah")]
        public long startingCash = 100000;
        public long roomPrice = 75000;
        public long upgradeCost = 150000;
        public long roomPriceAfterUpgrade = 90000;

        [Header("Time, in seconds")]
        [Min(0)] public float secondsBeforeGuestArrives = 3f;
        [Min(0)] public float secondsGuestStays = 15f;

        public EconomyValues ToValues()
        {
            return new EconomyValues
            {
                StartingCash = startingCash,
                RoomPrice = roomPrice,
                UpgradeCost = upgradeCost,
                RoomPriceAfterUpgrade = roomPriceAfterUpgrade
            };
        }
    }
}
