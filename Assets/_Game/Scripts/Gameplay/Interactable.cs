using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Anything the player can look at and use. It needs a collider on itself or a child.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        /// <summary>Text shown while the player looks at this. Empty means there is nothing to show.</summary>
        public abstract string Prompt { get; }

        /// <summary>False shows the text without letting the player do anything.</summary>
        public virtual bool CanInteract => !string.IsNullOrEmpty(Prompt);

        public abstract void Interact();
    }
}
