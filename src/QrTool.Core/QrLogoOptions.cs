namespace QrTool.Core;

/// <summary>Options for a logo placed in the center of a QR code.</summary>
public sealed record QrLogoOptions(
    byte[] ImageBytes,
    double SizePercent = 18,
    bool Padding = true,
    string PaddingColorHex = "#FFFFFF");
