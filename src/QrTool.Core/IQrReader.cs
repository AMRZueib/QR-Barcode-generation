namespace QrTool.Core;

/// <summary>Decodes QR codes from image bytes.</summary>
public interface IQrReader
{
    IReadOnlyList<QrReadResult> Read(byte[] imageBytes);
}
