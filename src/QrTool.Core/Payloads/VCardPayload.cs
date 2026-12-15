namespace QrTool.Core.Payloads;

/// <summary>Address components for a vCard 3.0 ADR line.</summary>
public sealed record VCardAddress(
    string Street,
    string City = "",
    string Region = "",
    string PostalCode = "",
    string Country = "");

/// <summary>A vCard 3.0 contact card with CRLF line endings.</summary>
public sealed record VCardPayload(
    string FirstName,
    string LastName = "",
    string? Organization = null,
    string? Phone = null,
    string? Email = null,
    string? Url = null,
    VCardAddress? Address = null) : IQrPayload
{
    public string ToContent()
    {
        var firstName = FirstName ?? string.Empty;
        var lastName = LastName ?? string.Empty;
        var formattedName = $"{firstName} {lastName}".Trim();

        if (formattedName.Length == 0)
        {
            throw new ArgumentException(
                "A vCard needs at least a first name or a last name.", nameof(FirstName));
        }

        var lines = new List<string>
        {
            "BEGIN:VCARD",
            "VERSION:3.0",
            $"N:{PayloadFormatting.EscapeVCard(lastName)};{PayloadFormatting.EscapeVCard(firstName)};;;",
            $"FN:{PayloadFormatting.EscapeVCard(formattedName)}"
        };

        AddOptionalLine(lines, "ORG", Organization);
        AddOptionalLine(lines, "TEL", Phone);
        AddOptionalLine(lines, "EMAIL", Email);
        AddOptionalLine(lines, "URL", Url);

        if (Address is not null)
        {
            lines.Add(
                $"ADR:;;{PayloadFormatting.EscapeVCard(Address.Street)};" +
                $"{PayloadFormatting.EscapeVCard(Address.City)};" +
                $"{PayloadFormatting.EscapeVCard(Address.Region)};" +
                $"{PayloadFormatting.EscapeVCard(Address.PostalCode)};" +
                $"{PayloadFormatting.EscapeVCard(Address.Country)}");
        }

        lines.Add("END:VCARD");
        return string.Join("\r\n", lines);
    }

    private static void AddOptionalLine(ICollection<string> lines, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            lines.Add($"{name}:{PayloadFormatting.EscapeVCard(value.Trim())}");
        }
    }
}
