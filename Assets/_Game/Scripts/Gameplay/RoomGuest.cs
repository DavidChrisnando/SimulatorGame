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
        [Tooltip("Where the guest goes when awake. The first one is the edge of the bed.")]
        [SerializeField] private Transform[] places;
        [Tooltip("The floor beside the bed, where the guest stands up and sits down. Empty for the simple shape, which can't sit.")]
        [SerializeField] private Transform bedside;
        [SerializeField] private GameObject standingModel;
        [SerializeField] private GameObject sittingModel;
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

        /// <summary>Without a shirt the guest keeps the last one.</summary>
        public void Sleep(Material shirtColour = null)
        {
            Hide();
            if (shirtColour != null) shirt.sharedMaterial = shirtColour;
            sleeper.SetActive(true);
        }

        /// <summary>Sits on the bed first, in the same shirt as outside.</summary>
        public void WakeUp(Material shirtColour)
        {
            Hide();
            shirt.sharedMaterial = shirtColour;
            place = 0;
            position = StopAt(0);
            awake.SetLocalPositionAndRotation(places[0].localPosition, places[0].localRotation);
            ShowSitting(true);
            PlanStop();
            awake.gameObject.SetActive(true);
        }

        private bool CanSit => bedside != null;

        /// <summary>Where the guest walks to. For the bed that is the floor beside it.</summary>
        private Vector3 StopAt(int index) => index == 0 && CanSit ? bedside.localPosition : places[index].localPosition;

        private void ShowSitting(bool sits)
        {
            newspaper.SetActive(sits);
            if (!CanSit) return;
            standingModel.SetActive(!sits);
            sittingModel.SetActive(sits);
        }

        private void PlanStop() => leaveAt = Time.time + Random.Range(ShortestStop, LongestStop);

        private void Update()
        {
            if (!awake.gameObject.activeSelf) return;
            Vector3 target = StopAt(place);
            bool hasArrived = position == target;
            if (!hasArrived)
            {
                position = Vector3.MoveTowards(position, target, WalkSpeed * Time.deltaTime);
                if (position == target) PlanStop();
            }
            else if (Time.time > leaveAt)
            {
                place = (place + Random.Range(1, places.Length)) % places.Length; // Never the same place twice.
                hasArrived = false;
            }

            bool sits = hasArrived && place == 0;
            ShowSitting(sits);
            if (sits && CanSit)
            {
                awake.SetLocalPositionAndRotation(places[0].localPosition, places[0].localRotation);
                return;
            }

            bool exercises = hasArrived && place == exercisePlace;
            float height = exercises ? Mathf.Abs(Mathf.Sin(Time.time * StretchSpeed)) * StretchHeight : 0f;
            Vector3 way = target - position;
            way.y = 0f;
            Quaternion facing = way.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(way) : places[place].localRotation;
            awake.SetLocalPositionAndRotation(position + Vector3.up * height, Quaternion.RotateTowards(awake.localRotation, facing, TurnSpeed * Time.deltaTime));
        }
    }
}
