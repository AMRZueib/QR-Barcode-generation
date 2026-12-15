using System.Globalization;

namespace QrTool.Core.Imaging;

/// <summary>Converts #RRGGBB color strings to the RGBA byte layout used by QRCoder.</summary>
internal static class HexColor
{
    public static byte[] ToRgba(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            throw new ArgumentException("Color must not be null or empty.", nameof(hex));
        }

        var value = hex.Trim();
        if (value.StartsWith('#'))
        {
            value = value[1..];
        }

        if (value.Length != 6 ||
            !int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var rgb))
        {
            throw new ArgumentException($"'{hex}' is not a valid #RRGGBB color.", nameof(hex));
        }

        return new[]
        {
            (byte)(rgb >> 16),
            (byte)(rgb >> 8),
            (byte)rgb,
            (byte)255
        };
    }
}
