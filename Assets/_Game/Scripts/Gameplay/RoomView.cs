using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows a room as an empty site, as scaffolding, or finished, and what is inside it.</summary>
    public sealed class RoomView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private int roomNumber;
        [SerializeField] private GameObject site;
        [SerializeField] private GameObject scaffolding;
        [SerializeField] private GameObject finished;

        [Header("Inside")]
        [SerializeField] private GameObject oldMattress;
        [SerializeField] private GameObject newMattress;
        [SerializeField] private GameObject mess;
        [SerializeField] private GameObject sleepingGuest;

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
            Room room = director.Game.Rooms[roomNumber - 1];
            site.SetActive(director.Game.IsForSale(room));
            scaffolding.SetActive(room.State == RoomState.Building);
            finished.SetActive(room.IsBuilt);
            oldMattress.SetActive(!room.HasBetterMattress);
            newMattress.SetActive(room.HasBetterMattress);
            mess.SetActive(room.State == RoomState.Dirty);
            sleepingGuest.SetActive(room.State == RoomState.Occupied);
        }
    }
}
