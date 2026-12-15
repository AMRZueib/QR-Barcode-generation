namespace QrTool.Avalonia.Models;

/// <summary>One decoded QR code shown in the reader result list.</summary>
public sealed class ReaderResultItem
{
    public ReaderResultItem(string text, string format)
    {
        Text = text;
        Format = format;
    }

    public string Text { get; }

    public string Format { get; }
}
