using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>How a part of the village looks on the map: in full colour, pale with a lock, or palest because it still has to be made.</summary>
    public enum AreaLook { Open, Closed, Soon }

    /// <summary>
    /// The map of the village, seen from above with the north at the top. One drawing holds the land, the houses and the signs; only the words
    /// and the arrow at the owner lie on top. All sizes are for a page of 1460 x 620 and grow or shrink with the box.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class VillageMap : MaskableGraphic
    {
        private const float PageWidth = 1460f;
        private const float PageHeight = 620f;
        private const float UnitsPerMetre = 21.5f;

        private const int WordSize = 40;
        private const int SmallestWords = 32;
        private const float SignHeight = 48f;
        private const float SignSpace = 16f; // Between the words and the end of their sign.
        private const float PillBelow = 50f; // How far the lock or "Segera" hangs below the name.
        private const float StarWidth = 36f;
        private const int StarsOnSign = 3;
        private const float WidestHotelSign = 330f; // A longer name would cover the neighbours.

        // Where places are, in metres (z) and on the page (y). The houses need more room than the land between them.
        private static readonly float[] Metres = { -30f, -20f, -8.5f, -2.5f, 4f, 15f, 19.2f, 30f };
        private static readonly float[] OnPage = { -310f, -200f, -94f, StreetBottom, StreetTop, 166f, PathY, 310f };
        private const float StreetBottom = -42f;
        private const float StreetTop = 30f;
        private const float PathY = 194f;
        private const float FieldPathY = -94f;
        // The same to the east. The road to the market is longer than the page, so it is squeezed together.
        private static readonly float[] MetresEast = { 23f, 30f, 45f, 70f };
        private static readonly float[] OnPageEast = { LaneX, 604f, 634f, 700f };
        private const float LaneX = 494f;
        private const float NorthEdge = 172f;

        private static readonly Color Paper = new Color32(0xF9, 0xF1, 0xDD, 0xFF); // The page of the phone.
        private static readonly Color Ink = new Color32(0x2B, 0x2F, 0x36, 0xFF);
        private static readonly Color Yellow = new Color32(0xF0, 0xC7, 0x4A, 0xFF);
        private static readonly Color Coral = new Color32(0xF2, 0x70, 0x5B, 0xFF);
        private static readonly Color Grass = new Color32(0xBF, 0xD6, 0x8F, 0xFF);
        private static readonly Color Leaves = new Color32(0x5F, 0x9A, 0x59, 0xFF);
        private static readonly Color LightLeaves = new Color32(0x7F, 0xB5, 0x66, 0xFF);
        private static readonly Color Wood = new Color32(0x8A, 0x5E, 0x3C, 0xFF);
        private static readonly Color Road = new Color32(0xE2, 0xCF, 0xA8, 0xFF);
        private static readonly Color RoadEdge = new Color32(0xC6, 0xAE, 0x82, 0xFF);
        private static readonly Color Earth = new Color32(0xA8, 0x7C, 0x54, 0xFF);
        private static readonly Color Water = new Color32(0x9C, 0xCB, 0xCF, 0xFF);
        private static readonly Color Rice = new Color32(0x86, 0xBE, 0x4F, 0xFF);
        private static readonly Color Roof = new Color32(0xC2, 0x62, 0x43, 0xFF);
        private static readonly Color BrownRoof = new Color32(0x9C, 0x5B, 0x40, 0xFF);
        private static readonly Color Wall = new Color32(0xFF, 0xF7, 0xE6, 0xFF);
        private static readonly Color Pink = new Color32(0xF0, 0xA9, 0xB0, 0xFF);
        private static readonly Color Teal = new Color32(0x4F, 0x96, 0x92, 0xFF);
        private static readonly Color Glass = new Color32(0x7F, 0xB4, 0xCF, 0xFF);
        private static readonly Color Shade = new Color(0.17f, 0.18f, 0.21f, 0.16f);

        [Tooltip("The font of the names, Baloo 2 Bold. Without one the words get Unity's own font.")]
        [SerializeField] private Font font;

        /// <summary>One name with its sign. Its place is the middle of the sign on the page.</summary>
        private sealed class Sign
        {
            public Text Words;
            public Vector2 Place;
            public float Width; // Of the whole sign.
            public float Beside; // Room for stars behind the words.
        }

        private readonly Dictionary<VillageArea, Sign> names = new Dictionary<VillageArea, Sign>();
        private readonly Dictionary<VillageArea, Sign> soon = new Dictionary<VillageArea, Sign>();
        private readonly List<Sign> all = new List<Sign>();
        private Sign hotel;
        private ArrowShape pin;

        private int stars = -1;
        private string hotelName;
        private string shortName; // Instead of a name that is empty or too long.
        private Vector3? shownOwner;
        private float arrangedFor; // The scale of the words now.

        // Only used while drawing.
        private VertexHelper shape;
        private float pale;

        public static AreaLook LookOf(VillageArea area, int stars)
        {
            if (!HotelGame.IsMade(area)) return AreaLook.Soon;
            return stars >= HotelGame.StarsFor(area) ? AreaLook.Open : AreaLook.Closed;
        }

        /// <summary>How the map shows this area now.</summary>
        public AreaLook LookOf(VillageArea area) => LookOf(area, stars);

        /// <summary>Draws the village as it is now. With the place of the owner an arrow points at it.</summary>
        public void Show(HotelGame game, GameTexts texts, Vector3? owner = null)
        {
            if (hotel == null) Build(texts);
            if (stars == game.Stars && hotelName == game.HotelName && shownOwner == owner) return;
            stars = game.Stars;
            hotelName = game.HotelName;
            shownOwner = owner;

            foreach (var pair in soon) pair.Value.Words.gameObject.SetActive(LookOf(pair.Key) == AreaLook.Soon);
            // The name of the street makes way for the owner.
            names[VillageArea.Street].Place.x = owner.HasValue && owner.Value.x > 0f ? -240f : 240f;
            hotel.Beside = 10f + StarWidth * Mathf.Max(StarsOnSign, stars);
            shortName = texts.Get("map.hotel");
            Arrange();
        }

        private void Build(GameTexts texts)
        {
            raycastTarget = false; // The map is only to look at.
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hotel = AddSign("Map hotel", "", -12f, 58f);
            AddSign("Map warung", texts.Get("map.warung"), -262f, 138f);
            AddSign("Map clinic", texts.Get("map.clinic"), 358f, 146f);
            AddArea(VillageArea.Street, texts.Get("map.street"), 240f, -6f);
            AddArea(VillageArea.PathBehind, texts.Get("map.path"), 530f, 280f);
            AddArea(VillageArea.Fields, texts.Get("map.fields"), 580f, -176f);
            AddArea(VillageArea.Square, texts.Get("map.square"), 0f, -230f);
            AddArea(VillageArea.Market, texts.Get("map.market"), 640f, 160f);
            foreach (VillageArea area in names.Keys)
            {
                Vector2 above = names[area].Place;
                soon[area] = AddSign("Map soon " + area, texts.Get("map.soon"), above.x, above.y - PillBelow);
            }

            var arrow = new GameObject("Map owner", typeof(RectTransform), typeof(CanvasRenderer), typeof(ArrowShape));
            arrow.transform.SetParent(transform, false);
            arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            pin = arrow.GetComponent<ArrowShape>();
            pin.color = Coral;
            pin.raycastTarget = false;
        }

        private void AddArea(VillageArea area, string words, float x, float y) => names[area] = AddSign("Map " + area, words, x, y);

        private Sign AddSign(string id, string words, float x, float y)
        {
            var item = new GameObject(id, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            item.transform.SetParent(transform, false);
            var text = item.GetComponent<Text>();
            text.font = font;
            text.fontSize = WordSize;
            text.text = words;
            text.color = Ink;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            var sign = new Sign { Words = text, Place = new Vector2(x, y) };
            all.Add(sign);
            return sign;
        }

        /// <summary>Follows its box, also while the game stands still.</summary>
        private void LateUpdate()
        {
            if (stars >= 0 && Scale != arrangedFor) Arrange();
        }

        /// <summary>How large one unit of the page is in this box.</summary>
        private float Scale => Mathf.Min(rectTransform.rect.width / PageWidth, rectTransform.rect.height / PageHeight);

        private float Measure(Sign sign) => sign.Words.preferredWidth / Mathf.Max(0.01f, Scale) + sign.Beside + 2f * SignSpace;

        /// <summary>Puts the words on their signs, in the size that fits the box.</summary>
        private void Arrange()
        {
            float scale = Scale;
            arrangedFor = scale;
            if (scale <= 0f) return;
            foreach (Sign sign in all) sign.Words.fontSize = Mathf.Max(SmallestWords, Mathf.RoundToInt(WordSize * scale));
            hotel.Words.text = hotelName;
            if (hotelName == "" || Measure(hotel) > WidestHotelSign) hotel.Words.text = shortName;
            foreach (Sign sign in all)
            {
                sign.Width = Measure(sign);
                RectTransform place = sign.Words.rectTransform;
                place.sizeDelta = new Vector2(sign.Width - sign.Beside - 2f * SignSpace, SignHeight) * scale;
                PutAt(place, sign.Place + Vector2.left * (0.5f * sign.Beside));
            }
            pin.gameObject.SetActive(shownOwner.HasValue);
            if (shownOwner.HasValue)
            {
                pin.rectTransform.sizeDelta = new Vector2(62f, 58f) * scale;
                Vector2 feet = PlaceOf(shownOwner.Value);
                PutAt(pin.rectTransform, new Vector2(Mathf.Clamp(feet.x, -690f, 690f), Mathf.Clamp(feet.y, -300f, 240f) + 29f));
            }
            SetVerticesDirty();
        }

        private void PutAt(RectTransform item, Vector2 place)
        {
            item.anchorMin = item.anchorMax = item.pivot = new Vector2(0.5f, 0.5f);
            item.anchoredPosition = place * Scale;
        }

        /// <summary>A place in the world on the page.</summary>
        private static Vector2 PlaceOf(Vector3 world)
        {
            float x = world.x < MetresEast[0] ? world.x * UnitsPerMetre : Between(MetresEast, OnPageEast, world.x);
            return new Vector2(x, Between(Metres, OnPage, world.z));
        }

        private static float Between(float[] metres, float[] onPage, float place)
        {
            int i = 1;
            while (i < metres.Length - 1 && place > metres[i]) i++;
            return Mathf.Lerp(onPage[i - 1], onPage[i], Mathf.InverseLerp(metres[i - 1], metres[i], place));
        }

        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            toFill.Clear();
            if (stars < 0 || Scale <= 0f) return;
            shape = toFill;
            DrawLand();
            DrawPathBehind();
            DrawFields();
            DrawSquare();
            DrawStreet();
            DrawMarket();
            DrawSigns();
            shape = null;
        }

        /// <summary>What follows belongs to this area, and is as pale as the area.</summary>
        private void Use(VillageArea area)
        {
            AreaLook look = LookOf(area);
            pale = look == AreaLook.Open ? 0f : look == AreaLook.Closed ? 0.52f : 0.7f;
        }

        private void DrawLand()
        {
            // The land fills the whole box, also when it is wider or higher than the page.
            float width = rectTransform.rect.width / Scale;
            float height = rectTransform.rect.height / Scale;
            Use(VillageArea.PathBehind);
            Box(0f, 0f, width, height, 28f, Grass);
            Use(VillageArea.Fields);
            Box(0f, 0.5f * (StreetTop - 0.5f * height), width, StreetTop + 0.5f * height, 28f, Grass);
            Use(VillageArea.Street);
            Box(0f, 0.5f * (StreetBottom + NorthEdge), width, NorthEdge - StreetBottom, 0f, Grass);
            for (float x = -0.5f * width + 26f; x <= 0.5f * width - 20f; x += 40f) Dot(x, NorthEdge - 7f, 46f, Grass); // Bushes instead of a hard edge.
            Box(0f, 0.5f * (StreetBottom + StreetTop), width, StreetTop - StreetBottom, 0f, RoadEdge);
            Box(0f, 0.5f * (StreetBottom + StreetTop), width, StreetTop - StreetBottom - 12f, 0f, Road);
        }

        private void DrawPathBehind()
        {
            Use(VillageArea.PathBehind);
            for (int pass = 0; pass < 2; pass++)
            {
                float wide = pass == 0 ? 30f : 20f;
                Color colour = pass == 0 ? RoadEdge : Road;
                float bottom = StreetTop - 6f * pass;
                foreach (float x in new[] { -LaneX, LaneX }) Box(x, 0.5f * (bottom + PathY), wide, PathY - bottom, 0f, colour);
                Box(0f, PathY, 2f * LaneX + wide, wide, 0.5f * wide, colour);
            }
            Tree(-676f, 226f, 1.05f);
            Tree(-600f, 236f, 1.15f);
            Tree(-520f, 226f, 0.95f);
            Tree(-440f, 240f, 1.1f);
            Tree(-228f, 238f, 1f);
            Tree(-166f, 226f, 0.8f);
            Tree(100f, 234f, 1.05f);
            Tree(168f, 224f, 0.8f);
            House(-333f, 220f, 112f, 76f, Wall, Teal);
            House(-21f, 220f, 116f, 78f, Wall, Roof);
            House(280f, 220f, 112f, 76f, Yellow, BrownRoof);
            // The vegetable garden.
            Box(-408f, 118f, 92f, 78f, 8f, Wood);
            Box(-408f, 118f, 84f, 70f, 5f, Earth);
            for (int i = 0; i < 12; i++) Dot(-438f + 20f * (i % 4), 140f - 22f * (i / 4), 16f, i % 3 == 0 ? LightLeaves : Leaves);
        }

        private void DrawFields()
        {
            Use(VillageArea.Fields);
            Box(0f, FieldPathY, 2f * LaneX, 24f, 12f, RoadEdge);
            Box(0f, FieldPathY, 2f * LaneX - 8f, 16f, 8f, Road);
            foreach (float side in new[] { -1f, 1f })
            {
                // Rice in rows, with water and low banks between them.
                for (int i = 0; i < 6; i++)
                {
                    float x = side * (450f + 128f * (i % 2) + 50f);
                    float y = -140f - 62f * (i / 2);
                    Box(x, y, 124f, 58f, 8f, LightLeaves);
                    Box(x, y, 114f, 48f, 5f, i % 3 == 1 ? Water : Rice);
                    for (int row = 0; row < 3; row++) Box(x, y + 15f * (row - 1), 100f, 5f, 2.5f, i % 3 == 1 ? Rice : Leaves);
                }
                Tree(side * 400f, -168f, 0.95f);
                Tree(side * 330f, -236f, 1.15f);
                Tree(side * 306f, -78f, 0.62f);
                Tree(side * 100f, -78f, 0.62f);
            }
            Palm(-404f, -290f, 0.9f);
            Palm(404f, -290f, 0.9f);
            House(-204f, -186f, 108f, 74f, Yellow, BrownRoof);
            House(183f, -186f, 108f, 74f, Wall, Teal);
        }

        private void DrawSquare()
        {
            Use(VillageArea.Square);
            Box(0f, 0.5f * (StreetBottom - 210f), 24f, 210f + StreetBottom, 0f, RoadEdge);
            Box(0f, 0.5f * (StreetBottom - 210f), 16f, 210f + StreetBottom, 0f, Road);
            Box(0f, -254f, 500f, 100f, 26f, RoadEdge);
            Box(0f, -254f, 488f, 88f, 21f, Road);
            // The old tree that gives shade, and a flag.
            Box(-186f, -276f, 76f, 16f, 8f, RoadEdge);
            Tree(-186f, -274f, 1.25f);
            Box(168f, -244f, 6f, 84f, 2f, Wood);
            Box(190f, -211f, 40f, 13f, 0f, Coral);
            Box(190f, -224f, 40f, 13f, 0f, Wall);
            Box(168f, -286f, 34f, 9f, 3f, RoadEdge);
        }

        private void DrawStreet()
        {
            Use(VillageArea.Street);
            Hotel();

            House(-640f, 52f, 118f, 80f, Pink, BrownRoof);
            Palm(-556f, 46f, 0.9f);
            Warung(-296f, 34f);

            House(246f, 46f, 112f, 78f, Yellow, Teal); // Pak RT.
            House(358f, 44f, 100f, 72f, Color.white, Glass, false);
            Box(358f, 66f, 26f, 9f, 1f, Leaves); // A green cross. The red one is protected.
            Box(358f, 66f, 9f, 26f, 1f, Leaves);

            House(551f, 44f, 84f, 66f, Wall, Coral, false); // The workshop with its wide door.
            Box(551f, 57f, 48f, 26f, 2f, Ink);
            Dot(570f, 53f, 18f, Wood);
            Dot(570f, 53f, 8f, Wall);

            foreach (float x in new[] { -419f, 419f })
            {
                Box(x, StreetTop + 6f, 18f, 30f, 3f, BrownRoof);
                Box(x, StreetBottom - 2f, 18f, 30f, 3f, BrownRoof);
                Box(x, -6f, 4f, 66f, 0f, Ink); // Little flags between the posts.
                for (int i = 0; i < 4; i++) Fill(i % 2 == 0 ? Coral : Wall, x, 17f - 14f * i, x, 3f - 14f * i, x + 18f, 10f - 14f * i);
                Box(x, 26f, 26f, 8f, 2f, Yellow);
                Box(x, -38f, 26f, 8f, 2f, Yellow);
            }
        }

        /// <summary>The long hall with a raised roof in the middle, and two stalls before it.</summary>
        private void DrawMarket()
        {
            Use(VillageArea.Market);
            Box(660f, 60f, 116f, 52f, 5f, RoadEdge);
            Box(660f, 60f, 108f, 44f, 3f, Wall);
            Box(660f, 78f, 100f, 20f, 0f, Wood);
            for (int i = 0; i < 5; i++) Box(616f + 22f * i, 78f, 5f, 20f, 0f, Wall);
            Fill(Roof, 602f, 86f, 718f, 86f, 700f, 104f, 620f, 104f);
            Fill(BrownRoof, 636f, 104f, 684f, 104f, 674f, 116f, 646f, 116f);
            foreach (float x in new[] { 632f, 688f })
            {
                Box(x, 44f, 34f, 12f, 2f, Wood);
                for (int i = 0; i < 4; i++) Box(x - 15f + 10f * i, 58f, 10f, 13f, 0f, i % 2 == 0 ? Leaves : Wall);
            }
        }

        /// <summary>The player's land and building, the brightest part of the map.</summary>
        private void Hotel()
        {
            Land(8f, Coral);
            Land(0f, new Color32(0xFB, 0xE3, 0x9A, 0xFF));
            Tree(-160f, 100f, 0.75f);
            Tree(122f, 96f, 0.8f);
            const float bottom = 86f;
            Box(-20f, bottom, 214f, 14f, 7f, Shade);
            Box(-20f, bottom + 25f, 196f, 50f, 3f, Wall);
            Box(-20f, bottom + 47f, 196f, 6f, 0f, Yellow);
            Fill(Roof, -132f, bottom + 50f, 92f, bottom + 50f, 60f, bottom + 88f, -100f, bottom + 88f);
            Box(-20f, bottom + 88f, 168f, 7f, 3f, BrownRoof);
            foreach (float x in new[] { -94f, -62f, 22f, 54f }) Box(x, bottom + 24f, 20f, 22f, 2f, Glass);
            Box(-20f, bottom + 19f, 28f, 38f, 3f, Coral);
        }

        /// <summary>The land behind the warung belongs to the hotel, the corner at the street doesn't.</summary>
        private void Land(float more, Color colour)
        {
            Box(-75.5f, 133f, 451f + 2f * more, 66f + 2f * more, 6f + more, colour);
            Box(-10.5f, 98f, 321f + 2f * more, 136f + 2f * more, 6f + more, colour);
        }

        private void Warung(float x, float bottom)
        {
            Box(x, bottom, 120f, 12f, 6f, Shade);
            Box(x, bottom + 24f, 104f, 48f, 3f, Yellow);
            Box(x, bottom + 25f, 84f, 24f, 2f, Ink);
            Box(x, bottom + 14f, 96f, 9f, 2f, Wood);
            for (int i = 0; i < 6; i++)
            {
                float left = x - 60f + 20f * i;
                Box(left + 10f, bottom + 43f, 20f, 18f, 0f, i % 2 == 0 ? Coral : Wall);
                Dot(left + 10f, bottom + 34f, 20f, i % 2 == 0 ? Coral : Wall);
            }
            Fill(BrownRoof, x - 62f, bottom + 52f, x + 62f, bottom + 52f, x + 48f, bottom + 72f, x - 48f, bottom + 72f);
        }

        /// <summary>A house from the front. x is its middle and bottom the ground before the door.</summary>
        private void House(float x, float bottom, float width, float height, Color wall, Color roof, bool hasDoor = true)
        {
            float walls = 0.55f * height;
            Box(x, bottom, width * 1.02f, 12f, 6f, Shade);
            Box(x, bottom + 0.5f * walls, 0.84f * width, walls, 3f, wall);
            Fill(roof, x - 0.52f * width, bottom + walls - 3f, x + 0.52f * width, bottom + walls - 3f, x + 0.3f * width, bottom + height, x - 0.3f * width, bottom + height);
            Box(x, bottom + walls - 3f, 1.04f * width, 6f, 3f, Color.Lerp(roof, Ink, 0.2f));
            if (!hasDoor) return;
            Box(x, bottom + 0.36f * walls, 0.17f * width, 0.72f * walls, 2f, Wood);
            foreach (float side in new[] { -0.26f, 0.26f }) Box(x + side * width, bottom + 0.48f * walls, 0.17f * width, 0.42f * walls, 2f, Glass);
        }

        private void Tree(float x, float bottom, float size)
        {
            Box(x, bottom, 44f * size, 10f * size, 5f * size, Shade);
            Box(x, bottom + 11f * size, 8f * size, 24f * size, 2f, Wood);
            Dot(x - 12f * size, bottom + 28f * size, 32f * size, Leaves);
            Dot(x + 12f * size, bottom + 28f * size, 32f * size, Leaves);
            Dot(x, bottom + 41f * size, 36f * size, Leaves);
            Dot(x - 5f * size, bottom + 44f * size, 19f * size, LightLeaves);
        }

        private void Palm(float x, float bottom, float size)
        {
            Box(x, bottom, 36f * size, 9f * size, 4.5f * size, Shade);
            Fill(Wood, x - 4f * size, bottom, x + 4f * size, bottom, x + 3f * size, bottom + 48f * size, x - 2f * size, bottom + 48f * size);
            float top = bottom + 48f * size;
            for (int i = 0; i < 6; i++)
            {
                float angle = (-25f + 46f * i) * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (32f * size);
                Vector2 side = Vector2.Perpendicular(way) * 0.2f;
                Fill(i % 2 == 0 ? Leaves : LightLeaves, x, top, x + 0.5f * way.x + side.x, top + 0.5f * way.y + side.y + 3f * size,
                    x + way.x, top + way.y - 5f * size, x + 0.5f * way.x - side.x, top + 0.5f * way.y - side.y + 3f * size);
            }
        }

        private void DrawSigns()
        {
            pale = 0f;
            foreach (Sign sign in all)
            {
                if (!soon.ContainsValue(sign)) Board(sign, sign == hotel ? Yellow : Wall, Ink);
            }
            float star = hotel.Place.x + 0.5f * hotel.Width - SignSpace - hotel.Beside + 10f + 0.5f * StarWidth;
            for (int i = 0; i < Mathf.Max(StarsOnSign, stars); i++)
            {
                Star(star + StarWidth * i, hotel.Place.y, 36f, Ink);
                Star(star + StarWidth * i, hotel.Place.y, 25f, i < stars ? Color.white : Color.Lerp(Yellow, Ink, 0.62f));
            }
            foreach (var pair in names)
            {
                AreaLook look = LookOf(pair.Key);
                if (look == AreaLook.Soon) Board(soon[pair.Key], new Color32(0xE6, 0xDC, 0xC3, 0xFF), new Color32(0x9A, 0x92, 0x82, 0xFF));
                else if (look == AreaLook.Closed) Lock(pair.Value.Place + Vector2.down * PillBelow, HotelGame.StarsFor(pair.Key));
            }
        }

        private void Board(Sign sign, Color colour, Color edge)
        {
            Box(sign.Place.x, sign.Place.y - 2f, sign.Width, SignHeight, 14f, edge);
            Box(sign.Place.x, sign.Place.y, sign.Width - 6f, SignHeight - 8f, 11f, colour);
        }

        /// <summary>A lock with the stars that open it, on a dark plate.</summary>
        private void Lock(Vector2 place, int needed)
        {
            float width = 64f + StarWidth * needed;
            Box(place.x, place.y - 2f, width, SignHeight - 2f, 14f, Ink);
            float x = place.x - 0.5f * width + 32f;
            Dot(x, place.y + 5f, 24f, Color.white);
            Dot(x, place.y + 5f, 13f, Ink);
            Box(x, place.y - 6f, 28f, 20f, 4f, Color.white);
            Dot(x, place.y - 6f, 7f, Ink);
            for (int i = 0; i < needed; i++) Star(x + 40f + StarWidth * i, place.y - 1f, 34f, Yellow);
        }

        // Simple shapes, all in units of the page counted from its middle

        private void Box(float x, float y, float width, float height, float round, Color colour)
        {
            float scale = Scale;
            Vector2 middle = rectTransform.rect.center + new Vector2(x, y) * scale;
            var size = new Vector2(width, height) * scale;
            if (round > 0f) RoundedShape.AddBox(shape, new Rect(middle - 0.5f * size, size), round * scale, Pale(colour));
            else Fill(colour, x - 0.5f * width, y - 0.5f * height, x + 0.5f * width, y - 0.5f * height, x + 0.5f * width, y + 0.5f * height, x - 0.5f * width, y + 0.5f * height);
        }

        private void Dot(float x, float y, float width, Color colour) => Box(x, y, width, width, 0.5f * width, colour);

        private void Star(float x, float y, float width, Color colour)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector2 left = OnCircle(i - 0.5f, 0.24f * width);
                Vector2 tip = OnCircle(i, 0.5f * width);
                Vector2 right = OnCircle(i + 0.5f, 0.24f * width);
                Fill(colour, x, y, x + left.x, y + left.y, x + tip.x, y + tip.y, x + right.x, y + right.y);
            }
        }

        /// <summary>One of the five directions of a star, counted clockwise from the top.</summary>
        private static Vector2 OnCircle(float index, float radius)
        {
            float angle = 2f * Mathf.PI * index / 5f;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }

        /// <summary>Fills the area between corners, given as x, y, x, y and so on. It can't have dents.</summary>
        private void Fill(Color colour, params float[] corners)
        {
            float scale = Scale;
            Vector2 middle = rectTransform.rect.center;
            int first = shape.currentVertCount;
            for (int i = 0; i < corners.Length; i += 2) shape.AddVert(middle + new Vector2(corners[i], corners[i + 1]) * scale, Pale(colour), Vector2.zero);
            for (int i = 2; i < corners.Length / 2; i++) shape.AddTriangle(first, first + i - 1, first + i);
        }

        /// <summary>The colour of the shape, paler in an area that isn't open, and see-through with the whole map.</summary>
        private Color Pale(Color colour)
        {
            Color paler = Color.Lerp(colour, new Color(Paper.r, Paper.g, Paper.b, colour.a), pale);
            return paler * color;
        }
    }
}
