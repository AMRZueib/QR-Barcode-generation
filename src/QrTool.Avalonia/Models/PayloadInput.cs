namespace QrTool.Avalonia.Models;

/// <summary>
/// Raw text entered in the generator. Converted to an <see cref="QrTool.Core.Payloads.IQrPayload"/>
/// by <see cref="Services.PayloadBuilder"/>.
/// </summary>
public sealed record PayloadInput(
    GeneratorContentKind Kind,
    string Text = "",
    string Url = "",
    string Ssid = "",
    string WifiPassword = "",
    WifiSecurityChoice WifiSecurity = WifiSecurityChoice.Wpa,
    bool WifiHidden = false,
    string EmailAddress = "",
    string EmailSubject = "",
    string EmailBody = "",
    string Phone = "",
    string SmsNumber = "",
    string SmsMessage = "",
    string Latitude = "",
    string Longitude = "",
    string FirstName = "",
    string LastName = "",
    string Organization = "",
    string VCardPhone = "",
    string VCardEmail = "",
    string VCardUrl = "",
    string Street = "",
    string City = "",
    string Region = "",
    string PostalCode = "",
    string Country = "");
