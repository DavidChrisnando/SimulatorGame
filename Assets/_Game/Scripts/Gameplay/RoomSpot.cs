using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The place in front of a room's door, where the player manages that room.</summary>
    public sealed class RoomSpot : ActionSpot
    {
        [SerializeField] private int roomNumber;

        private Room Room => director.Game.Rooms[roomNumber - 1];

        public override string ActionLabel => director.Game.IsForSale(Room) ? director.Texts.Get("action.build") : "";

        public override bool CanAct => director.Game.CanBuild(Room);

        public override void Act() => director.Build(Room);

        public override string InfoTitle
        {
            get
            {
                bool nothingToShow = Room.State == RoomState.NotBuilt && !director.Game.IsForSale(Room);
                return nothingToShow ? "" : director.Texts.Get("room.name", roomNumber);
            }
        }

        public override string InfoBody
        {
            get
            {
                HotelGame game = director.Game;
                switch (Room.State)
                {
                    case RoomState.NotBuilt:
                        long cost = game.BuildCost(Room);
                        return game.CanBuild(Room)
                            ? director.Texts.Get("room.empty", Rupiah.Format(cost))
                            : director.Texts.Get("room.empty_short", Rupiah.Format(cost), Rupiah.Format(cost - game.Wallet.Balance));
                    case RoomState.Building: return director.Texts.Get("room.building");
                    case RoomState.Ready: return director.Texts.Get("room.ready", Rupiah.Format(game.RoomPrice(Room)));
                    case RoomState.Dirty: return director.Texts.Get("room.dirty");
                    default: return director.Texts.Get("room.taken");
                }
            }
        }
    }
}
