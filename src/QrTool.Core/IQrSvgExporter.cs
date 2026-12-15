namespace QrTool.Core;

/// <summary>Exports QR codes as SVG markup.</summary>
public interface IQrSvgExporter
{
    /// <summary>Returns a complete SVG document for the QR code.</summary>
    string Export(QrOptions options);
}
