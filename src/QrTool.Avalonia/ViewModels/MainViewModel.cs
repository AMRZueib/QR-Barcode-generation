using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Core;
using QrTool.Core.Payloads;

namespace QrTool.Avalonia.ViewModels;

/// <summary>Full generator state and commands for the Avalonia front end.</summary>
public partial class MainViewModel : ViewModelBase
{
    private static readonly HashSet<string> InputPropertyNames = new(StringComparer.Ordinal)
    {
        nameof(SelectedKindIndex),
        nameof(TextContent),
        nameof(Url),
        nameof(WifiSsid),
        nameof(WifiPassword),
        nameof(WifiSecurityIndex),
        nameof(WifiHidden),
        nameof(EmailAddress),
        nameof(EmailSubject),
        nameof(EmailBody),
        nameof(PhoneNumber),
        nameof(SmsNumber),
        nameof(SmsMessage),
        nameof(Latitude),
        nameof(Longitude),
        nameof(FirstName),
        nameof(LastName),
        nameof(Organization),
        nameof(ContactPhone),
        nameof(ContactEmail),
        nameof(ContactUrl),
        nameof(Street),
        nameof(City),
        nameof(Region),
        nameof(PostalCode),
        nameof(Country),
        nameof(ErrorCorrection),
        nameof(QuietZone),
        nameof(LogoSize),
        nameof(IsLogoSelected),
        nameof(ForegroundHex),
        nameof(BackgroundHex)
    };

    private readonly QrGenerator generator = new();
    private readonly QrPngExporter pngExporter = new();
    private readonly QrSvgExporter svgExporter = new();

    private byte[]? logoBytes;
    private byte[]? lastPng;

    /// <summary>Raised whenever an input that can change the QR code changes.</summary>
    public event EventHandler? PreviewInvalidated;

    private static readonly string[] ContentTypeKeys =
    [
        "ContentType.Text",
        "ContentType.Url",
        "ContentType.Wifi",
        "ContentType.Email",
        "ContentType.Phone",
        "ContentType.Sms",
        "ContentType.Geo",
        "ContentType.VCard"
    ];

    private static readonly string[] WifiSecurityKeys =
    [
        "Wifi.SecurityWpa2",
        "Wifi.SecurityWep",
        "Wifi.SecurityNone"
    ];

    public static IReadOnlyList<int> ExportSizes { get; } = [256, 512, 1024, 2048];

    public ObservableCollection<LocalizedOption> ContentTypeOptions { get; }

    public ObservableCollection<LocalizedOption> WifiSecurityOptions { get; }

    [ObservableProperty]
    public partial int SelectedKindIndex { get; set; }

    [ObservableProperty]
    public partial string TextContent { get; set; } = "https://github.com/AMRZueib/QR-Barcode-generation";

    [ObservableProperty]
    public partial string Url { get; set; } = "";

    [ObservableProperty]
    public partial string WifiSsid { get; set; } = "";

    [ObservableProperty]
    public partial string WifiPassword { get; set; } = "";

    [ObservableProperty]
    public partial int WifiSecurityIndex { get; set; }

    [ObservableProperty]
    public partial bool WifiHidden { get; set; }

    [ObservableProperty]
    public partial string EmailAddress { get; set; } = "";

    [ObservableProperty]
    public partial string EmailSubject { get; set; } = "";

    [ObservableProperty]
    public partial string EmailBody { get; set; } = "";

    [ObservableProperty]
    public partial string PhoneNumber { get; set; } = "";

    [ObservableProperty]
    public partial string SmsNumber { get; set; } = "";

    [ObservableProperty]
    public partial string SmsMessage { get; set; } = "";

    [ObservableProperty]
    public partial string Latitude { get; set; } = "";

    [ObservableProperty]
    public partial string Longitude { get; set; } = "";

    [ObservableProperty]
    public partial string FirstName { get; set; } = "";

    [ObservableProperty]
    public partial string LastName { get; set; } = "";

    [ObservableProperty]
    public partial string Organization { get; set; } = "";

    [ObservableProperty]
    public partial string ContactPhone { get; set; } = "";

    [ObservableProperty]
    public partial string ContactEmail { get; set; } = "";

    [ObservableProperty]
    public partial string ContactUrl { get; set; } = "";

    [ObservableProperty]
    public partial string Street { get; set; } = "";

    [ObservableProperty]
    public partial string City { get; set; } = "";

    [ObservableProperty]
    public partial string Region { get; set; } = "";

    [ObservableProperty]
    public partial string PostalCode { get; set; } = "";

    [ObservableProperty]
    public partial string Country { get; set; } = "";

    [ObservableProperty]
    public partial QrErrorCorrection ErrorCorrection { get; set; } = QrErrorCorrection.M;

