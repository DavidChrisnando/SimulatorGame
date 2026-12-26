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
        [Tooltip("What disappears. Empty means this object, with everything inside it.")]
        [SerializeField] private Transform hides;

        private Renderer[] renderers;
        private bool[] castShadows;
        private Canvas[] signs;
        private bool blocksCamera;
        private bool openedUp;

        /// <summary>True while it is out of sight, for whichever reason.</summary>
        public bool IsHidden => blocksCamera || openedUp;

        /// <summary>Used by the camera.</summary>
        public void SetBlocksCamera(bool value)
        {
            blocksCamera = value;
            Apply();
        }

        /// <summary>Used by the row of rooms, to show the inside like a doll's house.</summary>
        public void SetOpenedUp(bool value)
        {
            openedUp = value;
            Apply();
        }

        private void Apply()
        {
            // Looked up here and not in Awake, because Awake doesn't run while the object is switched off.
            if (renderers == null)
            {
                Transform all = hides != null ? hides : transform;
                renderers = all.GetComponentsInChildren<Renderer>(true);
                castShadows = System.Array.ConvertAll(renderers, item => item.shadowCastingMode != ShadowCastingMode.Off);
                signs = all.GetComponentsInChildren<Canvas>(true);
            }

            bool hidden = IsHidden;
            for (int i = 0; i < renderers.Length; i++)
            {
                // Small parts have no shadow that could stay, so they are simply switched off.
                if (castShadows[i]) renderers[i].shadowCastingMode = hidden ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                else renderers[i].enabled = !hidden;
            }
            foreach (Canvas sign in signs) sign.enabled = !hidden;
        }
    }
}
