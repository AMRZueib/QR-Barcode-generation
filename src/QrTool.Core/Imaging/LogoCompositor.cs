using SkiaSharp;

namespace QrTool.Core.Imaging;

/// <summary>Centers a logo over a QR image with optional rounded padding.</summary>
internal static class LogoCompositor
{
    public const double MinSizePercent = 10;
    public const double MaxSizePercent = 25;

    private const double PaddingRatio = 0.08;

    public static double ClampSizePercent(double sizePercent)
    {
        if (!double.IsFinite(sizePercent))
        {
            throw new ArgumentOutOfRangeException(
                nameof(sizePercent), sizePercent, "Logo size percent must be a finite number.");
        }

        return Math.Clamp(sizePercent, MinSizePercent, MaxSizePercent);
    }

    public static byte[] Compose(
        byte[] qrPng,
        byte[] logoPng,
        double sizePercent,
        bool padding,
        string paddingColorHex)
    {
        ArgumentNullException.ThrowIfNull(qrPng);
        ArgumentNullException.ThrowIfNull(logoPng);

        var clampedPercent = ClampSizePercent(sizePercent);

        using var qr = Decode(qrPng, nameof(qrPng), "The QR image could not be decoded.");
        using var logo = Decode(logoPng, nameof(logoPng), "The logo image could not be decoded.");

        if (qr.Width <= 0 || qr.Height <= 0)
        {
            throw new ArgumentException("The QR image has no pixels.", nameof(qrPng));
        }

        if (logo.Width <= 0 || logo.Height <= 0)
        {
            throw new ArgumentException("The logo image has no pixels.", nameof(logoPng));
        }

        using var surface = new SKBitmap(qr.Width, qr.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(surface);

        canvas.DrawBitmap(qr, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest), null);

        var targetSide = qr.Width * clampedPercent / 100.0;
        var scale = Math.Min(targetSide / logo.Width, targetSide / logo.Height);
        var width = (float)(logo.Width * scale);
        var height = (float)(logo.Height * scale);
        var destination = SKRect.Create(
            (qr.Width - width) / 2f,
            (qr.Height - height) / 2f,
            width,
            height);

        if (padding)
        {
            var paddingPixels = (float)(targetSide * PaddingRatio);
            var paddingRect = SKRect.Create(
                destination.Left - paddingPixels,
                destination.Top - paddingPixels,
                destination.Width + (paddingPixels * 2),
                destination.Height + (paddingPixels * 2));

            var cornerRadius = Math.Max(2f, paddingPixels * 0.8f);
            using var paddingPaint = new SKPaint
            {
                Color = ToSKColor(paddingColorHex),
                IsAntialias = true
            };

            canvas.DrawRoundRect(paddingRect, cornerRadius, cornerRadius, paddingPaint);
        }

        canvas.DrawBitmap(logo, destination, new SKSamplingOptions(SKFilterMode.Linear), null);

        using var image = SKImage.FromBitmap(surface);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("The composed PNG could not be encoded.");

        return data.ToArray();
    }

    private static SKBitmap Decode(byte[] imageBytes, string paramName, string message)
    {
        try
        {
            return SKBitmap.Decode(imageBytes)
                ?? throw new ArgumentException(message, paramName);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new ArgumentException(message, paramName, ex);
        }
    }

    private static SKColor ToSKColor(string hex)
    {
        var rgba = HexColor.ToRgba(hex);
        return new SKColor(rgba[0], rgba[1], rgba[2], rgba[3]);
    }
}
