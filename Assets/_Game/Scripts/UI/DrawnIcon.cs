using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// A simple picture drawn by code, so it needs no image files. All sizes are parts of the width of its box, counted from the middle.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public abstract class DrawnIcon : MaskableGraphic
    {
        protected void Box(VertexHelper shape, float x, float y, float width, float height, float roundness, Color colour)
        {
            Rect all = rectTransform.rect;
            float size = all.width;
            var box = new Rect(all.center.x + (x - 0.5f * width) * size, all.center.y + (y - 0.5f * height) * size, width * size, height * size);
            RoundedShape.AddBox(shape, box, roundness * size, colour);
        }

        protected void Dot(VertexHelper shape, float x, float y, float width, Color colour) => Box(shape, x, y, width, width, 0.5f * width, colour);

        /// <summary>A thick line between two points, with straight ends.</summary>
        protected void Line(VertexHelper shape, float fromX, float fromY, float toX, float toY, float thickness, Color colour)
        {
            Vector2 side = Vector2.Perpendicular(new Vector2(toX - fromX, toY - fromY).normalized) * (0.5f * thickness);
            Corners(shape, colour, fromX + side.x, fromY + side.y, toX + side.x, toY + side.y, toX - side.x, toY - side.y, fromX - side.x, fromY - side.y);
        }

        /// <summary>Fills the area between corners, given as x, y, x, y and so on. It can't have dents.</summary>
        protected void Corners(VertexHelper shape, Color colour, params float[] corners)
        {
            Rect all = rectTransform.rect;
            int first = shape.currentVertCount;
            for (int i = 0; i < corners.Length; i += 2)
            {
                shape.AddVert(new Vector3(all.center.x + corners[i] * all.width, all.center.y + corners[i + 1] * all.width), colour, Vector2.zero);
            }
            for (int i = 2; i < corners.Length / 2; i++) shape.AddTriangle(first, first + i - 1, first + i);
        }
    }
}
