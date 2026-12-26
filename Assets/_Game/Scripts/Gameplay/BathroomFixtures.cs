using UnityEngine;

namespace HotelJuragan.Gameplay
{
    public enum BathroomUse { Toilet, Sink, Shower }

    /// <summary>
    /// The toilet, the sink and the shower of the shared bathroom: running water, steam and the curtain. It is only for show, so the
    /// rules don't know about it. Each use ends by itself, also when a guest suddenly has to leave.
    /// </summary>
    public sealed class BathroomFixtures : MonoBehaviour
    {
        private const float FlushSeconds = 2f;
        private const float FlushTurn = 540f; // Degrees per second.
        private const float WaterSpeed = 2.4f; // Metres per second. Slower than real, or it can't be seen.
        private const float SteamSpeed = 0.3f;
        private const float CurtainSpeed = 1.6f; // Whole curtains per second.
        private const float DoorSpeed = 600f; // Degrees per second.
        private const float DoorOpen = -180f; // Flat against the wall outside.

        /// <summary>Stops the owner while a guest is inside. Guests may still walk through, so it isn't an obstacle for them.</summary>
        public const string ClosedDoorName = "Toilet closed door";

        // Seen from the middle of the building. The way in counts too, so the door never closes on someone.
        private static readonly Vector3 DoorPlace = new Vector3(1.2f, 1f, -0.1f);
        private static readonly Vector3 DoorSize = new Vector3(0.1f, 2f, 1.3f);
        private const float InsideX = 1.75f;
        private const float InsideZ = 1.4f;
        private const float RoomX = 1.15f; // Between the walls.
        private const float DoorwayX = 0.75f; // Whoever stands from here to the door, and not at the sink, is on the way in or out.
        private const float DoorwayZ = 0.3f;
        private const float SquatWater = 0.268f; // Where the water of the squat toilet is.

        [Tooltip("Where someone sits on the toilet.")]
        [SerializeField] private Transform seat;
        [Tooltip("The water in the toilet, which turns while it flushes.")]
        [SerializeField] private Transform flushWater;
        [SerializeField] private Transform[] tapDrops = new Transform[0];
        [SerializeField] private float tapFall = 0.16f;
        [SerializeField] private Transform[] showerDrops = new Transform[0];
        [SerializeField] private float showerFall = 1.6f;
        [SerializeField] private Transform[] steamPuffs = new Transform[0];
        [SerializeField] private float steamRise = 0.5f;
        [Tooltip("The folds of the curtain, from the wall to the glass, where they hang when it is closed.")]
        [SerializeField] private Transform[] folds = new Transform[0];
        [SerializeField] private float openFoldWidth = 0.025f;
        [Tooltip("The hinge of the door. Without a turn the door is closed.")]
        [SerializeField] private Transform door;

        private readonly float[] endsAt = new float[3];
        private float flushEndsAt;
        private float bowlWater; // The same height in the usual toilet.
        private float closed; // The curtain: 0 is open and 1 is closed.
        private bool wasToiletUsed;
        private BoxCollider closedDoor;
        private Transform guest;
        private float doorTurn;
        private Vector3[] tapStarts;
        private Vector3[] showerStarts;
        private Vector3[] steamStarts;
        private Vector3[] steamSizes;
        private Vector3[] foldPlaces;

        /// <summary>
        /// Before the first star: a squat toilet, and a dipper instead of the shower. Everything works the same and only looks different.
        /// </summary>
        public bool IsSimple { get; set; }

        /// <summary>Null for the squat toilet, where nobody sits. The guest just stands behind the closed door.</summary>
        public Transform Seat => IsSimple ? null : seat;

        public bool IsUsed(BathroomUse use) => Time.time < endsAt[(int)use];

        /// <summary>True while a guest uses the bathroom. Nobody else comes in then.</summary>
        public bool HasGuest => guest != null;

        // The guest who uses the bathroom from now on, or null.
        public void LetIn(Transform newGuest)
        {
            guest = newGuest;
            closedDoor.enabled = newGuest != null;
        }

        // True while the door is closed behind someone. For the tests.
        public bool IsDoorClosed => door != null && doorTurn == 0f;

        /// <summary>True in the bathroom and in its doorway.</summary>
        public bool IsInside(Vector3 point)
        {
            Vector3 place = transform.InverseTransformPoint(point);
            return Mathf.Abs(place.x) < InsideX && Mathf.Abs(place.z) < InsideZ;
        }

        /// <summary>For the sound.</summary>
        public bool IsWaterRunning => isActiveAndEnabled && (IsUsed(BathroomUse.Sink) || IsUsed(BathroomUse.Shower) || IsFlushing);

        private bool IsFlushing => Time.time < flushEndsAt;

        public void Use(BathroomUse use, float seconds)
        {
            endsAt[(int)use] = Time.time + seconds;
            if (use == BathroomUse.Toilet) wasToiletUsed = true;
        }

        /// <summary>Ends it early.</summary>
        public void Stop(BathroomUse use) => endsAt[(int)use] = 0f;