    [ObservableProperty]
    public partial bool QuietZone { get; set; } = true;

    [ObservableProperty]
    public partial double LogoSize { get; set; } = 18;

    [ObservableProperty]
    public partial int ExportSizeIndex { get; set; } = 2;

    [ObservableProperty]
    public partial bool IsLogoSelected { get; set; }

    [ObservableProperty]
    public partial string Status { get; set; } = Loc.T("Common.Ready");

    [ObservableProperty]
    public partial bool IsStatusWarning { get; set; }

    [ObservableProperty]
    public partial string ValidationMessage { get; set; } = "";

    [ObservableProperty]
    public partial Bitmap? Preview { get; set; }

    [ObservableProperty]
    public partial Bitmap? LogoPreview { get; set; }

    [ObservableProperty]
    public partial string ForegroundHex { get; set; } = "#000000";

    [ObservableProperty]
    public partial string BackgroundHex { get; set; } = "#FFFFFF";

    public MainViewModel()
    {
        ContentTypeOptions = CreateLocalizedOptions(ContentTypeKeys);
        WifiSecurityOptions = CreateLocalizedOptions(WifiSecurityKeys);
        RefreshPreview(announce: false);
    }

    public GeneratorContentKind SelectedKind => (GeneratorContentKind)SelectedKindIndex;

    public bool IsTextKind => SelectedKind == GeneratorContentKind.Text;

    public bool IsUrlKind => SelectedKind == GeneratorContentKind.Url;

    public bool IsWifiKind => SelectedKind == GeneratorContentKind.Wifi;

    public bool IsEmailKind => SelectedKind == GeneratorContentKind.Email;

    public bool IsPhoneKind => SelectedKind == GeneratorContentKind.Phone;

    public bool IsSmsKind => SelectedKind == GeneratorContentKind.Sms;

    public bool IsGeoKind => SelectedKind == GeneratorContentKind.Geo;

    public bool IsVCardKind => SelectedKind == GeneratorContentKind.VCard;

    public bool IsEccEnabled => !IsLogoSelected;

    public string ChooseLogoText =>
        Loc.T(IsLogoSelected ? "Main.ChangeLogo" : "Main.ChooseLogo");

    public string LogoSizeLabel => Loc.Format("Logo.SizeFormat", LogoSize);

    public int ExportSizePixels => ExportSizeIndex switch
    {
        0 => 256,
        1 => 512,
        2 => 1024,
        3 => 2048,
        _ => 1024
    };

    public IBrush ForegroundBrush => new SolidColorBrush(UiHelpers.FromHex(ForegroundHex));

    public IBrush BackgroundBrush => new SolidColorBrush(UiHelpers.FromHex(BackgroundHex));

