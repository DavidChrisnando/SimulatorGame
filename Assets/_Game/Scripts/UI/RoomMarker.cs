using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Shows a room's state above its door, as an icon and the number of the room. The panel at the door tells the rest.</summary>
    public sealed class RoomMarker : DoorMarker
    {
        private static readonly Vector3 BelowFloor = new Vector3(0f, -1.25f, -1.8f); // At the edge of the gallery.

        [SerializeField] private int roomNumber;

        private RoomRow row;
        private RoomGuest inside;
        private bool sawOpen;
        private bool sawInside;

        private void Awake()
        {
            inside = GetComponentInParent<RoomGuest>();
            // Kamar 3 opens on its own, so there is more than one row.
            row = FindObjectsByType<RoomRow>(FindObjectsSortMode.None).First(item => item.Has(inside.transform));
        }

        private void Update()
        {
            // Where the guest is, and if the front is hidden, changes without the rules of the game.
            if (row.IsOpen != sawOpen || IsGuestInside != sawInside) Refresh();
        }

        private bool IsGuestInside => inside.IsAsleep || inside.IsAwakeInside;

        // The floor above would cover the usual place. While the owner is on the terrace, that floor is out of sight.
        private bool IsBelowFloor => director.Game.HasFloorAbove(roomNumber) && !row.IsOpen;
        protected override Vector3 Shift => IsBelowFloor ? BelowFloor : Vector3.zero;

        protected override void Refresh()
        {
            sawOpen = row.IsOpen;
            sawInside = IsGuestInside;
            HotelGame game = director.Game;
            Room room = game.Rooms[roomNumber - 1];
            Symbol icon = IconOf(game, room);
            // While the player can see the guest inside, the sign would only cover their head.
            if (icon == Symbol.Occupied && sawInside && sawOpen) icon = Symbol.None;
            bool isOwnerHere = game.OwnerRoom == room;
            bool needsPlayer = isOwnerHere || icon == Symbol.Broken || icon == Symbol.Request || icon == Symbol.Dirty || icon == Symbol.Sheet;
            Show(isOwnerHere ? Symbol.Working : icon, roomNumber.ToString(), needsPlayer);
        }

        internal static Symbol IconOf(HotelGame game, Room room)
        {
            switch (room.State)
            {
                case RoomState.NotBuilt: return Symbol.None;
                case RoomState.Building: return Symbol.Building;
                case RoomState.Dirty when game.IsCleanerCleaning && game.Cleaner.RoomNumber == room.Number: return Symbol.Working;
                case RoomState.Dirty: return game.CanTidySheet(room) ? Symbol.Sheet : Symbol.Dirty;
                case RoomState.Occupied when game.IsWaitingForTowel(game.GuestIn(room)) && !game.WillStaffBringTowel(game.GuestIn(room)): return Symbol.Request;
            }
            if (game.IsFanBroken(room)) return Symbol.Broken;
            if (room.State != RoomState.Ready) return Symbol.Occupied;
            return game.IsKeptForBooking(room) ? Symbol.Reserved : Symbol.Free;
        }
    }
}
