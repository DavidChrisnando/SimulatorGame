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
        [Tooltip("The guest in bed. RoomGuest shows and hides it.")]
        [SerializeField] private GameObject sleeper;
        [Tooltip("The model of the guest in bed, and where the awake guest sits. Both follow the height of the bed.")]
        [SerializeField] private Transform sleepingModel;
        [SerializeField] private Transform bedEdge;
        [Tooltip("Every piece of furniture in every place: first all pieces of place 1 in the order of FurnitureKind, then place 2 and so on.")]
        [SerializeField] private GameObject[] furniture = new GameObject[0];

        [Header("Finished models, or empty for the simple shapes")]
        [Tooltip("The bed frame, old mattress, new mattress, fan and mess, each with its model in the same place of the other list.")]
        [SerializeField] private GameObject[] simpleShapes = new GameObject[0];
        [SerializeField] private GameObject[] models = new GameObject[0];
        [Tooltip("Simple shapes that are only hidden, because a model that is always there replaces them.")]
        [SerializeField] private GameObject[] replaced = new GameObject[0];
        [Tooltip("Stands at the second marked place until the player puts furniture there.")]
        [SerializeField] private GameObject chair;
        [Tooltip("In front of the door while the room has a guest.")]
        [SerializeField] private GameObject sandals;

        [Header("The modern room, which comes with the best bed. Empty for the simple shapes")]
        [Tooltip("The wooden floor with its rug, and what hangs on the back wall.")]
        [SerializeField] private GameObject[] modern = new GameObject[0];
        [Tooltip("The old bed frame and the old window, which the modern room replaces.")]
        [SerializeField] private GameObject[] beforeModern = new GameObject[0];
        [Tooltip("Stand at the second and the third marked place until the player puts furniture there.")]
        [SerializeField] private GameObject armchair;
        [SerializeField] private GameObject modernPlant;

        private const float ThinMattressIsLower = 0.09f; // The guest lies at the right height for all better beds.
        // Under the head of the sleeping guest, for the old mattress, the new one, the spring bed and the premium bed.
        // The last two have two pillows, and the guest takes the one at the wall.
        private static readonly Vector3[] HeadPlaces = { new Vector3(-0.9f, 0.68f, 1.42f), new Vector3(-0.9f, 0.84f, 1.42f), new Vector3(-1.2f, 0.91f, 1.42f), new Vector3(-1.2f, 0.88f, 1.42f) };
        private static readonly float[] SeatHeights = { 0.52f, 0.69f, 0.78f, 0.73f };
        private const int ChairPlace = 1; // Counted from 0.
        private const int PlantPlace = 2;

        private void Start()
        {
            HideSimpleShapes();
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
            if (sleeper != null) sleeper.transform.localPosition = room.HasBetterMattress ? Vector3.zero : Vector3.down * ThinMattressIsLower;
            int height = !room.HasBetterMattress ? 0 : bed + 2;
            if (sleepingModel != null) sleepingModel.localPosition = HeadPlaces[height] - sleeper.transform.localPosition;
            if (bedEdge != null) bedEdge.localPosition = new Vector3(bedEdge.localPosition.x, SeatHeights[height], bedEdge.localPosition.z);
            mess.SetActive(room.State == RoomState.Dirty && !director.Game.CanTidySheet(room));
            bool isModern = modern.Length > 0 && room.Bed == RoomExtras.PremiumBed;
            bool hasSeat = room.FurnitureAt(ChairPlace) == FurnitureKind.None;
            if (chair != null) chair.SetActive(hasSeat && !isModern);
            if (armchair != null) armchair.SetActive(hasSeat && isModern);
            if (modernPlant != null) modernPlant.SetActive(isModern && room.FurnitureAt(PlantPlace) == FurnitureKind.None);
            foreach (GameObject part in modern) part.SetActive(isModern);
            if (sandals != null) sandals.SetActive(room.State == RoomState.Occupied);
            for (int i = 0; i < models.Length; i++)
            {
                if (models[i] != null && simpleShapes[i] != null) models[i].SetActive(simpleShapes[i].activeSelf);
            }
            foreach (GameObject part in beforeModern) part.SetActive(!isModern); // After the models, because the bed frame is one of them.
        }

        /// <summary>They stay in the scene with their colliders. Only their look goes, so a model can always be left out again.</summary>
        private void HideSimpleShapes()
        {
            for (int i = 0; i < models.Length; i++)
            {
                if (models[i] != null) Hide(simpleShapes[i]);
            }
            foreach (GameObject shape in replaced) Hide(shape);
        }

        private static void Hide(GameObject shape)
        {
            if (shape == null) return;
            foreach (Renderer part in shape.GetComponentsInChildren<Renderer>(true)) part.enabled = false;
        }
    }
}
