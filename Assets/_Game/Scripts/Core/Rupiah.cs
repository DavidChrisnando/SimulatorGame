using System.Globalization;

namespace HotelJuragan.Core
{
    /// <summary>The one place that turns an amount of money into text, such as Rp75.000.</summary>
    public static class Rupiah
    {
        // Written out by hand so the result never depends on the phone's language settings.
        private static readonly NumberFormatInfo Dots = new NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalSeparator = ",",
            NumberGroupSizes = new[] { 3 },
            NegativeSign = "-"
        };

        public static string Format(long amount)
        {
            string digits = amount.ToString("#,0", Dots);
            return amount < 0 ? "-Rp" + digits.Substring(1) : "Rp" + digits;
        }
    }
}
