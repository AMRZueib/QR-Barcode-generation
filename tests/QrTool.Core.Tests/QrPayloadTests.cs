using QrTool.Core.Payloads;

namespace QrTool.Core.Tests;

public sealed class QrPayloadTests
{
    private static readonly QrGenerator Generator = new();
    private static readonly QrReader Reader = new();

    [Fact]
    public void TextPayload_ReturnsTextAsIs()
    {
        Assert.Equal("  hello  ", new TextPayload("  hello  ").ToContent());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void TextPayload_NullOrEmpty_Throws(string? text)
    {
        Assert.Throws<ArgumentException>(() => new TextPayload(text!).ToContent());
    }

    [Fact]
    public void UrlPayload_AddsHttpsPrefix()
    {
        Assert.Equal("https://example.com/path?x=1", new UrlPayload("example.com/path?x=1").ToContent());
    }

    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://example.com/path")]
    [InlineData("HTTPS://EXAMPLE.COM")]
    public void UrlPayload_KeepsHttpSchemes(string url)
    {
        Assert.Equal(url, new UrlPayload(url).ToContent());
    }

    [Fact]
    public void UrlPayload_RejectsUnsupportedScheme()
    {
        Assert.Throws<ArgumentException>(() => new UrlPayload("ftp://example.com").ToContent());
    }

    [Fact]
    public void UrlPayload_RejectsEmptyValue()
    {
        Assert.Throws<ArgumentException>(() => new UrlPayload(" ").ToContent());
    }

    [Fact]
    public void WifiPayload_FormatsWpaExactly()
    {
        var content = new WifiPayload("MyNet", "secret").ToContent();

        Assert.Equal("WIFI:T:WPA;S:MyNet;P:secret;H:false;;", content);
    }

    [Fact]
    public void WifiPayload_FormatsNoPassHiddenExactly()
    {
        var content = new WifiPayload("Open", Security: WifiSecurity.NoPass, Hidden: true).ToContent();

        Assert.Equal("WIFI:T:nopass;S:Open;P:;H:true;;", content);
    }

    [Fact]
    public void WifiPayload_EscapesSemicolonColonComma()
    {
        var content = new WifiPayload("My;Net", "p:a,ss").ToContent();

        Assert.Equal("WIFI:T:WPA;S:My\\;Net;P:p\\:a\\,ss;H:false;;", content);
    }

    [Fact]
    public void WifiPayload_EscapesBackslashAndQuote()
    {
        var content = new WifiPayload("A\\B\"C", string.Empty).ToContent();

        Assert.Equal("WIFI:T:WPA;S:A\\\\B\\\"C;P:;H:false;;", content);
    }

    [Fact]
    public void WifiPayload_EmptySsid_Throws()
    {
        Assert.Throws<ArgumentException>(() => new WifiPayload(string.Empty).ToContent());
    }

    [Fact]
    public void WifiPayload_UnknownSecurity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new WifiPayload("Net", Security: (WifiSecurity)99).ToContent());
    }

    [Fact]
    public void EmailPayload_FormatsAndEncodes()
    {
        var content = new EmailPayload("a@example.com", "Hello World", "Line1 & more").ToContent();

        Assert.Equal(
            "mailto:a@example.com?subject=Hello%20World&body=Line1%20%26%20more",
            content);
    }

    [Fact]
    public void EmailPayload_EmptySubjectAndBody_FormatsExactly()
    {
        var content = new EmailPayload("a@example.com").ToContent();

        Assert.Equal("mailto:a@example.com?subject=&body=", content);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("Name <a@example.com>")]
    public void EmailPayload_InvalidAddress_Throws(string address)
    {
        Assert.Throws<ArgumentException>(() => new EmailPayload(address).ToContent());
    }

    [Fact]
    public void PhonePayload_RemovesSpaces()
    {
        Assert.Equal("tel:+20123456789", new PhonePayload("+20 123 456 789").ToContent());
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("+20-123")]
    [InlineData("++20123")]
    public void PhonePayload_InvalidNumber_Throws(string number)
    {
        Assert.Throws<ArgumentException>(() => new PhonePayload(number).ToContent());
    }

    [Fact]
    public void SmsPayload_FormatsExactly()
    {
        var content = new SmsPayload("+20 123 456 789", "Hello").ToContent();

        Assert.Equal("SMSTO:+20123456789:Hello", content);
    }

    [Fact]
    public void SmsPayload_KeepsArabicMessage()
    {
        var content = new SmsPayload("+20123456789", "مرحبا").ToContent();

        Assert.Equal("SMSTO:+20123456789:مرحبا", content);
    }

    [Fact]
    public void SmsPayload_InvalidNumber_Throws()
    {
        Assert.Throws<ArgumentException>(() => new SmsPayload("call-me").ToContent());
    }

    [Fact]
    public void GeoPayload_FormatsWithInvariantDot()
    {
        var content = new GeoPayload(30.0444, 31.2357).ToContent();

        Assert.Equal("geo:30.0444,31.2357", content);
    }

    [Fact]
    public void GeoPayload_FormatsNegativeCoordinates()
    {
        var content = new GeoPayload(-33.8688, 151.2093).ToContent();

        Assert.Equal("geo:-33.8688,151.2093", content);
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(-91, 0)]
    [InlineData(0, 181)]
    [InlineData(0, -181)]
    public void GeoPayload_OutOfRange_Throws(double latitude, double longitude)
    {
        Assert.Throws<ArgumentException>(() => new GeoPayload(latitude, longitude).ToContent());
    }

    [Fact]
    public void GeoPayload_NonFinite_Throws()
    {
        Assert.Throws<ArgumentException>(() => new GeoPayload(double.NaN, 0).ToContent());
        Assert.Throws<ArgumentException>(() => new GeoPayload(0, double.PositiveInfinity).ToContent());
    }

    [Fact]
    public void VCardPayload_MinimalFormatsWithCrlf()
    {
        var content = new VCardPayload("John", "Doe").ToContent();

        Assert.Equal(
            "BEGIN:VCARD\r\nVERSION:3.0\r\nN:Doe;John;;;\r\nFN:John Doe\r\nEND:VCARD",
            content);
    }

    [Fact]
    public void VCardPayload_FullIncludesOptionalFieldsAndEscapes()
    {
        var payload = new VCardPayload(
            "John",
            "Doe",
            Organization: "ACME, Inc.",
            Phone: "+20 123 456 789",
            Email: "john@example.com",
            Url: "https://example.com",
            Address: new VCardAddress("1 Main St; Apt 2", "Cairo", "Cairo", "11511", "Egypt"));

        var expected =
            "BEGIN:VCARD\r\n" +
            "VERSION:3.0\r\n" +
            "N:Doe;John;;;\r\n" +
            "FN:John Doe\r\n" +
            "ORG:ACME\\, Inc.\r\n" +
            "TEL:+20 123 456 789\r\n" +
            "EMAIL:john@example.com\r\n" +
            "URL:https://example.com\r\n" +
            "ADR:;;1 Main St\\; Apt 2;Cairo;Cairo;11511;Egypt\r\n" +
            "END:VCARD";

        Assert.Equal(expected, payload.ToContent());
    }

    [Fact]
    public void VCardPayload_ArabicNames_RoundTrip()
    {
        var payload = new VCardPayload("محمد", "عبدالله", Organization: "شركة النور");
        var content = payload.ToContent();

        Assert.Contains("N:عبدالله;محمد;;;", content);
        Assert.Contains("FN:محمد عبدالله", content);
        Assert.Contains("ORG:شركة النور", content);
        Assert.Equal(content, ReadBack(content));
    }

    [Fact]
    public void VCardPayload_EscapesNewlines()
    {
        var content = new VCardPayload("John", "Doe", Organization: "Line1\nLine2").ToContent();

        Assert.Contains("ORG:Line1\\nLine2", content);
    }

    [Fact]
    public void VCardPayload_MissingName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new VCardPayload("", " ").ToContent());
    }

    [Fact]
    public void AllPayloadTypes_GenerateAndReadBackExactly()
    {
        var payloads = new IQrPayload[]
        {
            new TextPayload("Plain text with spaces"),
            new UrlPayload("example.com/path"),
            new WifiPayload("شبكة;البيت", "p:a,ss", WifiSecurity.Wpa, Hidden: true),
            new EmailPayload("a@example.com", "مرحبا بالعالم", "Line1 & more"),
            new PhonePayload("+20 123 456 789"),
            new SmsPayload("+20 123 456 789", "مرحبا"),
            new GeoPayload(30.0444, 31.2357),
            new VCardPayload("محمد", "عبدالله", Organization: "شركة النور")
        };

        foreach (var payload in payloads)
        {
            var content = payload.ToContent();
            Assert.Equal(content, ReadBack(content));
        }
    }

    private static string ReadBack(string content)
    {
        var png = Generator.GeneratePng(new QrOptions(content, PixelsPerModule: 8));
        return Assert.Single(Reader.Read(png)).Text;
    }
}
