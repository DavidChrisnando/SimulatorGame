using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The yard gets nicer with the hotel: a path when Kamar 1 is finished, paving everywhere and a few plants with the first star,
    /// and the other plants with the second. It is free, and older saved games get what belongs to their stars.
    /// </summary>
    public sealed class YardView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("From Kamar 1 until the first star.")]
        [SerializeField] private GameObject path;
        [Tooltip("From the first star.")]
        [SerializeField] private GameObject paving;
        [SerializeField] private GameObject firstPlants;
        [Tooltip("From the second star.")]
        [SerializeField] private GameObject morePlants;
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
            paving.SetActive(game.Stars >= 1);
            path.SetActive(game.Stars == 0 && game.Rooms[0].IsBuilt);

            int plants = Mathf.Min(game.Stars, 2);
            if (plants == plantsShown) return;
            bool isNew = plantsShown >= 0; // When the game starts, the walkable area is worked out a moment later anyway.
            plantsShown = plants;
            firstPlants.SetActive(plants >= 1);
            morePlants.SetActive(plants >= 2);
            if (isNew) walkableArea.Refresh();
        }
    }
}
