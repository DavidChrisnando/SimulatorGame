using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The empty land beside the hotel. With the first star the old fence goes, and a new one stands around Kamar 3's place.</summary>
    public sealed class SideLand : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("Shown while the land isn't part of the hotel.")]
        [SerializeField] private GameObject closed;
        [Tooltip("Shown from the first star.")]
        [SerializeField] private GameObject open;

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
            closed.SetActive(!director.Game.HasSideLand);
            open.SetActive(director.Game.HasSideLand);
        }
    }
}
