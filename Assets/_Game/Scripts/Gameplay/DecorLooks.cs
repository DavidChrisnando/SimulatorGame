using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the look the player chose for one place, and nothing while the place is empty.</summary>
    public sealed class DecorLooks : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The number of the place, in the order of DecorSlot, counted from 1.")]
        [SerializeField] private int place;
        [Tooltip("One object for each style, in the order of the names in Texts.txt.")]
        [SerializeField] private GameObject[] looks;
        [Tooltip("Only for something that guests have to walk around.")]
        [SerializeField] private RuntimeNavMesh walkableArea;

        private int shown = -1;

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
            int style = director.Game.StyleOf((DecorSlot)(place - 1));
            if (style == shown) return;
            bool isNew = shown >= 0; // When the game starts, the walkable area is worked out a moment later anyway.
            shown = style;
            for (int i = 0; i < looks.Length; i++) looks[i].SetActive(i == style - 1);
            if (isNew && walkableArea != null) walkableArea.Refresh();
        }
    }
}
