using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A coloured sign above a door that can be read from far away. Rooms and the toilet each decide what it says.</summary>
    public abstract class DoorMarker : MonoBehaviour
    {
        // Markers stay below this part of the screen's height, because the money and the goal are above it.
        private const float HighestOnScreen = 0.77f;
        private const float SideMargin = 12f;

        [SerializeField] protected HotelDirector director;
        [SerializeField] protected GameObject canvas;
        [SerializeField] private Image background;
        [SerializeField] private Text words;

        private Camera view;
        private Vector3 usualPosition;

        private void Start()
        {
            view = Camera.main;
            usualPosition = transform.position;
            words.rectTransform.offsetMin = new Vector2(SideMargin, 0f);
            words.rectTransform.offsetMax = new Vector2(-SideMargin, 0f);
            words.resizeTextForBestFit = true; // Longer words get smaller letters.
            words.resizeTextMaxSize = words.fontSize;
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void LateUpdate()
        {
            // Always turned to the camera, so it can be read from every side.
            Transform eye = view.transform;
            transform.rotation = eye.rotation;

            Vector3 onScreen = view.WorldToViewportPoint(usualPosition);
            float tooHigh = onScreen.z > 0f ? Mathf.Max(0f, onScreen.y - HighestOnScreen) : 0f;
            float metresOnScreen = 2f * onScreen.z * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            transform.position = usualPosition - eye.up * (tooHigh * metresOnScreen);
        }

        protected abstract void Refresh();

        protected void Show(string id, Color colour)
        {
            words.text = director.Texts.Get(id);
            background.color = colour;
        }
    }
}
