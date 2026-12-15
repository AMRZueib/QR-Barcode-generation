using System.Globalization;

namespace QrTool.Core.Payloads;

internal static class PayloadFormatting
{
    public static string EscapeWifi(string value) =>
        (value ?? string.Empty)
            .Replace("\\", "\\\\")
            .Replace(";", "\\;")
            .Replace(",", "\\,")
            .Replace(":", "\\:")
            .Replace("\"", "\\\"");

    public static string EscapeVCard(string value) =>
        (value ?? string.Empty)
            .Replace("\\", "\\\\")
            .Replace("\r\n", "\\n")
            .Replace("\r", "\\n")
            .Replace("\n", "\\n")
            .Replace(";", "\\;")
            .Replace(",", "\\,");

    public static string NormalizePhone(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Phone number must not be empty.", nameof(number));
        }

        var normalized = new string(number.Where(character => !char.IsWhiteSpace(character)).ToArray());
        var digitStart = normalized.StartsWith('+') ? 1 : 0;

        if (digitStart == normalized.Length ||
            normalized.AsSpan(digitStart).ContainsAnyExceptInRange('0', '9'))
        {
            throw new ArgumentException(
                "Phone number may contain only digits, spaces, and an optional leading '+'.",
                nameof(number));
        }

        return normalized;
    }

    public static string FormatCoordinate(double value) =>
        value.ToString("0.######", CultureInfo.InvariantCulture);
}
