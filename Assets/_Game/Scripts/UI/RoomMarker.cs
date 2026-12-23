using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Shows a room's state above its door.</summary>
    public sealed class RoomMarker : DoorMarker
    {
        [SerializeField] private int roomNumber;

        [Header("Colours")]
        [SerializeField] private Color building = new Color(0.45f, 0.45f, 0.45f);
        [SerializeField] private Color ready = new Color(0.18f, 0.6f, 0.28f);
        [SerializeField] private Color taken = new Color(0.15f, 0.4f, 0.8f);
        [SerializeField] private Color dirty = new Color(0.9f, 0.45f, 0.05f);
        [SerializeField] private Color request = new Color(0.8f, 0.2f, 0.35f);

        private int shownSeconds;

        private void Update()
        {
            // Counts down while the owner works. Everything else only changes together with the game.
            if (IsOwnerHere && SecondsLeft != shownSeconds) Refresh();
        }

        private bool IsOwnerHere => director.Game.OwnerRoom?.Number == roomNumber;
        private static string BrokenSign(Room room) => room.HasAc ? "marker.ac" : "marker.fan";
        private int SecondsLeft => Mathf.CeilToInt((float)director.Game.OwnerSecondsLeft - 0.001f);

        protected override void Refresh()
        {
            shownSeconds = IsOwnerHere ? SecondsLeft : 0;
            HotelGame game = director.Game;
            Room room = game.Rooms[roomNumber - 1];
            RoomState state = room.State;
            canvas.SetActive(state != RoomState.NotBuilt);
            if (IsOwnerHere)
            {
                Show("marker.seconds", taken, shownSeconds);
                return;
            }
            switch (state)
            {
                case RoomState.Building: ShowRoom("marker.building", building); break;
                case RoomState.Ready when game.IsFanBroken(room): ShowRoom(BrokenSign(room), request); break;
                case RoomState.Ready: ShowRoom("marker.ready", ready); break;
                case RoomState.Dirty when game.IsCleanerCleaning && game.Cleaner.RoomNumber == roomNumber: ShowRoom("marker.cleaning", taken); break;
                case RoomState.Dirty when game.CanTidySheet(room): ShowRoom("marker.sheet", dirty); break;
                case RoomState.Dirty: ShowRoom("marker.dirty", dirty); break;
                default:
                    if (game.IsWaitingForTowel(game.GuestIn(room))) ShowRoom("marker.towel", request);
                    else if (game.IsFanBroken(room)) ShowRoom(BrokenSign(room), request);
                    else ShowRoom("marker.taken", taken);
                    break;
            }
        }

        // With the number it is clear which room is meant, also when the marker had to move away from its door.
        private void ShowRoom(string id, Color colour) => Show("marker.room", colour, roomNumber, director.Texts.Get(id));
    }
}
