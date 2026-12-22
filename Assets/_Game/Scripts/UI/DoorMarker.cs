using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A coloured sign above a door that can be read from far away. Rooms and the toilet each decide what it says.</summary>
    public abstract class DoorMarker : MonoBehaviour
    {
        // Markers stay below this part of the screen's height, because the money and the goal are above it.
        private const float HighestOnScreen = 0.81f;
        // Near the left edge they stay lower, because Lewati is there.
        private const float HighestAtLeft = 0.69f;
        private const float LeftEnds = 0.18f;
        private const float MiddleStarts = 0.24f;
        // A marker that moved down is also drawn closer to the camera, so a table or a roof can't cover it.
        private const float Closer = 0.3f;
        private const float SideMargin = 12f;

        [SerializeField] protected HotelDirector director;
        [SerializeField] protected GameObject canvas;
        [SerializeField] private Image background;
        [SerializeField] private Text words;
        [Tooltip("Words on buildings. A marker moves out of their way.")]
        [SerializeField] private RectTransform[] signs = new RectTransform[0];

        private Camera view;
        private Vector2 halfSize;
        private Vector3 usualPosition;

        private void Start()
        {
            view = Camera.main;
            usualPosition = transform.position;
            halfSize = HalfSizeOf((RectTransform)canvas.transform);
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
            float move = onScreen.z > 0f ? HeightFor(onScreen) - onScreen.y : 0f;
            Vector3 moved = usualPosition + eye.up * (move * MetresOnScreen(onScreen.z));
            // Closer and smaller by the same amount looks the same size on the screen.
            float scale = move != 0f ? Closer : 1f;
            transform.position = eye.position + (moved - eye.position) * scale;
            transform.localScale = Vector3.one * scale;
        }

        /// <summary>Where the middle of the marker goes: 0 is the bottom of the screen and 1 is the top.</summary>
        private float HeightFor(Vector3 onScreen)
        {
            Vector2 half = OnScreen(halfSize, onScreen.z);
            float highest = Mathf.Lerp(HighestAtLeft, HighestOnScreen, Mathf.InverseLerp(LeftEnds, MiddleStarts, onScreen.x - half.x));
            float height = Mathf.Min(onScreen.y, highest - half.y);
            foreach (RectTransform item in signs)
            {
                if (item == null || !item.gameObject.activeInHierarchy) continue;
                Vector3 sign = view.WorldToViewportPoint(item.position);
                if (sign.z <= 0f) continue;
                Vector2 distance = half + OnScreen(HalfSizeOf(item), sign.z);
                if (Mathf.Abs(onScreen.x - sign.x) >= distance.x || Mathf.Abs(height - sign.y) >= distance.y) continue;
                float above = sign.y + distance.y;
                height = above + half.y <= highest ? above : sign.y - distance.y;
            }
            return height;
        }

        private static Vector2 HalfSizeOf(RectTransform board) => Vector2.Scale(board.sizeDelta, board.localScale) * 0.5f;

        private float MetresOnScreen(float distance) => 2f * distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);

        private Vector2 OnScreen(Vector2 metres, float distance)
        {
            return new Vector2(metres.x / view.aspect, metres.y) / MetresOnScreen(distance);
        }

        protected abstract void Refresh();

        protected void Show(string id, Color colour, params object[] values)
        {
            words.text = director.Texts.Get(id, values);
            background.color = colour;
        }
    }
}
