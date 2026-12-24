using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>Furniture that the player can put in a room. Saved games store these as numbers, so add new ones only at the end.</summary>
    public enum FurnitureKind { None, Desk, Plant, Wardrobe, Television, Fridge }

    /// <summary>One piece in the EconomyConfig. A new kind also needs a model in NeighbourhoodGenerator and its words in Texts.txt.</summary>
    [Serializable]
    public sealed class FurnitureValues
    {
        public FurnitureKind kind;
        public long cost;
        /// <summary>How much more a night costs in the room where it stands.</summary>
        public long priceExtra;
        public int starsNeeded;
    }

    // The part of the rules about furniture. Every room has the same marked places along one wall, so nothing can stand in the way.
    // What is taken away goes to the storage and can be put in any room for free, so the player never loses a piece.
    public sealed partial class HotelGame
    {
        public const int FurniturePlaces = 3;

        private readonly Dictionary<FurnitureKind, int> storedFurniture = new Dictionary<FurnitureKind, int>();

        /// <summary>Every piece that this version of the game has, in the order of the EconomyConfig.</summary>
        public IReadOnlyList<FurnitureValues> Furniture => values.Furniture ?? Array.Empty<FurnitureValues>();

        /// <summary>How many of these are in the storage, bought but not in a room.</summary>
        public int StoredFurniture(FurnitureKind kind) => storedFurniture.TryGetValue(kind, out int amount) ? amount : 0;

        /// <summary>False while a guest is inside, or on the way to this room.</summary>
        public bool CanMoveFurniture(Room room) => IsOpen && (room.State == RoomState.Ready || room.State == RoomState.Dirty);

        /// <summary>Nothing if there is one in the storage.</summary>
        public long FurnitureCost(FurnitureKind kind) => StoredFurniture(kind) > 0 ? 0 : ValuesOf(kind)?.cost ?? 0;

        /// <summary>True if this piece may stand here, even if the player can't pay for it yet. A room never has two of the same.</summary>
        public bool IsFurniturePossible(Room room, int place, FurnitureKind kind)
        {
            if (!CanMoveFurniture(room) || place < 0 || place >= FurniturePlaces || room.FurnitureAt(place) == kind) return false;
            if (kind == FurnitureKind.None) return true;
            FurnitureValues item = ValuesOf(kind);
            return item != null && (StoredFurniture(kind) > 0 || Stars >= item.starsNeeded) && !room.HasFurniture(kind);
        }

        public bool CanPutFurniture(Room room, int place, FurnitureKind kind) => IsFurniturePossible(room, place, kind) && Wallet.Balance >= FurnitureCost(kind);

        /// <summary>Takes the piece from the storage, or else buys it. What stood there goes to the storage. None only clears the place.</summary>
        public bool PutFurniture(Room room, int place, FurnitureKind kind)
        {
            if (!CanPutFurniture(room, place, kind)) return false;
            if (kind != FurnitureKind.None)
            {
                if (StoredFurniture(kind) > 0) storedFurniture[kind]--;
                else if (FurnitureCost(kind) > 0 && !Wallet.TrySpend(FurnitureCost(kind), TransactionKind.Furniture, room.Number)) return false;
            }
            FurnitureKind before = room.FurnitureAt(place);
            if (before != FurnitureKind.None) storedFurniture[before] = StoredFurniture(before) + 1;
            room.SetFurniture(place, kind);
            return Done();
        }

        /// <summary>The pieces in two places of one room change places.</summary>
        public bool SwapFurniture(Room room, int place, int other)
        {
            if (!CanMoveFurniture(room) || place < 0 || other < 0 || place >= FurniturePlaces || other >= FurniturePlaces) return false;
            FurnitureKind first = room.FurnitureAt(place);
            if (first == room.FurnitureAt(other)) return false;
            room.SetFurniture(place, room.FurnitureAt(other));
            room.SetFurniture(other, first);
            return Done();
        }

        private FurnitureValues ValuesOf(FurnitureKind kind)
        {
            for (int i = 0; i < Furniture.Count; i++) if (Furniture[i].kind == kind) return Furniture[i];
            return null;
        }

        // The price of a room is asked in every frame, so this makes no new objects.
        private long PriceOfFurniture(Room room)
        {
            long sum = 0;
            for (int i = 0; i < Furniture.Count; i++) if (room.HasFurniture(Furniture[i].kind)) sum += Furniture[i].priceExtra;
            return sum;
        }

        private void SaveFurniture(SaveData save)
        {
            save.storedFurniture = storedFurniture.SelectMany(pair => Enumerable.Repeat(pair.Key, pair.Value)).ToList();
        }

        private void RestoreFurniture(SaveData save)
        {
            foreach (FurnitureKind kind in save.storedFurniture ?? new List<FurnitureKind>()) storedFurniture[kind] = StoredFurniture(kind) + 1;
            for (int i = 0; i < rooms.Count && i < save.rooms.Count; i++)
            {
                List<FurnitureKind> saved = save.rooms[i].furniture;
                for (int place = 0; saved != null && place < saved.Count && place < FurniturePlaces; place++) rooms[i].SetFurniture(place, saved[place]);
            }
        }
    }
}
