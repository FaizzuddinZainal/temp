using System.Globalization;

namespace SmsGatewayMonitoringSystem.Helpers
{
    public class StringHelper
    {
        public static string LongDate(
            string? input,
            string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            string[] formats =
            {
                "ddMMyyyy",
                "dd/MM/yyyy",
                "d/M/yyyy",
                "yyyy-MM-dd",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss.fff",
                "yyyy-MM-ddTHH:mm:ss.fffffff",
                "dd/MM/yyyy HH:mm:ss",
                "dd-MM-yyyy",
                "dd-MM-yyyy HH:mm:ss",
                "MM/dd/yyyy",
                "MM/dd/yyyy HH:mm:ss"
            };

            if (DateTime.TryParseExact(
                    input.Trim(),
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date)
                || DateTime.TryParse(
                    input.Trim(),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
            {
                return date.ToString(
                    "dddd, dd MMMM yyyy hh:mm:ss tt",
                    CultureInfo.InvariantCulture);
            }

            return defaultValue;
        }

        public static string GetEmailTypeDescription(string? emailType)
        {
            return emailType?.Trim().ToUpper() switch
            {
                "AP" => "Placement",
                "AR" => "Renewal",
                "AM" => "Maturity",
                _ => "-"
            };
        }

        public static string GeneratePassword(string name, string idNumber)
        {
            string firstTwoChars = name.Substring(0, 2).ToUpper();

            string lastSixDigits = idNumber.Length < 6
                ? idNumber + new string('*', 6 - idNumber.Length) // Pad with '*' at the end if less than 6 digits
                : idNumber.Substring(idNumber.Length - 6); // Otherwise, take the last 6 digits

            string password = firstTwoChars + lastSixDigits;

            return password;
        }
    }
}
