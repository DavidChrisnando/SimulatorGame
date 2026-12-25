using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Draws an arrowhead that points up, with a dark edge so it can be seen in front of anything.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ArrowShape : MaskableGraphic
    {
        private static readonly Color Edge = new Color(0.1f, 0.1f, 0.1f, 0.9f);

        // Parts of the box. The notch in the back and the narrow wings show which end is the front.
        private const float WingWidth = 0.4f;
        private const float Notch = 0.3f;
        private const float InnerSize = 0.68f;
        private const float ShrinksTowards = 0.52f;

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            AddArrow(shape, 0, 1f, Edge);
            AddArrow(shape, 4, InnerSize, color);
        }

        private void AddArrow(VertexHelper shape, int first, float size, Color colour)
        {
            AddCorner(shape, 0f, 1f, size, colour);
            AddCorner(shape, WingWidth, 0f, size, colour);
            AddCorner(shape, 0f, Notch, size, colour);
            AddCorner(shape, -WingWidth, 0f, size, colour);
            shape.AddTriangle(first, first + 1, first + 2);
            shape.AddTriangle(first, first + 2, first + 3);
        }

        /// <summary>Sideways counts from the middle of the box, and up from its bottom.</summary>
        private void AddCorner(VertexHelper shape, float sideways, float up, float size, Color colour)
        {
            Rect box = rectTransform.rect;
            float height = Mathf.Lerp(ShrinksTowards, up, size);
            shape.AddVert(new Vector3(box.center.x + sideways * size * box.width, box.yMin + height * box.height), colour, Vector2.zero);
        }
    }
}
