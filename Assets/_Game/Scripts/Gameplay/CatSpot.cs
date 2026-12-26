using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The cat that visits the yard. It comes in through the gate, strolls from place to place and sits at each of them for a while.
    /// The owner can pet it once a day. It isn't solid, so it never blocks anyone.
    /// </summary>
    public sealed class CatSpot : ActionSpot
    {
        private const int FirstInYard = 2; // The places before it are the way in.
        private const float StrollSpeed = 0.5f; // Metres per second.
        private const float TrotSpeed = 1.4f; // Between the street and the yard.
        private const float TurnSpeed = 240f; // Degrees per second.
        private const float ShortestRest = 8f; // Seconds.
        private const float LongestRest = 16f;
        private const float PettedSeconds = 3.5f;

        [Tooltip("Where it comes from, the gate, and then the places in the yard. The straight way from each to the next must be free, and from the last back to the third.")]
        [SerializeField] private Vector3[] places =
        {
            new Vector3(9.6f, 0f, 2.55f), new Vector3(0.4f, 0f, 2.55f),
            new Vector3(-0.6f, 0f, 5f), new Vector3(-0.3f, 0f, 8f), new Vector3(-5.5f, 0f, 8.3f), new Vector3(-2.7f, 0f, 6.3f)
        };
        [SerializeField] private GameObject standing;
        [SerializeField] private GameObject sitting;
        [Tooltip("The tail of each of the two, which swings.")]
        [SerializeField] private Transform[] tails;

        private int next;
        private float restsUntil;
        private float pettedUntil;
        private string thanks = ""; // What it does while it is petted.

        private HotelGame Game => director.Game;

        private bool IsAway => next == 0 && transform.position == places[0];

        private void Start()
        {
            // A saved game goes on with the cat in the yard.
            next = Game.IsCatHere ? FirstInYard : 0;
            transform.position = places[next];
        }

        private void Update()
        {
            bool isPetted = Time.time < pettedUntil;
            bool moves = !isPetted && !WaitsForOwner && (Time.time >= restsUntil || !Game.IsCatHere) && Walk();
            if (isPetted) TurnTo(director.OwnerPosition);
            standing.SetActive(moves && !IsAway);
            sitting.SetActive(!moves && !IsAway);

            float swing = Mathf.Sin(Time.time * (isPetted ? 5f : 1.8f)) * 18f;
            foreach (Transform tail in tails) tail.localRotation = Quaternion.Euler(0f, swing, 0f);
            standing.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 9f) * 2.5f); // Its steps.
        }

        /// <summary>It doesn't walk away from someone who comes to pet it, also while the player chooses its name.</summary>
        private bool WaitsForOwner => !IsAway && IsInReachOf(director.OwnerPosition) && (Game.CanPetCat || (Game.IsCatHere && !director.Owner.ControlsEnabled));

        /// <summary>Returns false while it stays where it is.</summary>
        private bool Walk()
        {
            if (transform.position == places[next])
            {
                int before = next;
                next = PlaceAfter(next);
                if (next == before) return false;
            }
            float speed = next < FirstInYard || !Game.IsCatHere ? TrotSpeed : StrollSpeed;
            TurnTo(places[next]);
            transform.position = Vector3.MoveTowards(transform.position, places[next], speed * Time.deltaTime);
            if (transform.position == places[next] && next >= FirstInYard && Game.IsCatHere) restsUntil = Time.time + Random.Range(ShortestRest, LongestRest);
            return true;
        }

        /// <summary>Around the yard, or back to the street when it is time to go. It only leaves the round where the way to the gate is free.</summary>
        private int PlaceAfter(int place)
        {
            if (!Game.IsCatHere && place <= FirstInYard) return Mathf.Max(place - 1, 0);
            return place == places.Length - 1 ? FirstInYard : place + 1;
        }

        private void TurnTo(Vector3 target)
        {
            Vector3 way = target - transform.position;
            way.y = 0f;
            if (way != Vector3.zero) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(way), TurnSpeed * Time.deltaTime);
        }

        protected override float Reach => 1.4f;

        /// <summary>A sweet extra. Everything else in reach is more important, except leaves, which lie there all day.</summary>
        public override bool GivesWay => true;

        public override bool IsCompany => Game.CanPetCat;

        public override string ActionLabel => Game.CanPetCat ? director.Texts.Get("action.pet") : "";

        public override string InfoTitle => !Game.IsCatHere ? "" : director.Texts.Get(Game.HasCatName ? "cat.name." + Game.CatName : "cat.title");

        public override string InfoBody => Time.time < pettedUntil ? thanks : director.Texts.Get("cat.body." + (Game.IsCatPettedToday ? "today" : Game.DoesCatLiveHere ? "3" : Game.CatPets >= 2 ? "2" : "1"));

        public override void Act()
        {
            if (!Game.PetCat()) return;
            pettedUntil = Time.time + PettedSeconds;
            director.Owner.Face(transform.position);
            WalkMotion body = WalkMotion.Of(director.Owner);
            if (body != null) body.Play(PersonMove.Pet, PettedSeconds);
            thanks = director.Texts.Get(director.RandomLine("cat.petted"));
            if (Game.CanNameCat) director.ChooseCatName();
        }
    }
}
