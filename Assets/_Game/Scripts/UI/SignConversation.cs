using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The choice between three simple signs. Choosing one also opens the business.</summary>
    public sealed class SignConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.ChooseSignRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.ChooseSignRequested -= Ask;
        }

        private void Ask()
        {
            GameTexts texts = director.Texts;
            Choice[] signs = Enumerable.Range(0, HotelGame.SignStyles)
                .Select(style => new Choice(texts.Get("sign.style." + (style + 1)), () => director.Game.OpenBusiness(style))).ToArray();
            panel.Show(texts.Get("sign.choose"), texts.Get("sign.choose_why"), signs);
        }
    }
}
