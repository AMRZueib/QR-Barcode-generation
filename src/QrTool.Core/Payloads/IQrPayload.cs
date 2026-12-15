namespace QrTool.Core.Payloads;

/// <summary>Structured content that can be encoded into a QR code.</summary>
public interface IQrPayload
{
    /// <summary>Returns the exact string to encode in the QR code.</summary>
    string ToContent();
}
