using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// What the guest says, edited in the Inspector. These lines are placeholders
    /// until the real dialogue from task T-12 replaces them.
    /// </summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Guest Dialogue")]
    public sealed class GuestDialogue : ScriptableObject
    {
        [TextArea] public string askForRoom = "Permisi, Kak. Masih ada kamar kosong buat semalam?";
        [TextArea] public string accepted = "Wah, makasih ya, Kak! Saya langsung ke kamar.";
        [TextArea] public string rejected = "Yah, penuh ya? Ya sudah, saya cari tempat lain.";
        [TextArea] public string checkout = "Kak, saya mau check-out. Ini kuncinya.";
        [TextArea] public string goodbye = "Makasih, Kak. Lumayan lah buat rebahan!";
    }
}
