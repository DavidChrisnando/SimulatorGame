using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Draws a triangle that points up, with a dark edge so it can be seen in front of anything.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ArrowShape : MaskableGraphic
    {
        private static readonly Color Edge = new Color(0.1f, 0.1f, 0.1f, 0.9f);

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            Rect box = rectTransform.rect;
            AddTriangle(shape, 0, box, 1f, Edge);
            AddTriangle(shape, 3, box, 0.7f, color);
        }

        private static void AddTriangle(VertexHelper shape, int first, Rect box, float size, Color colour)
        {
            // Both triangles shrink towards the same point, so the edge is equally wide on every side.
            var middle = new Vector2(box.center.x, box.yMin + box.height * 0.36f);
            shape.AddVert(middle + (new Vector2(box.xMin, box.yMin) - middle) * size, colour, Vector2.zero);
            shape.AddVert(middle + (new Vector2(box.center.x, box.yMax) - middle) * size, colour, Vector2.zero);
            shape.AddVert(middle + (new Vector2(box.xMax, box.yMin) - middle) * size, colour, Vector2.zero);
            shape.AddTriangle(first, first + 1, first + 2);
        }
    }
}
