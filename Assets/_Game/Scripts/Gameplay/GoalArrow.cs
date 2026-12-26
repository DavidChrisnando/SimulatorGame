using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Floats above the place where a new player has to go next. After the first guest the player knows every place,
    /// so it comes back only for the first towels from the storage, the first laundry, an order from the warung,
    /// and the first time someone shelters from the rain or Pak RT asks for something, and for what is new in a neighbour's story.
    /// </summary>
    public sealed class GoalArrow : MonoBehaviour
    {
        private const float Height = 2.6f;
        private const float BounceHeight = 0.2f;
        private const float BounceSpeed = 4f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private GameObject arrow;
        [SerializeField] private Transform land;
        [SerializeField] private Transform firstRoom;
        [SerializeField] private Transform gate;
        [SerializeField] private Transform reception;
        [SerializeField] private Transform laundry;
        [Tooltip("In front of the roof where someone waits for the rain to stop.")]
        [SerializeField] private Transform shelter;
        [Tooltip("The people who order something from the warung, in the order of warung.place in Texts.txt.")]
        [SerializeField] private Transform[] customers = new Transform[0];
        [SerializeField] private Transform warung;
        [Tooltip("The places of the neighbours' stories, in the order of QuestPlace without None. Empty for something the player has to look for.")]
        [SerializeField] private Transform[] questPlaces = new Transform[0];

        /// <summary>Where the player should go now, or null.</summary>
        public Transform Target
        {
            get
            {
                HotelGame game = director.Game;
                if (!game.IsLandTidy) return land;
                if (game.Rooms[0].State == RoomState.NotBuilt) return firstRoom;
                if (!game.IsOpen) return game.Rooms[0].State == RoomState.Ready ? gate : null;
                if (game.GuestAtTable != null) return game.HadPayingGuest ? null : reception;
                if (game.CarriesOrderTo > 0 && game.CarriesOrderTo <= customers.Length) return customers[game.CarriesOrderTo - 1];
                if (game.IsLearningToCarry) return laundry; // The storage stands beside the machine.
                if (game.IsFirstStranger && game.Tasks().Count == 0) return shelter;
                if (game.IsFirstFavour && game.Tasks().Count == 0) return gate;
                if (game.IsQuestStarted && game.IsQuestStepReady && game.QuestStep.IsNew && game.Tasks().Count == 0) return PlaceOf(game.QuestStep);
                return game.UsesStock && game.Laundry.LoadsWashed == 0 && (game.ShouldWash || game.MustPutSheets) ? laundry : null;
            }
        }

        private Transform PlaceOf(QuestStep step)
        {
            if (step.IsTalk) return !director.Game.CanTalkAboutQuest(step.Person) ? null : step.Person == QuestGiver.BuSri ? warung : gate;
            int index = (int)step.Place - 1;
            return index < questPlaces.Length ? questPlaces[index] : null;
        }

        /// <summary>Like Target, but a guest at the table counts for experienced players too. The arrow at the edge of the screen uses it.</summary>
        public Transform Place => Target != null ? Target : director.Game.GuestAtTable != null ? reception : null;

        private void Update()
        {
            Transform target = Target;
            arrow.SetActive(target != null);
            if (target == null) return;
            float bounce = Mathf.Abs(Mathf.Sin(Time.time * BounceSpeed)) * BounceHeight;
            arrow.transform.position = target.position + Vector3.up * (Height + bounce);
        }
    }
}
