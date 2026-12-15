using System;
using System.Globalization;
using QrTool.Avalonia.Models;
using QrTool.Core.Payloads;

namespace QrTool.Avalonia.Services;

/// <summary>
/// Builds Core payloads from the generator's raw fields. This mirrors the WinForms
/// <c>ContentEditor</c> rules so both front ends produce identical content.
/// </summary>
public static class PayloadBuilder
{
    public static IQrPayload Build(PayloadInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input.Kind switch
        {
            GeneratorContentKind.Text => new TextPayload(input.Text.Trim()),

            GeneratorContentKind.Url => new UrlPayload(input.Url),

            GeneratorContentKind.Wifi => new WifiPayload(
                input.Ssid.Trim(),
                input.WifiPassword,
                input.WifiSecurity switch
                {
                    WifiSecurityChoice.Wpa => WifiSecurity.Wpa,
                    WifiSecurityChoice.Wep => WifiSecurity.Wep,
                    WifiSecurityChoice.NoPass => WifiSecurity.NoPass,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(input), input.WifiSecurity, "Unknown Wi-Fi security type.")
                },
                input.WifiHidden),

            GeneratorContentKind.Email => new EmailPayload(
                input.EmailAddress.Trim(),
                input.EmailSubject,
                input.EmailBody),

            GeneratorContentKind.Phone => new PhonePayload(input.Phone),

            GeneratorContentKind.Sms => new SmsPayload(input.SmsNumber, input.SmsMessage),

            GeneratorContentKind.Geo => BuildGeo(input),

            GeneratorContentKind.VCard => BuildVCard(input),

            _ => throw new ArgumentOutOfRangeException(
                nameof(input), input.Kind, "Unknown content type.")
        };
    }

    /// <summary>True when the active content type has any non-whitespace input.</summary>
    public static bool HasAnyInput(PayloadInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input.Kind switch
        {
            GeneratorContentKind.Text => !string.IsNullOrWhiteSpace(input.Text),
            GeneratorContentKind.Url => !string.IsNullOrWhiteSpace(input.Url),
            GeneratorContentKind.Wifi =>
                !string.IsNullOrWhiteSpace(input.Ssid) ||
                !string.IsNullOrWhiteSpace(input.WifiPassword),
            GeneratorContentKind.Email =>
                !string.IsNullOrWhiteSpace(input.EmailAddress) ||
                !string.IsNullOrWhiteSpace(input.EmailSubject) ||
                !string.IsNullOrWhiteSpace(input.EmailBody),
            GeneratorContentKind.Phone => !string.IsNullOrWhiteSpace(input.Phone),
            GeneratorContentKind.Sms =>
                !string.IsNullOrWhiteSpace(input.SmsNumber) ||
                !string.IsNullOrWhiteSpace(input.SmsMessage),
            GeneratorContentKind.Geo =>
                !string.IsNullOrWhiteSpace(input.Latitude) ||
                !string.IsNullOrWhiteSpace(input.Longitude),
            GeneratorContentKind.VCard =>
                !string.IsNullOrWhiteSpace(input.FirstName) ||
                !string.IsNullOrWhiteSpace(input.LastName) ||
                !string.IsNullOrWhiteSpace(input.Organization) ||
                !string.IsNullOrWhiteSpace(input.VCardPhone) ||
                !string.IsNullOrWhiteSpace(input.VCardEmail) ||
                !string.IsNullOrWhiteSpace(input.VCardUrl) ||
                HasAddress(input),
            _ => false
        };
    }

    /// <summary>The message shown when the active content type is empty.</summary>
    public static string RequiredMessage(GeneratorContentKind kind) => kind switch
    {
        GeneratorContentKind.Text => Loc.T("Validation.RequiredText"),
        GeneratorContentKind.Url => Loc.T("Validation.RequiredUrl"),
        GeneratorContentKind.Wifi => Loc.T("Validation.RequiredWifi"),
        GeneratorContentKind.Email => Loc.T("Validation.RequiredEmail"),
        GeneratorContentKind.Phone => Loc.T("Validation.RequiredPhone"),
        GeneratorContentKind.Sms => Loc.T("Validation.RequiredSms"),
        GeneratorContentKind.Geo => Loc.T("Validation.RequiredGeo"),
        GeneratorContentKind.VCard => Loc.T("Validation.RequiredVCard"),
        _ => Loc.T("Validation.RequiredDefault")
    };

    /// <summary>The message shown when the active content fails Core validation.</summary>
    public static string InvalidMessage(GeneratorContentKind kind) => kind switch
    {
        GeneratorContentKind.Text => Loc.T("Validation.InvalidText"),
        GeneratorContentKind.Url => Loc.T("Validation.InvalidUrl"),
        GeneratorContentKind.Wifi => Loc.T("Validation.InvalidWifi"),
        GeneratorContentKind.Email => Loc.T("Validation.InvalidEmail"),
        GeneratorContentKind.Phone => Loc.T("Validation.InvalidPhone"),
        GeneratorContentKind.Sms => Loc.T("Validation.InvalidSms"),
        GeneratorContentKind.Geo => Loc.T("Validation.InvalidGeo"),
        GeneratorContentKind.VCard => Loc.T("Validation.InvalidVCard"),
        _ => Loc.T("Validation.InvalidData")
    };

    private static GeoPayload BuildGeo(PayloadInput input)
    {
        if (!double.TryParse(
                input.Latitude.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var latitude) ||
            !double.TryParse(
                input.Longitude.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var longitude))
        {
            throw new ArgumentException("Latitude and longitude must be numbers.");
        }

        return new GeoPayload(latitude, longitude);
    }

    private static VCardPayload BuildVCard(PayloadInput input)
    {
        var firstName = input.FirstName.Trim();
        var lastName = input.LastName.Trim();

        if (firstName.Length == 0 && lastName.Length == 0)
        {
            throw new ArgumentException("A vCard needs at least a first name or a last name.");
        }

        return new VCardPayload(
            firstName,
            lastName,
            EmptyToNull(input.Organization),
            EmptyToNull(input.VCardPhone),
            EmptyToNull(input.VCardEmail),
            EmptyToNull(input.VCardUrl),
            HasAddress(input)
                ? new VCardAddress(
                    input.Street.Trim(),
                    input.City.Trim(),
                    input.Region.Trim(),
                    input.PostalCode.Trim(),
                    input.Country.Trim())
                : null);
    }

    private static bool HasAddress(PayloadInput input) =>
        !string.IsNullOrWhiteSpace(input.Street) ||
        !string.IsNullOrWhiteSpace(input.City) ||
        !string.IsNullOrWhiteSpace(input.Region) ||
        !string.IsNullOrWhiteSpace(input.PostalCode) ||
        !string.IsNullOrWhiteSpace(input.Country);

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
