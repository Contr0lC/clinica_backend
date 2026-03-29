using System.Globalization;

namespace Domain.Shared.Utils
{
    public static class StringUtils
    {
        public static string NormalizeCapitalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(value.ToLower());
        }

        public static string NormalizeLower(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.ToLower();
        }

        public static string NormalizeUpper(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.ToUpper();
        }
    }
}
