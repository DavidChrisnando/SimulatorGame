using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The stone and the plants that the player chose for the yard with the phone, both free from the first star on.
    /// Until then the yard is bare soil.
    /// </summary>
    public sealed class YardView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The first style of the yard.")]
        [SerializeField] private GameObject path;
        [Tooltip("The second style of the yard.")]
        [SerializeField] private GameObject paving;
        [Tooltip("Both styles of the pots have these.")]
        [SerializeField] private GameObject firstPlants;
        [Tooltip("Only the second style of the pots.")]
        [SerializeField] private GameObject morePlants;
        [Tooltip("The banana plant beside the first breakfast display. It comes with the second style of the pots too.")]
        [SerializeField] private GameObject besideBreakfast;
        [Tooltip("Guests walk around the pots.")]
        [SerializeField] private RuntimeNavMesh walkableArea;

        private int plantsShown = -1;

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
            HotelGame game = director.Game;
            int stone = game.StyleOf(DecorSlot.Yard);
            path.SetActive(stone == 1);
            paving.SetActive(stone == 2);

            int plants = game.StyleOf(DecorSlot.Pots);
            if (plants == plantsShown) return;
            bool isNew = plantsShown >= 0; // When the game starts, the walkable area is worked out a moment later anyway.
            plantsShown = plants;
            firstPlants.SetActive(plants >= 1);
            morePlants.SetActive(plants >= 2);
            if (besideBreakfast != null) besideBreakfast.SetActive(plants >= 2);
            if (isNew) walkableArea.Refresh();
        }
    }
}
