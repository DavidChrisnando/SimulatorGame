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
        [Tooltip("The spring bed and the premium bed. Each one replaces the mattress before it.")]
        [SerializeField] private GameObject[] betterBeds = new GameObject[0];
        [SerializeField] private GameObject fan;
        [Tooltip("The AC inside and its machine outside.")]
        [SerializeField] private GameObject[] ac;
        [Tooltip("The bathroom inside and its water tank on the roof.")]
        [SerializeField] private GameObject[] bathroom = new GameObject[0];
        [SerializeField] private GameObject mess;
        [Tooltip("Every piece of furniture in every place: first all pieces of place 1 in the order of FurnitureKind, then place 2 and so on.")]
        [SerializeField] private GameObject[] furniture = new GameObject[0];

        [Header("Finished models, or empty for the simple shapes")]
        [Tooltip("The bed frame, old mattress, new mattress, fan and mess, each with its model in the same place of the other list. " +
                 "Anything after that, such as the simple pillow, is only hidden.")]
        [SerializeField] private GameObject[] simpleShapes = new GameObject[0];
        [SerializeField] private GameObject[] models = new GameObject[0];

        private void Start()
        {
            if (models.Length > 0) HideSimpleShapes();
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
            // Without these models, until the neighbourhood is built again, the room keeps the soft mattress.
            int bed = room.Bed == RoomExtras.None || betterBeds.Length == 0 ? -1 : room.Bed == RoomExtras.SpringBed ? 0 : 1;
            newMattress.SetActive(room.HasBetterMattress && bed < 0);
            for (int i = 0; i < betterBeds.Length; i++) betterBeds[i].SetActive(i == bed);
            if (fan != null) fan.SetActive(room.HasFan && !room.HasAc); // Null until the neighbourhood is built again.
            foreach (GameObject part in ac) part.SetActive(room.HasAc);
            bool hasRoof = !director.Game.HasFloorAbove(roomNumber); // Otherwise there is no place for a water tank.
            for (int i = 0; i < bathroom.Length; i++) bathroom[i].SetActive(room.Has(RoomExtras.Bathroom) && (i == 0 || hasRoof));
            int kinds = furniture.Length / HotelGame.FurniturePlaces;
            for (int i = 0; i < furniture.Length; i++) furniture[i].SetActive((int)room.FurnitureAt(i / kinds) == i % kinds + 1);
            mess.SetActive(room.State == RoomState.Dirty && !director.Game.CanTidySheet(room));
            for (int i = 0; i < models.Length; i++)
            {
                if (models[i] != null && simpleShapes[i] != null) models[i].SetActive(simpleShapes[i].activeSelf);
            }
        }

        /// <summary>They stay in the scene with their colliders. Only their look goes, so a model can always be left out again.</summary>
        private void HideSimpleShapes()
        {
            for (int i = 0; i < simpleShapes.Length; i++)
            {
                bool hasModel = i >= models.Length || models[i] != null;
                if (!hasModel || simpleShapes[i] == null) continue;
                foreach (Renderer part in simpleShapes[i].GetComponentsInChildren<Renderer>(true)) part.enabled = false;
            }
        }
    }
}
