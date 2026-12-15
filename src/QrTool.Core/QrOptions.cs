namespace QrTool.Core;

/// <summary>Options for generating a QR code PNG.</summary>
public sealed record QrOptions(
    string Content,
    int PixelsPerModule = 10,
    QrErrorCorrection ErrorCorrection = QrErrorCorrection.M,
    string DarkColorHex = "#000000",
    string LightColorHex = "#FFFFFF",
    bool QuietZone = true,
    QrLogoOptions? Logo = null);
