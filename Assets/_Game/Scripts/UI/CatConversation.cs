using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The choice of a name for the cat. Someone who can't decide is asked again after the next petting.</summary>
    public sealed class CatConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.ChooseCatNameRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.ChooseCatNameRequested -= Ask;
        }

        private string Words(string id) => director.Texts.Get(id);

        private void Ask()
        {
            var names = Enumerable.Range(1, HotelGame.CatNames).Select(name => new Choice(Words("cat.name." + name), () => director.Game.NameCat(name)));
            panel.Show(Words("cat.title"), Words("cat.ask_name"), names.Append(new Choice(Words("game.later"), null)).ToArray());
        }
    }
}
