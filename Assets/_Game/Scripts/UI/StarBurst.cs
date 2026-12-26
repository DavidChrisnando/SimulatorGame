using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A few small stars that fall away from the lower edge of the goal sign. It draws nothing until someone shows it.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StarBurst : MaskableGraphic
    {
        private const int Stars = 14;
        private const int Points = 10; // Five tips and the five corners between them.
        private const float Size = 24f; // From the middle to a tip.
        private const float InnerSize = 0.5f;
        private const float Edge = 1.4f; // The dark star behind each one is this much larger.
        private const float Reach = 170f;
        private const float Fall = 150f;
        private const float Turns = 0.4f;

        private static readonly Color Yellow = new Color32(0xF0, 0xC7, 0x4A, 0xFF); // Kuning Papan
        private static readonly Color Coral = new Color32(0xF2, 0x70, 0x5B, 0xFF); // Koral Juragan
        private static readonly Color Ink = new Color32(0x2B, 0x2F, 0x36, 0xFF);

        private float part = 1f;

        public bool IsShown => part < 1f;

        /// <summary>How far the stars are, from 0 to 1. At 1 they are gone.</summary>
        public void Show(float newPart)
        {
            part = Mathf.Clamp01(newPart);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            if (!IsShown) return;
            Rect sign = rectTransform.rect;
            float left = 1f - part;
            float way = 1f - left * left * left; // Fast at first.
            float alpha = Mathf.Clamp01(3f * left);
            float grown = Mathf.Clamp01(8f * part) * Mathf.Lerp(0.6f, 1f, left);
            for (int i = 0; i < Stars; i++)
            {
                // Around the lower half of the sign. Every second star flies less far, so they don't look like a row.
                float angle = Mathf.PI * (1f + (i + 0.5f) / Stars);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 place = sign.center + new Vector2(direction.x * sign.width, direction.y * sign.height) * 0.5f;
                place += direction * (way * Reach * (i % 2 == 0 ? 1f : 0.55f)) + Vector2.down * (Fall * part * part);
                float turn = (i % 2 == 0 ? 1f : -1f) * part * Turns * 2f * Mathf.PI;
                float size = grown * Size * (i % 3 == 0 ? 1.25f : 1f);
                AddStar(shape, place, size * Edge, turn, Ink, alpha);
                AddStar(shape, place, size, turn, i % 3 == 1 ? Coral : Yellow, alpha);
            }
        }

        private static void AddStar(VertexHelper shape, Vector2 middle, float size, float turn, Color colour, float alpha)
        {
            colour.a = alpha;
            int first = shape.currentVertCount;
            shape.AddVert(middle, colour, Vector2.zero);
            for (int i = 0; i < Points; i++)
            {
                float angle = turn + 2f * Mathf.PI * i / Points;
                float length = i % 2 == 0 ? size : size * InnerSize;
                shape.AddVert(middle + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * length, colour, Vector2.zero);
            }
            for (int i = 0; i < Points; i++) shape.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % Points);
        }
    }
}
