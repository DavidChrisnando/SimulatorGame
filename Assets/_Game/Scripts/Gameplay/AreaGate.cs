using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The mouth of a part of the village. Until it opens, a bamboo barrier stops the owner and its sign says what opens it.</summary>
    public sealed class AreaGate : ActionSpot
    {
        [SerializeField] private VillageArea area;
        [Tooltip("The barrier with its sign and an invisible wall.")]
        [SerializeField] private GameObject closed;

        [Tooltip("Another invisible wall that goes away with it. It isn't part of the barrier, because guests may walk through it.")]
        [SerializeField] private GameObject wall;

        private bool IsOpen => director.Game.IsAreaOpen(area);

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            if (closed.activeSelf == IsOpen) closed.SetActive(!IsOpen);
            if (wall != null && wall.activeSelf == IsOpen) wall.SetActive(!IsOpen);
        }

        public override string ActionLabel => "";
        public override bool GivesWay => true;
        public override void Act() { }
        public override string InfoTitle => IsOpen ? "" : director.Texts.Get("village.area." + (int)area);
        public override string InfoBody => director.Texts.Get("village.closed", HotelGame.StarsFor(area));
    }
}
