using UnityEngine.InputSystem;

namespace HotelJuragan.UI
{
    /// <summary>Escape on a keyboard, and the back button of an Android phone. It does the same as the cross of an open panel.</summary>
    internal static class BackKey
    {
        public static bool WasPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }
}
