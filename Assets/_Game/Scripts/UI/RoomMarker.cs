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

        protected override void Refresh()
        {
            HotelGame game = director.Game;
            Room room = game.Rooms[roomNumber - 1];
            RoomState state = room.State;
            canvas.SetActive(state != RoomState.NotBuilt);
            switch (state)
            {
                case RoomState.Building: Show("marker.building", building); break;
                case RoomState.Ready: Show("marker.ready", ready); break;
                case RoomState.Dirty when game.IsCleanerCleaning && game.Cleaner.RoomNumber == roomNumber: Show("marker.cleaning", taken); break;
                case RoomState.Dirty: Show("marker.dirty", dirty); break;
                default:
                    if (game.IsWaitingForTowel(game.GuestIn(room))) Show("marker.towel", request);
                    else Show("marker.taken", taken);
                    break;
            }
        }
    }
}
