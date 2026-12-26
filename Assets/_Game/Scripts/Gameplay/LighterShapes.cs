using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A list with a lighter shape for some finished models, so a phone has less to draw. Build Neighbourhood makes the shapes from
    /// the models and never changes a model. The lists are in Art/Placeholder:
    /// "Simple shadows" has a very simple shape for the shadow of each person. The shadow is soft and lies on the ground, so nobody
    /// sees buttons and fingers in it. "Seen sides" has guests who sit or sleep, without what the camera can never see.
    /// For things there are two more lists with shadows: "Village shadows" for what always stands in the same way, such as houses and
    /// trees, without the sides that the sun never reaches, and "Thing shadows" for JoinedParts, such as pots and balls.
    /// </summary>
    public sealed class LighterShapes : ScriptableObject
    {
        [Serializable]
        public struct Pair
        {
            public Mesh model;
            public Mesh lighter;
            [Tooltip("How many points the model had when this was made. With another number it is made again.")]
            public int points;
        }

        [Tooltip("Switch this off to use the finished models again, for example to compare. Shadows of people and small things change with the next Play, everything else with the next Build Neighbourhood.")]
        [SerializeField] private bool use = true;
        [SerializeField] private List<Pair> pairs = new List<Pair>();

        public bool Use => use;
        public List<Pair> Pairs => pairs;

        /// <summary>The lighter shape of this model, or null.</summary>
        public Mesh For(Mesh model)
        {
            if (!use || model == null) return null;
            foreach (Pair pair in pairs)
            {
                if (pair.model == model) return pair.lighter;
            }
            return null;
        }
    }
}
