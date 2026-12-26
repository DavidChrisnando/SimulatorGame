using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The owner uses the shower or the sink, or flushes the toilet. It goes on by itself, and walking away stops it.</summary>
    public sealed class BathroomSpot : ActionSpot
    {
        private const float SinkSeconds = 3f;
        private const float ShowerSeconds = 7f;
        private const float CloseBy = 0.8f; // Metres. The three are close together.

        [SerializeField] private BathroomFixtures fixtures;
        [Tooltip("1 is the toilet, 2 the sink and 3 the shower.")]
        [SerializeField] private int number;
        [Tooltip("Only for the shower: the owner walks here first, so the curtain closes in front of them.")]
        [SerializeField] private Transform standsAt;

        private bool isMine;
        private float startedAt;

        private BathroomUse Use => (BathroomUse)(number - 1);
        private float Seconds => Use == BathroomUse.Shower ? ShowerSeconds : SinkSeconds;

        protected override float Reach => CloseBy;

        protected override float KeepsButton => 0.1f;

        // Cleaning and paper come first. That is done at the door.
        public override string ActionLabel => director.Game.Toilet.Problem == ToiletProblem.None ? director.Texts.Get("action.bathroom_use." + number) : "";

        public override bool CanAct => !fixtures.HasGuest && !fixtures.IsUsed(Use);

        public override bool IsOwnerWorkingHere => isMine && Time.time < startedAt + Seconds && fixtures.IsUsed(Use);

        public override float WorkProgress => IsOwnerWorkingHere ? Mathf.Clamp01((Time.time - startedAt) / Seconds) : 0f;

        public override void Act()
        {
            if (Use == BathroomUse.Toilet)
            {
                fixtures.Flush();
                return;
            }
            if (standsAt != null) director.Owner.WalkAlong(new[] { standsAt.position });
            isMine = true;
            startedAt = Time.time;
            fixtures.Use(Use, Seconds);
            if (Use != BathroomUse.Sink) return;
            WalkMotion body = WalkMotion.Of(director.Owner);
            if (body != null) body.Play(PersonMove.Wash, Seconds);
            director.Game.StartMoment(Moment.WashHands);
        }

        public override void StopWork()
        {
            if (IsOwnerWorkingHere) fixtures.Stop(Use);
            isMine = false;
        }
    }
}
