using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Shows something simple until the hotel has its first star, and then what is usually there. The usual things only become invisible:
    /// their colliders stay, so everybody walks and stands the same in both looks. If someone deleted the simple model, the usual look stays.
    /// </summary>
    public sealed class EarlyLooks : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("Only there before the first star.")]
        [SerializeField] private GameObject[] early = new GameObject[0];
        [Tooltip("Invisible before the first star. They stay solid.")]
        [SerializeField] private Renderer[] later = new Renderer[0];
        [Tooltip("Turns the washing in the tub while it is washed. May stay empty.")]
        [SerializeField] private Spin washing;

        /// <summary>True while the hotel looks as simple as at the start.</summary>
        public static bool IsEarly(HotelGame game) => game.Stars == 0;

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
            bool isEarly = IsEarly(director.Game);
            foreach (GameObject item in early)
            {
                if (item != null && item.activeSelf != isEarly) item.SetActive(isEarly);
            }
            bool hides = isEarly && early.Length > 0 && early[0] != null;
            foreach (Renderer item in later)
            {
                // Not "enabled" and not the shadow, because HideWhenBlocking changes those.
                if (item != null) item.forceRenderingOff = hides;
            }
            if (washing != null) washing.enabled = director.Game.Laundry.IsRunning;
        }
    }
}
