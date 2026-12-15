using CommunityToolkit.Mvvm.ComponentModel;
using QrTool.Avalonia.Services;

namespace QrTool.Avalonia.Models;

/// <summary>
/// A combo-box choice whose visible label is re-read from resources when the language changes.
/// Keeping the same item instances preserves the selected index during a live switch.
/// </summary>
public sealed class LocalizedOption : ObservableObject
{
    private readonly string resourceKey;
    private string label;

    public LocalizedOption(string resourceKey)
    {
        this.resourceKey = resourceKey;
        label = Loc.T(resourceKey);
    }

    public string Label
    {
        get => label;
        private set => SetProperty(ref label, value);
    }

    public void Refresh() => Label = Loc.T(resourceKey);
}
