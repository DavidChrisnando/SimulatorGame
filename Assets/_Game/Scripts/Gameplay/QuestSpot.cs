using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A place where the owner does something for the story of a neighbour: find, plant, water, put down or take a picture.</summary>
    public sealed class QuestSpot : ActionSpot
    {
        private const float SecondsToRead = 5f;
        private const float MoveSeconds = 2f;

        [Tooltip("Which place in the stories this is. The numbers are those of QuestPlace.")]
        [SerializeField] private int place;
        [Tooltip("What shows the place while the owner is needed here.")]
        [SerializeField] private GameObject look;
        [Tooltip("Only for something that is lost: it lies at one of these.")]
        [SerializeField] private Transform[] hidingPlaces = new Transform[0];

        private string answer = "";
        private string answerTitle = "";
        private float answerUntil;

        private HotelGame Game => director.Game;
        private QuestPlace Place => (QuestPlace)place;
        private bool IsNeeded => Game.CanDoQuestAt(Place);
        private bool IsAnswering => Time.time < answerUntil;

        /// <summary>The present step in Texts.txt.</summary>
        private string Id(string what) => $"quest.{Game.QuestNumber}.{what}.{Game.QuestSteps + 1}";

        private void Start()
        {
            if (hidingPlaces.Length > 0) transform.position = hidingPlaces[Game.NotebookPlace(hidingPlaces.Length)].position;
            Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh() => look.SetActive(IsNeeded);

        protected override float Reach => 1.4f;

        public override string ActionLabel => IsNeeded ? director.Texts.Get(Id("action")) : "";

        /// <summary>Leaves can wait.</summary>
        public override bool IsCompany => IsNeeded;

        /// <summary>Otherwise the card of something close by would hide what happened.</summary>
        public override bool IsUrgent => IsAnswering;

        public override string InfoTitle => IsAnswering ? answerTitle : IsNeeded ? director.Texts.Get($"quest.{Game.QuestNumber}.title") : "";

        public override string InfoBody => IsAnswering ? answer : IsNeeded ? director.Texts.Get(Id("step")) : "";

        public override void Act()
        {
            string title = InfoTitle;
            string words = director.Texts.Get(Id("done"));
            if (!Game.DoQuestAt(Place)) return;
            answerTitle = title;
            answer = words;
            answerUntil = Time.time + SecondsToRead;
            if (Place == QuestPlace.HotelPhoto || Place == QuestPlace.GatewayPhoto) return; // Standing still is best for a picture.
            WalkMotion motion = WalkMotion.Of(director.Owner);
            if (motion != null) motion.Play(PersonMove.Pet, MoveSeconds); // On the knees.
        }

        /// <summary>For the generator, when it makes this place.</summary>
        public void Use(QuestPlace newPlace) => place = (int)newPlace;
    }
}
