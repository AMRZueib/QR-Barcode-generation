using QRCoder;
using QrTool.Core.Imaging;

namespace QrTool.Core;

/// <summary>SVG exporter backed by QRCoder's vector renderer.</summary>
public sealed class QrSvgExporter : IQrSvgExporter
{
    private const int PixelsPerModule = 10;

    /// <inheritdoc />
    public string Export(QrOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrEmpty(options.Content))
        {
            throw new ArgumentException("Content must not be null or empty.", nameof(options));
        }

        var errorCorrection = options.Logo is null ? options.ErrorCorrection : QrErrorCorrection.H;

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(options.Content, QrGenerator.ToEcc(errorCorrection));

        var logo = CreateLogo(options.Logo);
        return new SvgQRCode(data).GetGraphic(
            PixelsPerModule,
            options.DarkColorHex,
            options.LightColorHex,
            options.QuietZone,
            SvgQRCode.SizingMode.WidthHeightAttribute,
            logo);
    }

    private static SvgQRCode.SvgLogo? CreateLogo(QrLogoOptions? logoOptions)
    {
        if (logoOptions is null)
        {
            return null;
        }

        if (logoOptions.ImageBytes is null || logoOptions.ImageBytes.Length == 0)
        {
            throw new ArgumentException(
                "Logo image bytes must not be null or empty.",
                nameof(logoOptions));
        }

        var percent = (int)Math.Round(LogoCompositor.ClampSizePercent(logoOptions.SizePercent));
        return new SvgQRCode.SvgLogo(logoOptions.ImageBytes, percent, logoOptions.Padding);
    }
}
