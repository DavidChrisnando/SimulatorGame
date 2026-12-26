using System;

namespace HotelJuragan.UI
{
    /// <summary>What the colour of a row says: nothing, good, take care, a problem, not there yet, or "tap again to be sure".</summary>
    public enum PhoneTone { Plain, Good, Warn, Bad, Locked, Ask }

    /// <summary>One line or card in an app of the phone. The picture and the colour say most of it, so the words stay short.</summary>
    public sealed class PhoneRow
    {
        public string Words;
        public string Value = "";
        public PhonePicture Picture = PhonePicture.None;
        public PhoneTone Tone = PhoneTone.Plain;
        public float Meter = -1f; // How full the bar is, from 0 to 1. Below 0 there is no bar.
        public Portrait Person = Portrait.None; // Instead of the picture.
        public Action Tapped; // Null for a row that opens nothing.
    }
}
