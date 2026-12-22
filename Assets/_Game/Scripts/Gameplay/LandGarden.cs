using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows how much of the land is paid off: Pak RT brings a pot of jasmine for every milestone.</summary>
    public sealed class LandGarden : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("They appear in this order. After the last one, milestones only bring a message.")]
        [SerializeField] private GameObject[] pots;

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
            for (int i = 0; i < pots.Length; i++) pots[i].SetActive(i < director.Game.LandMilestones);
        }
    }
}
