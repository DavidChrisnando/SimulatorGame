using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Points from the edge of the screen to the place where the player is needed, while that place is out of view.
    /// It belongs on the canvas of the screen, where one unit of position is one pixel.
    /// </summary>
    public sealed class EdgeArrow : MonoBehaviour
    {
        // At the height of a person, so the arrow leads to the guest and not to their feet.
        private const float LookHeight = 1f;
        // Free space around the arrow, in canvas units.
        private const float Space = 14f;
        // Closer to the middle than this it would cover the owner, so it goes to the left or right side.
        // Everything that switches has two values, so it can't flicker between them.
        private const float LeavesMiddleWithin = 170f;
        private const float ReturnsBeyond = 210f;
        // Straight below there is no side to choose. Then it hides until the words there are gone.
        private const float HidesWithin = 0.15f;
        private const float AppearsBeyond = 0.25f;
        private const float FollowSpeed = 14f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GoalArrow goal;
        [SerializeField] private Camera view;
        [SerializeField] private RectTransform arrow;
        [Tooltip("Buttons and words that the arrow stays clear of while they are visible.")]
        [SerializeField] private RectTransform[] obstacles = new RectTransform[0];

        private readonly Vector3[] corners = new Vector3[4];
        private Rect[] taken;
        private Transform place;
        private bool isOutOfView;
        private bool isAtSide;

        public bool IsShown => arrow.gameObject.activeSelf;

        private void Start()
        {
            taken = new Rect[obstacles.Length];
            arrow.gameObject.SetActive(false);
            director.Game.Changed += FindPlace;
            FindPlace();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= FindPlace;
        }

        private void FindPlace() => place = goal.Place;

        private void LateUpdate()
        {
            bool wasShown = IsShown;
            bool isShown = PointTheWay(wasShown);
            if (isShown != wasShown) arrow.gameObject.SetActive(isShown);
        }

        private bool PointTheWay(bool wasShown)
        {
            // Every panel stops the owner, and so does the title screen.
            if (place == null || !owner.ControlsEnabled) return false;
            Vector3 target = place.position + Vector3.up * LookHeight;
            isOutOfView = ScreenEdge.IsOutOfView(view.WorldToViewportPoint(target), isOutOfView);
            if (!isOutOfView) return false;

            Vector2 middle = transform.position;
            Vector2 direction = ScreenEdge.DirectionTo(view.transform.InverseTransformPoint(target));
            float scale = transform.lossyScale.x;
            // The arrow turns, so half of its diagonal is what it needs.
            float half = (arrow.rect.size.magnitude * 0.5f + Space) * scale;
            Rect area = BoxOf((RectTransform)arrow.parent);
            int count = FindTaken();
            float reach = ScreenEdge.Reach(middle, direction, area, taken, count, half);
            isAtSide = reach < (isAtSide ? ReturnsBeyond : LeavesMiddleWithin) * scale;
            Vector2 wanted = middle + direction * reach;
            if (isAtSide)
            {
                if (Mathf.Abs(direction.x) < (wasShown ? HidesWithin : AppearsBeyond)) return false;
                Vector2 side = direction.x > 0f ? Vector2.right : Vector2.left;
                wanted = middle + side * ScreenEdge.Reach(middle, side, area, taken, count, half);
            }

            // It glides when a button appears or disappears, and starts in the right place.
            float step = wasShown ? 1f - Mathf.Exp(-FollowSpeed * Time.unscaledDeltaTime) : 1f;
            arrow.position = Vector2.Lerp(arrow.position, wanted, step);
            arrow.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
            return true;
        }

        private int FindTaken()
        {
            int count = 0;
            foreach (RectTransform item in obstacles)
            {
                if (item != null && item.gameObject.activeInHierarchy) taken[count++] = BoxOf(item);
            }
            return count;
        }

        private Rect BoxOf(RectTransform item)
        {
            item.GetWorldCorners(corners);
            return new Rect(corners[0], corners[2] - corners[0]);
        }
    }
}
