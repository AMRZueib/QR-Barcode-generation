namespace QrTool.Core.Payloads;

/// <summary>An SMS message in SMSTO: format.</summary>
public sealed record SmsPayload(string Number, string Message = "") : IQrPayload
{
    public string ToContent() =>
        $"SMSTO:{PayloadFormatting.NormalizePhone(Number)}:{Message ?? string.Empty}";
}
