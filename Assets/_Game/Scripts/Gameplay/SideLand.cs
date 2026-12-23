using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Empty land beside the hotel. When it becomes part of the hotel the old fence goes, and a new one stands around it.</summary>
    public sealed class SideLand : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The land that this room needs. 0 means Kamar 3.")]
        [SerializeField] private int roomNumber;
        [Tooltip("Shown while the land isn't part of the hotel.")]
        [SerializeField] private GameObject closed;
        [Tooltip("Shown once it is.")]
        [SerializeField] private GameObject open;

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            bool isOurs = director.Game.HasSite(RoomPlan.Of(roomNumber == 0 ? 3 : roomNumber).Site);
            closed.SetActive(!isOurs);
            open.SetActive(isOurs);
        }
    }
}
