using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Avalonia.ViewModels;

namespace QrTool.Avalonia.Views;

public partial class ReaderWindow : Window
{
    public ReaderWindow()
    {
        InitializeComponent();

        Loc.ApplyDirection(this);
        Opened += (_, _) => Loc.ApplyAccessibility(this);

        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DropEvent, OnDrop);
    }

    private ReaderViewModel? ViewModel => DataContext as ReaderViewModel;

    protected override void OnClosed(EventArgs e)
    {
        ViewModel?.Dispose();
        base.OnClosed(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.V)
        {
            e.Handled = true;
            _ = PasteImageAsync();
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.O)
        {
            e.Handled = true;
            _ = OpenImageAsync();
        }
        else if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }

        base.OnKeyDown(e);
    }

    private async void OpenImage_Click(object? sender, RoutedEventArgs e) =>
        await OpenImageAsync();

    private async Task OpenImageAsync()
    {
        if (ViewModel is null)
        {
            return;
        }

        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = Loc.T("Reader.OpenTitle"),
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

            ViewModel.LoadImageFile(files[0].Path.LocalPath);
        }
        catch (Exception ex)
        {
            ViewModel.ReportError(Loc.T("Error.OpenImagePrefix") + UiHelpers.FriendlyMessage(ex));
        }
    }

    private async void PasteImage_Click(object? sender, RoutedEventArgs e) =>
        await PasteImageAsync();

    private async Task PasteImageAsync()
    {
        if (ViewModel is null)
        {
            return;
        }

        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

            if (clipboard is null)
            {
                ViewModel.SetStatus(Loc.T("Error.ClipboardUnavailable"), isWarning: true);
                return;
            }

            var bitmap = await clipboard.TryGetBitmapAsync();

            if (bitmap is null)
            {
                ViewModel.SetStatus(Loc.T("Reader.ClipboardNoImage"), isWarning: true);
                return;
            }

            using (bitmap)
            {
                using var stream = new MemoryStream();
                bitmap.Save(stream, PngBitmapEncoderOptions.Default);
                ViewModel.LoadImageBytes(stream.ToArray(), Loc.T("Reader.ClipboardSource"));
            }
        }
        catch (Exception ex)
        {
            ViewModel.SetStatus(
                Loc.T("Error.PasteImagePrefix") + UiHelpers.FriendlyMessage(ex),
                isWarning: true);
        }
    }

    private void Clear_Click(object? sender, RoutedEventArgs e) => ViewModel?.Clear();

    private async void CopyText_Click(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is null ||
            sender is not Button { DataContext: ReaderResultItem item })
        {
            return;
        }

        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

            if (clipboard is null)
            {
                ViewModel.SetStatus(Loc.T("Error.ClipboardUnavailable"), isWarning: true);
                return;
            }

            await clipboard.SetTextAsync(item.Text);
            ViewModel.SetStatus(Loc.T("Reader.TextCopied"));
        }
        catch (Exception ex)
        {
            ViewModel.SetStatus(
                Loc.T("Reader.CopyFailedPrefix") + UiHelpers.FriendlyMessage(ex),
                isWarning: true);
        }
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.TryGetFiles() is { Length: > 0 }
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private async void OnDrop(object? sender, DragEventArgs e)
    {
        if (ViewModel is null)
        {
            return;
        }

        var files = e.DataTransfer.TryGetFiles();

        if (files is null || files.Length == 0)
        {
            ViewModel.SetStatus(Loc.T("Reader.NoFileInDrop"), isWarning: true);
            return;
        }

        var file = files
            .OfType<IStorageFile>()
            .FirstOrDefault(item => ReaderViewModel.IsSupportedImageFile(item.Name));

        if (file is null)
        {
            ViewModel.SetStatus(Loc.T("Reader.UnsupportedDrop"), isWarning: true);
            return;
        }

        try
        {
            await using var source = await file.OpenReadAsync();
            using var buffer = new MemoryStream();
            await source.CopyToAsync(buffer);
            ViewModel.LoadImageBytes(buffer.ToArray(), file.Name);
        }
        catch (Exception ex)
        {
            ViewModel.SetStatus(
                Loc.T("Error.OpenImagePrefix") + UiHelpers.FriendlyMessage(ex),
                isWarning: true);
        }
    }
}
