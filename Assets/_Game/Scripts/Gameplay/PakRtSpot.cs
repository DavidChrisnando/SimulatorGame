using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Pak RT waits in front of the plot until it is sold, and then goes home. When he has news he walks to the gate, stays
    /// for a moment, and leaves again. While he is there the owner can talk to him.
    /// </summary>
    public sealed class PakRtSpot : ActionSpot
    {
        private const float WalkSpeed = 2.5f; // Metres per second.
        private const float TurnSpeed = 360f; // Degrees per second.
        private const float VisitSeconds = 9f;
        private const float OwnerIsClear = 0.8f; // In metres.

        [Tooltip("The front door of his house.")]
        [SerializeField] private Vector3 home = new Vector3(11.8f, 0f, 3.4f);

        private Vector3 post;
        private Quaternion postRotation;
        private float staysUntil;
        private bool isShown = true;
        private Collider body;

        private HotelGame Game => director.Game;
        private bool IsAtPost => transform.position == post;
        private bool IsNeeded => !Game.OwnsPlot || Time.time < staysUntil;

        private void Awake()
        {
            post = transform.position;
            postRotation = transform.rotation;
            body = GetComponent<Collider>();
        }

        private void Start()
        {
            director.PakRtNeeded += Visit;
            if (!Game.OwnsPlot) return;
            transform.position = home;
            body.enabled = false;
            Show(false);
        }

        private void OnDestroy()
        {
            if (director != null) director.PakRtNeeded -= Visit;
        }

        private void Visit() => staysUntil = Time.time + Vector3.Distance(transform.position, post) / WalkSpeed + VisitSeconds;

        private void Update()
        {
            Vector3 target = IsNeeded ? post : home;
            Show(IsNeeded || transform.position != home);
            Vector3 way = target - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, target, WalkSpeed * Time.deltaTime);
            Quaternion facing = way != Vector3.zero ? Quaternion.LookRotation(way) : postRotation;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, TurnSpeed * Time.deltaTime);
            // He only blocks the way while he stands there, and never appears solid on top of the owner.
            body.enabled = IsAtPost && (body.enabled || Vector3.Distance(director.OwnerPosition, post) > OwnerIsClear);
        }

        private void Show(bool value)
        {
            if (value == isShown) return;
            isShown = value;
            foreach (Transform part in transform) part.gameObject.SetActive(value);
        }

        public override string ActionLabel => IsNeeded && IsAtPost ? director.Texts.Get("action.talk") : "";

        public override void Act() => director.TalkToPakRt();
    }
}
