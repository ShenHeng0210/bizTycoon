using System.Globalization;

namespace BizTycoon.Unity.UI
{
    public static class UiFormat
    {
        public static string Money(decimal value)
        {
            var abs = value < 0m ? -value : value;
            var sign = value < 0m ? "-" : string.Empty;

            if (abs >= 1_000_000_000m)
            {
                return sign + (abs / 1_000_000_000m).ToString("0.00", CultureInfo.InvariantCulture) + "B";
            }

            if (abs >= 1_000_000m)
            {
                return sign + (abs / 1_000_000m).ToString("0.00", CultureInfo.InvariantCulture) + "M";
            }

            if (abs >= 1_000m)
            {
                return sign + (abs / 1_000m).ToString("0.00", CultureInfo.InvariantCulture) + "K";
            }

            return sign + abs.ToString("0.00", CultureInfo.InvariantCulture);
        }

        public static string Percent(decimal ratio)
        {
            return (ratio * 100m).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        }
    }
}

