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

        /// <summary>Stops the owner while a guest is inside. Guests may still walk through, so it isn't an obstacle for them.</summary>
        public const string ClosedDoorName = "Toilet closed door";

        // Seen from the middle of the building. The way in counts too, so the door never closes on someone.
        private static readonly Vector3 DoorPlace = new Vector3(1.2f, 1f, -0.1f);
        private static readonly Vector3 DoorSize = new Vector3(0.1f, 2f, 1.3f);
        private const float InsideX = 1.75f;
        private const float InsideZ = 1.4f;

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

        private readonly float[] endsAt = new float[3];
        private float flushEndsAt;
        private float closed; // The curtain: 0 is open and 1 is closed.
        private bool wasToiletUsed;
        private BoxCollider closedDoor;
        private Vector3[] tapStarts;
        private Vector3[] showerStarts;
        private Vector3[] steamStarts;
        private Vector3[] steamSizes;
        private Vector3[] foldPlaces;

        public Transform Seat => seat;

        public bool IsUsed(BathroomUse use) => Time.time < endsAt[(int)use];

        /// <summary>True while a guest uses the bathroom. Nobody else comes in then.</summary>
        public bool HasGuest
        {
            get => closedDoor != null && closedDoor.enabled;
            set => closedDoor.enabled = value;
        }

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

            var door = new GameObject(ClosedDoorName);
            door.transform.SetParent(transform, false);
            closedDoor = door.AddComponent<BoxCollider>();
            closedDoor.center = DoorPlace;
            closedDoor.size = DoorSize;
            closedDoor.enabled = false;
        }

        private void OnEnable()
        {
            for (int i = 0; i < endsAt.Length; i++) endsAt[i] = 0f;
            flushEndsAt = 0f;
            wasToiletUsed = false;
            HasGuest = false;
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
                if (IsFlushing) flushWater.Rotate(0f, FlushTurn * Time.deltaTime, 0f, Space.Self);
            }

            Move(tapDrops, tapStarts, IsUsed(BathroomUse.Sink), -tapFall, WaterSpeed * 0.4f);
            bool showers = IsUsed(BathroomUse.Shower);
            Move(showerDrops, showerStarts, showers, -showerFall, WaterSpeed);
            Move(steamPuffs, steamStarts, showers, steamRise, SteamSpeed);
            for (int i = 0; showers && i < steamPuffs.Length; i++)
            {
                // Small at the beginning and the end, so a puff never appears or disappears suddenly.
                steamPuffs[i].localScale = steamSizes[i] * Mathf.Sin(Mathf.PI * PartOfWay(i, steamPuffs.Length, steamRise, SteamSpeed));
            }

            float wanted = showers ? 1f : 0f;
            if (closed == wanted) return;
            closed = Mathf.MoveTowards(closed, wanted, CurtainSpeed * Time.deltaTime);
            HangCurtain();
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
