using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sits on the generator's parent object and remembers everything it ever made,
    /// so objects you deleted or unmarked by hand are not created a second time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GeneratedRoot : MonoBehaviour
    {
        [SerializeField] private List<string> createdIds = new List<string>();

        public bool WasCreated(string id) => createdIds.Contains(id);

        public void Remember(string id) => createdIds.Add(id);
    }
}
