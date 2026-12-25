namespace HotelJuragan.Core
{
    /// <summary>Something to buy instead of the next step of the hotel: the food stall, or a place to decorate.</summary>
    public readonly struct SidePlan
    {
        /// <summary>The place to decorate, or null for the food stall.</summary>
        public readonly DecorSlot? Decor;
        public readonly long Cost;

        public SidePlan(DecorSlot? decor, long cost)
        {
            Decor = decor;
            Cost = cost;
        }
    }

    // The part of the rules about what the player could do next.
    public sealed partial class HotelGame
    {
        /// <summary>
        /// The second choice beside the main goal, or null when there is only one sensible thing to do. It starts with the first star,
        /// because until then every rupiah is needed for the first rooms.
        /// </summary>
        /// <param name="mainCost">What the main goal costs. Decoration only counts as a choice when it isn't dearer.</param>
        public SidePlan? SidePlanBeside(long mainCost)
        {
            if (Stars == 0) return null;
            if (IsRestaurantForSale) return new SidePlan(null, RestaurantCost);
            DecorValues decor = NextDecor;
            return decor != null && decor.cost <= mainCost ? new SidePlan(decor.slot, decor.cost) : (SidePlan?)null;
        }
    }
}
