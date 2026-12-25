using System.Linq;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>At each end of the stairs: one press walks the owner to the other floor. The player can also walk there without it.</summary>
    public sealed class StairsSpot : ActionSpot
    {
        [SerializeField] private OwnerController owner;
        [Tooltip("The places to walk to, in order. The last one is on the other floor.")]
        [SerializeField] private Transform[] way;

        private bool GoesUp => way[way.Length - 1].position.y > transform.position.y;

        public override string ActionLabel => director.Texts.Get(GoesUp ? "action.up" : "action.down");

        public override void Act() => owner.WalkAlong(way.Select(place => place.position));
    }
}
