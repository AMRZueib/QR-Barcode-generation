using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using QrTool.Avalonia.Services;

namespace QrTool.Avalonia.Views;

public partial class AboutWindow : Window
{
    private readonly Bitmap logo;

    public AboutWindow()
    {
        InitializeComponent();
        Loc.ApplyDirection(this);
        VersionLabel.Text = "QR Tool  " + AuthorProfile.Version;
        Profile.Content = AuthorProfile.Caption;
        using var source = AuthorProfile.OpenLogo();
        logo = Bitmap.DecodeToWidth(source, 336);
        Logo.Source = logo;
    }

    private void Profile_Click(object? sender, RoutedEventArgs e)
    {
        if (AuthorProfile.TryOpen()) return;
        Fallback.Text = Loc.T("About.Error") + Environment.NewLine + AuthorProfile.Url;
        Fallback.IsVisible = true;
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();

    protected override void OnClosed(EventArgs e)
    {
        logo.Dispose();
        base.OnClosed(e);
    }
}
