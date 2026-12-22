using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Put this on a roof, wall or building that may cover the owner. The camera hides
    /// it, with everything inside it, while it is in the way. Its shadow stays.
    /// </summary>
    public sealed class HideWhenBlocking : MonoBehaviour
    {
        private Renderer[] renderers;
        private Canvas[] signs;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            signs = GetComponentsInChildren<Canvas>(true);
        }

        public void SetHidden(bool hidden)
        {
            foreach (Renderer item in renderers)
            {
                item.shadowCastingMode = hidden ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            }
            foreach (Canvas sign in signs) sign.enabled = !hidden;
        }
    }
}
