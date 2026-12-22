using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Makes the lamps under this object look lit from evening to morning. It only swaps their material for one that
    /// ignores the darkness, because real lights are expensive on a phone.
    /// </summary>
    public sealed class NightLamps : MonoBehaviour
    {
        private const int OnFromHour = 18;
        private const int OffFromHour = 6;

        [SerializeField] private HotelDirector director;
        [SerializeField] private Material off;
        [SerializeField] private Material lit;

        private Renderer[] lamps;
        private bool isLit;

        private void Start()
        {
            lamps = GetComponentsInChildren<Renderer>(true);
            Switch(IsNight());
        }

        private void Update()
        {
            if (IsNight() != isLit) Switch(!isLit);
        }

        private bool IsNight()
        {
            int hour = director.Game.Clock.MinuteOfDay / 60;
            return hour >= OnFromHour || hour < OffFromHour;
        }

        private void Switch(bool on)
        {
            isLit = on;
            foreach (Renderer lamp in lamps) lamp.sharedMaterial = on ? lit : off;
        }
    }
}
