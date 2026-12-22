using System;
using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Owns the game rules and leads the guest through one visit after another.</summary>
    [DefaultExecutionOrder(-50)] // Game must exist before other scripts look for it.
    public sealed class HotelDirector : MonoBehaviour
    {
        [SerializeField] private EconomyConfig economy;
        [SerializeField] private GuestDialogue dialogue;
        [SerializeField] private GuestActor guest;
        [SerializeField] private Transform outsidePoint;
        [SerializeField] private Transform receptionPoint;
        [SerializeField] private Transform roomPoint;

        public HotelGame Game { get; private set; }

        /// <summary>The guest said something. The screen shows it.</summary>
        public event Action<string> GuestSpoke;

        /// <summary>The player started serving a guest who wants a room.</summary>
        public event Action BookingRequested;

        private void Awake()
        {
            Game = new HotelGame(economy.ToValues());
        }

        private void Start()
        {
            StartCoroutine(GuestVisits());
        }

        /// <summary>Serves whoever is standing at the desk.</summary>
        public void ServeGuest()
        {
            if (Game.Guest == GuestState.WaitingAtReception) BookingRequested?.Invoke();
            else Game.CompleteCheckout();
        }

        // Read this from top to bottom: it is the guest's whole visit, in order.
        private IEnumerator GuestVisits()
        {
            while (true)
            {
                yield return new WaitForSeconds(economy.secondsBeforeGuestArrives);

                Game.GuestArrives();
                guest.Appear(outsidePoint.position);
                yield return guest.WalkTo(receptionPoint);

                Game.GuestReachesReception();
                GuestSpoke?.Invoke(dialogue.askForRoom);
                yield return new WaitUntil(() => Game.Guest != GuestState.WaitingAtReception);

                if (Game.Guest == GuestState.WalkingToRoom)
                {
                    GuestSpoke?.Invoke(dialogue.accepted);
                    yield return guest.WalkTo(roomPoint);

                    Game.GuestReachesRoom();
                    yield return new WaitForSeconds(economy.secondsGuestStays);

                    Game.GuestFinishesStay();
                    yield return guest.WalkTo(receptionPoint);

                    Game.GuestReachesReception();
                    GuestSpoke?.Invoke(dialogue.checkout);
                    yield return new WaitUntil(() => Game.Guest == GuestState.Gone);

                    GuestSpoke?.Invoke(dialogue.goodbye);
                }
                else
                {
                    GuestSpoke?.Invoke(dialogue.rejected);
                }

                yield return guest.WalkTo(outsidePoint);
                guest.Disappear();
            }
        }
    }
}
