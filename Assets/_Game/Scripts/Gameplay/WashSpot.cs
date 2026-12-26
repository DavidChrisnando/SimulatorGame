using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The tap in the yard, where the owner can wash their hands. It goes on by itself, and walking away stops it.</summary>
    public sealed class WashSpot : ActionSpot
    {
        private const float Seconds = 3f;
        private const float SecondsToRead = 4f;

        [Tooltip("It comes together with the reception.")]
        [SerializeField] private GameObject tap;
        [SerializeField] private GameObject water;

        private float runsUntil;
        private float freshUntil;

        /// <summary>For the sound.</summary>
        public bool IsWaterRunning => Time.time < runsUntil;

        private void Start()
        {
            water.SetActive(false);
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh() => tap.SetActive(director.Game.Rooms[0].IsBuilt);

        private void Update()
        {
            if (water.activeSelf != IsWaterRunning) water.SetActive(IsWaterRunning);
        }

        protected override float Reach => 0.9f;

        public override string ActionLabel => director.Game.IsOpen ? director.Texts.Get("action.bathroom_use.2") : "";

        public override bool CanAct => !IsWaterRunning;

        public override bool IsOwnerWorkingHere => IsWaterRunning;

        public override float WorkProgress => IsWaterRunning ? 1f - (runsUntil - Time.time) / Seconds : 0f;

        public override string InfoTitle => director.Game.IsOpen ? director.Texts.Get("wash.title") : "";

        public override string InfoBody => director.Texts.Get(!IsWaterRunning && Time.time < freshUntil ? "wash.done" : "wash.body");

        public override void Act()
        {
            if (IsWaterRunning || !director.Game.StartMoment(Moment.WashHands)) return;
            runsUntil = Time.time + Seconds;
            freshUntil = runsUntil + SecondsToRead;
            director.Owner.Face(tap.transform.position);
            WalkMotion body = WalkMotion.Of(director.Owner);
            if (body != null) body.Play(PersonMove.Wash, Seconds);
        }

        public override void StopWork() => runsUntil = freshUntil = 0f;
    }
}