        /// <summary>Only the water of the toilet, without someone sitting on it.</summary>
        public void Flush() => flushEndsAt = Time.time + FlushSeconds;

        private void Awake()
        {
            tapStarts = PlacesOf(tapDrops);
            showerStarts = PlacesOf(showerDrops);
            steamStarts = PlacesOf(steamPuffs);
            steamSizes = System.Array.ConvertAll(steamPuffs, item => item.localScale);
            foldPlaces = PlacesOf(folds);
            if (flushWater != null) bowlWater = flushWater.localPosition.y;

            var barrier = new GameObject(ClosedDoorName);
            barrier.transform.SetParent(transform, false);
            closedDoor = barrier.AddComponent<BoxCollider>();
            closedDoor.center = DoorPlace;
            closedDoor.size = DoorSize;
            closedDoor.enabled = false;
        }

        private void OnEnable()
        {
            for (int i = 0; i < endsAt.Length; i++) endsAt[i] = 0f;
            flushEndsAt = 0f;
            wasToiletUsed = false;
            LetIn(null);
            doorTurn = DoorOpen;
            TurnDoor();
            closed = 0f;
            HangCurtain();
            Show();
        }

        private void Update() => Show();

        private void Show()
        {
            if (wasToiletUsed && !IsUsed(BathroomUse.Toilet))
            {
                wasToiletUsed = false;
                Flush();
            }
            if (flushWater != null)
            {
                SetActive(flushWater, IsFlushing);
                Vector3 place = flushWater.localPosition;
                place.y = IsSimple ? SquatWater : bowlWater;
                flushWater.localPosition = place;
                if (IsFlushing) flushWater.Rotate(0f, FlushTurn * Time.deltaTime, 0f, Space.Self);
            }

            Move(tapDrops, tapStarts, IsUsed(BathroomUse.Sink), -tapFall, WaterSpeed * 0.4f);
            bool showers = IsUsed(BathroomUse.Shower);
            bool hasShower = showers && !IsSimple;
            Move(showerDrops, showerStarts, hasShower, -showerFall, WaterSpeed);
            Move(steamPuffs, steamStarts, hasShower, steamRise, SteamSpeed);
            for (int i = 0; hasShower && i < steamPuffs.Length; i++)
            {
                // Small at the beginning and the end, so a puff never appears or disappears suddenly.
                steamPuffs[i].localScale = steamSizes[i] * Mathf.Sin(Mathf.PI * PartOfWay(i, steamPuffs.Length, steamRise, SteamSpeed));
            }

            float wantedTurn = IsBehindDoor(guest) || IsBehindDoor(WalkMotion.Owner) ? 0f : DoorOpen;
            if (doorTurn != wantedTurn)
            {
                doorTurn = Mathf.MoveTowards(doorTurn, wantedTurn, DoorSpeed * Time.deltaTime);
                TurnDoor();
            }

            float wanted = showers ? 1f : 0f;
            if (closed == wanted) return;
            closed = Mathf.MoveTowards(closed, wanted, CurtainSpeed * Time.deltaTime);
            HangCurtain();
        }

        // Someone in the doorway is still on the way, so the door waits.
        private bool IsBehindDoor(Transform person)
        {
            if (person == null) return false;
            Vector3 place = transform.InverseTransformPoint(person.position);
            bool isInside = Mathf.Abs(place.x) < RoomX && Mathf.Abs(place.z) < InsideZ && Mathf.Abs(place.y) < 1f;
            return isInside && !(place.x > DoorwayX && place.z < DoorwayZ);
        }

        private void TurnDoor()
        {
            if (door != null) door.localRotation = Quaternion.Euler(0f, doorTurn, 0f);
        }

        /// <summary>Pushed together at the wall, or spread to where the folds were placed.</summary>
        private void HangCurtain()
        {
            for (int i = 0; i < folds.Length; i++)
            {
                Vector3 place = foldPlaces[i];
                place.x = Mathf.Lerp(foldPlaces[0].x + i * openFoldWidth, place.x, closed);
                folds[i].localPosition = place;
            }
        }

        /// <summary>Each part goes the same way again and again, one after the other.</summary>
        private static void Move(Transform[] parts, Vector3[] starts, bool isOn, float metres, float speed)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                SetActive(parts[i], isOn);
                if (isOn) parts[i].localPosition = starts[i] + Vector3.up * (metres * PartOfWay(i, parts.Length, metres, speed));
            }
        }

        private static float PartOfWay(int index, int count, float metres, float speed)
        {
            return Mathf.Repeat(Time.time * speed / Mathf.Abs(metres) + index * 0.618f + index / (float)count, 1f);
        }

        private static void SetActive(Transform item, bool value)
        {
            if (item.gameObject.activeSelf != value) item.gameObject.SetActive(value);
        }

        private static Vector3[] PlacesOf(Transform[] items) => System.Array.ConvertAll(items, item => item.localPosition);
    }
}
