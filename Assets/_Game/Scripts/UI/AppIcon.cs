using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// The picture of an app on the phone: a coloured box with a simple white drawing. It is drawn by code, so it needs
    /// no image files. Sizes inside are parts of the box, counted from its middle.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class AppIcon : MaskableGraphic
    {
        private const float Roundness = 0.22f;

        private static readonly Color[] Backs =
        {
            new Color(0.13f, 0.6f, 0.35f), new Color(0.93f, 0.62f, 0.1f), new Color(0.45f, 0.48f, 0.55f),
            new Color(0.55f, 0.35f, 0.8f), new Color(0.85f, 0.3f, 0.3f), new Color(0.1f, 0.6f, 0.65f),
            new Color(0.8f, 0.4f, 0.15f), new Color(0.9f, 0.35f, 0.55f), new Color(0.15f, 0.4f, 0.8f)
        };

        private static readonly Color MessageBack = new Color(0.2f, 0.65f, 0.3f);

        private static readonly Color TroubleBack = new Color(0.85f, 0.25f, 0.2f);

        private static readonly Color DecorBack = new Color(0.4f, 0.65f, 0.25f);

        [SerializeField] private PhonePage app;

        public void Show(PhonePage newApp)
        {
            app = newApp;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper shape)
        {
            shape.Clear();
            if ((int)app >= Backs.Length && app != PhonePage.Message && app != PhonePage.Trouble && app != PhonePage.Decor) return;
            // "color" dims the whole picture while the app can't be used yet.
            Color back = (app == PhonePage.Message ? MessageBack : app == PhonePage.Trouble ? TroubleBack : app == PhonePage.Decor ? DecorBack : Backs[(int)app]) * color;
            Box(shape, 0f, 0f, 1f, 1f, Roundness, back);
            switch (app)
            {
                case PhonePage.History: // A banknote.
                    Box(shape, 0f, 0f, 0.66f, 0.4f, 0.05f, color);
                    Box(shape, 0f, 0f, 0.22f, 0.22f, 0.11f, back);
                    break;
                case PhonePage.Message: // A speech bubble.
                    Box(shape, 0f, 0.06f, 0.64f, 0.42f, 0.1f, color);
                    Corners(shape, color, -0.2f, -0.1f, 0.02f, -0.1f, -0.2f, -0.32f);
                    for (int i = -1; i <= 1; i++) Box(shape, 0.16f * i, 0.06f, 0.08f, 0.08f, 0.04f, back);
                    break;
                case PhonePage.Trouble: // An exclamation mark.
                    Box(shape, 0f, 0.09f, 0.13f, 0.4f, 0.05f, color);
                    Box(shape, 0f, -0.25f, 0.14f, 0.14f, 0.07f, color);
                    break;
                case PhonePage.Decor: // A plant in a pot.
                    Corners(shape, color, -0.18f, -0.08f, 0.18f, -0.08f, 0.12f, -0.34f, -0.12f, -0.34f);
                    Box(shape, 0f, 0.16f, 0.17f, 0.4f, 0.085f, color);
                    Box(shape, -0.17f, 0.07f, 0.17f, 0.26f, 0.085f, color);
                    Box(shape, 0.17f, 0.07f, 0.17f, 0.26f, 0.085f, color);
                    break;
                case PhonePage.Reviews:
                    Star(shape, 0.34f, color);
                    break;
                case PhonePage.Missed: // Someone who walks past.
                    Box(shape, -0.08f, 0.17f, 0.22f, 0.22f, 0.11f, color);
                    Box(shape, -0.08f, -0.14f, 0.38f, 0.32f, 0.15f, color);
                    Corners(shape, color, 0.18f, 0.12f, 0.36f, 0f, 0.18f, -0.12f);
                    break;
                case PhonePage.Investments: // A light bulb.
                    Box(shape, 0f, 0.08f, 0.4f, 0.4f, 0.2f, color);
                    Box(shape, 0f, -0.14f, 0.18f, 0.12f, 0.02f, color);
                    Box(shape, 0f, -0.27f, 0.18f, 0.07f, 0.03f, color);
                    break;
                case PhonePage.Level: // Growing bars.
                    Box(shape, -0.21f, -0.15f, 0.15f, 0.22f, 0.03f, color);
                    Box(shape, 0f, -0.06f, 0.15f, 0.4f, 0.03f, color);
                    Box(shape, 0.21f, 0.03f, 0.15f, 0.58f, 0.03f, color);
                    break;
                case PhonePage.Skills: // A broom.
                    Box(shape, 0f, 0.14f, 0.07f, 0.42f, 0.03f, color);
                    Corners(shape, color, -0.1f, -0.03f, 0.1f, -0.03f, 0.22f, -0.32f, -0.22f, -0.32f);
                    break;
                case PhonePage.Prices: // A price tag with its hole.
                    Corners(shape, color, -0.36f, 0f, -0.18f, 0.22f, 0.34f, 0.22f, 0.34f, -0.22f, -0.18f, -0.22f);
                    Box(shape, -0.17f, 0f, 0.11f, 0.11f, 0.055f, back);
                    Box(shape, 0.12f, 0.07f, 0.28f, 0.06f, 0.02f, back);
                    Box(shape, 0.12f, -0.07f, 0.28f, 0.06f, 0.02f, back);
                    break;
                case PhonePage.Stock: // A shopping bag.
                    Box(shape, 0f, 0.15f, 0.3f, 0.3f, 0.15f, color);
                    Box(shape, 0f, 0.15f, 0.18f, 0.18f, 0.09f, back);
                    Box(shape, 0f, -0.1f, 0.52f, 0.42f, 0.06f, color);
                    break;
                case PhonePage.Bank:
                    Corners(shape, color, 0f, 0.34f, 0.34f, 0.12f, -0.34f, 0.12f);
                    for (int i = -1; i <= 1; i++) Box(shape, 0.2f * i, -0.05f, 0.09f, 0.26f, 0f, color);
                    Box(shape, 0f, -0.25f, 0.62f, 0.09f, 0.02f, color);
                    break;
            }
        }

        private void Box(VertexHelper shape, float x, float y, float width, float height, float roundness, Color colour)
        {
            Rect all = rectTransform.rect;
            float size = all.width;
            var box = new Rect(all.center.x + (x - 0.5f * width) * size, all.center.y + (y - 0.5f * height) * size, width * size, height * size);
            RoundedShape.AddBox(shape, box, roundness * size, colour);
        }

        /// <summary>Fills the area between corners, given as x, y, x, y and so on. It can't have dents.</summary>
        private void Corners(VertexHelper shape, Color colour, params float[] corners)
        {
            Rect all = rectTransform.rect;
            int first = shape.currentVertCount;
            for (int i = 0; i < corners.Length; i += 2)
            {
                shape.AddVert(new Vector3(all.center.x + corners[i] * all.width, all.center.y + corners[i + 1] * all.width), colour, Vector2.zero);
            }
            for (int i = 2; i < corners.Length / 2; i++) shape.AddTriangle(first, first + i - 1, first + i);
        }

        private void Star(VertexHelper shape, float size, Color colour)
        {
            Rect all = rectTransform.rect;
            int middle = shape.currentVertCount;
            shape.AddVert(all.center, colour, Vector2.zero);
            for (int i = 0; i < 10; i++)
            {
                float far = (i % 2 == 0 ? size : size * 0.42f) * all.width;
                float angle = (0.5f + 0.2f * i) * Mathf.PI;
                shape.AddVert(new Vector3(all.center.x + Mathf.Cos(angle) * far, all.center.y + Mathf.Sin(angle) * far), colour, Vector2.zero);
            }
            for (int i = 0; i < 10; i++) shape.AddTriangle(middle, middle + 1 + i, middle + 1 + (i + 1) % 10);
        }
    }
}
