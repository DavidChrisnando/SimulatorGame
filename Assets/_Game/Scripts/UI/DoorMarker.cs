using System;
using System.Collections.Generic;
using System.Linq;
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
        private const float SideMargin = 8f;
        private const float SecondLine = 2.2f; // Times half the height of a marker.
        private const float LowestOnScreen = 0.3f; // A marker never makes way for another one below this.

        private const float SmallGap = 0.004f; // Between two markers, and it also hides rounding.

        [SerializeField] protected HotelDirector director;
        [SerializeField] protected GameObject canvas;
        [SerializeField] private Image background;
        [SerializeField] private Text words;
        [Tooltip("Words on buildings. A marker moves out of their way.")]
        [SerializeField] private RectTransform[] signs = new RectTransform[0];

        [Tooltip("The goal on the screen. A marker moves below it or to its right.")]
        [SerializeField] private RectTransform goalStrip;

        private static readonly List<DoorMarker> All = new List<DoorMarker>();
        private static readonly List<DoorMarker> Placed = new List<DoorMarker>();
        private static readonly Comparison<DoorMarker> Order = InOrder; // Kept, so that no frame makes a new one.
        private static int placedInFrame = -1;

        private readonly Vector3[] corners = new Vector3[4];
        private Rect shownAt; // As parts of the screen.
        private Camera view;
        private Canvas canvasPart;
        private Vector3 onScreen; // Where its usual place is, and how far away.
        private Vector2 place; // Where it is drawn. Both are parts of the screen.
        private Vector2 halfSize;
        private Vector3 usualPosition;

        private void Start()
        {
            view = Camera.main;
            canvasPart = canvas.GetComponent<Canvas>();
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

        private void OnEnable() => All.Add(this);

        private void OnDisable() => All.Remove(this);

        private void LateUpdate()
        {
            // The first one finds a place for all of them, because they have to make way for each other.
            if (placedInFrame != Time.frameCount) PlaceAll();
            if (view == null) return; // Switched on in this frame.

            // Always turned to the camera, so it can be read from every side.
            Transform eye = view.transform;
            transform.rotation = eye.rotation;
            Vector3 usual = usualPosition + Shift;
            Vector2 move = place - (Vector2)onScreen;
            Vector3 moved = usual + (eye.up * move.y + eye.right * (move.x * view.aspect)) * MetresOnScreen(onScreen.z);
            // Closer and smaller by the same amount looks the same size on the screen.
            float scale = move != Vector2.zero ? Closer : 1f;
            transform.position = eye.position + (moved - eye.position) * scale;
            transform.localScale = Vector3.one * scale;
        }

        private bool IsMoved => place != (Vector2)onScreen;

        private bool IsVisible => canvas.activeSelf && canvasPart.enabled && onScreen.z > 0f;

        /// <summary>
        /// A marker that moved, for example away from the hotel's name, makes way for all others. Markers above their own doors
        /// stay there, even if one is in front of another, because then the doors are too.
        /// </summary>
        private static void PlaceAll()
        {
            placedInFrame = Time.frameCount;
            Placed.Clear();
            foreach (DoorMarker marker in All)
            {
                if (marker.view == null) continue;
                marker.onScreen = marker.view.WorldToViewportPoint(marker.usualPosition + marker.Shift);
                marker.place = marker.onScreen.z > 0f ? marker.PlaceFor(marker.onScreen) : (Vector2)marker.onScreen;
                if (marker.IsVisible) Placed.Add(marker);
                else marker.shownAt = Rect.zero;
            }
            Placed.Sort(Order);
            for (int i = 0; i < Placed.Count; i++) Placed[i].MakeWay(i);
        }

        /// <summary>First those that didn't move, and then the upper floor. The order never depends on the camera, so markers don't swap places.</summary>
        private static int InOrder(DoorMarker one, DoorMarker other)
        {
            if (one.IsMoved != other.IsMoved) return one.IsMoved ? 1 : -1;
            int height = other.usualPosition.y.CompareTo(one.usualPosition.y);
            return height != 0 ? height : one.usualPosition.x.CompareTo(other.usualPosition.x);
        }

        /// <summary>Moves down until none of the markers before it, and no words on a building, are behind it.</summary>
        private void MakeWay(int before)
        {
            Vector2 half = OnScreen(halfSize, onScreen.z);
            shownAt = Around(place, half);
            if (!IsMoved) return;
            Rect found = shownAt;
            for (int tries = 0; tries <= before + signs.Length; tries++)
            {
                float lower = found.yMin;
                for (int i = 0; i < before; i++)
                {
                    if (Placed[i].shownAt.Overlaps(found)) lower = Mathf.Min(lower, Placed[i].shownAt.yMin - half.y * 2f);
                }
                foreach (RectTransform item in signs)
                {
                    if (item == null || !item.gameObject.activeInHierarchy) continue;
                    Vector3 sign = view.WorldToViewportPoint(item.position);
                    if (sign.z <= 0f) continue;
                    Rect words = Around(sign, OnScreen(HalfSizeOf(item), sign.z));
                    if (words.Overlaps(found)) lower = Mathf.Min(lower, words.yMin - half.y * 2f);
                }
                if (lower >= found.yMin - SmallGap) break;
                found.y = lower - SmallGap;
            }
            if (found.yMin < LowestOnScreen) return;
            shownAt = found;
            place = found.center;
        }

        /// <summary>
        /// Where the middle of the marker goes, as parts of the screen's width and height.
        /// The goal is drawn over everything, so a marker behind it takes the shortest way out.
        /// It only goes to the right if no other marker is there.
        /// </summary>
        private Vector2 PlaceFor(Vector3 onScreen)
        {
            var place = new Vector2(onScreen.x, HeightFor(onScreen));
            if (goalStrip == null || !goalStrip.gameObject.activeInHierarchy || onScreen.x < 0f) return place;
            goalStrip.GetWorldCorners(corners); // In pixels: the first is the lower left one, the third the upper right one.
            Vector2 low = view.ScreenToViewportPoint(corners[0]);
            Vector2 high = view.ScreenToViewportPoint(corners[2]);
            Vector2 half = OnScreen(halfSize, onScreen.z);
            if (place.x - half.x >= high.x || place.x + half.x <= low.x || place.y - half.y >= high.y || place.y + half.y <= low.y) return place;

            // To the right the hotel's name may be in the way, which can move the marker up or down once more.
            var right = new Vector3(high.x + half.x, onScreen.y, onScreen.z);
            right.y = HeightFor(right);
            var below = new Vector3(onScreen.x, low.y - half.y, onScreen.z);
            below.y = HeightFor(below, true);
            return Distance(right) < Distance(below) && !IsBehindAnother(Around(right, half)) ? right : below;

            float Distance(Vector3 other) => new Vector2((other.x - onScreen.x) * view.aspect, other.y - onScreen.y).magnitude;
        }

        private bool IsBehindAnother(Rect place) => All.Any(other => other != this && other.shownAt.Overlaps(place));

        private static Rect Around(Vector2 middle, Vector2 half) => new Rect(middle - half, half * 2f);

        /// <summary>Where the middle of the marker goes: 0 is the bottom of the screen and 1 is the top.</summary>
        private float HeightFor(Vector3 onScreen, bool onlyDown = false)
        {
            Vector2 half = OnScreen(halfSize, onScreen.z);
            float highest = Mathf.Lerp(HighestAtLeft, HighestOnScreen, Mathf.InverseLerp(LeftEnds, MiddleStarts, onScreen.x - half.x));
            if (HasMarkerAbove) highest -= half.y * SecondLine;
            float height = Mathf.Min(onScreen.y, highest - half.y);
            foreach (RectTransform item in signs)
            {
                if (item == null || !item.gameObject.activeInHierarchy) continue;
                Vector3 sign = view.WorldToViewportPoint(item.position);
                if (sign.z <= 0f) continue;
                Vector2 distance = half + OnScreen(HalfSizeOf(item), sign.z);
                if (Mathf.Abs(onScreen.x - sign.x) >= distance.x || Mathf.Abs(height - sign.y) >= distance.y) continue;
                float above = sign.y + distance.y;
                height = !onlyDown && above + half.y <= highest ? above : sign.y - distance.y;
            }
            return height;
        }

        private static Vector2 HalfSizeOf(RectTransform board) => Vector2.Scale(board.sizeDelta, board.localScale) * 0.5f;

        private float MetresOnScreen(float distance) => 2f * distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);

        private Vector2 OnScreen(Vector2 metres, float distance)
        {
            return new Vector2(metres.x / view.aspect, metres.y) / MetresOnScreen(distance);
        }

        /// <summary>Moves the marker while something else is in its usual place.</summary>
        protected virtual Vector3 Shift => Vector3.zero;

        /// <summary>True while another marker is straight above. At the top of the screen this one then takes the second line.</summary>
        protected virtual bool HasMarkerAbove => false;

        protected abstract void Refresh();

        protected void Show(string id, Color colour, params object[] values)
        {
            // These spaces never start a new line, so long words get smaller letters instead.
            words.text = director.Texts.Get(id, values).Replace(' ', '\u00A0');
            background.color = colour;
        }
    }
}
