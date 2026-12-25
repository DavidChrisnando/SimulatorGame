using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>The fixed places for decoration. Saved games store these as numbers, so add new ones only at the end.</summary>
    public enum DecorSlot { Garden, Bench, Lights, Paint, Terrace, RoadSign, Curtains, Parking }

    /// <summary>
    /// One place for decoration in the EconomyConfig. A new one also needs its models in NeighbourhoodGenerator and its words
    /// in Texts.txt. What isn't filled in does nothing.
    /// </summary>
    [Serializable]
    public sealed class DecorValues
    {
        public DecorSlot slot;
        /// <summary>The first time. Another style later is much cheaper.</summary>
        public long cost;
        /// <summary>How many looks there are to choose from. They all do the same, so the choice is only about taste.</summary>
        public int styles;
        /// <summary>The first looks that are no longer for sale, for example cream walls since every wall starts cream. Who has one keeps it.</summary>
        public int oldStyles;
        public int starsNeeded;
        /// <summary>How much more a night costs in every room.</summary>
        public long priceExtra;
        /// <summary>The extra chance that one more visitor comes on a day, from 0 to 1.</summary>
        public float visitorChance;
        public float tipChance;
        /// <summary>How many more neighbours drink something on the terrace each day.</summary>
        public int drinkers;
        /// <summary>How much longer guests wait before they find the service slow, in game minutes.</summary>
        public int patienceMinutes;
        /// <summary>Guests don't wake each other any more.</summary>
        public bool isQuiet;
    }

    // The part of the rules about decoration. The player chooses a style for a fixed place, so nothing can stand in the way.
    // Building or improving something never changes a choice.
    public sealed partial class HotelGame
    {
        private int[] decorStyles = new int[0]; // By the number of the place. 0 means nothing is there yet.

        /// <summary>The place that has a new look.</summary>
        private const int StarForUniforms = 2;

        public event Action<DecorSlot> Decorated;

        /// <summary>True once there is something to decorate: from the first star on.</summary>
        public bool HasDecor => IsOpen && Decor.Any(IsDecorKnown);

        /// <summary>From the second star on the receptionist wears a hotel uniform. It is free and changes nothing else.</summary>
        public bool HasUniforms => Stars >= StarForUniforms;

        /// <summary>Every place that this version of the game has, in the order of the EconomyConfig.</summary>
        public IReadOnlyList<DecorValues> Decor => values.Decor ?? Array.Empty<DecorValues>();

        public bool IsDecorKnown(DecorValues decor) => Stars >= decor.starsNeeded;

        /// <summary>The chosen look, counted from 1, or 0 when nothing is there yet.</summary>
        public int StyleOf(DecorSlot slot) => (int)slot < decorStyles.Length ? decorStyles[(int)slot] : 0;

        /// <summary>The full price the first time, and a part of it for another style.</summary>
        public long DecorCost(DecorSlot slot)
        {
            long cost = ValuesOf(slot)?.cost ?? 0;
            return StyleOf(slot) == 0 ? cost : cost * values.NewStylePercent / 100;
        }

        /// <summary>True if this look is for sale, even if the player can't pay for it yet.</summary>
        public bool IsStyleForSale(DecorSlot slot, int style)
        {
            DecorValues decor = ValuesOf(slot);
            return IsOpen && decor != null && IsDecorKnown(decor) && style > decor.oldStyles && style <= decor.styles && style != StyleOf(slot);
        }

        public bool CanDecorate(DecorSlot slot, int style) => IsStyleForSale(slot, style) && Wallet.Balance >= DecorCost(slot);

        public bool Decorate(DecorSlot slot, int style)
        {
            if (!IsStyleForSale(slot, style) || !Wallet.TrySpend(DecorCost(slot), TransactionKind.Decoration)) return false;
            SetStyle(slot, style);
            Decorated?.Invoke(slot);
            return Done();
        }

        /// <summary>The cheapest place that is still empty, or null.</summary>
        public DecorValues NextDecor => Decor.Where(decor => IsDecorKnown(decor) && StyleOf(decor.slot) == 0).OrderBy(decor => decor.cost).FirstOrDefault();

        private DecorValues ValuesOf(DecorSlot slot) => Decor.FirstOrDefault(decor => decor.slot == slot);

        private void SetStyle(DecorSlot slot, int style)
        {
            if ((int)slot >= decorStyles.Length) Array.Resize(ref decorStyles, (int)slot + 1);
            decorStyles[(int)slot] = style;
        }

        // What all of it does together. The price of a room is asked in every frame, so this makes no new objects.

        private long PriceOfDecor
        {
            get
            {
                long sum = 0;
                for (int i = 0; i < Decor.Count; i++) if (StyleOf(Decor[i].slot) > 0) sum += Decor[i].priceExtra;
                return sum;
            }
        }

        private IEnumerable<DecorValues> Placed => Decor.Where(decor => StyleOf(decor.slot) > 0);
        private double VisitorChanceFromDecor => Placed.Sum(decor => (double)decor.visitorChance);
        private double TipChanceFromDecor => Placed.Sum(decor => (double)decor.tipChance);
        private int DrinkersFromDecor => Placed.Sum(decor => decor.drinkers);
        private int PatienceFromDecor => Placed.Sum(decor => decor.patienceMinutes);
        private bool AreRoomsQuiet => Placed.Any(decor => decor.isQuiet);

        // A later version may have fewer places or styles. Someone who paid for a place keeps something there.
        private void RestoreDecor(SaveData save)
        {
            foreach (DecorValues decor in Decor)
            {
                int style = save.decor != null && (int)decor.slot < save.decor.Count ? save.decor[(int)decor.slot] : 0;
                if (style > 0) SetStyle(decor.slot, Math.Min(style, decor.styles));
            }
        }
    }
}
