using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Shows the receptionist behind the table during working hours, and the technician at a door during a repair.
    /// They only stand there, because the rules already decide everything they do.
    /// </summary>
    public sealed class TeamView : MonoBehaviour
    {
        // The technician is on the way for the first part of the time.
        private const int MinutesAtWork = 40;

        [SerializeField] private HotelDirector director;
        [SerializeField] private GameObject receptionist;
        [Tooltip("Dimas in his batik shirt, and in the hotel uniform that he gets with the second star. Empty for the simple shapes.")]
        [SerializeField] private GameObject batik;
        [SerializeField] private GameObject uniform;
        [SerializeField] private Transform technician;
        [Tooltip("Beside the doors, for Kamar 1, Kamar 2 and so on.")]
        [SerializeField] private Transform[] doors;

        private Renderer[] technicianLooks;
        private bool isOutOfSight;

        private void Start() => technicianLooks = technician.GetComponentsInChildren<Renderer>(true);

        private void Update()
        {
            HotelGame game = director.Game;
            Show(receptionist, game.IsAtWork(HelperRole.Receptionist));
            if (batik != null && uniform != null)
            {
                Show(batik, !game.HasUniforms);
                Show(uniform, game.HasUniforms);
            }

            Fans fans = game.Fans;
            bool works = fans.BrokenRoom > 0 && fans.TechnicianDoneAt > 0 && game.Clock.Minute >= fans.TechnicianDoneAt - MinutesAtWork;
            Show(technician.gameObject, works);
            if (!works) return;
            Transform door = doors[fans.BrokenRoom - 1];
            technician.SetPositionAndRotation(door.position, door.rotation);
        }

        /// <summary>Upstairs he disappears together with the floor.</summary>
        private void LateUpdate()
        {
            if (!technician.gameObject.activeSelf) return;
            bool hide = FloorView.Hides(technician.position);
            if (hide == isOutOfSight) return;
            isOutOfSight = hide;
            foreach (Renderer item in technicianLooks) item.forceRenderingOff = hide;
        }

        private static void Show(GameObject item, bool show)
        {
            if (item.activeSelf != show) item.SetActive(show);
        }
    }
}
