using System.Net.Mail;

namespace QrTool.Core.Payloads;

/// <summary>A mailto: link with an optional subject and body.</summary>
public sealed record EmailPayload(string Address, string Subject = "", string Body = "") : IQrPayload
{
    public string ToContent()
    {
        var address = Address?.Trim();

        if (string.IsNullOrEmpty(address))
        {
            throw new ArgumentException("Email address must not be null or empty.", nameof(Address));
        }

        if (!MailAddress.TryCreate(address, out var parsed) || parsed.Address != address)
        {
            throw new ArgumentException($"'{Address}' is not a valid email address.", nameof(Address));
        }

        return $"mailto:{address}?subject={Uri.EscapeDataString(Subject ?? string.Empty)}" +
               $"&body={Uri.EscapeDataString(Body ?? string.Empty)}";
    }
}
