using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// What rain looks like, besides the light, which DayLight changes. It switches the drops on, keeps them in front of the
    /// camera, tells the shader Cozy Lit how wet everything is, and draws a small map of all roofs so it stays dry below them.
    /// The rules decide when it rains. While it is dry it does nothing, and nothing is drawn.
    /// </summary>
    public sealed class RainLook : MonoBehaviour
    {
        // In minutes of the game. The ground is wet soon and dries slowly.
        private const float GetsWetIn = 1f;
        private const float DriesIn = 120f;
        private const float FastestChange = 0.7f; // Each real second, so it is also soft while the clock runs fast.

        // The map of the roofs: from the pink house to the workshop, and from the pos ronda to behind the rooms, one dot for each quarter of a metre.
        private const int MapWidth = 272;
        private const int MapDepth = 152; // To z 30, behind the houses on the path behind the hotel.
        private const float Dot = 0.25f;
        private const float MapWest = -34f;
        private const float MapSouth = -8f;
        private const float HighestCover = 8f; // The same as COZY_HIGHEST_COVER in CozyRain.hlsl.

        // The box with drops grows with the distance to the owner, so there are always as many in the picture.
        private const float BoxWidth = 1.6f;
        private const float BoxAhead = 0.85f;
        private const float BoxHeight = 0.7f; // Of the height of the camera, because drops right in front of it only disturb.
        private const float DropWidth = 0.0009f; // Half of it, for each metre away. About 2 pixels on a phone, also from far away.
        private const float ClearsPerSecond = 2f;
        private const float LongestStep = 0.1f; // In seconds, so a slow frame doesn't make the drops jump.

        private static readonly int WetId = Shader.PropertyToID("_CozyWet");
        private static readonly int RainId = Shader.PropertyToID("_CozyRain");
        private static readonly int FromId = Shader.PropertyToID("_CozyRainFrom");
        private static readonly int SizeId = Shader.PropertyToID("_CozyRainSize");
        private static readonly int MapId = Shader.PropertyToID("_CozyCover");
        private static readonly int MapPlaceId = Shader.PropertyToID("_CozyCoverPlace");

        [SerializeField] private HotelDirector director;
        [SerializeField] private DayLight dayLight;
        [SerializeField] private Camera view;
        [SerializeField] private Transform owner;
        [Tooltip("The shape with all drops.")]
        [SerializeField] private Renderer drops;

        private readonly byte[] heights = new byte[MapWidth * MapDepth];
        private Texture2D map;
        private float wetNow;
        private float clear;
        private float seconds; // Since the rain began, so the numbers stay small and exact.
        private float fallen; // How often a drop of 1 metre a second went through the box. The box changes its height while zooming.
        private long lastMinute;

        /// <summary>How wet the ground is, from 0 to 1. After the rain it dries slowly.</summary>
        public float Wetness { get; private set; }

        /// <summary>True while drops are drawn.</summary>
        public bool ShowsDrops => drops != null && drops.enabled;

        private void Start()
        {
            lastMinute = director.Game.Clock.Minute;
            Wetness = wetNow = director.Game.IsRaining ? 1f : 0f; // Continued in the middle of a shower.
            if (drops != null)
            {
                drops.enabled = false;
                // They move in the shader, so Unity can't know where they are. They are always in front of the camera.
                drops.localBounds = new Bounds(Vector3.zero, Vector3.one * 500f);
            }
            Shader.SetGlobalFloat(WetId, Wetness);
        }

        private void OnDestroy()
        {
            // These stay after the game stops.
            Shader.SetGlobalFloat(WetId, 0f);
            Shader.SetGlobalVector(RainId, Vector4.zero);
            Shader.SetGlobalTexture(MapId, null);
            if (map != null) Destroy(map);
        }

        // After the owner has moved and the light has changed.
        private void LateUpdate()
        {
            GetWetOrDry();
            float rain = dayLight.Rain;
            bool falls = rain > 0f && !dayLight.IsSimple;
            if (drops != null && drops.enabled != falls) drops.enabled = falls;
            if (!falls) seconds = fallen = 0f;
            if (!falls && Wetness <= 0f) return;

            if (map == null || RainCover.HaveChanged) DrawMap();
            if (falls) MoveDrops(rain);
        }

        private void GetWetOrDry()
        {
            long minute = director.Game.Clock.Minute;
            float passed = minute - lastMinute;
            lastMinute = minute;
            if (director.Game.IsRaining) wetNow = Mathf.Min(1f, wetNow + passed / GetsWetIn);
            else wetNow = Mathf.Max(0f, wetNow - passed / DriesIn);
            if (Wetness == wetNow && passed == 0f) return;
            Wetness = Mathf.MoveTowards(Wetness, wetNow, FastestChange * Time.deltaTime);
            Shader.SetGlobalFloat(WetId, Wetness);
        }

        private void MoveDrops(float rain)
        {
            Transform eye = view.transform;
            Vector3 ahead = eye.forward;
            // How far the middle of the picture is from the camera, on the ground.
            float metres = Mathf.Clamp(eye.position.y / Mathf.Max(0.2f, -ahead.y), 6f, 30f);
            var size = new Vector3(metres * BoxWidth, eye.position.y * BoxHeight, metres * BoxWidth);
            ahead.y = 0f;
            Vector3 from = eye.position + ahead.normalized * (metres * BoxAhead) - size * 0.5f;
            clear = Mathf.MoveTowards(clear, IsCovered(owner.position) ? 1f : 0f, ClearsPerSecond * Time.deltaTime);

            // It goes on falling while the game is paused, like its sound.
            float step = Mathf.Min(Time.unscaledDeltaTime, LongestStep);
            seconds += step;
            fallen += step / size.y;

            Shader.SetGlobalVector(RainId, new Vector4(rain, clear, seconds, DropWidth));
            Shader.SetGlobalVector(FromId, new Vector4(from.x, 0f, from.z, fallen));
            Shader.SetGlobalVector(SizeId, size);
        }

        /// <summary>True for a place below a roof.</summary>
        public bool IsCovered(Vector3 place)
        {
            int x = Mathf.FloorToInt((place.x - MapWest) / Dot);
            int z = Mathf.FloorToInt((place.z - MapSouth) / Dot);
            if (x < 0 || z < 0 || x >= MapWidth || z >= MapDepth) return false;
            return heights[z * MapWidth + x] * HighestCover / byte.MaxValue > place.y + 1f;
        }

        /// <summary>Only after something was built, and only while it is wet. Each dot has the height of the highest roof there.</summary>
        private void DrawMap()
        {
            RainCover.HaveChanged = false;
            System.Array.Clear(heights, 0, heights.Length);
            foreach (RainCover cover in RainCover.All)
            {
                Rect area = cover.Area;
                var height = (byte)Mathf.RoundToInt(Mathf.Clamp01(cover.Height / HighestCover) * byte.MaxValue);
                int east = Mathf.Min(MapWidth, Mathf.RoundToInt((area.xMax - MapWest) / Dot));
                int north = Mathf.Min(MapDepth, Mathf.RoundToInt((area.yMax - MapSouth) / Dot));
                for (int z = Mathf.Max(0, Mathf.RoundToInt((area.yMin - MapSouth) / Dot)); z < north; z++)
                {
                    for (int x = Mathf.Max(0, Mathf.RoundToInt((area.xMin - MapWest) / Dot)); x < east; x++)
                    {
                        int i = z * MapWidth + x;
                        if (heights[i] < height) heights[i] = height;
                    }
                }
            }
            if (map == null)
            {
                map = new Texture2D(MapWidth, MapDepth, TextureFormat.R8, false, true)
                {
                    name = "Roofs", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp
                };
            }
            map.SetPixelData(heights, 0);
            map.Apply(false);
            Shader.SetGlobalTexture(MapId, map);
            Shader.SetGlobalVector(MapPlaceId, new Vector4(MapWest, MapSouth, 1f / (MapWidth * Dot), 1f / (MapDepth * Dot)));
        }
    }
}
