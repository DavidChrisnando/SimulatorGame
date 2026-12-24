using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A box with round corners, filled or only its edge. The phone's case, its screen and the badge are made of it.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RoundedShape : MaskableGraphic
    {
        private const int StepsPerCorner = 8;

        [Tooltip("How round the corners are. Half of the size makes a circle.")]
        [SerializeField, Min(0f)] private float radius = 40f;
        [Tooltip("0 fills the box. Anything else draws only an edge this thick.")]
        [SerializeField, Min(0f)] private float edge;
        [Tooltip("How thick the line around a filled box is. 0 is no line.")]
        [SerializeField, Min(0f)] private float rim;
        [SerializeField] private Color rimColour = Color.black;
        [Tooltip("How far the line continues below the box, which makes a button look thick.")]
        [SerializeField, Min(0f)] private float drop;

        public void Set(float newRadius, float newEdge = 0f)
        {
            radius = newRadius;
            edge = newEdge;
            SetVerticesDirty();
        }

        /// <summary>A line around a filled box, and more of it below.</summary>
        public void SetRim(float thickness, Color colour, float below)
        {
            rim = thickness;
            rimColour = colour;
            drop = below;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            Rect box = rectTransform.rect;
            if (edge <= 0f)
            {
                if (rim <= 0f)
                {
                    AddBox(shape, box, radius, color);
                    return;
                }
                AddBox(shape, new Rect(box.x, box.y - drop, box.width, box.height + drop), radius, rimColour);
                AddBox(shape, new Rect(box.x + rim, box.y + rim, box.width - 2f * rim, box.height - 2f * rim), Mathf.Max(0f, radius - rim), color);
                return;
            }
            var inner = new Rect(box.x + edge, box.y + edge, box.width - 2f * edge, box.height - 2f * edge);
            int points = 4 * (StepsPerCorner + 1);
            for (int i = 0; i < points; i++)
            {
                shape.AddVert(EdgePoint(box, radius, i), color, Vector2.zero);
                shape.AddVert(EdgePoint(inner, Mathf.Max(0f, radius - edge), i), color, Vector2.zero);
            }
            for (int i = 0; i < points; i++)
            {
                int now = 2 * i;
                int next = 2 * ((i + 1) % points);
                shape.AddTriangle(now, next, now + 1);
                shape.AddTriangle(next, next + 1, now + 1);
            }
        }

        /// <summary>Adds a filled box with round corners to a drawing.</summary>
        internal static void AddBox(VertexHelper shape, Rect box, float radius, Color colour)
        {
            int middle = shape.currentVertCount;
            int points = 4 * (StepsPerCorner + 1);
            shape.AddVert(box.center, colour, Vector2.zero);
            for (int i = 0; i < points; i++) shape.AddVert(EdgePoint(box, radius, i), colour, Vector2.zero);
            for (int i = 0; i < points; i++) shape.AddTriangle(middle, middle + 1 + i, middle + 1 + (i + 1) % points);
        }

        /// <summary>One point on the edge, counted around the box from the right side.</summary>
        private static Vector3 EdgePoint(Rect box, float radius, int index)
        {
            float round = Mathf.Min(radius, 0.5f * Mathf.Min(box.width, box.height));
            int corner = index / (StepsPerCorner + 1);
            float angle = (corner + index % (StepsPerCorner + 1) / (float)StepsPerCorner) * 0.5f * Mathf.PI;
            float x = corner == 0 || corner == 3 ? box.xMax - round : box.xMin + round;
            float y = corner < 2 ? box.yMax - round : box.yMin + round;
            return new Vector3(x + Mathf.Cos(angle) * round, y + Mathf.Sin(angle) * round);
        }
    }
}
