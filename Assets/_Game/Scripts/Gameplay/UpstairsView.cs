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
            site.SetActive(game.IsUpstairsOffered);
            scaffolding.SetActive(game.IsUpstairsBeingBuilt);
            columns.SetActive(game.UpstairsStagesDone > 0);
            beams.SetActive(game.UpstairsStagesDone > 0 && !game.HasUpstairs);
            stairs.SetActive(game.HasUpstairs);
            floor.SetActive(game.HasUpstairs);
        }
    }
}
