using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A place where the owner can do something by standing close to it.</summary>
    public abstract class ActionSpot : MonoBehaviour
    {
        private static readonly List<ActionSpot> Active = new List<ActionSpot>();

        private const float ClearlyCloser = 0.3f; // In metres.

        [SerializeField] protected HotelDirector director;
        [Tooltip("The owner must be this close, in metres.")]
        [SerializeField] private float reach = 1.8f;

        protected virtual float Reach => reach;

        /// <summary>How much closer another spot has to be, in metres, before it takes the button over.</summary>
        protected virtual float KeepsButton => ClearlyCloser;

        /// <summary>The word on the action button. Empty means there is nothing to do here now.</summary>
        public abstract string ActionLabel { get; }

        /// <summary>False shows the button greyed out, for example when there isn't enough money.</summary>
        public virtual bool CanAct => true;

        /// <summary>True when the button spends money. Then the player must press twice, so a stray tap buys nothing.</summary>
        public virtual bool IsPurchase => false;

        /// <summary>True when someone is waiting for the owner here. Then this spot wins from a closer one.</summary>
        public virtual bool IsUrgent => false;

        /// <summary>True when there is only something to read here. Then any other spot in reach wins, also from further away.</summary>
        public virtual bool GivesWay => false;

        /// <summary>True for a guest or an animal that the owner can turn to now. They go away again, so they win from what WaitsForCompany.</summary>
        public virtual bool IsCompany => false;

        /// <summary>True for a small job that can just as well be done a moment later.</summary>
        public virtual bool WaitsForCompany => false;

        /// <summary>How long the player must hold the button. 0 means one press is enough.</summary>
        public virtual float HoldSeconds => 0f;

        /// <summary>How the owner moves while the player holds the button.</summary>
        public virtual PersonMove HoldMove => PersonMove.None;

        /// <summary>True while the owner is busy here with work that goes on by itself. Walking away pauses it.</summary>
        public virtual bool IsOwnerWorkingHere => false;

        /// <summary>From 0 to 1, for the ring above the button.</summary>
        public virtual float WorkProgress => 0f;

        /// <summary>Text for the small information panel. Empty means no panel.</summary>
        public virtual string InfoTitle => "";
        public virtual string InfoBody => "";

        public abstract void Act();

        /// <summary>The owner walked away from the work here.</summary>
        public virtual void StopWork() { }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        /// <summary>Only on the same floor, so nobody uses a room through the ceiling.</summary>
        public bool IsInReachOf(Vector3 position) => Vector3.Distance(position, transform.position) <= Reach && Floors.Of(position) == Floors.Of(transform.position);

        /// <summary>
        /// The closest spot within reach that has something to show, or null. An urgent one comes first.
        /// The current one stays until another is clearly closer, so the button doesn't jump while the owner walks past.
        /// </summary>
        public static ActionSpot Closest(Vector3 position, ActionSpot current)
        {
            ActionSpot best = null;
            float bestDistance = float.MaxValue;
            foreach (ActionSpot spot in Active)
            {
                if (!spot.IsInReachOf(position)) continue;
                float distance = Vector3.Distance(position, spot.transform.position);
                if (spot == current) distance -= spot.KeepsButton;
                if (spot.ActionLabel == "" && spot.InfoTitle == "") continue;
                bool isBetter = best == null
                    || (spot.IsUrgent != best.IsUrgent ? spot.IsUrgent
                    : spot.GivesWay != best.GivesWay ? best.GivesWay
                    : distance < bestDistance);
                if (!isBetter) continue;
                best = spot;
                bestDistance = distance;
            }
            if (best == null || !best.WaitsForCompany) return best;
            ActionSpot company = null;
            foreach (ActionSpot spot in Active)
            {
                if (!spot.IsCompany || !spot.IsInReachOf(position)) continue;
                if (company == null || Vector3.Distance(position, spot.transform.position) < Vector3.Distance(position, company.transform.position)) company = spot;
            }
            return company != null ? company : best;
        }
    }
}
