using QRCoder;
using QrTool.Core.Imaging;
using SkiaSharp;

namespace QrTool.Core;

/// <summary>
/// Exports QR codes at exact square sizes. Each module is drawn with an integer pixel scale,
/// then the image is centered on a light-colored square so no resampling blurs the code.
/// </summary>
public sealed class QrPngExporter : IQrPngExporter
{
    private const int MaxSizePixels = 8192;

    private readonly QrGenerator generator = new();

    /// <inheritdoc />
    public QrGenerationResult Export(QrOptions options, int sizePixels)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (sizePixels is < 1 or > MaxSizePixels)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sizePixels),
                sizePixels,
                $"Output size must be between 1 and {MaxSizePixels} pixels.");
        }

        if (string.IsNullOrEmpty(options.Content))
        {
            throw new ArgumentException("Content must not be null or empty.", nameof(options));
        }

        var moduleCount = GetModuleCount(options);
        var pixelsPerModule = sizePixels / moduleCount;

        if (pixelsPerModule < 1)
        {
            throw new ArgumentException(
                $"An output size of {sizePixels}px is too small for this QR code " +
                $"({moduleCount} modules including the quiet zone).",
                nameof(sizePixels));
        }

        var result = generator.Generate(options with { PixelsPerModule = pixelsPerModule });
        var png = PadToSquare(result.Png, sizePixels, options.LightColorHex);
        return result with { Png = png };
    }

    private static int GetModuleCount(QrOptions options)
    {
        var errorCorrection = options.Logo is null ? options.ErrorCorrection : QrErrorCorrection.H;

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(options.Content, QrGenerator.ToEcc(errorCorrection));
        var count = data.ModuleMatrix.Count;
        return options.QuietZone ? count : Math.Max(1, count - 8);
    }

    private static byte[] PadToSquare(byte[] png, int sizePixels, string lightColorHex)
    {
        using var source = SKBitmap.Decode(png)
            ?? throw new InvalidOperationException("The generated QR image could not be decoded.");

        if (source.Width > sizePixels || source.Height > sizePixels)
        {
            throw new InvalidOperationException("The generated QR image is larger than the requested size.");
        }

        using var target = new SKBitmap(
            sizePixels,
            sizePixels,
            SKColorType.Rgba8888,
            SKAlphaType.Premul);
        using var canvas = new SKCanvas(target);

        var rgba = HexColor.ToRgba(lightColorHex);
        canvas.Clear(new SKColor(rgba[0], rgba[1], rgba[2], rgba[3]));
        canvas.DrawBitmap(
            source,
            (sizePixels - source.Width) / 2,
            (sizePixels - source.Height) / 2,
            new SKSamplingOptions(SKFilterMode.Nearest),
            null);

        using var image = SKImage.FromBitmap(target);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("The exported PNG could not be encoded.");

        return encoded.ToArray();
    }
}
