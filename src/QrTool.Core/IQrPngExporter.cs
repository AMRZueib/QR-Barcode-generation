namespace QrTool.Core;

/// <summary>Generates QR code PNG images at a requested square output size.</summary>
public interface IQrPngExporter
{
    /// <summary>
    /// Exports a QR code as a PNG whose width and height are exactly <paramref name="sizePixels"/>.
    /// Modules are scaled by an integer factor and the remainder is padded with the light color.
    /// </summary>
    QrGenerationResult Export(QrOptions options, int sizePixels);
}
