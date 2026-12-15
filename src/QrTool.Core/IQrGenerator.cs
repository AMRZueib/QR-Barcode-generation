namespace QrTool.Core;

/// <summary>Generates QR codes as PNG bytes.</summary>
public interface IQrGenerator
{
    /// <summary>Generates a QR code and reports whether an optional logo was applied.</summary>
    QrGenerationResult Generate(QrOptions options);

    /// <summary>Generates a QR code as PNG bytes.</summary>
    byte[] GeneratePng(QrOptions options);
}
