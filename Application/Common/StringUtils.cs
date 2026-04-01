using System.Globalization;

namespace Application.Common
{
    public static class StringUtils
    {
        public static string NormalizeCapitalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            var textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(value.ToLower());
        }

        public static string NormalizeUpper(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return value.ToUpperInvariant();
        }
    }
}
