using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The garden grows with the business: a new pot of jasmine after every few guests.</summary>
    public sealed class LandGarden : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("They appear in this order. After the last one, nothing more is added.")]
        [SerializeField] private GameObject[] pots;
        [SerializeField, Min(1)] private int guestsPerPot = 5;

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
            for (int i = 0; i < pots.Length; i++) pots[i].SetActive(i < director.Game.Stays.Count / guestsPerPot);
        }
    }
}
