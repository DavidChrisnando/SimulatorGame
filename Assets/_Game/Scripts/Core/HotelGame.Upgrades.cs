using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// What can be added to a room, on top of the first better mattress, the fan and the AC. Saved games store these as numbers.
    /// The premium bed replaces the spring bed, and the room then has both of these.
    /// </summary>
    [Flags]
    public enum RoomExtras { None = 0, Bathroom = 1, SpringBed = 2, PremiumBed = 4 }

    /// <summary>One extra in the EconomyConfig. A new kind also needs a look in RoomView and its words in Texts.txt.</summary>
    [Serializable]
    public sealed class RoomExtraValues
    {
        public RoomExtras kind;
        public long cost;
        /// <summary>How much more a night costs with it.</summary>
        public long priceExtra;
        /// <summary>The hotel needs this many stars first.</summary>
        public int starsNeeded;
    }

    public enum UpgradeKind { Mattress, Fan, Ac, Bathroom, SpringBed, PremiumBed }

    /// <summary>Something the player can add to a room now, if there is enough money.</summary>
    public readonly struct Upgrade
    {
        public UpgradeKind Kind { get; }
        public long Cost { get; }
        /// <summary>How much more a night in this room costs afterwards.</summary>
        public long Gain { get; }

        internal Upgrade(UpgradeKind kind, long cost, long gain)
        {
            Kind = kind;
            Cost = cost;
            Gain = gain;
        }
    }

    // The part of the rules about improving a room.
    public sealed partial class HotelGame
    {
        private Upgrade MattressUpgrade => new Upgrade(UpgradeKind.Mattress, values.MattressCost, values.RoomPriceWithMattress - values.RoomPrice);
        private Upgrade FanUpgrade => new Upgrade(UpgradeKind.Fan, values.FanCost, values.FanPriceExtra);
        private Upgrade AcUpgrade => new Upgrade(UpgradeKind.Ac, values.AcCost, values.AcPriceExtra - values.FanPriceExtra);
        private Upgrade BathroomUpgrade => new Upgrade(UpgradeKind.Bathroom, BathroomCost, ValuesOf(RoomExtras.Bathroom).priceExtra);

        private Upgrade BedUpgrade(RoomExtras bed) => new Upgrade(bed == RoomExtras.SpringBed ? UpgradeKind.SpringBed : UpgradeKind.PremiumBed, ValuesOf(bed).cost, ValuesOf(bed).priceExtra);

        /// <summary>
        /// Everything the player can add to this room now. The mattress comes first and then the fan. After those there is a choice.
        /// </summary>
        public List<Upgrade> UpgradesFor(Room room)
        {
            var upgrades = new List<Upgrade>();
            if (IsMattressForSale(room)) upgrades.Add(MattressUpgrade);
            if (IsFanForSale(room)) upgrades.Add(FanUpgrade);
            if (IsAcForSale(room)) upgrades.Add(AcUpgrade);
            if (IsBathroomForSale(room)) upgrades.Add(BathroomUpgrade);
            if (IsBedForSale(room)) upgrades.Add(BedUpgrade(NextBed(room)));
            return upgrades;
        }

        /// <summary>
        /// What to save for once every room is built, or null when each room has everything. It doesn't matter if someone is in the room now.
        /// Every room gets a mattress and a fan before the first one gets more. The better beds come last, because no star asks for them.
        /// </summary>
        public Upgrade? NextUpgrade(out Room room)
        {
            Upgrade? forStar = NextNeededUpgrade(out room);
            if (forStar.HasValue) return forStar;
            foreach (RoomExtras bed in Beds)
            {
                room = rooms.Find(one => one.IsBuilt && NextBed(one) == bed);
                if (room != null && IsExtraKnown(bed)) return BedUpgrade(bed);
            }
            return null;
        }

        /// <summary>The same, but only what the stars ask for.</summary>
        private Upgrade? NextNeededUpgrade(out Room room)
        {
            room = rooms.Find(one => one.IsBuilt && !one.HasBetterMattress);
            if (room != null) return MattressUpgrade;
            room = rooms.Find(one => one.IsBuilt && !one.HasFan);
            if (room != null && values.FanCost > 0) return FanUpgrade;
            room = rooms.Find(one => one.IsBuilt && !one.Has(RoomExtras.Bathroom));
            if (room != null && IsExtraKnown(RoomExtras.Bathroom)) return BathroomUpgrade;
            room = rooms.Find(one => one.IsBuilt && !one.HasAc);
            if (room != null && values.AcCost > 0) return AcUpgrade;
            return null;
        }

        /// <summary>True if there is something to choose, so one button isn't enough. The screen asks this in every frame, so it makes no new objects.</summary>
        public bool HasChoiceOfUpgrades(Room room) => (IsAcForSale(room) ? 1 : 0) + (IsBathroomForSale(room) ? 1 : 0) + (IsBedForSale(room) ? 1 : 0) > 1;

        public bool Buy(Room room, UpgradeKind upgrade)
        {
            switch (upgrade)
            {
                case UpgradeKind.Mattress: return BuyMattress(room);
                case UpgradeKind.Fan: return BuyFan(room);
                case UpgradeKind.Ac: return BuyAc(room);
                case UpgradeKind.SpringBed: return NextBed(room) == RoomExtras.SpringBed && BuyExtra(room, RoomExtras.SpringBed, TransactionKind.Bed);
                case UpgradeKind.PremiumBed: return NextBed(room) == RoomExtras.PremiumBed && BuyExtra(room, RoomExtras.PremiumBed, TransactionKind.Bed);
                default: return BuyExtra(room, RoomExtras.Bathroom, TransactionKind.Bathroom);
            }
        }

        // A bathroom inside the room

        public long BathroomCost => ValuesOf(RoomExtras.Bathroom)?.cost ?? 0;
        public bool IsBathroomForSale(Room room) => IsExtraForSale(room, RoomExtras.Bathroom);
        public bool CanBuyBathroom(Room room) => IsBathroomForSale(room) && Wallet.Balance >= BathroomCost;

        /// <summary>The guest doesn't have to walk far at night: the shared toilet is close, or there is one inside.</summary>
        public static bool HasToiletNear(Room room) => Room.IsNearToilet(room.Number) || room.Has(RoomExtras.Bathroom);

        // Better beds, one after the other

        private static readonly RoomExtras[] Beds = { RoomExtras.SpringBed, RoomExtras.PremiumBed };

        /// <summary>The bed that comes after the one in this room, or None if it has the best one.</summary>
        private static RoomExtras NextBed(Room room) => !room.Has(RoomExtras.SpringBed) ? RoomExtras.SpringBed : !room.Has(RoomExtras.PremiumBed) ? RoomExtras.PremiumBed : RoomExtras.None;

        public bool IsBedForSale(Room room) => NextBed(room) != RoomExtras.None && IsExtraForSale(room, NextBed(room));
        public long BedCost(Room room) => ValuesOf(NextBed(room))?.cost ?? 0;
        public bool CanBuyBed(Room room) => IsBedForSale(room) && Wallet.Balance >= BedCost(room);
        public bool BuyBed(Room room) => Buy(room, NextBed(room) == RoomExtras.PremiumBed ? UpgradeKind.PremiumBed : UpgradeKind.SpringBed);

        // What all extras share

        private RoomExtraValues ValuesOf(RoomExtras kind)
        {
            if (values.RoomExtras == null) return null;
            foreach (RoomExtraValues extra in values.RoomExtras)
            {
                if (extra.kind == kind) return extra;
            }
            return null;
        }

        /// <summary>True once the hotel is good enough for it. From then on guests ask for it too.</summary>
        private bool IsExtraKnown(RoomExtras kind)
        {
            RoomExtraValues extra = ValuesOf(kind);
            return extra != null && extra.cost > 0 && Stars >= extra.starsNeeded;
        }

        private bool IsExtraForSale(Room room, RoomExtras kind)
        {
            return IsOpen && room.HasFan && !room.Has(kind) && IsExtraKnown(kind) && (room.State == RoomState.Ready || room.State == RoomState.Dirty);
        }

        private bool BuyExtra(Room room, RoomExtras kind, TransactionKind transaction)
        {
            if (!IsExtraForSale(room, kind) || !Wallet.TrySpend(ValuesOf(kind).cost, transaction, room.Number)) return false;
            room.Extras |= kind;
            return Done();
        }

        private long PriceOfExtras(Room room) => values.RoomExtras == null || room.Extras == RoomExtras.None ? 0 : values.RoomExtras.Where(extra => room.Has(extra.kind)).Sum(extra => extra.priceExtra);
    }
}
