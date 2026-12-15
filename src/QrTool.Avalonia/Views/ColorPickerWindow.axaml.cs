using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using QrTool.Avalonia.Services;

namespace QrTool.Avalonia.Views;

public partial class ColorPickerWindow : Window
{
    private Color currentColor;
    private bool updating;

    public ColorPickerWindow()
        : this(Colors.Black)
    {
    }

    public ColorPickerWindow(Color initialColor)
    {
        InitializeComponent();

        Loc.ApplyDirection(this);
        Opened += (_, _) => Loc.ApplyAccessibility(this);

        Result = initialColor;
        ApplyColor(initialColor);
    }

    public Color Result { get; private set; }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        HexBox.Focus();
        HexBox.SelectAll();
    }

    private void ApplyColor(Color color)
    {
        updating = true;

        currentColor = Color.FromRgb(color.R, color.G, color.B);
        RedSlider.Value = currentColor.R;
        GreenSlider.Value = currentColor.G;
        BlueSlider.Value = currentColor.B;
        RedValue.Text = currentColor.R.ToString();
        GreenValue.Text = currentColor.G.ToString();
        BlueValue.Text = currentColor.B.ToString();
        HexBox.Text = UiHelpers.ToHex(currentColor);
        PreviewBorder.Background = new SolidColorBrush(currentColor);

        updating = false;
    }

    private void Component_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (updating)
        {
            return;
        }

        ApplyColor(Color.FromRgb(
            (byte)Math.Round(RedSlider.Value),
            (byte)Math.Round(GreenSlider.Value),
            (byte)Math.Round(BlueSlider.Value)));
    }

    private void CommitHex()
    {
        if (updating)
        {
            return;
        }

        if (Color.TryParse(HexBox.Text?.Trim(), out var parsed))
        {
            ApplyColor(parsed);
        }
        else
        {
            HexBox.Text = UiHelpers.ToHex(currentColor);
        }
    }

    private void HexBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            CommitHex();
        }
    }

    private void HexBox_LostFocus(object? sender, RoutedEventArgs e) => CommitHex();

    private void Ok_Click(object? sender, RoutedEventArgs e)
    {
        CommitHex();
        Result = currentColor;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
