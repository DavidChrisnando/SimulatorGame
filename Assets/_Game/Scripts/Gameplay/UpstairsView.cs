using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows how far the second floor is: a sign, scaffolding, a stronger building, and then the stairs with the floor.</summary>
    public sealed class UpstairsView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The place for the stairs, while the next step is for sale.")]
        [SerializeField] private GameObject site;
        [SerializeField] private GameObject scaffolding;
        [Tooltip("The columns, which stay.")]
        [SerializeField] private GameObject columns;
        [Tooltip("The beams on the roof, until the floor covers them.")]
        [SerializeField] private GameObject beams;
        [SerializeField] private GameObject stairs;
        [SerializeField] private GameObject floor;

        [Header("The longer floor, above Kamar 3 and Kamar 4")]
        [Tooltip("The sign at the end of the gallery, while the longer floor is for sale.")]
        [SerializeField] private GameObject longSite;
        [SerializeField] private GameObject longScaffolding;
        [SerializeField] private GameObject longFloor;
        [Tooltip("The rail that closes the short gallery in the west.")]
        [SerializeField] private GameObject[] closedEnd = new GameObject[0];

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
            bool isLonger = game.UpstairsStagesPaid > game.UpstairsStepsToFloor;
            site.SetActive(game.IsUpstairsOffered && !game.IsLongFloorNext);
            scaffolding.SetActive(game.IsUpstairsBeingBuilt && !isLonger);
            columns.SetActive(game.UpstairsStagesDone > 0);
            beams.SetActive(game.UpstairsStagesDone > 0 && !game.HasUpstairs);
            stairs.SetActive(game.HasUpstairs);
            floor.SetActive(game.HasUpstairs);
            if (longFloor == null) return; // Until the neighbourhood is built again.
            longSite.SetActive(game.IsUpstairsOffered && game.IsLongFloorNext);
            longScaffolding.SetActive(game.IsUpstairsBeingBuilt && isLonger);
            longFloor.SetActive(game.HasLongFloor);
            foreach (GameObject part in closedEnd) part.SetActive(!game.HasLongFloor);
        }
    }
}
