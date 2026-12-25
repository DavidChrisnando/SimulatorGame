using System;
using System.Collections.Generic;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// A small sign above a door with an icon. Rooms and the toilet each decide what it shows.
    /// It moves down when something on the screen is in its way, and fades out where that isn't possible.
    /// Every state has its own colour and picture, from Jiliani's screens. A sign that asks the player for something shows
    /// from far away and from the other floor. The others only show while the owner is close.
    /// </summary>
    public abstract class DoorMarker : MonoBehaviour
    {
        // All of these are parts of the screen's height or width.
        private const float HighestOnScreen = 0.86f; // The money is above it.
        private const float HighestAtLeft = 0.64f; // Lewati is near the left edge.
        private const float LeftEnds = 0.2f;
        private const float MiddleStarts = 0.27f;
        private const float FarthestMove = 0.8f; // Enough for a room upstairs, seen from the street.
        // Whatever moved or faded only comes back once it is clearly free, so it never goes back and forth.
        private const float ClearlyFree = 0.02f;
        private const float ComesBackAt = 0.9f; // Times the farthest move.
        private const float StackSpace = 0.005f;
        private const float CloseToOwner = 7f; // In metres. This is about the room itself and the ones beside it.
        private const float NoLongerClose = 8f;
        private const float SecondsBeforeShowing = 0.4f; // Something that is free for a moment only would blink.

        private const float GlideSpeed = 1f; // Screen heights in a second.
        private const float FadeSeconds = 0.2f;
        // A marker that moved is also drawn closer to the camera, so a table or a roof can't cover it.
        private const float Closer = 0.3f;

        [SerializeField] protected HotelDirector director;
        [SerializeField] protected GameObject canvas;
        [SerializeField] private RoundedShape back;
        [SerializeField] private GameIcon icon;
        [SerializeField] private Text label;

        [Header("Colours")]
        [SerializeField] private Color darkLetters = new Color32(0x2B, 0x2F, 0x36, 0xFF);
        [SerializeField] private Color freeColour = new Color32(0x30, 0x6B, 0x50, 0xFF);
        [SerializeField] private Color takenColour = new Color32(0x22, 0x62, 0x8E, 0xFF);
        [SerializeField] private Color dirtyColour = new Color32(0xF3, 0xA4, 0x3F, 0xFF);
        [SerializeField] private Color requestColour = new Color32(0xF3, 0x70, 0x5D, 0xFF);
        [SerializeField] private Color workColour = new Color32(0xF0, 0xC7, 0x4A, 0xFF);

        [Tooltip("Words on buildings. A marker moves out of their way.")]
        [SerializeField] private RectTransform[] signs = new RectTransform[0];

        [Tooltip("The goal on the screen. A marker moves below it.")]
        [SerializeField] private RectTransform goalStrip;

        private static readonly List<DoorMarker> All = new List<DoorMarker>();
        private static readonly List<DoorMarker> Placed = new List<DoorMarker>();
        private static readonly Comparison<DoorMarker> Order = MostImportantFirst; // Kept, so that no frame makes a new one.
        private static int placedInFrame = -1;

        private readonly Vector3[] corners = new Vector3[4];
        private Camera view;
        private Canvas canvasPart;
        private CanvasGroup fade;
        private Vector2 halfSize;
        private Vector3 usualPosition;

        private Vector3 onScreen; // Where its usual place is, and how far away.
        private Vector2 half; // Half its size on the screen.
        private float wantedMove; // Down is below zero.
        private float move;
        private bool isTooFar;
        private bool isCovered;
        private bool isStacked; // Below another sign that was in its way.
        private bool isOnOtherFloor;
        private bool isFarAway;
        private float freeSince;

        /// <summary>True while the sign asks the player for something.</summary>
        private bool NeedsPlayer { get; set; }

        public Symbol Icon => canvas.activeSelf ? icon.Kind : Symbol.None;

        private void Start()
        {
            view = Camera.main;
            canvasPart = canvas.GetComponent<Canvas>();
            fade = canvas.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            usualPosition = transform.position;
            halfSize = HalfSizeOf((RectTransform)canvas.transform);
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
            // The first one finds a place for all of them, because they have to look at each other.
            if (placedInFrame != Time.frameCount) PlaceAll();
            if (view == null) return; // Switched on in this frame.

            bool isFree = IsUsed && !isOnOtherFloor && !isFarAway && !isTooFar && !isCovered;
            if (!isFree) freeSince = Time.time;
            bool show = isFree && (fade.alpha > 0f || Time.time - freeSince >= SecondsBeforeShowing);
            // Nobody sees where an invisible sign is, so it starts in the right place.
            if (show) move = fade.alpha <= 0f ? wantedMove : Mathf.MoveTowards(move, wantedMove, GlideSpeed * Time.deltaTime);
            fade.alpha = !IsUsed ? 0f : Mathf.MoveTowards(fade.alpha, show ? 1f : 0f, Time.deltaTime / FadeSeconds);

            // Always turned to the camera, so it can be read from every side.
            Transform eye = view.transform;
            transform.rotation = eye.rotation;
            Vector3 moved = usualPosition + Shift + eye.up * (move * MetresOnScreen(onScreen.z));
            // Closer and smaller by the same amount looks the same size on the screen.
            float scale = move != 0f && onScreen.z > 0f ? Closer : 1f;
            transform.position = eye.position + (moved - eye.position) * scale;
            transform.localScale = Vector3.one * scale;
        }

        /// <summary>True if there is something to say, and the floor or wall it belongs to isn't hidden.</summary>
        private bool IsUsed => canvas.activeSelf && canvasPart.enabled && onScreen.z > 0f;

        private bool IsMoved => wantedMove != 0f;

        private Rect Place => new Rect((Vector2)onScreen + Vector2.up * wantedMove - half, half * 2f);

        private static void PlaceAll()
        {
            placedInFrame = Time.frameCount;
            Placed.Clear();
            foreach (DoorMarker marker in All)
            {
                if (marker.view == null) continue;
                marker.FindPlace();
                if (!marker.IsUsed) marker.isCovered = false;
                else if (!marker.isTooFar && !marker.isOnOtherFloor && !marker.isFarAway) Placed.Add(marker);
            }

            // Where two signs would cover each other, the less important one goes below the other. If nothing has to be done there, it hides.
            Placed.Sort(Order);
            for (int i = 0; i < Placed.Count; i++)
            {
                DoorMarker marker = Placed[i];
                Rect place = marker.Place;
                if (marker.isCovered || marker.isStacked) place = Larger(place);
                marker.isCovered = false;
                marker.isStacked = false;
                for (int j = 0; j < i && !marker.isCovered; j++)
                {
                    DoorMarker other = Placed[j];
                    if (other.isCovered || !other.Place.Overlaps(place)) continue;
                    marker.isStacked = marker.NeedsPlayer;
                    if (marker.isStacked) marker.wantedMove = other.Place.yMin - StackSpace - marker.half.y - marker.onScreen.y;
                    marker.isCovered = !marker.isStacked || -marker.wantedMove > FarthestMove;
                    place = marker.Place;
                    j = -1; // Lower down there can be another one.
                }
            }
        }

        // The end of the order never depends on the camera, so two signs don't take turns.
        private static int MostImportantFirst(DoorMarker one, DoorMarker other)
        {
            if (one.NeedsPlayer != other.NeedsPlayer) return one.NeedsPlayer ? -1 : 1;
            if (one.IsMoved != other.IsMoved) return one.IsMoved ? 1 : -1;
            int height = one.usualPosition.y.CompareTo(other.usualPosition.y);
            return height != 0 ? height : other.usualPosition.x.CompareTo(one.usualPosition.x);
        }

        /// <summary>How far down the marker has to go until nothing on the screen covers it, and if that is too far.</summary>
        private void FindPlace()
        {
            onScreen = view.WorldToViewportPoint(usualPosition + Shift);
            if (onScreen.z <= 0f) return;
            half = OnScreen(halfSize, onScreen.z);
            Rect goal = GoalOnScreen();
            Rect place = new Rect((Vector2)onScreen - half, half * 2f);
            if (IsMoved) place = Larger(place);

            float highest = Mathf.Lerp(HighestAtLeft, HighestOnScreen, Mathf.InverseLerp(LeftEnds, MiddleStarts, onScreen.x - half.x));
            float height = Mathf.Min(onScreen.y, highest - half.y);
            // Twice, because below one thing there can be another.
            for (int round = 0; round < 2; round++)
            {
                height = Below(goal, place, height);
                foreach (RectTransform item in signs)
                {
                    if (item == null || !item.gameObject.activeInHierarchy) continue;
                    Vector3 middle = view.WorldToViewportPoint(item.position);
                    if (middle.z <= 0f) continue;
                    Vector2 size = OnScreen(HalfSizeOf(item), middle.z);
                    height = Below(new Rect((Vector2)middle - size, size * 2f), place, height);
                }
            }
            wantedMove = height - onScreen.y;
            isTooFar = -wantedMove > (isTooFar ? FarthestMove * ComesBackAt : FarthestMove);
            Vector3 door = transform.parent.position;
            isOnOtherFloor = !NeedsPlayer && Floors.Of(director.OwnerPosition) != Floors.Of(door);
            isFarAway = !NeedsPlayer && Vector3.Distance(director.OwnerPosition, door) > (isFarAway ? CloseToOwner : NoLongerClose);
        }

        private float Below(Rect other, Rect place, float height)
        {
            place.y += height - onScreen.y;
            return place.Overlaps(other) ? Mathf.Min(height, other.yMin - half.y) : height;
        }

        private Rect GoalOnScreen()
        {
            if (goalStrip == null || !goalStrip.gameObject.activeInHierarchy) return Rect.zero;
            goalStrip.GetWorldCorners(corners); // In pixels: the first is the lower left one, the third the upper right one.
            Vector2 low = view.ScreenToViewportPoint(corners[0]);
            Vector2 high = view.ScreenToViewportPoint(corners[2]);
            return new Rect(low, high - low);
        }

        private static Rect Larger(Rect place) => new Rect(place.position - Vector2.one * ClearlyFree, place.size + Vector2.one * (ClearlyFree * 2f));

        private static Vector2 HalfSizeOf(RectTransform board) => Vector2.Scale(board.sizeDelta, board.localScale) * 0.5f;

        private float MetresOnScreen(float distance) => 2f * distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);

        private Vector2 OnScreen(Vector2 metres, float distance)
        {
            return new Vector2(metres.x / view.aspect, metres.y) / MetresOnScreen(distance);
        }

        /// <summary>Moves the marker while something else is in its usual place.</summary>
        protected virtual Vector3 Shift => Vector3.zero;

        protected abstract void Refresh();

        /// <summary>Without an icon the sign disappears.</summary>
        protected void Show(Symbol kind, string words, bool needsPlayer)
        {
            NeedsPlayer = needsPlayer;
            canvas.SetActive(kind != Symbol.None);
            if (kind == Symbol.None) return;
            Color colour = ColourOf(kind);
            back.color = colour;
            icon.color = label.color = colour == freeColour || colour == takenColour ? Color.white : darkLetters;
            icon.Show(kind);
            label.text = words;
        }

        private Color ColourOf(Symbol kind)
        {
            switch (kind)
            {
                case Symbol.Free: return freeColour;
                case Symbol.Dirty: case Symbol.Sheet: case Symbol.Paper: return dirtyColour;
                case Symbol.Broken: case Symbol.Request: return requestColour;
                case Symbol.Working: case Symbol.Building: return workColour;
                default: return takenColour;
            }
        }
    }
}
