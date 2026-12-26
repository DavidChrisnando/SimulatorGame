using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the carpet with palms at the gate and the big reception desk, which the player can choose with the second and the third star.</summary>
    public sealed class StarLooks : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The carpet with its palms, and the big reception.")]
        [SerializeField] private GameObject[] looks;
        [Tooltip("Guests walk around the wall of the big reception.")]
        [SerializeField] private RuntimeNavMesh walkableArea;

        private static readonly DecorSlot[] Places = { DecorSlot.Entrance, DecorSlot.Reception };

        private bool hasStarted;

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
            bool isNew = false;
            for (int i = 0; i < looks.Length; i++)
            {
                bool show = director.Game.StyleOf(Places[i]) > 0;
                if (looks[i].activeSelf == show) continue;
                looks[i].SetActive(show);
                isNew = true;
            }
            // When the game starts, the walkable area is worked out a moment later anyway.
            if (isNew && hasStarted && walkableArea != null) walkableArea.Refresh();
            hasStarted = true;
        }
    }
}
