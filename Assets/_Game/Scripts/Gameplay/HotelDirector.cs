using System;
using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Owns the game rules and runs everything that takes time: building, and each guest's visit.</summary>
    [DefaultExecutionOrder(-50)] // Game must exist before other scripts look for it.
    public sealed class HotelDirector : MonoBehaviour
    {
        [SerializeField] private EconomyConfig economy;
        [SerializeField] private TextAsset texts;
        [SerializeField] private RuntimeNavMesh walkableArea;

        [Header("Guests")]
        [Tooltip("The switched-off guest in the scene. Every guest is a copy of it.")]
        [SerializeField] private GuestActor guestTemplate;
        [SerializeField] private Transform arrivalPoint;
        [SerializeField] private Transform tablePoint;
        [Tooltip("Where a guest stands before going in, for Kamar 1, Kamar 2 and so on.")]
        [SerializeField] private Transform[] doorPoints;

        private readonly List<GuestActor> actors = new List<GuestActor>();

        public HotelGame Game { get; private set; }
        public GameTexts Texts { get; private set; }

        /// <summary>The player wants to talk to Pak RT. The screen shows the conversation.</summary>
        public event Action TalkToPakRtRequested;

        /// <summary>The player starts serving the guest at the table. The screen shows the conversation.</summary>
        public event Action ServeGuestRequested;

        /// <summary>A guest says something while walking. The screen shows the words.</summary>
        public event Action<string> GuestSpoke;

        private void Awake()
        {
            Game = new HotelGame(economy.ToValues(), new System.Random().NextDouble);
            Texts = new GameTexts(texts.text);
        }

        private void Start()
        {
            StartCoroutine(SendGuests());
        }

        public void TalkToPakRt() => TalkToPakRtRequested?.Invoke();

        public void ServeGuest() => ServeGuestRequested?.Invoke();

        public void Build(Room room)
        {
            if (Game.StartBuilding(room)) StartCoroutine(FinishBuildingLater(room));
        }

        private IEnumerator FinishBuildingLater(Room room)
        {
            yield return new WaitForSeconds(economy.buildSeconds);
            Game.FinishBuilding(room);
            // Guests must walk around the new walls.
            walkableArea.Refresh();
        }

        private IEnumerator SendGuests()
        {
            while (true)
            {
                yield return new WaitUntil(() => Game.CanGuestArrive);
                yield return new WaitForSeconds(economy.secondsBeforeGuestArrives);
                Guest guest = Game.GuestArrives();
                if (guest != null) StartCoroutine(Visit(guest));
            }
        }

        // Read this from top to bottom: it is a guest's whole visit, in order.
        private IEnumerator Visit(Guest guest)
        {
            GuestActor actor = FreeActor();
            actor.StartVisit();
            actor.Appear(arrivalPoint);
            yield return actor.WalkTo(tablePoint);

            Game.GuestReachesTable(guest);
            yield return new WaitUntil(() => guest.State != GuestState.AtTable);

            if (guest.State == GuestState.WalkingToRoom)
            {
                Say("say.thanks");
                Transform door = doorPoints[guest.Room.Number - 1];
                yield return actor.WalkTo(door);

                // Going through the door is not shown. RoomView shows the guest in bed instead.
                actor.Disappear();
                Game.GuestReachesRoom(guest);
                yield return new WaitForSeconds(economy.staySeconds);

                Game.GuestFinishesStay(guest);
                actor.Appear(door);
                Say("say.goodbye");
            }
            else
            {
                Say("say.no_deal");
            }

            yield return actor.WalkTo(arrivalPoint);
            actor.EndVisit();
            Game.GuestIsGone(guest);
        }

        private void Say(string id) => GuestSpoke?.Invoke(Texts.Get(id));

        /// <summary>Reuses the body of a guest who has left, or makes one more.</summary>
        private GuestActor FreeActor()
        {
            foreach (GuestActor actor in actors)
            {
                if (!actor.IsTaken) return actor;
            }
            GuestActor made = Instantiate(guestTemplate, guestTemplate.transform.parent);
            actors.Add(made);
            return made;
        }
    }
}
