using System;

namespace HotelJuragan.Core
{
    /// <summary>The parts of the village. New ones go at the end, because the texts use the numbers.</summary>
    public enum VillageArea { Street, PathBehind, Fields, Square, Market }

    // The part of the rules about the village around the hotel: which parts are open, and the vegetable garden on the path behind it.
    // An area opens with a star, so the hotel and the map grow together and only the last harvest has to be saved.
    public sealed partial class HotelGame
    {
        private const int GardenOpens = 6 * 60;
        private const int GardenCloses = 18 * 60;

        private int harvestDay; // The last day the owner harvested, or 0.

        /// <summary>A part of the village can be explored from now on.</summary>
        public event Action<VillageArea> AreaOpened;

        /// <summary>The owner picked vegetables. Gives how many portions of ingredients that is.</summary>
        public event Action<int> Harvested;

        /// <summary>The number of stars that opens this area. The street is open from the first day.</summary>
        public static int StarsFor(VillageArea area) => area == VillageArea.Market || area == VillageArea.Square ? 1 : (int)area;

        /// <summary>False for an area that is only on the map yet, because it still has to be made.</summary>
        public static bool IsMade(VillageArea area) => area != VillageArea.Fields;

        public bool IsAreaOpen(VillageArea area) => IsMade(area) && Stars >= StarsFor(area);

        /// <summary>The next area that a star opens, or null if the player has seen everything there is.</summary>
        public VillageArea? NextArea
        {
            get
            {
                foreach (VillageArea area in (VillageArea[])Enum.GetValues(typeof(VillageArea)))
                {
                    if (IsMade(area) && !IsAreaOpen(area)) return area;
                }
                return null;
            }
        }

        private void OpenAreas(int stars)
        {
            foreach (VillageArea area in (VillageArea[])Enum.GetValues(typeof(VillageArea)))
            {
                if (IsMade(area) && StarsFor(area) == stars) AreaOpened?.Invoke(area);
            }
        }

        // The market

        private const int MarketOpens = 5 * 60;
        private const int MarketEmpties = 9 * 60;
        private const int MarketIsQuiet = 12 * 60;
        private const int MarketCloses = 17 * 60;
        private const int MarketWarungsClose = 21 * 60;
        private const float QuietCrowd = 0.1f; // Enough for one.

        /// <summary>How busy the market at the east end of the street is: 1 early in the morning, less from 09.00, quiet from noon and 0 when it is closed.</summary>
        public float MarketCrowd
        {
            get
            {
                int minute = Clock.MinuteOfDay;
                if (!IsMarketOpen) return 0f;
                return minute < MarketEmpties ? 1f : minute < MarketIsQuiet ? 0.5f : QuietCrowd;
            }
        }

        /// <summary>The sellers are at their stalls.</summary>
        public bool IsMarketOpen => IsMarketTime(MarketCloses);

        /// <summary>The two warungs on the market also cook in the evening.</summary>
        public bool AreMarketWarungsOpen => IsMarketTime(MarketWarungsClose);

        private bool IsMarketTime(int until) => IsAreaOpen(VillageArea.Market) && Clock.MinuteOfDay >= MarketOpens && Clock.MinuteOfDay < until;

        // The square

        private const int ChildrenCome = 8 * 60;
        private const int ChildrenGoHome = 18 * 60;
        private const int CartsClose = 21 * 60;

        /// <summary>The children play on the square until it gets dark.</summary>
        public bool AreChildrenOnSquare => IsSquareTime(ChildrenGoHome);

        /// <summary>The three food carts on the square also sell in the evening.</summary>
        public bool AreSquareCartsOpen => IsSquareTime(CartsClose);

        private bool IsSquareTime(int until) => IsAreaOpen(VillageArea.Square) && Clock.MinuteOfDay >= ChildrenCome && Clock.MinuteOfDay < until;

        // The vegetable garden

        /// <summary>From 1 for bare earth to 3 for ripe, so the player sees that waiting helps.</summary>
        public int GardenStage
        {
            get
            {
                if (IsGardenRipe) return 3;
                return Clock.Day - harvestDay > 0 ? 2 : 1;
            }
        }

        /// <summary>In how many days there is something to pick again. 0 means now.</summary>
        public int DaysUntilHarvest => harvestDay == 0 ? 0 : Math.Max(0, harvestDay + values.GardenDays - Clock.Day);

        private bool IsGardenRipe => DaysUntilHarvest == 0;

        /// <summary>The neighbour who owns the garden is there.</summary>
        public bool IsGardenerThere => values.GardenPortions > 0 && IsOpen && IsAreaOpen(VillageArea.PathBehind)
            && Clock.MinuteOfDay >= GardenOpens && Clock.MinuteOfDay < GardenCloses;

        /// <summary>How many portions the storage can still take from one harvest.</summary>
        public int HarvestPortions => Math.Max(0, Math.Min(values.GardenPortions, StorageSpace - Owned(StockItem.Food) - Stock.OnTheWay(StockItem.Food)));

        public bool CanHarvest => IsGardenerThere && IsGardenRipe && HasBreakfastDisplay && UsesStock && HarvestPortions > 0;

        /// <summary>A gift from the garden for the breakfast of the guests. It never brings money.</summary>
        public bool Harvest()
        {
            if (!CanHarvest) return false;
            int portions = HarvestPortions;
            Stock.Put(StockItem.Food, portions);
            harvestDay = Clock.Day;
            Harvested?.Invoke(portions);
            return Done();
        }

        private void SaveVillage(SaveData save) => save.harvestDay = harvestDay;

        private void RestoreVillage(SaveData save) => harvestDay = save.harvestDay;
    }
}
