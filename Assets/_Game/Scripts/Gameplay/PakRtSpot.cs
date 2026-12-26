using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Pak RT lives next door. When he has news he walks to the gate, stays for a moment, and goes home again. With a request or a story he
    /// waits there for the answer. While he is there the owner can talk to him. He never has to be there for the game to go on.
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
        private bool hasRequest;
        private bool hasStory;
        private bool isShown = true;
        private Collider body;
        private bool wasAtPost;

        private bool IsAtPost => transform.position == post;
        private bool IsNeeded => hasRequest || hasStory || Time.time < staysUntil;

        private void Awake()
        {
            post = transform.position;
            postRotation = transform.rotation;
            body = GetComponent<Collider>();
        }

        private void Start()
        {
            director.PakRtNeeded += Visit;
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
            bool isAsked = director.Game.IsFavourAsked;
            if (hasRequest && !isAsked) staysUntil = 0f; // He has his answer, or it got late.
            hasRequest = isAsked;
            hasStory = director.Game.CanTalkAboutQuest(QuestGiver.PakRt);
            Vector3 target = IsNeeded ? post : home;
            Show(IsNeeded || transform.position != home);
            Vector3 way = target - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, target, WalkSpeed * Time.deltaTime);
            Quaternion facing = way != Vector3.zero ? Quaternion.LookRotation(way) : postRotation;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, TurnSpeed * Time.deltaTime);
            // He only blocks the way while he stands there, and never appears solid on top of the owner.
            if (IsAtPost != wasAtPost) GuestActor.StandsInStreet(transform, wasAtPost = IsAtPost);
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
