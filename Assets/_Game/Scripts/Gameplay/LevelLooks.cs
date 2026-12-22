using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows what each business level added to the hotel's look.</summary>
    public sealed class LevelLooks : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The first one appears at level 2, the next one at level 3.")]
        [SerializeField] private GameObject[] looks;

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
            for (int i = 0; i < looks.Length; i++) looks[i].SetActive(director.Game.Level >= i + 2);
        }
    }
}
