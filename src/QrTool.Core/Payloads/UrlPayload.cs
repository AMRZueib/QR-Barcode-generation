namespace QrTool.Core.Payloads;

/// <summary>An HTTP or HTTPS URL. A missing scheme is completed with <c>https://</c>.</summary>
public sealed record UrlPayload(string Url) : IQrPayload
{
    public string ToContent()
    {
        var value = Url?.Trim();

        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("URL must not be null or empty.", nameof(Url));
        }

        var hasHttpScheme = value.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
        var hasHttpsScheme = value.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        if (!hasHttpScheme && !hasHttpsScheme)
        {
            if (value.Contains("://", StringComparison.Ordinal))
            {
                throw new ArgumentException("Only http:// and https:// URLs are supported.", nameof(Url));
            }

            value = "https://" + value;
        }

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"'{Url}' is not a valid HTTP or HTTPS URL.", nameof(Url));
        }

        return value;
    }
}
