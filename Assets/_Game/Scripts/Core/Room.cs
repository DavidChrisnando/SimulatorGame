namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new states only at the end.
    public enum RoomState { NotBuilt, Building, Ready, Reserved, Occupied, Dirty }

    public sealed class Room
    {
        public static bool IsNearToilet(int roomNumber) => RoomPlan.Of(roomNumber).IsNearToilet;

        public int Number { get; }
        public RoomState State { get; internal set; } = RoomState.NotBuilt;
        public bool HasBetterMattress { get; internal set; }

        /// <summary>What the player asks more than usual for a night. Below 0 the room is cheap.</summary>
        public long PriceChange { get; internal set; }

        public bool HasFan { get; internal set; }

        /// <summary>The AC takes the place of the fan, so HasFan stays true.</summary>
        public bool HasAc { get; internal set; }

        /// <summary>What was added on top of those, such as a bathroom.</summary>
        public RoomExtras Extras { get; internal set; }

        public bool Has(RoomExtras extra) => (Extras & extra) != 0;

        /// <summary>The better bed that stands here now, or None.</summary>
        public RoomExtras Bed => Has(RoomExtras.PremiumBed) ? RoomExtras.PremiumBed : Extras & RoomExtras.SpringBed;

        /// <summary>What has to be repaired when it breaks. An AC takes longer than a fan.</summary>
        internal JobKind RepairKind => HasAc ? JobKind.MajorRepair : JobKind.StandardRepair;

        /// <summary>How many steps of the building work are paid for.</summary>
        public int StagesPaid { get; internal set; }

        /// <summary>True if it was last cleaned without clean sheets and soap.</summary>
        public bool HasOldSheets { get; internal set; }

        public bool IsBuilt => State != RoomState.NotBuilt && State != RoomState.Building;

        private readonly FurnitureKind[] furniture = new FurnitureKind[HotelGame.FurniturePlaces];

        /// <summary>What stands in this place, counted from 0 at the back wall. None if it is empty.</summary>
        public FurnitureKind FurnitureAt(int place) => furniture[place];

        public bool HasFurniture(FurnitureKind kind) => System.Array.IndexOf(furniture, kind) >= 0;

        internal void SetFurniture(int place, FurnitureKind kind) => furniture[place] = kind;

        internal Room(int number)
        {
            Number = number;
        }
    }
}
