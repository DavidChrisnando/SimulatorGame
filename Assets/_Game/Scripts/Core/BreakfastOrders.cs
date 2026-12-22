using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    /// <summary>Two trays, each with one food and one drink. The four pieces lie in a mixed order that stays the same all day.</summary>
    public sealed class BreakfastOrders
    {
        public const int Trays = 2;
        public const int Kinds = 4;

        // Pieces 0 and 1 are the food for tray 0 and 1, and pieces 2 and 3 the drinks, before they are mixed.
        private readonly int[] order = { 0, 1, 2, 3 };

        /// <summary>Who ordered. A neighbour takes the tray that is left.</summary>
        public IReadOnlyList<Guest> Guests { get; }

        /// <summary>For each tray a number from 1, which picks a name from Texts.txt.</summary>
        public int[] Food { get; }
        public int[] Drinks { get; }

        public BreakfastOrders(IReadOnlyList<Guest> guests, int seed)
        {
            Guests = guests;
            var random = new Random(seed);
            Food = TwoDifferent(random);
            Drinks = TwoDifferent(random);
            for (int i = order.Length - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (order[i], order[other]) = (order[other], order[i]);
            }
        }

        public bool IsDrink(int piece) => order[piece] >= Trays;
        public int TrayOf(int piece) => order[piece] % Trays;

        private static int[] TwoDifferent(Random random)
        {
            int first = random.Next(Kinds);
            int second = (first + 1 + random.Next(Kinds - 1)) % Kinds;
            return new[] { first + 1, second + 1 };
        }
    }
}
