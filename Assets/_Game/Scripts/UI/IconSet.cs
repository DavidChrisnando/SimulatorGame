using System;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The small pictures of the game. The scene stores them as numbers, so add new ones only at the end.</summary>
    public enum Symbol { None, Free, Occupied, Dirty, Working, Sheet, Broken, Request, Reserved, Building, Paper, Phone, Pause, North, Review, Towel, Laundry, Soap, Food, Drink, Money, Clock, Bed, Star, Faster }

    /// <summary>
    /// Pictures that replace the ones drawn by code. Drag a white picture with a clear background into the list and choose what it is for.
    /// What isn't in the list keeps its drawing.
    /// </summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Icon Set")]
    public sealed class IconSet : ScriptableObject
    {
        [Serializable]
        public struct Picture
        {
            public Symbol kind;
            public Sprite sprite;
        }

        [SerializeField] private Picture[] pictures = new Picture[0];

        /// <summary>The picture for this icon, or null if it is drawn by code.</summary>
        public Sprite Find(Symbol kind)
        {
            foreach (Picture picture in pictures) if (picture.kind == kind && picture.sprite != null) return picture.sprite;
            return null;
        }
    }
}
