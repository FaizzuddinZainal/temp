using ECert.Models;
using System.Globalization;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ECert.Helpers
{
    public static class StringHelper
    {
        // Simple email regex pattern (RFC 5322 compliant is more complex)
        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return EmailRegex.IsMatch(email);
        }

        public static string Value(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input) || input.Equals("NA"))
                return defaultValue;
            else
                return input;
        }

        public static string Name(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input) || input.Equals("NA"))
                return defaultValue;
            else
                return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
        }

        public static string CertAndAccountNumber(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input) || input.Equals("NA"))
                return defaultValue;

            if (decimal.TryParse(input, out var value) && value == 0)
                return defaultValue;

            return input;
        }

        public static string ValueWithoutLeadingZero(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            if (int.TryParse(input, out int value))
                return value.ToString();   // removes leading zeros

            return input; // return original if not a valid number
        }

        public static string Money(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            if (!decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
                return defaultValue;

            return "RM " + value.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        public static string ProfitAmount(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            if (!decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value) ||
                   value == 0)
                return defaultValue;

            return "RM " + value.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        public static string Duration(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            input = input.Trim().ToUpperInvariant();

            // Get last character as unit
            char unit = input[^1];

            // Extract numeric part
            string numberPart = input.Substring(0, input.Length - 1);

            if (!int.TryParse(numberPart.Replace(",", ""),
                              NumberStyles.Any,
                              CultureInfo.InvariantCulture,
                              out int value))
                return defaultValue;

            return unit switch
            {
                'M' => value == 1 ? $"{value} Month" : $"{value} Months",
                'D' => value == 1 ? $"{value} Day" : $"{value} Days",
                _ => defaultValue
            };
        }

        public static string Percent(string? input, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(input))
                return defaultValue;

            if (!decimal.TryParse(
                    input.Replace(",", ""),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal value))
                return defaultValue;

            return value.ToString("#,##0.00##########################",
                                  CultureInfo.InvariantCulture) + "%";
        }

        public static string ShortDate(string? input, string defaultValue = "N/A")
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
                return date.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture);
            }

            return defaultValue;
        }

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

        public static string FormatDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "N/A";

            if (DateTime.TryParseExact(
                    value,
                    "ddMMyyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                return date.ToString("dd/MM/yyyy");
            }

            return "N/A";
        }

        public static string FormatDateToYYYYMMDD(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "N/A";

            if (DateTime.TryParseExact(
                    value,
                    "ddMMyyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                return date.ToString("yyyyMMdd");
            }

            return "N/A";
        }

        public static string FormatDateToDDMMMMYYYY(string? input, string defaultValue = "N/A")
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
                return date.ToString("dd MMMM yyyy", CultureInfo.InvariantCulture);
            }

            return defaultValue;
        }

        public static string FormatTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "N/A";

            if (DateTime.TryParseExact(
                    value,
                    "HHmmss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime time))
            {
                return time.ToString("HH:mm", CultureInfo.InvariantCulture);
            }

            return "N/A";
        }

        public static string MaskAccountNumber(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return "N/A";

            int visibleDigits = 5;
            if (accountNumber.Length <= visibleDigits)
                return accountNumber;

            int maskLength = accountNumber.Length - visibleDigits;
            return new string('x', maskLength) + accountNumber[^visibleDigits..];
        }

        public static string MaskAccountNumberSixthToNinth(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return "N/A";

            int length = accountNumber.Length;

            // Not enough characters to mask
            if (length < 6)
                return accountNumber;

            // Length between 6 and 9: mask 3 middle characters
            if (length <= 9)
            {
                int start = Math.Max(1, (length / 2) - 1);

                char[] chars = accountNumber.ToCharArray();

                for (int i = start; i < Math.Min(start + 3, length); i++)
                {
                    chars[i] = 'X';
                }

                return new string(chars);
            }

            // Length > 9: mask 6th to 9th characters
            return accountNumber[..5] + "XXXX" + accountNumber[9..];
        }

        public static string RemapToBaseCategory(string? productCategory, string defaultValue = "N/A")
        {
            if (string.IsNullOrWhiteSpace(productCategory) || productCategory.Equals("NA"))
                return defaultValue;

            productCategory = productCategory.Trim();

            if (productCategory.StartsWith("TDT STAFF", StringComparison.OrdinalIgnoreCase))
            {
                return "Term Deposit Tawarruq Staff";
            }
            else if (productCategory.StartsWith("TDT PREMIUM", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT P", StringComparison.OrdinalIgnoreCase))
            {
                return "Term Deposit Tawarruq Premium";
            }
            else if (productCategory.StartsWith("TDT-i TWQ", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT-i", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT - EFS", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT-EFS", StringComparison.OrdinalIgnoreCase))
            {
                return "Term Deposit-i Tawarruq";
            }
            else if (productCategory.StartsWith("WAFIYAH IA", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("WAFIYAH", StringComparison.OrdinalIgnoreCase))
            {
                return "Wafiyah";
            }
            else if (productCategory.StartsWith("STDT-i TWQ", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("STDT-i", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDTS-i TWQ", StringComparison.OrdinalIgnoreCase))
            {
                return "Term Deposit-i (Tawarruq) Special";
            }
            return productCategory;
        }

        public static string BuildSubject(string env, string emailType, string productCategory, List<Product> products)
        {
            if (emailType.Equals("Maturity"))
            {
                List<string> productCategories = [];

                if (products.Any(x => IsTDT(x.Productcategory?.Trim() ?? "")))
                    productCategories.Add("Term Deposit-i (Tawarruq)");

                if (products.Any(x => IsTDTS(x.Productcategory?.Trim() ?? "")))
                    productCategories.Add("Term Deposit-i (Tawarruq) Special");

                if (products.Any(x => IsWafiyah(x.Productcategory?.Trim() ?? "")))
                    productCategories.Add("Wafiyah Investment Account");

                if (productCategories.Count > 0)
                    return $"{env}Notification on {emailType} for {string.Join(" / ", productCategories)}";
                else
                {
                    return $"{env}Notification on {emailType}";
                }
            }
            else
            {
                productCategory = productCategory.Trim();
                if (string.IsNullOrWhiteSpace(productCategory) || productCategory.Equals("NA"))
                    return $"{env}Notification on {emailType}";

                if (IsTDT(productCategory))
                    productCategory = "Term Deposit-i (Tawarruq)";

                if (IsTDTS(productCategory))
                    productCategory = "Term Deposit-i (Tawarruq) Special";

                if (IsWafiyah(productCategory))
                    productCategory = "Wafiyah Investment Account";

                return $"{env}Notification on {emailType} for {productCategory}";
            }
        }

        public static bool IsTDT(string productCategory)
        {
            return (
                productCategory.StartsWith("TDT-i TWQ", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT-i", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT PREMIUM", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT P", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT STAFF", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT - EFS", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDT-EFS", StringComparison.OrdinalIgnoreCase) ||
                productCategory.Equals("Term Deposit-i Tawarruq", StringComparison.OrdinalIgnoreCase) ||
                productCategory.Equals("Term Deposit Tawarruq-i", StringComparison.OrdinalIgnoreCase) ||
                productCategory.Equals("Term Deposit Tawarruq Staff", StringComparison.OrdinalIgnoreCase) ||
                productCategory.Equals("Term Deposit Tawarruq Premium", StringComparison.OrdinalIgnoreCase)
           );
        }

        public static bool IsTDTS(string productCategory)
        {
            return (
                productCategory.StartsWith("STDT-i TWQ", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("STDT-i", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("TDTS-i TWQ", StringComparison.OrdinalIgnoreCase) ||
                productCategory.Equals("Term Deposit-i (Tawarruq) Special", StringComparison.OrdinalIgnoreCase)
            );
        }

        public static bool IsWafiyah(string productCategory)
        {
            return (
                productCategory.StartsWith("WAFIYAH IA", StringComparison.OrdinalIgnoreCase) ||
                productCategory.StartsWith("WAFIYAH", StringComparison.OrdinalIgnoreCase)
            );
        }
    }
}

