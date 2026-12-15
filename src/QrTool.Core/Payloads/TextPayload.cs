namespace QrTool.Core.Payloads;

/// <summary>Free text encoded exactly as entered.</summary>
public sealed record TextPayload(string Text) : IQrPayload
{
    public string ToContent()
    {
        if (string.IsNullOrEmpty(Text))
        {
            throw new ArgumentException("Text must not be null or empty.", nameof(Text));
        }

        return Text;
    }
}
