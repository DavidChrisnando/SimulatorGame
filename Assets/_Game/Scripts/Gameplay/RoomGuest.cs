using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Where a guest is for a moment. The numbers are used in Texts.txt, so add new ones at the end.</summary>
    public enum Outing { None, Toilet, Air, Warung, Town }

    /// <summary>
    /// The guest inside a room: asleep in bed, or awake and moving between a few places. It is only for show, so the rules
    /// don't know about it. GuestLife decides when the guest is in.
    /// </summary>
    public sealed class RoomGuest : MonoBehaviour
    {
        private const float WalkSpeed = 0.9f; // Metres per second.
        private const float TurnSpeed = 300f; // Degrees per second.
        private const float ShortestStop = 6f;
        private const float LongestStop = 14f;
        private const float StretchHeight = 0.07f;
        private const float StretchSpeed = 5f;

        [SerializeField] private GameObject sleeper;
        [SerializeField] private Transform awake;
        [SerializeField] private Renderer shirt;
        [Tooltip("The same model as outside. Empty if there is none.")]
        [SerializeField] private GameObject ownModel;
        [Tooltip("Shown for everyone else.")]
        [SerializeField] private GameObject[] simpleShapes = new GameObject[0];
        [Tooltip("Where the guest goes when awake. The first one is the edge of the bed.")]
        [SerializeField] private Transform[] places;
        [Tooltip("Held while sitting on the bed.")]
        [SerializeField] private GameObject newspaper;
        [Tooltip("The place in the list where the guest does some exercise, counted from 0.")]
        [SerializeField] private int exercisePlace = 1;

        private int place;
        private float leaveAt;
        private Vector3 position;

        public bool IsAsleep => sleeper.activeSelf;
        public bool IsAwakeInside => awake.gameObject.activeSelf;

        /// <summary>Where the guest went, or None while they are in or the room is empty.</summary>
        public Outing Outing { get; private set; }

        private void Awake() => Hide();

        public void GoOut(Outing where)
        {
            Hide();
            Outing = where;
        }

        public void Hide()
        {
            Outing = Outing.None;
            sleeper.SetActive(false);
            awake.gameObject.SetActive(false);
        }

        public void Sleep()
        {
            Hide();
            sleeper.SetActive(true);
        }

        /// <summary>Sits on the bed first, and looks the same as outside.</summary>
        public void WakeUp(GuestActor outside)
        {
            Hide();
            shirt.sharedMaterial = outside.Shirt;
            if (ownModel != null)
            {
                ownModel.SetActive(outside.ShowsModel);
                foreach (GameObject shape in simpleShapes)
                {
                    if (shape != null) shape.SetActive(!outside.ShowsModel);
                }
            }
            place = 0;
            position = places[0].localPosition;
            awake.SetLocalPositionAndRotation(position, places[0].localRotation);
            PlanStop();
            awake.gameObject.SetActive(true);
        }

        private void PlanStop() => leaveAt = Time.time + Random.Range(ShortestStop, LongestStop);

        private void Update()
        {
            if (!awake.gameObject.activeSelf) return;
            Vector3 target = places[place].localPosition;
            bool hasArrived = position == target;
            if (!hasArrived)
            {
                position = Vector3.MoveTowards(position, target, WalkSpeed * Time.deltaTime);
                if (position == target) PlanStop();
            }
            else if (Time.time > leaveAt)
            {
                place = (place + Random.Range(1, places.Length)) % places.Length; // Never the same place twice.
            }

            bool exercises = hasArrived && place == exercisePlace;
            float height = exercises ? Mathf.Abs(Mathf.Sin(Time.time * StretchSpeed)) * StretchHeight : 0f;
            Vector3 way = target - position;
            way.y = 0f;
            Quaternion facing = way.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(way) : places[place].localRotation;
            awake.SetLocalPositionAndRotation(position + Vector3.up * height, Quaternion.RotateTowards(awake.localRotation, facing, TurnSpeed * Time.deltaTime));
            newspaper.SetActive(hasArrived && place == 0);
        }
    }
}
