namespace QrTool.Core;

/// <summary>
/// Result of generating a QR code. When a logo was requested but could not be applied safely,
/// <see cref="LogoApplied"/> is <c>false</c>, <see cref="Png"/> contains the QR code without
/// the logo, and <see cref="Warning"/> explains what happened.
/// </summary>
public sealed record QrGenerationResult(
    byte[] Png,
    bool LogoApplied,
    double FinalLogoPercent,
    string? Warning);
