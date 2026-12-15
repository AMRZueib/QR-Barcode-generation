using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Core.Payloads;

namespace QrTool.Avalonia.Tests;

public sealed class PayloadBuilderTests
{
    [Fact]
    public void Text_IsTrimmed()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Text,
            Text: "  hello  "));

        Assert.IsType<TextPayload>(payload);
        Assert.Equal("hello", payload.ToContent());
    }

    [Fact]
    public void Url_AddsHttpsScheme()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Url,
            Url: "example.com/page"));

        Assert.Equal("https://example.com/page", payload.ToContent());
    }

    [Fact]
    public void Url_RejectsUnsupportedScheme()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Url,
            Url: "ftp://example.com"));

        Assert.Throws<ArgumentException>(() => payload.ToContent());
    }

    [Fact]
    public void Wifi_EscapesFieldsAndKeepsSecurity()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Wifi,
            Ssid: "Cafe;Guest",
            WifiPassword: "pass,word",
            WifiSecurity: WifiSecurityChoice.Wpa,
            WifiHidden: true));

        Assert.Equal(
            "WIFI:T:WPA;S:Cafe\\;Guest;P:pass\\,word;H:true;;",
            payload.ToContent());
    }

    [Fact]
    public void Wifi_NoPassUsesNopass()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Wifi,
            Ssid: "Open",
            WifiSecurity: WifiSecurityChoice.NoPass));

        Assert.Equal("WIFI:T:nopass;S:Open;P:;H:false;;", payload.ToContent());
    }

    [Fact]
    public void Email_RejectsInvalidAddress()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Email,
            EmailAddress: "not-an-email"));

        Assert.Throws<ArgumentException>(() => payload.ToContent());
    }

    [Fact]
    public void Email_EncodesSubjectAndBody()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Email,
            EmailAddress: "hello@example.com",
            EmailSubject: "Hi there",
            EmailBody: "Line 1\nLine 2"));

        Assert.Equal(
            "mailto:hello@example.com?subject=Hi%20there&body=Line%201%0ALine%202",
            payload.ToContent());
    }

    [Fact]
    public void Phone_RemovesSpaces()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Phone,
            Phone: "+966 55 123 4567"));

        Assert.Equal("tel:+966551234567", payload.ToContent());
    }

    [Fact]
    public void Sms_UsesSmstoFormat()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Sms,
            SmsNumber: "+966 55 123 4567",
            SmsMessage: "Hello"));

        Assert.Equal("SMSTO:+966551234567:Hello", payload.ToContent());
    }

    [Fact]
    public void Geo_UsesInvariantCoordinates()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.Geo,
            Latitude: "24.7136",
            Longitude: "46.6753"));

        Assert.Equal("geo:24.7136,46.6753", payload.ToContent());
    }

    [Fact]
    public void Geo_RejectsNonNumericInput()
    {
        var input = new PayloadInput(
            GeneratorContentKind.Geo,
            Latitude: "north",
            Longitude: "east");

        Assert.Throws<ArgumentException>(() => PayloadBuilder.Build(input));
    }

    [Fact]
    public void VCard_RequiresAName()
    {
        var input = new PayloadInput(
            GeneratorContentKind.VCard,
            Organization: "Example Org");

        Assert.Throws<ArgumentException>(() => PayloadBuilder.Build(input));
    }

    [Fact]
    public void VCard_BuildsCrLfCardWithAddress()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.VCard,
            FirstName: "Ahmed",
            LastName: "Zueib",
            Organization: "Example Org",
            VCardPhone: "+966551234567",
            VCardEmail: "ahmed@example.com",
            VCardUrl: "https://example.com",
            Street: "King Fahd Road",
            City: "Riyadh",
            Region: "Riyadh",
            PostalCode: "12345",
            Country: "Saudi Arabia"));

        var content = payload.ToContent();

        Assert.StartsWith("BEGIN:VCARD\r\nVERSION:3.0\r\n", content);
        Assert.Contains("N:Zueib;Ahmed;;;", content);
        Assert.Contains("FN:Ahmed Zueib", content);
        Assert.Contains("ORG:Example Org", content);
        Assert.Contains("ADR:;;King Fahd Road;Riyadh;Riyadh;12345;Saudi Arabia", content);
        Assert.EndsWith("END:VCARD", content);
    }

    [Fact]
    public void VCard_OmitsEmptyAddress()
    {
        var payload = PayloadBuilder.Build(new PayloadInput(
            GeneratorContentKind.VCard,
            FirstName: "Ahmed"));

        Assert.DoesNotContain("ADR:", payload.ToContent());
    }

    [Theory]
    [InlineData(GeneratorContentKind.Text, " ")]
    [InlineData(GeneratorContentKind.Url, "")]
    [InlineData(GeneratorContentKind.Wifi, "")]
    [InlineData(GeneratorContentKind.Email, "")]
    [InlineData(GeneratorContentKind.Phone, "")]
    [InlineData(GeneratorContentKind.Sms, "")]
    [InlineData(GeneratorContentKind.Geo, "")]
    [InlineData(GeneratorContentKind.VCard, "")]
    public void HasAnyInput_FalseForEmptyFields(GeneratorContentKind kind, string value)
    {
        var input = new PayloadInput(kind, Text: value);

        Assert.False(PayloadBuilder.HasAnyInput(input));
    }

    [Fact]
    public void HasAnyInput_TrueForVCardAddressOnly()
    {
        var input = new PayloadInput(
            GeneratorContentKind.VCard,
            City: "Riyadh");

        Assert.True(PayloadBuilder.HasAnyInput(input));
    }
}
