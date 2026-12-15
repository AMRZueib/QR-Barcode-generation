namespace QrTool.Core.Payloads;

public enum WifiSecurity
{
    Wpa,
    Wep,
    NoPass
}

/// <summary>A Wi-Fi network configuration in the standard WIFI: payload format.</summary>
public sealed record WifiPayload(
    string Ssid,
    string Password = "",
    WifiSecurity Security = WifiSecurity.Wpa,
    bool Hidden = false) : IQrPayload
{
    public string ToContent()
    {
        if (string.IsNullOrEmpty(Ssid))
        {
            throw new ArgumentException("Wi-Fi SSID must not be null or empty.", nameof(Ssid));
        }

        var security = Security switch
        {
            WifiSecurity.Wpa => "WPA",
            WifiSecurity.Wep => "WEP",
            WifiSecurity.NoPass => "nopass",
            _ => throw new ArgumentOutOfRangeException(
                nameof(Security), Security, "Unknown Wi-Fi security type.")
        };

        return $"WIFI:T:{security};S:{PayloadFormatting.EscapeWifi(Ssid)};" +
               $"P:{PayloadFormatting.EscapeWifi(Password)};H:{(Hidden ? "true" : "false")};;";
    }
}
