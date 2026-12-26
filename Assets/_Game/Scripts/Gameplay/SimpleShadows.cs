using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A phone draws everybody twice: once for the picture and once for the shadow. The shadow is soft and lies on the ground, so
    /// nobody sees buttons and fingers in it. This list has a much simpler shape for the shadow of each model.
    /// Build Neighbourhood makes the shapes from the finished models and never changes a model.
    /// </summary>
    public sealed class SimpleShadows : ScriptableObject
    {
        [Serializable]
        public struct Pair
        {
            public Mesh model;
            public Mesh shadow;
            [Tooltip("How many points the model had when its shadow was made. With another number the shadow is made again.")]
            public int points;
        }

        [Tooltip("Switch this off before pressing Play to give everybody the exact shadow of the model again, for example to compare.")]
        [SerializeField] private bool use = true;
        [SerializeField] private List<Pair> pairs = new List<Pair>();

        public List<Pair> Pairs => pairs;

        /// <summary>The simple shape for this model, or null. Then the model makes its own shadow.</summary>
        public Mesh For(Mesh model)
        {
            if (!use || model == null) return null;
            foreach (Pair pair in pairs)
            {
                if (pair.model == model) return pair.shadow;
            }
            return null;
        }
    }
}
