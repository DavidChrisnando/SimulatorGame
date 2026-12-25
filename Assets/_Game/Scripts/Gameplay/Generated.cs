using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Marks an object made by a generator. Running the generator again skips the
    /// object if you have moved it, resized it or changed its material by hand.
    /// Remove this component to make the generator leave the object alone for good.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Generated : MonoBehaviour
    {
        [SerializeField] private string id;
        [SerializeField] private string fingerprint;

        public string Id => id;

        /// <summary>How the object looked right after the generator last changed it.</summary>
        public string Fingerprint => fingerprint;

        public void Record(string newId, string newFingerprint)
        {
            id = newId;
            fingerprint = newFingerprint;
        }
    }
}
