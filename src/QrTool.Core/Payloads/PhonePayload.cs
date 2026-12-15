namespace QrTool.Core.Payloads;

/// <summary>A telephone number in tel: format. Spaces are removed.</summary>
public sealed record PhonePayload(string Number) : IQrPayload
{
    public string ToContent() => "tel:" + PayloadFormatting.NormalizePhone(Number);
}
