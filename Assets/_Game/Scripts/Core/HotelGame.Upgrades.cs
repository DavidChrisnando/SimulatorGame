using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>What can be added to a room, on top of the mattress, the fan and the AC. Saved games store these as numbers.</summary>
    [Flags]
    public enum RoomExtras { None = 0, Bathroom = 1 }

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

    public enum UpgradeKind { Mattress, Fan, Ac, Bathroom }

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
        /// <summary>
        /// Everything the player can add to this room now. The mattress comes first and then the fan. After those there is a choice.
        /// </summary>
        public List<Upgrade> UpgradesFor(Room room)
        {
            var upgrades = new List<Upgrade>();
            if (IsMattressForSale(room)) upgrades.Add(new Upgrade(UpgradeKind.Mattress, values.MattressCost, values.RoomPriceWithMattress - values.RoomPrice));
            if (IsFanForSale(room)) upgrades.Add(new Upgrade(UpgradeKind.Fan, values.FanCost, values.FanPriceExtra));
            if (IsAcForSale(room)) upgrades.Add(new Upgrade(UpgradeKind.Ac, values.AcCost, values.AcPriceExtra - values.FanPriceExtra));
            if (IsBathroomForSale(room)) upgrades.Add(new Upgrade(UpgradeKind.Bathroom, BathroomCost, ValuesOf(RoomExtras.Bathroom).priceExtra));
            return upgrades;
        }

        /// <summary>
        /// What to save for once every room is built, or null when each room has everything. It doesn't matter if someone is in the room now.
        /// Every room gets a mattress and a fan before the first one gets more.
        /// </summary>
        public Upgrade? NextUpgrade(out Room room)
        {
            room = rooms.Find(one => one.IsBuilt && !one.HasBetterMattress);
            if (room != null) return new Upgrade(UpgradeKind.Mattress, values.MattressCost, values.RoomPriceWithMattress - values.RoomPrice);
            room = rooms.Find(one => one.IsBuilt && !one.HasFan);
            if (room != null && values.FanCost > 0) return new Upgrade(UpgradeKind.Fan, values.FanCost, values.FanPriceExtra);
            room = rooms.Find(one => one.IsBuilt && !one.Has(RoomExtras.Bathroom));
            if (room != null && IsExtraKnown(RoomExtras.Bathroom)) return new Upgrade(UpgradeKind.Bathroom, BathroomCost, ValuesOf(RoomExtras.Bathroom).priceExtra);
            room = rooms.Find(one => one.IsBuilt && !one.HasAc);
            if (room != null && values.AcCost > 0) return new Upgrade(UpgradeKind.Ac, values.AcCost, values.AcPriceExtra - values.FanPriceExtra);
            return null;
        }

        /// <summary>True if there is something to choose, so one button isn't enough. The screen asks this in every frame, so it makes no new objects.</summary>
        public bool HasChoiceOfUpgrades(Room room) => IsAcForSale(room) && IsBathroomForSale(room);

        public bool Buy(Room room, UpgradeKind upgrade)
        {
            switch (upgrade)
            {
                case UpgradeKind.Mattress: return BuyMattress(room);
                case UpgradeKind.Fan: return BuyFan(room);
                case UpgradeKind.Ac: return BuyAc(room);
                default: return BuyExtra(room, RoomExtras.Bathroom, TransactionKind.Bathroom);
            }
        }

        // A bathroom inside the room

        public long BathroomCost => ValuesOf(RoomExtras.Bathroom)?.cost ?? 0;
        public bool IsBathroomForSale(Room room) => IsExtraForSale(room, RoomExtras.Bathroom);
        public bool CanBuyBathroom(Room room) => IsBathroomForSale(room) && Wallet.Balance >= BathroomCost;

        /// <summary>The guest doesn't have to walk far at night: the shared toilet is close, or there is one inside.</summary>
        public static bool HasToiletNear(Room room) => Room.IsNearToilet(room.Number) || room.Has(RoomExtras.Bathroom);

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
