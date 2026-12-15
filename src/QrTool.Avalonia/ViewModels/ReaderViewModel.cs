using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Core;

namespace QrTool.Avalonia.ViewModels;

/// <summary>Reader state for opening, dropping, pasting, and listing decoded QR codes.</summary>
public partial class ReaderViewModel : ViewModelBase
{
    private static readonly HashSet<string> SupportedImageExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".png",
            ".jpg",
            ".jpeg",
            ".bmp",
            ".gif",
            ".webp"
        };

    private readonly QrReader reader = new();

    public ObservableCollection<ReaderResultItem> Results { get; } = [];

    [ObservableProperty]
    public partial Bitmap? Preview { get; set; }

    [ObservableProperty]
    public partial string Status { get; set; } = Loc.T("Reader.Ready");

    [ObservableProperty]
    public partial bool IsStatusWarning { get; set; }

    [ObservableProperty]
    public partial bool HasImage { get; set; }

    [ObservableProperty]
    public partial bool HasResults { get; set; }

    [ObservableProperty]
    public partial string ResultsHeader { get; set; } = Loc.T("Reader.Results");

    public bool HasNoImage => !HasImage;

    public bool HasNoResults => !HasResults;

    public IBrush StatusBrush => IsStatusWarning
        ? new SolidColorBrush(Color.Parse("#A13510"))
        : new SolidColorBrush(Color.Parse("#006D62"));

    public static bool IsSupportedImageFile(string path) =>
        SupportedImageExtensions.Contains(Path.GetExtension(path));

    public void LoadImageFile(string path)
    {
        if (!IsSupportedImageFile(path))
        {
            SetStatus(Loc.T("Reader.UnsupportedFormat"), isWarning: true);
            return;
        }

        try
        {
            LoadImageBytes(File.ReadAllBytes(path), Path.GetFileName(path));
        }
        catch (Exception ex)
        {
            SetStatus(Loc.T("Error.OpenImagePrefix") + UiHelpers.FriendlyMessage(ex), isWarning: true);
        }
    }

    public void LoadImageBytes(byte[] imageBytes, string sourceLabel)
    {
        try
        {
            var results = reader.Read(imageBytes);

            SetPreview(imageBytes);
            Results.Clear();

            foreach (var result in results)
            {
                Results.Add(new ReaderResultItem(result.Text, result.Format));
            }

            HasResults = Results.Count > 0;
            ResultsHeader = HasResults
                ? Loc.Format("Reader.ResultsCount", Results.Count)
                : Loc.T("Reader.Results");
            SetStatus(
                results.Count == 0
                    ? Loc.Format("Reader.NoQrFound", sourceLabel)
                    : Loc.Format("Reader.CodesRead", results.Count, sourceLabel),
                isWarning: results.Count == 0);
        }
        catch (ArgumentException)
        {
            SetStatus(Loc.T("Reader.InvalidImage"), isWarning: true);
        }
        catch (Exception ex)
        {
            SetStatus(Loc.T("Error.ReadImagePrefix") + UiHelpers.FriendlyMessage(ex), isWarning: true);
        }
    }

    public void Clear()
    {
        var previous = Preview;
        Preview = null;
        previous?.Dispose();

        Results.Clear();
        HasImage = false;
        HasResults = false;
        ResultsHeader = Loc.T("Reader.Results");
        SetStatus(Loc.T("Reader.Ready"));
    }

    public void ReportError(string message) => SetStatus(message, isWarning: true);

    public void SetStatus(string message, bool isWarning = false)
    {
        Status = message;
        IsStatusWarning = isWarning;
    }

    public void Dispose()
    {
        var previous = Preview;
        Preview = null;
        previous?.Dispose();
    }

    partial void OnHasImageChanged(bool value) => OnPropertyChanged(nameof(HasNoImage));

    partial void OnHasResultsChanged(bool value) => OnPropertyChanged(nameof(HasNoResults));

    partial void OnIsStatusWarningChanged(bool value) => OnPropertyChanged(nameof(StatusBrush));

    private void SetPreview(byte[] imageBytes)
    {
        Bitmap? bitmap = null;

        try
        {
            using var stream = new MemoryStream(imageBytes);
            bitmap = new Bitmap(stream);
        }
        catch (Exception)
        {
            // Some decodable formats have no Avalonia preview; the results are still valid.
        }

        var previous = Preview;
        Preview = bitmap;
        previous?.Dispose();
        HasImage = bitmap is not null;
    }
}
