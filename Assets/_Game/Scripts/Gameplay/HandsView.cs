using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the towels, paper and dirty sheets that the owner carries.</summary>
    public sealed class HandsView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("As many show as there are towels in the owner's hands.")]
        [SerializeField] private GameObject[] towels = new GameObject[0];
        [SerializeField] private GameObject[] papers = new GameObject[0];
        [Tooltip("The last one stands for all the rest.")]
        [SerializeField] private GameObject[] dirtySheets = new GameObject[0];
        [Tooltip("The bag with an order from the warung.")]
        [SerializeField] private GameObject order;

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
            Show(towels, HandItem.Towel);
            Show(papers, HandItem.Paper);
            Show(dirtySheets, HandItem.DirtySheet);
            if (order != null) order.SetActive(director.Game.CarriesOrderTo > 0);
        }

        private void Show(GameObject[] items, HandItem kind)
        {
            for (int i = 0; i < items.Length; i++) items[i].SetActive(i < director.Game.InHands(kind));
        }
    }
}
