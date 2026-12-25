using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>One small picture, on a sign above a door or on the screen. Each kind has its own shape, so nobody needs the colours to tell them apart.</summary>
    public sealed class GameIcon : DrawnIcon
    {
        [SerializeField] private Symbol kind;
        [Tooltip("Pictures that replace the drawings.")]
        [SerializeField] private IconSet replacements;

        private Sprite Replacement => replacements != null ? replacements.Find(kind) : null;

        public Symbol Kind => kind;

        public override Texture mainTexture => Replacement != null ? Replacement.texture : base.mainTexture;

        public void Show(Symbol newKind)
        {
            if (newKind == kind) return;
            kind = newKind;
            SetVerticesDirty();
            SetMaterialDirty();
        }

        /// <summary>All points of the drawing as text, so a test can compare two of them.</summary>
        public string Outline()
        {
            using (var shape = new VertexHelper())
            {
                var points = new System.Text.StringBuilder();
                var corner = new UIVertex();
                Draw(shape);
                for (int i = 0; i < shape.currentVertCount; i++)
                {
                    shape.PopulateUIVertex(ref corner, i);
                    points.Append(corner.position).Append(' ');
                }
                return points.ToString();
            }
        }

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            Sprite picture = Replacement;
            if (picture != null) AddPicture(shape, picture);
            else Draw(shape);
        }

        private void AddPicture(VertexHelper shape, Sprite picture)
        {
            Rect all = rectTransform.rect;
            Vector4 part = UnityEngine.Sprites.DataUtility.GetOuterUV(picture);
            shape.AddVert(new Vector3(all.xMin, all.yMin), color, new Vector2(part.x, part.y));
            shape.AddVert(new Vector3(all.xMin, all.yMax), color, new Vector2(part.x, part.w));
            shape.AddVert(new Vector3(all.xMax, all.yMax), color, new Vector2(part.z, part.w));
            shape.AddVert(new Vector3(all.xMax, all.yMin), color, new Vector2(part.z, part.y));
            shape.AddTriangle(0, 1, 2);
            shape.AddTriangle(0, 2, 3);
        }

        private void Draw(VertexHelper shape)
        {
            switch (kind)
            {
                case Symbol.Free: // A tick.
                    Line(shape, -0.34f, 0.02f, -0.07f, -0.25f, 0.15f, color);
                    Line(shape, -0.15f, -0.25f, 0.34f, 0.26f, 0.15f, color);
                    break;
                case Symbol.Occupied: // A person.
                    Dot(shape, 0f, 0.2f, 0.4f, color);
                    Box(shape, 0f, -0.2f, 0.72f, 0.32f, 0.16f, color);
                    Box(shape, 0f, -0.31f, 0.72f, 0.18f, 0.03f, color);
                    break;
                case Symbol.Dirty: // A broom.
                    Line(shape, 0.32f, 0.42f, 0.02f, 0.02f, 0.09f, color);
                    Corners(shape, color, -0.12f, 0.1f, 0.13f, -0.1f, 0f, -0.44f, -0.44f, -0.14f);
                    break;
                case Symbol.Working: // An hourglass.
                    Box(shape, 0f, 0.38f, 0.6f, 0.11f, 0.03f, color);
                    Box(shape, 0f, -0.38f, 0.6f, 0.11f, 0.03f, color);
                    Corners(shape, color, -0.23f, 0.32f, 0.23f, 0.32f, 0.03f, 0f, -0.03f, 0f);
                    Corners(shape, color, -0.03f, 0f, 0.03f, 0f, 0.23f, -0.32f, -0.23f, -0.32f);
                    break;
                case Symbol.Sheet: // A pile of folded sheets.
                    for (int i = -1; i <= 1; i++) Box(shape, 0f, 0.25f * i, 0.76f - 0.08f * i, 0.19f, 0.08f, color);
                    break;
                case Symbol.Broken: // A wrench.
                    Line(shape, -0.34f, -0.34f, 0.12f, 0.12f, 0.17f, color);
                    Dot(shape, -0.34f, -0.34f, 0.17f, color);
                    Dot(shape, 0.12f, 0.12f, 0.32f, color);
                    Line(shape, -0.02f, 0.16f, 0.12f, 0.42f, 0.14f, color);
                    Line(shape, 0.16f, -0.02f, 0.42f, 0.12f, 0.14f, color);
                    break;
                case Symbol.Request: // A bell.
                    Dot(shape, 0f, -0.33f, 0.18f, color);
                    Box(shape, 0f, -0.2f, 0.78f, 0.1f, 0.05f, color);
                    Corners(shape, color, -0.32f, -0.18f, -0.24f, 0.12f, 0.24f, 0.12f, 0.32f, -0.18f);
                    Dot(shape, 0f, 0.12f, 0.48f, color);
                    Dot(shape, 0f, 0.38f, 0.12f, color);
                    break;
                case Symbol.Reserved: // A calendar.
                    Box(shape, 0f, 0.24f, 0.76f, 0.16f, 0.04f, color);
                    Box(shape, -0.2f, 0.36f, 0.08f, 0.16f, 0.03f, color);
                    Box(shape, 0.2f, 0.36f, 0.08f, 0.16f, 0.03f, color);
                    for (int i = 0; i < 6; i++) Box(shape, 0.27f * (i % 3 - 1), -0.03f - 0.26f * (i / 3), 0.2f, 0.2f, 0.03f, color);
                    break;
                case Symbol.Building: // A hammer.
                    Line(shape, -0.32f, -0.4f, 0.08f, 0.14f, 0.12f, color);
                    Corners(shape, color, -0.2f, 0.32f, -0.04f, 0.44f, 0.38f, 0.12f, 0.2f, -0.06f);
                    break;
                case Symbol.Paper: // A roll with its end hanging down.
                    Box(shape, -0.06f, 0.16f, 0.62f, 0.42f, 0.16f, color);
                    Box(shape, 0.19f, -0.12f, 0.24f, 0.56f, 0.03f, color);
                    break;
                case Symbol.Phone: // Its edge and four apps.
                    Box(shape, -0.25f, 0f, 0.09f, 0.86f, 0.03f, color);
                    Box(shape, 0.25f, 0f, 0.09f, 0.86f, 0.03f, color);
                    Box(shape, 0f, 0.38f, 0.56f, 0.12f, 0.05f, color);
                    Box(shape, 0f, -0.36f, 0.56f, 0.16f, 0.05f, color);
                    for (int i = 0; i < 4; i++) Box(shape, 0.17f * (i % 2 - 0.5f), 0.14f - 0.19f * (i / 2), 0.12f, 0.12f, 0.03f, color);
                    break;
                case Symbol.Pause:
                    Box(shape, -0.16f, 0f, 0.17f, 0.6f, 0.04f, color);
                    Box(shape, 0.16f, 0f, 0.17f, 0.6f, 0.04f, color);
                    break;
                case Symbol.North: // The needle of a compass.
                    Corners(shape, color, 0f, 0.44f, 0.18f, 0.02f, -0.18f, 0.02f);
                    Corners(shape, color * new Color(1f, 1f, 1f, 0.5f), 0f, -0.44f, -0.18f, -0.02f, 0.18f, -0.02f);
                    break;
                case Symbol.Review: // A speech bubble with two lines in it.
                    Box(shape, 0f, 0.37f, 0.88f, 0.09f, 0.04f, color);
                    Box(shape, 0f, -0.2f, 0.88f, 0.09f, 0.04f, color);
                    Box(shape, -0.395f, 0.085f, 0.09f, 0.62f, 0.04f, color);
                    Box(shape, 0.395f, 0.085f, 0.09f, 0.62f, 0.04f, color);
                    Box(shape, 0f, 0.18f, 0.52f, 0.08f, 0.03f, color);
                    Box(shape, -0.08f, 0.01f, 0.36f, 0.08f, 0.03f, color);
                    Corners(shape, color, -0.26f, -0.2f, 0.02f, -0.2f, -0.26f, -0.44f);
                    break;
                case Symbol.Towel: // It hangs over a rail.
                    Box(shape, 0f, 0.36f, 0.9f, 0.09f, 0.04f, color);
                    Box(shape, 0f, 0.06f, 0.58f, 0.46f, 0.03f, color);
                    Box(shape, 0f, -0.31f, 0.58f, 0.16f, 0.03f, color);
                    break;
                case Symbol.Laundry: // A full basket.
                    Corners(shape, color, -0.44f, -0.04f, 0.44f, -0.04f, 0.32f, -0.42f, -0.32f, -0.42f);
                    Dot(shape, -0.18f, 0.12f, 0.3f, color);
                    Dot(shape, 0.13f, 0.17f, 0.4f, color);
                    break;
                case Symbol.Soap: // A bottle with a pump.
                    Box(shape, 0f, -0.16f, 0.5f, 0.56f, 0.1f, color);
                    Box(shape, 0f, 0.18f, 0.14f, 0.16f, 0.02f, color);
                    Box(shape, -0.09f, 0.32f, 0.38f, 0.12f, 0.04f, color);
                    break;
                case Symbol.Food: // A warm bowl.
                    Box(shape, 0f, -0.02f, 0.88f, 0.1f, 0.04f, color);
                    Corners(shape, color, 0.38f, -0.1f, 0.18f, -0.4f, -0.18f, -0.4f, -0.38f, -0.1f);
                    for (int i = -1; i <= 1; i++) Box(shape, 0.2f * i, 0.26f, 0.08f, 0.26f, 0.04f, color);
                    break;
                case Symbol.Drink: // A glass with a straw.
                    Corners(shape, color, -0.3f, 0.14f, 0.3f, 0.14f, 0.21f, -0.42f, -0.21f, -0.42f);
                    Line(shape, 0.05f, 0.14f, 0.18f, 0.44f, 0.09f, color);
                    break;
                case Symbol.Money: // A banknote.
                    Box(shape, 0f, 0.27f, 0.96f, 0.1f, 0.05f, color);
                    Box(shape, 0f, -0.27f, 0.96f, 0.1f, 0.05f, color);
                    Box(shape, -0.43f, 0f, 0.1f, 0.62f, 0.05f, color);
                    Box(shape, 0.43f, 0f, 0.1f, 0.62f, 0.05f, color);
                    Dot(shape, 0f, 0f, 0.28f, color);
                    Dot(shape, -0.26f, 0.12f, 0.1f, color);
                    Dot(shape, 0.26f, -0.12f, 0.1f, color);
                    break;
                case Symbol.Clock:
                    const int parts = 20;
                    for (int i = 0; i < parts; i++)
                    {
                        Vector2 from = OnCircle(i, parts, 0.38f);
                        Vector2 to = OnCircle(i + 1.2f, parts, 0.38f); // A little too long, so no gap shows between two parts.
                        Line(shape, from.x, from.y, to.x, to.y, 0.1f, color);
                    }
                    Line(shape, 0f, 0.24f, 0f, -0.04f, 0.09f, color);
                    Line(shape, -0.03f, 0.02f, 0.17f, -0.1f, 0.09f, color);
                    break;
                case Symbol.Bed: // A bed from the side.
                    Box(shape, -0.4f, 0f, 0.09f, 0.62f, 0.03f, color);
                    Box(shape, 0f, -0.12f, 0.86f, 0.16f, 0.03f, color);
                    Box(shape, 0.39f, -0.16f, 0.09f, 0.3f, 0.03f, color);
                    Dot(shape, -0.21f, 0.08f, 0.2f, color);
                    Box(shape, 0.12f, 0.06f, 0.42f, 0.16f, 0.07f, color);
                    break;
                case Symbol.Star:
                    for (int i = 0; i < 5; i++)
                    {
                        Vector2 left = OnCircle(i - 0.5f, 5, 0.23f);
                        Vector2 tip = OnCircle(i, 5, 0.48f);
                        Vector2 right = OnCircle(i + 0.5f, 5, 0.23f);
                        Corners(shape, color, 0f, 0f, left.x, left.y, tip.x, tip.y, right.x, right.y);
                    }
                    break;
                case Symbol.Faster: // Two arrow heads.
                    for (int i = 0; i < 2; i++)
                    {
                        float x = 0.38f * i;
                        Line(shape, -0.34f + x, 0.32f, 0f + x, -0.04f, 0.12f, color);
                        Line(shape, -0.34f + x, -0.32f, 0f + x, 0.04f, 0.12f, color);
                    }
                    break;
            }
        }

        /// <summary>A point on a circle, counted clockwise from the top.</summary>
        private static Vector2 OnCircle(float index, int count, float radius)
        {
            float angle = 2f * Mathf.PI * index / count;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }
    }
}