    public IBrush StatusBrush => IsStatusWarning
        ? new SolidColorBrush(Color.Parse("#A13510"))
        : new SolidColorBrush(Color.Parse("#006D62"));

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName is not null && InputPropertyNames.Contains(e.PropertyName))
        {
            ClearPreview();
            SetStatus(Loc.T("Common.Ready"));
            UpdateValidation();
            PreviewInvalidated?.Invoke(this, EventArgs.Empty);
        }
    }

    partial void OnSelectedKindIndexChanged(int value)
    {
        OnPropertyChanged(nameof(SelectedKind));
        OnPropertyChanged(nameof(IsTextKind));
        OnPropertyChanged(nameof(IsUrlKind));
        OnPropertyChanged(nameof(IsWifiKind));
        OnPropertyChanged(nameof(IsEmailKind));
        OnPropertyChanged(nameof(IsPhoneKind));
        OnPropertyChanged(nameof(IsSmsKind));
        OnPropertyChanged(nameof(IsGeoKind));
        OnPropertyChanged(nameof(IsVCardKind));
    }

    partial void OnIsLogoSelectedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsEccEnabled));
        OnPropertyChanged(nameof(ChooseLogoText));
    }

    partial void OnLogoSizeChanged(double value) => OnPropertyChanged(nameof(LogoSizeLabel));

    partial void OnForegroundHexChanged(string value) => OnPropertyChanged(nameof(ForegroundBrush));

    partial void OnBackgroundHexChanged(string value) => OnPropertyChanged(nameof(BackgroundBrush));

    partial void OnIsStatusWarningChanged(bool value) => OnPropertyChanged(nameof(StatusBrush));

    public void SetForegroundPreset(string preset)
    {
        switch (preset)
        {
            case "black":
                ForegroundHex = "#000000";
                break;
            case "white":
                ForegroundHex = "#FFFFFF";
                break;
        }
    }

    public void SetBackgroundPreset(string preset)
    {
        switch (preset)
        {
            case "white":
                BackgroundHex = "#FFFFFF";
                break;
            case "black":
                BackgroundHex = "#000000";
                break;
        }
    }

    public void SetForegroundColor(Color color) => ForegroundHex = UiHelpers.ToHex(color);

    public void SetBackgroundColor(Color color) => BackgroundHex = UiHelpers.ToHex(color);

    public void SetLogo(byte[] imageBytes)
    {
        ArgumentNullException.ThrowIfNull(imageBytes);

        Bitmap bitmap;

        try
        {
            using var stream = new MemoryStream(imageBytes);
            bitmap = new Bitmap(stream);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new ArgumentException("The selected file is not a valid image.", nameof(imageBytes), ex);
        }

        logoBytes = imageBytes;
        var previous = LogoPreview;
        LogoPreview = bitmap;
        previous?.Dispose();
        if (IsLogoSelected)
        {
            ClearPreview();
            PreviewInvalidated?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            IsLogoSelected = true;
        }

        SetStatus(Loc.T("Status.LogoSelected"));
    }

    public void RemoveLogo()
    {
        logoBytes = null;
        var previous = LogoPreview;
        LogoPreview = null;
        previous?.Dispose();
        IsLogoSelected = false;
        SetStatus(Loc.T("Status.LogoRemoved"));
    }

    [RelayCommand]
    private void Generate() => RefreshPreview(announce: true);

    /// <summary>Regenerates the preview. Returns false when the content is invalid.</summary>
    public bool RefreshPreview(bool announce)
    {
        if (!TryCreateOptions(out var options, requireInput: announce))
        {
            return false;
        }

        try
        {
            var result = generator.Generate(options);
            SetPreview(result.Png);

            if (result.Warning is not null)
            {
                SetStatus(Loc.T("Messages.LogoFallback"), isWarning: true);
            }
            else if (HasLowContrast())
            {
                SetStatus(Loc.T("Status.LowContrast"), isWarning: true);
            }
            else if (announce)
            {
                SetStatus(result.LogoApplied
                    ? Loc.Format("Status.GeneratedWithLogo", result.FinalLogoPercent)
                    : Loc.T("Status.Generated"));
            }
            else if (IsStatusWarning)
            {
                SetStatus(Loc.T("Common.Ready"));
            }

            return true;
        }
        catch (Exception ex)
        {
            SetStatus(Loc.T("Error.GeneratePrefix") + UiHelpers.FriendlyMessage(ex), isWarning: true);
            return false;
        }
    }

    /// <summary>Validates the input and prepares the suggested export file name.</summary>
    public bool TryPrepareExport(out string suggestedFileName)
    {
        suggestedFileName = "qrcode";

        if (!TryBuildPayload(out var payload))
        {
            return false;
        }

        suggestedFileName = UiHelpers.CreateDefaultFileName(payload!.ToContent());
        return true;
    }

    public bool ExportPng(string path)
    {
        if (!TryCreateOptions(out var options))
        {
            return false;
        }

        try
        {
            var size = ExportSizePixels;
            var result = pngExporter.Export(options, size);
            File.WriteAllBytes(path, result.Png);

            if (result.Warning is not null)
            {
                SetStatus(Loc.T("Messages.LogoFallback"), isWarning: true);
            }
            else if (HasLowContrast())
            {
                SetStatus(Loc.T("Status.LowContrast"), isWarning: true);
            }
            else
            {
                SetStatus(Loc.Format("Status.PngSaved", size, Path.GetFileName(path)));
            }

            return true;
        }
        catch (Exception ex)
        {
            SetStatus(Loc.T("Error.SavePngPrefix") + UiHelpers.FriendlyMessage(ex), isWarning: true);
            return false;
        }
    }

    public bool ExportSvg(string path)
    {
        if (!TryCreateOptions(out var options))
        {
            return false;
        }

        try
        {
            var svg = svgExporter.Export(options);
            File.WriteAllText(path, svg, new UTF8Encoding(false));

            if (HasLowContrast())
            {
                SetStatus(Loc.T("Status.LowContrast"), isWarning: true);
            }
            else
            {
                SetStatus(Loc.Format("Status.SvgSaved", Path.GetFileName(path)));
            }

            return true;
        }
        catch (Exception ex)
        {
            SetStatus(Loc.T("Error.SaveSvgPrefix") + UiHelpers.FriendlyMessage(ex), isWarning: true);
            return false;
        }
    }

    /// <summary>Generates a fresh preview bitmap for the clipboard.</summary>
    public Bitmap? CreateBitmapForClipboard()
    {
        if (!RefreshPreview(announce: false))
        {
            return null;
        }

        if (lastPng is null)
        {
            return null;
        }

        SetStatus(Loc.T("Status.ImageCopied"));

        using var stream = new MemoryStream(lastPng);
        return new Bitmap(stream);
    }

    public void DisposePreviewImages()
    {
        ClearPreview();

        var logo = LogoPreview;
        LogoPreview = null;
        logo?.Dispose();
    }

    public void ReportError(string message) => SetStatus(message, isWarning: true);

    private bool TryCreateOptions(out QrOptions options, bool requireInput = true)
    {
        options = null!;

        if (!TryBuildPayload(out var payload, requireInput))
        {
            return false;
        }

        var logo = logoBytes is null
            ? null
            : new QrLogoOptions(
                logoBytes,
                SizePercent: LogoSize,
                Padding: true,
                PaddingColorHex: BackgroundHex);

        options = new QrOptions(
            payload!.ToContent(),
            PixelsPerModule: 25,
            ErrorCorrection: ErrorCorrection,
            DarkColorHex: ForegroundHex,
            LightColorHex: BackgroundHex,
            QuietZone: QuietZone,
            Logo: logo);

        return true;
    }

    private bool TryBuildPayload(out IQrPayload? payload, bool requireInput = true)
    {
        var input = ToPayloadInput();

        if (!PayloadBuilder.HasAnyInput(input))
        {
            payload = null;

            if (requireInput)
            {
                ValidationMessage = "⚠ " + PayloadBuilder.RequiredMessage(SelectedKind);
            }

            return false;
        }

        try
        {
            payload = PayloadBuilder.Build(input);
            _ = payload.ToContent();
            ValidationMessage = "";
            return true;
        }
        catch (ArgumentException)
        {
            payload = null;
            ValidationMessage = "⚠ " + PayloadBuilder.InvalidMessage(SelectedKind);
            return false;
        }
    }

    private void UpdateValidation()
    {
        var input = ToPayloadInput();

        if (!PayloadBuilder.HasAnyInput(input))
        {
            ValidationMessage = "";
            return;
        }

        _ = TryBuildPayload(out _);
    }

    private PayloadInput ToPayloadInput() => new(
        SelectedKind,
        Text: TextContent,
        Url: Url,
        Ssid: WifiSsid,
        WifiPassword: WifiPassword,
        WifiSecurity: WifiSecurityIndex switch
        {
            1 => WifiSecurityChoice.Wep,
            2 => WifiSecurityChoice.NoPass,
            _ => WifiSecurityChoice.Wpa
        },
        WifiHidden: WifiHidden,
        EmailAddress: EmailAddress,
        EmailSubject: EmailSubject,
        EmailBody: EmailBody,
        Phone: PhoneNumber,
        SmsNumber: SmsNumber,
        SmsMessage: SmsMessage,
        Latitude: Latitude,
        Longitude: Longitude,
        FirstName: FirstName,
        LastName: LastName,
        Organization: Organization,
        VCardPhone: ContactPhone,
        VCardEmail: ContactEmail,
        VCardUrl: ContactUrl,
        Street: Street,
        City: City,
        Region: Region,
        PostalCode: PostalCode,
        Country: Country);

    private bool HasLowContrast() =>
        UiHelpers.HasLowContrast(
            UiHelpers.FromHex(ForegroundHex),
            UiHelpers.FromHex(BackgroundHex));

    private void ClearPreview()
    {
        lastPng = null;
        var previous = Preview;
        Preview = null;
        previous?.Dispose();
    }

    private void SetPreview(byte[] png)
    {
        Bitmap bitmap;

        using (var stream = new MemoryStream(png))
        {
            bitmap = new Bitmap(stream);
        }

        lastPng = png;
        var previous = Preview;
        Preview = bitmap;
        previous?.Dispose();
    }

    private void SetStatus(string message, bool isWarning = false)
    {
        Status = message;
        IsStatusWarning = isWarning;
    }

    /// <summary>Refreshes localized labels after a live language change.</summary>
    public void RefreshLocalization()
    {
        foreach (var option in ContentTypeOptions)
        {
            option.Refresh();
        }

        foreach (var option in WifiSecurityOptions)
        {
            option.Refresh();
        }

        OnPropertyChanged(nameof(ChooseLogoText));
        OnPropertyChanged(nameof(LogoSizeLabel));
        UpdateValidation();
        SetStatus(Loc.T("Common.Ready"));
    }

    private static ObservableCollection<LocalizedOption> CreateLocalizedOptions(string[] keys)
    {
        var options = new ObservableCollection<LocalizedOption>();

        foreach (var key in keys)
        {
            options.Add(new LocalizedOption(key));
        }

        return options;
    }
}
