using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A place where the owner can do something by standing close to it.</summary>
    public abstract class ActionSpot : MonoBehaviour
    {
        private static readonly List<ActionSpot> Active = new List<ActionSpot>();

        [SerializeField] protected HotelDirector director;
        [Tooltip("The owner must be this close, in metres.")]
        [SerializeField] private float reach = 1.8f;

        /// <summary>The word on the action button. Empty means there is nothing to do here now.</summary>
        public abstract string ActionLabel { get; }

        /// <summary>False shows the button greyed out, for example when there isn't enough money.</summary>
        public virtual bool CanAct => true;

        /// <summary>True when the button spends money. Then the player must press twice, so a stray tap buys nothing.</summary>
        public virtual bool IsPurchase => false;

        /// <summary>True when someone is waiting for the owner here. Then this spot wins from a closer one.</summary>
        public virtual bool IsUrgent => false;

        /// <summary>How long the player must hold the button. 0 means one press is enough.</summary>
        public virtual float HoldSeconds => 0f;

        /// <summary>Text for the small information panel. Empty means no panel.</summary>
        public virtual string InfoTitle => "";
        public virtual string InfoBody => "";

        public abstract void Act();

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        /// <summary>The closest spot within reach that has something to show, or null. An urgent one comes first.</summary>
        public static ActionSpot Closest(Vector3 position)
        {
            ActionSpot best = null;
            float bestDistance = float.MaxValue;
            foreach (ActionSpot spot in Active)
            {
                float distance = Vector3.Distance(position, spot.transform.position);
                if (distance > spot.reach) continue;
                if (spot.ActionLabel == "" && spot.InfoTitle == "") continue;
                bool isBetter = best == null || (spot.IsUrgent == best.IsUrgent ? distance < bestDistance : spot.IsUrgent);
                if (!isBetter) continue;
                best = spot;
                bestDistance = distance;
            }
            return best;
        }
    }
}
