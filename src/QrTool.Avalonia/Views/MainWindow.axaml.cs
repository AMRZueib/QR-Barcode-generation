using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using QrTool.Avalonia.Services;
using QrTool.Avalonia.ViewModels;
using QrTool.Core;

namespace QrTool.Avalonia.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer previewTimer;
    private MainViewModel? viewModel;
    private Bitmap? clipboardBitmap;
    private bool languageReady;

    public MainWindow()
    {
        InitializeComponent();

        Loc.ApplyDirection(this);
        languageReady = true;
        LanguageCombo.SelectedIndex = Loc.Language == "ar" ? 1 : 0;
        Opened += (_, _) => Loc.ApplyAccessibility(this);

        previewTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(350)
        };
        previewTimer.Tick += PreviewTimer_Tick;

        DataContextChanged += MainWindow_DataContextChanged;
    }

    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        var about = new AboutWindow();
        await about.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        previewTimer.Stop();
        clipboardBitmap?.Dispose();
        clipboardBitmap = null;

        if (viewModel is not null)
        {
            viewModel.PreviewInvalidated -= ViewModel_PreviewInvalidated;
            viewModel.DisposePreviewImages();
        }

        base.OnClosed(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.Enter)
        {
            e.Handled = true;
            viewModel?.GenerateCommand.Execute(null);
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.S)
        {
            e.Handled = true;
            _ = ExportPngAsync();
        }

        base.OnKeyDown(e);
    }

    private void MainWindow_DataContextChanged(object? sender, EventArgs e)
    {
        if (viewModel is not null)
        {
            viewModel.PreviewInvalidated -= ViewModel_PreviewInvalidated;
        }

        viewModel = DataContext as MainViewModel;

        if (viewModel is not null)
        {
            viewModel.PreviewInvalidated += ViewModel_PreviewInvalidated;
        }
    }

    private void ViewModel_PreviewInvalidated(object? sender, EventArgs e)
    {
        previewTimer.Stop();
        previewTimer.Start();
    }

    private void Language_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!languageReady || LanguageCombo.SelectedIndex < 0)
        {
            return;
        }

        var language = LanguageCombo.SelectedIndex == 1 ? "ar" : "en";

        if (language == Loc.Language)
        {
            return;
        }

        Loc.SetLanguage(language);
        AppSettingsStore.SaveLanguage(language);

        if (Application.Current is { } application)
        {
            Loc.ApplyResources(application);
        }

        Loc.ApplyDirection(this);
        viewModel?.RefreshLocalization();
        Loc.ApplyAccessibility(this);
    }

    private void PreviewTimer_Tick(object? sender, EventArgs e)
    {
        previewTimer.Stop();
        viewModel?.RefreshPreview(announce: false);
    }

    private void Ecc_Checked(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null || sender is not RadioButton { IsChecked: true, Tag: string tag })
        {
            return;
        }

        viewModel.ErrorCorrection = tag switch
        {
            "L" => QrErrorCorrection.L,
            "Q" => QrErrorCorrection.Q,
            "H" => QrErrorCorrection.H,
            _ => QrErrorCorrection.M
        };
    }

    private void Foreground_Checked(object? sender, RoutedEventArgs e)
    {
        if (viewModel is not null && sender is RadioButton { IsChecked: true, Tag: string tag })
        {
            viewModel.SetForegroundPreset(tag);
        }
    }

    private void Background_Checked(object? sender, RoutedEventArgs e)
    {
        if (viewModel is not null && sender is RadioButton { IsChecked: true, Tag: string tag })
        {
            viewModel.SetBackgroundPreset(tag);
        }
    }

    private async void ForegroundColor_Click(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null)
        {
            return;
        }

        var dialog = new ColorPickerWindow(UiHelpers.FromHex(viewModel.ForegroundHex));
        var accepted = await dialog.ShowDialog<bool>(this);

        if (!accepted)
        {
            return;
        }

        viewModel.SetForegroundColor(dialog.Result);
        FgCustom.IsChecked = true;
    }

    private async void BackgroundColor_Click(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null)
        {
            return;
        }

        var dialog = new ColorPickerWindow(UiHelpers.FromHex(viewModel.BackgroundHex));
        var accepted = await dialog.ShowDialog<bool>(this);

        if (!accepted)
        {
            return;
        }

        viewModel.SetBackgroundColor(dialog.Result);
        BgCustom.IsChecked = true;
    }

    private async void ChooseLogo_Click(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null)
        {
            return;
        }

        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = Loc.T("Logo.FileDialogTitle"),
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType(Loc.T("Common.ImageFilter"))
                    {
                        Patterns = ["*.png", "*.jpg", "*.jpeg", "*.bmp", "*.gif", "*.webp"]
                    }
                ]
            });

            if (files.Count == 0)
            {
                return;
            }

            await using var source = await files[0].OpenReadAsync();
            using var buffer = new MemoryStream();
            await source.CopyToAsync(buffer);
            viewModel.SetLogo(buffer.ToArray());
        }
        catch (Exception ex)
        {
            viewModel.ReportError(Loc.T("Error.LoadLogoPrefix") + UiHelpers.FriendlyMessage(ex));
        }
    }

    private void RemoveLogo_Click(object? sender, RoutedEventArgs e) => viewModel?.RemoveLogo();

    private async void ExportPng_Click(object? sender, RoutedEventArgs e) =>
        await ExportPngAsync();

    private async Task ExportPngAsync()
    {
        if (viewModel is null || !viewModel.TryPrepareExport(out var suggestedName))
        {
            return;
        }

        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = Loc.T("SavePngTitle"),
                SuggestedFileName = suggestedName + ".png",
                DefaultExtension = "png",
                FileTypeChoices =
                [
                    new FilePickerFileType(Loc.T("Common.PngImage")) { Patterns = ["*.png"] }
                ]
            });

            if (file is null)
            {
                viewModel.Status = Loc.T("Common.SaveCancelled");
                viewModel.IsStatusWarning = false;
                return;
            }

            viewModel.ExportPng(file.Path.LocalPath);
        }
        catch (Exception ex)
        {
            viewModel.ReportError(Loc.T("Error.SavePngPrefix") + UiHelpers.FriendlyMessage(ex));
        }
    }

    private async void ExportSvg_Click(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null || !viewModel.TryPrepareExport(out var suggestedName))
        {
            return;
        }

        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = Loc.T("SaveSvgTitle"),
                SuggestedFileName = suggestedName + ".svg",
                DefaultExtension = "svg",
                FileTypeChoices =
                [
                    new FilePickerFileType(Loc.T("Common.SvgImage")) { Patterns = ["*.svg"] }
                ]
            });

            if (file is null)
            {
                viewModel.Status = Loc.T("Common.SaveCancelled");
                viewModel.IsStatusWarning = false;
                return;
            }

            viewModel.ExportSvg(file.Path.LocalPath);
        }
        catch (Exception ex)
        {
            viewModel.ReportError(Loc.T("Error.SaveSvgPrefix") + UiHelpers.FriendlyMessage(ex));
        }
    }

    private async void CopyImage_Click(object? sender, RoutedEventArgs e)
    {
        if (viewModel is null)
        {
            return;
        }

        try
        {
            var bitmap = viewModel.CreateBitmapForClipboard();

            if (bitmap is null)
            {
                return;
            }

            clipboardBitmap?.Dispose();
            clipboardBitmap = bitmap;

            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

            if (clipboard is null)
            {
                viewModel.ReportError(Loc.T("Error.ClipboardUnavailable"));
                return;
            }

            await clipboard.SetBitmapAsync(bitmap);
        }
        catch (Exception ex)
        {
            viewModel.ReportError(Loc.T("Error.CopyImagePrefix") + UiHelpers.FriendlyMessage(ex));
        }
    }

    private async void OpenReader_Click(object? sender, RoutedEventArgs e)
    {
        var reader = new ReaderWindow
        {
            DataContext = new ReaderViewModel()
        };

        await reader.ShowDialog(this);
    }
}
