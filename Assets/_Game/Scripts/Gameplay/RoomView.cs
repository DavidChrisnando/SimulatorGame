using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows a room as an empty site, partly built, as scaffolding, or finished, and what is inside it.</summary>
    public sealed class RoomView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private int roomNumber;
        [SerializeField] private GameObject site;
        [SerializeField] private GameObject scaffolding;
        [SerializeField] private GameObject finished;
        [Tooltip("What stands there after each step, for a room that is built in several.")]
        [SerializeField] private GameObject[] stages;

        [Header("Inside")]
        [SerializeField] private GameObject oldMattress;
        [SerializeField] private GameObject newMattress;
        [SerializeField] private GameObject fan;
        [Tooltip("The AC inside and its machine outside.")]
        [SerializeField] private GameObject[] ac;
        [Tooltip("The bathroom inside and its water tank on the roof.")]
        [SerializeField] private GameObject[] bathroom = new GameObject[0];
        [SerializeField] private GameObject mess;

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
            // While the workers are busy, their new part isn't there yet.
            int stagesDone = room.State == RoomState.Building ? room.StagesPaid - 1 : room.StagesPaid;
            for (int i = 0; i < stages.Length; i++) stages[i].SetActive(!room.IsBuilt && stagesDone > i);
            site.SetActive(director.Game.IsForSale(room) && stagesDone == 0);
            scaffolding.SetActive(room.State == RoomState.Building);
            finished.SetActive(room.IsBuilt);
            oldMattress.SetActive(!room.HasBetterMattress);
            newMattress.SetActive(room.HasBetterMattress);
            if (fan != null) fan.SetActive(room.HasFan && !room.HasAc); // Null until the neighbourhood is built again.
            foreach (GameObject part in ac) part.SetActive(room.HasAc);
            bool hasRoof = !director.Game.HasUpstairs || RoomPlan.RoomAbove(roomNumber) == 0; // Otherwise there is no place for a water tank.
            for (int i = 0; i < bathroom.Length; i++) bathroom[i].SetActive(room.Has(RoomExtras.Bathroom) && (i == 0 || hasRoof));
            mess.SetActive(room.State == RoomState.Dirty && !director.Game.CanTidySheet(room));
        }
    }
}
