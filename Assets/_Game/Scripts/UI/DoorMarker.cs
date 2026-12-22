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
        // Near the left and right edges they stay lower, because buttons such as Lewati are there.
        private const float HighestAtSides = 0.65f;
        private const float SidesEnd = 0.2f;
        private const float MiddleStarts = 0.26f;
        // A marker that moved down is also drawn closer to the camera, so a table or a roof can't cover it.
        private const float Closer = 0.3f;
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
            float fromSide = Mathf.Min(onScreen.x, 1f - onScreen.x);
            float highest = Mathf.Lerp(HighestAtSides, HighestOnScreen, Mathf.InverseLerp(SidesEnd, MiddleStarts, fromSide));
            float tooHigh = onScreen.z > 0f ? Mathf.Max(0f, onScreen.y - highest) : 0f;
            float metresOnScreen = 2f * onScreen.z * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector3 lowered = usualPosition - eye.up * (tooHigh * metresOnScreen);
            // Closer and smaller by the same amount looks the same size on the screen.
            float scale = tooHigh > 0f ? Closer : 1f;
            transform.position = eye.position + (lowered - eye.position) * scale;
            transform.localScale = Vector3.one * scale;
        }

        protected abstract void Refresh();

        protected void Show(string id, Color colour)
        {
            words.text = director.Texts.Get(id);
            background.color = colour;
        }
    }
}
