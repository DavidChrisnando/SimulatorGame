using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Gives everything with one material the colour that the player chose, such as all walls of the hotel. Parts that are
    /// built later are found too, because they are in the scene from the start.
    /// </summary>
    public sealed class DecorPaint : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("The number of the place, in the order of DecorSlot, counted from 1.")]
        [SerializeField] private int place;
        [Tooltip("What has this material gets the new colour. A new model that should be painted needs it as well.")]
        [SerializeField] private Material original;
        [Tooltip("One for each style, in the order of the names in Texts.txt.")]
        [SerializeField] private Material[] styles;
        [Tooltip("Only things inside these are painted, so the neighbours keep their own colours.")]
        [SerializeField] private Transform[] places;
        [Tooltip("Appears with the first style, such as a window with its curtain.")]
        [SerializeField] private GameObject[] added = new GameObject[0];

        private readonly List<Renderer> painted = new List<Renderer>();
        private int shown = -1;

        private void Start()
        {
            foreach (Transform item in places)
            {
                foreach (Renderer part in item.GetComponentsInChildren<Renderer>(true))
                {
                    if (part.sharedMaterial == original) painted.Add(part);
                }
            }
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            int style = Mathf.Min(director.Game.StyleOf((DecorSlot)(place - 1)), styles.Length);
            if (style == shown) return;
            shown = style;
            foreach (Renderer part in painted) part.sharedMaterial = style == 0 ? original : styles[style - 1];
            foreach (GameObject item in added) item.SetActive(style > 0);
        }
    }
}
