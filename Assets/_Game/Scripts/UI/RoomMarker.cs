using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Shows a room's state above its door.</summary>
    public sealed class RoomMarker : DoorMarker
    {
        private static readonly Vector3 BelowFloor = new Vector3(0f, -1.25f, -1.8f); // At the edge of the gallery.

        [SerializeField] private int roomNumber;

        [Header("Colours")]
        [SerializeField] private Color building = new Color(0.45f, 0.45f, 0.45f);
        [SerializeField] private Color ready = new Color(0.18f, 0.6f, 0.28f);
        [SerializeField] private Color taken = new Color(0.15f, 0.4f, 0.8f);
        [SerializeField] private Color dirty = new Color(0.9f, 0.45f, 0.05f);
        [SerializeField] private Color request = new Color(0.8f, 0.2f, 0.35f);

        private int shownSeconds;
        private RoomRow row;
        private RoomGuest inside;
        private bool sawOpen;
        private bool sawAsleep;
        private bool sawAwake;
        private Outing sawOuting;

        private void Awake()
        {
            inside = GetComponentInParent<RoomGuest>();
            // Kamar 3 opens on its own, so there is more than one row.
            row = FindObjectsByType<RoomRow>(FindObjectsSortMode.None).First(item => item.Has(inside.transform));
        }

        private void Update()
        {
            // Where the guest is, and if the front is hidden, changes without the rules of the game.
            if (row.IsOpen != sawOpen || inside.IsAsleep != sawAsleep || inside.IsAwakeInside != sawAwake || inside.Outing != sawOuting) Refresh();
            // Counts down while the owner works. Everything else only changes together with the game.
            if (IsOwnerHere && SecondsLeft != shownSeconds) Refresh();
        }

        // The floor above would cover the usual place. While the owner is on the terrace, that floor is out of sight.
        private bool IsBelowFloor => director.Game.HasFloorAbove(roomNumber) && !row.IsOpen;
        protected override Vector3 Shift => IsBelowFloor ? BelowFloor : Vector3.zero;

        private bool IsOwnerHere => director.Game.OwnerRoom?.Number == roomNumber;
        private static string BrokenSign(Room room) => room.HasAc ? "marker.ac" : "marker.fan";
        private int SecondsLeft => Mathf.CeilToInt((float)director.Game.OwnerSecondsLeft - 0.001f);

        protected override void Refresh()
        {
            shownSeconds = IsOwnerHere ? SecondsLeft : 0;
            sawOpen = row.IsOpen;
            sawAsleep = inside.IsAsleep;
            sawAwake = inside.IsAwakeInside;
            sawOuting = inside.Outing;
            HotelGame game = director.Game;
            Room room = game.Rooms[roomNumber - 1];
            RoomState state = room.State;
            canvas.SetActive(state != RoomState.NotBuilt);
            bool isBeingCleaned = game.IsCleanerCleaning && game.Cleaner.RoomNumber == roomNumber;
            NeedsPlayer = IsOwnerHere || game.IsFanBroken(room) || (state == RoomState.Dirty && !isBeingCleaned) || (state == RoomState.Occupied && game.IsWaitingForTowel(game.GuestIn(room)));
            if (IsOwnerHere)
            {
                Show("marker.seconds", taken, shownSeconds);
                return;
            }
            switch (state)
            {
                case RoomState.Building: ShowRoom("marker.building", building); break;
                case RoomState.Ready when game.IsFanBroken(room): ShowRoom(BrokenSign(room), request); break;
                case RoomState.Ready when game.IsKeptForBooking(room): Show("marker.booked", taken); break; // Without the number, so the word is larger. Only one room is held.
                case RoomState.Ready: ShowRoom("marker.ready", ready); break;
                case RoomState.Dirty when isBeingCleaned: ShowRoom("marker.cleaning", taken); break;
                case RoomState.Dirty when game.CanTidySheet(room): ShowRoom("marker.sheet", dirty); break;
                case RoomState.Dirty: ShowRoom("marker.dirty", dirty); break;
                default:
                    if (game.IsWaitingForTowel(game.GuestIn(room))) ShowRoom("marker.towel", request);
                    else if (game.IsFanBroken(room)) ShowRoom(BrokenSign(room), request);
                    else ShowGuest();
                    break;
            }
        }

        /// <summary>Nobody needs anything. While the player can see the guest inside, the sign would only cover their head.</summary>
        private void ShowGuest()
        {
            if ((sawAsleep || sawAwake) && sawOpen) canvas.SetActive(false);
            else if (sawAsleep) ShowRoom("marker.asleep", taken);
            else ShowRoom(sawOuting != Outing.None ? "marker.away." + (int)sawOuting : "marker.taken", taken);
        }

        // With the number it is clear which room is meant, also when the marker had to move away from its door.
        private void ShowRoom(string id, Color colour) => Show("marker.room", colour, roomNumber, director.Texts.Get(id));
    }
}
