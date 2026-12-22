using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The coloured sign above a door that shows the room's state from far away.</summary>
    public sealed class RoomMarker : MonoBehaviour
    {
        // Markers stay below this part of the screen's height, because the money and the goal are above it.
        private const float HighestOnScreen = 0.77f;
        private const float SideMargin = 12f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private int roomNumber;
        [SerializeField] private GameObject canvas;
        [SerializeField] private Image background;
        [SerializeField] private Text words;

        [Header("Colours")]
        [SerializeField] private Color building = new Color(0.45f, 0.45f, 0.45f);
        [SerializeField] private Color ready = new Color(0.18f, 0.6f, 0.28f);
        [SerializeField] private Color taken = new Color(0.15f, 0.4f, 0.8f);
        [SerializeField] private Color dirty = new Color(0.9f, 0.45f, 0.05f);
        [SerializeField] private Color request = new Color(0.8f, 0.2f, 0.35f);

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

        private void Refresh()
        {
            HotelGame game = director.Game;
            Room room = game.Rooms[roomNumber - 1];
            RoomState state = room.State;
            canvas.SetActive(state != RoomState.NotBuilt);
            switch (state)
            {
                case RoomState.Building: Show("marker.building", building); break;
                case RoomState.Ready: Show("marker.ready", ready); break;
                case RoomState.Dirty: Show("marker.dirty", dirty); break;
                default:
                    if (game.IsWaitingForTowel(game.GuestIn(room))) Show("marker.towel", request);
                    else Show("marker.taken", taken);
                    break;
            }
        }

        private void Show(string id, Color colour)
        {
            words.text = director.Texts.Get(id);
            background.color = colour;
        }
    }
}
