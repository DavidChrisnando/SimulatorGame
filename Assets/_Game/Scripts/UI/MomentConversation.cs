using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>What the owner can do at the daybed.</summary>
    public sealed class MomentConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.ChooseMomentRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.ChooseMomentRequested -= Ask;
        }

        private string Words(string id) => director.Texts.Get(id);

        private void Ask(RestSpot spot)
        {
            Choice Of(Moment moment) => new Choice(Words("rest.choice." + ((int)moment + 1)), () => spot.Begin(moment));
            panel.Show(Words("rest.ask"), "", Of(Moment.Sit), Of(Moment.Sleep), Of(Moment.Sing), Of(Moment.Dance), Of(Moment.Exercise), new Choice(Words("game.later"), null));
        }
    }
}
