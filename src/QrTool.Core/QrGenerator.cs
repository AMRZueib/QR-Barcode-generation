using QRCoder;
using QrTool.Core.Imaging;

namespace QrTool.Core;

/// <summary>QR code generator backed by QRCoder's platform-neutral PNG renderer.</summary>
public sealed class QrGenerator : IQrGenerator
{
    /// <inheritdoc />
    public QrGenerationResult Generate(QrOptions options)
    {
        Validate(options);

        if (options.Logo is null)
        {
            var png = GeneratePngCore(options, options.ErrorCorrection);
            return new QrGenerationResult(png, LogoApplied: false, FinalLogoPercent: 0, Warning: null);
        }

        var logo = options.Logo;
        if (logo.ImageBytes is null || logo.ImageBytes.Length == 0)
        {
            throw new ArgumentException("Logo image bytes must not be null or empty.", nameof(options));
        }

        // A logo hides modules, so always use the highest error-correction level.
        var basePng = GeneratePngCore(options, QrErrorCorrection.H);
        var reader = new QrReader();
        var percent = LogoCompositor.ClampSizePercent(logo.SizePercent);

        if (!DecodesTo(reader, basePng, options.Content))
        {
            return new QrGenerationResult(
                basePng,
                LogoApplied: false,
                FinalLogoPercent: 0,
                Warning: "The QR code could not be decoded with the selected colors; the logo was not applied.");
        }

        while (true)
        {
            var composed = LogoCompositor.Compose(
                basePng,
                logo.ImageBytes,
                percent,
                logo.Padding,
                logo.PaddingColorHex);

            if (DecodesTo(reader, composed, options.Content))
            {
                return new QrGenerationResult(composed, LogoApplied: true, percent, Warning: null);
            }

            if (percent <= LogoCompositor.MinSizePercent)
            {
                break;
            }

            percent = Math.Max(LogoCompositor.MinSizePercent, percent - 2);
        }

        return new QrGenerationResult(
            basePng,
            LogoApplied: false,
            FinalLogoPercent: 0,
            Warning: "The logo could not be applied while keeping the QR code readable.");
    }

    /// <inheritdoc />
    public byte[] GeneratePng(QrOptions options) => Generate(options).Png;

    private static byte[] GeneratePngCore(QrOptions options, QrErrorCorrection errorCorrection)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(options.Content, ToEcc(errorCorrection));

        var code = new PngByteQRCode(data);
        return code.GetGraphic(
            options.PixelsPerModule,
            HexColor.ToRgba(options.DarkColorHex),
            HexColor.ToRgba(options.LightColorHex),
            options.QuietZone);
    }

    private static void Validate(QrOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrEmpty(options.Content))
        {
            throw new ArgumentException("Content must not be null or empty.", nameof(options));
        }

        if (options.PixelsPerModule <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options), "PixelsPerModule must be greater than zero.");
        }
    }

    private static bool DecodesTo(QrReader reader, byte[] png, string expectedContent) =>
        reader.Read(png).Any(result => result.Text == expectedContent);

    internal static QRCodeGenerator.ECCLevel ToEcc(QrErrorCorrection level) => level switch
    {
        QrErrorCorrection.L => QRCodeGenerator.ECCLevel.L,
        QrErrorCorrection.M => QRCodeGenerator.ECCLevel.M,
        QrErrorCorrection.Q => QRCodeGenerator.ECCLevel.Q,
        QrErrorCorrection.H => QRCodeGenerator.ECCLevel.H,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown error-correction level.")
    };
}
