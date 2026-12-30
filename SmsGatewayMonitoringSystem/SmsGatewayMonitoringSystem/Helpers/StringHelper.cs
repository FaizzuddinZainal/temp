using System.Globalization;

namespace SmsGatewayMonitoringSystem.Helpers
{
    public class StringHelper
    {
        public static string LongDate(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            if (DateTime.TryParseExact(
                    input,
                    "ddMMyyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                return date.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture);
            }

            return defaultValue;
        }
    }
}
