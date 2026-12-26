using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Makes the shadow of one person with the simple shape from SimpleShadows. WalkMotion adds it when the game starts and tells it
    /// everything that the shader needs, so the shadow walks and sits like the person. In the scene nothing is different.
    /// </summary>
    [DefaultExecutionOrder(100)] // After everything that hides people.
    public sealed class BodyShadow : MonoBehaviour
    {
        private MeshRenderer body;
        private MeshRenderer shadow;
        private MeshFilter shape;

        /// <summary>True while the shadow is in the picture. The person can be just outside it then.</summary>
        public bool IsVisible => shadow != null && shadow.isVisible;

        /// <summary>Null for someone without a shadow, such as a guest inside a room.</summary>
        public static BodyShadow For(MeshRenderer body)
        {
            if (body.shadowCastingMode != ShadowCastingMode.On) return null;
            var made = body.gameObject.AddComponent<BodyShadow>();
            made.body = body;
            return made;
        }

        /// <summary>The person has this model now. Without a simple shape for it, the model makes the shadow itself.</summary>
        public void Fit(Mesh simple)
        {
            if (simple == null && shadow == null) return;
            if (shadow == null)
            {
                var item = new GameObject("Shadow") { layer = body.gameObject.layer };
                item.transform.SetParent(body.transform, false);
                shape = item.AddComponent<MeshFilter>();
                shadow = item.AddComponent<MeshRenderer>();
                shadow.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                shadow.receiveShadows = false;
                shadow.sharedMaterial = body.sharedMaterial; // Its colour doesn't matter, only that it is the same shader.
            }
            shape.sharedMesh = simple;
            body.shadowCastingMode = simple != null ? ShadowCastingMode.Off : ShadowCastingMode.On;
            Follow();
        }

        /// <summary>The number that CozyPerson in CozyLit.shader takes apart.</summary>
        public void Show(uint number)
        {
            if (shadow != null) shadow.SetShaderUserValue(number);
        }

        /// <summary>The room that the person needs, which changes when they lie down.</summary>
        public void Reach(Bounds bounds)
        {
            if (shadow != null) shadow.localBounds = bounds;
        }

        private void LateUpdate() => Follow();

        /// <summary>Several scripts hide people, each in its own way, and none of them has to know about the shadow.</summary>
        private void Follow()
        {
            if (shadow == null) return;
            bool isShown = body.enabled && shape.sharedMesh != null;
            if (shadow.enabled != isShown) shadow.enabled = isShown;
            if (shadow.forceRenderingOff != body.forceRenderingOff) shadow.forceRenderingOff = body.forceRenderingOff;
        }
    }
}
