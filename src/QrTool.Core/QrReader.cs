using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace QrTool.Core;

/// <summary>QR code reader backed by ZXing and SkiaSharp.</summary>
public sealed class QrReader : IQrReader
{
    /// <inheritdoc />
    public IReadOnlyList<QrReadResult> Read(byte[] imageBytes)
    {
        ArgumentNullException.ThrowIfNull(imageBytes);

        if (imageBytes.Length == 0)
        {
            throw new ArgumentException("Image bytes must not be empty.", nameof(imageBytes));
        }

        using var bitmap = DecodeBitmap(imageBytes);

        var reader = new BarcodeReaderGeneric
        {
            Options = new DecodingOptions
            {
                TryHarder = true,
                PossibleFormats = new[] { BarcodeFormat.QR_CODE }
            }
        };

        var results = reader.DecodeMultiple(bitmap);
        if (results is null)
        {
            return Array.Empty<QrReadResult>();
        }

        return results
            .Where(result => !string.IsNullOrEmpty(result?.Text))
            .Select(result => new QrReadResult(result.Text, result.BarcodeFormat.ToString()))
            .ToArray();
    }

    private static SKBitmap DecodeBitmap(byte[] imageBytes)
    {
        try
        {
            return SKBitmap.Decode(imageBytes)
                ?? throw new ArgumentException("The image bytes are not a valid image.", nameof(imageBytes));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new ArgumentException("The image bytes are not a valid image.", nameof(imageBytes), ex);
        }
    }
}
