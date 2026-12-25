using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Hides small words in the world, such as the name cards of the dishes, while they are too far away to read. Letters of a few
    /// pixels only look like a smudge. They come back when the player zooms in.
    /// </summary>
    public sealed class SmallPrint : MonoBehaviour
    {
        // The words appear a little later than they disappear, so they don't flicker at the border.
        private const float PixelsToHide = 5f;
        private const float PixelsToShow = 5.5f;

        [Tooltip("The words. What they are written on stays.")]
        [SerializeField] private Canvas[] words = new Canvas[0];
        [Tooltip("The height of the letters in metres.")]
        [SerializeField] private float letterHeight = 0.062f;

        private Camera view;
        private bool isShown = true;

        /// <summary>How many pixels high the letters are on the screen now.</summary>
        public float PixelsNow
        {
            get
            {
                if (view == null) view = Camera.main;
                if (view == null) return float.MaxValue;
                float distance = Mathf.Max(0.1f, Vector3.Dot(transform.position - view.transform.position, view.transform.forward));
                return letterHeight * view.pixelHeight / (2f * distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad));
            }
        }

        private void LateUpdate()
        {
            bool shows = PixelsNow >= (isShown ? PixelsToHide : PixelsToShow);
            if (shows == isShown) return;
            isShown = shows;
            foreach (Canvas item in words)
            {
                if (item != null) item.enabled = shows;
            }
        }
    }
}
