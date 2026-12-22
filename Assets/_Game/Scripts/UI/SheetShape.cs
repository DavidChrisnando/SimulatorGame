using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Draws the sheet on the bed. Its left side is fixed, and the two corners on the right follow the player.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SheetShape : MaskableGraphic
    {
        private Vector2 upperCorner;
        private Vector2 lowerCorner;

        public void SetCorners(Vector2 upper, Vector2 lower)
        {
            upperCorner = upper;
            lowerCorner = lower;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            Rect bed = rectTransform.rect;
            shape.AddVert(new Vector3(bed.xMin, bed.yMin), color, Vector2.zero);
            shape.AddVert(new Vector3(bed.xMin, bed.yMax), color, Vector2.zero);
            shape.AddVert(upperCorner, color, Vector2.zero);
            shape.AddVert(lowerCorner, color, Vector2.zero);
            shape.AddTriangle(0, 1, 2);
            shape.AddTriangle(2, 3, 0);
        }
    }
}
