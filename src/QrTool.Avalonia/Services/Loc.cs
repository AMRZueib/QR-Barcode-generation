using System;
using System.Collections;
using System.Globalization;
using System.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace QrTool.Avalonia.Services;

/// <summary>
/// Looks up localized UI strings and applies language direction to Avalonia windows.
/// </summary>
public static class Loc
{
    private static readonly ResourceManager Manager =
        new("QrTool.Avalonia.Resources.Strings", typeof(Loc).Assembly);

    /// <summary>Current UI language: <c>en</c> or <c>ar</c>.</summary>
    public static string Language { get; private set; } = "en";

    public static bool IsRightToLeft => Language == "ar";

    public static FlowDirection FlowDirection =>
        IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    /// <summary>Raised after the language changes so view models can refresh labels.</summary>
    public static event EventHandler? LanguageChanged;

    public static void SetLanguage(string language)
    {
        var normalized = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : "en";

        if (Language == normalized)
        {
            return;
        }

        Language = normalized;
        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    public static string T(string key) =>
        Manager.GetString(key, CultureInfo.GetCultureInfo(Language)) ?? key;

    public static string Format(string key, params object[] args) =>
        string.Format(CultureInfo.InvariantCulture, T(key), args);

    /// <summary>Copies every resource into application resources for DynamicResource lookups.</summary>
    public static void ApplyResources(Application application)
    {
        ArgumentNullException.ThrowIfNull(application);

        var resourceSet = Manager.GetResourceSet(
            CultureInfo.GetCultureInfo(Language),
            createIfNotExists: true,
            tryParents: true);

        if (resourceSet is null)
        {
            return;
        }

        foreach (DictionaryEntry entry in resourceSet)
        {
            if (entry.Key is string key && entry.Value is string value)
            {
                application.Resources[key] = value;
            }
        }
    }

    public static void ApplyDirection(Window window) => window.FlowDirection = FlowDirection;

    /// <summary>
    /// Refreshes the shared help text for interactive controls. Names come from explicit
    /// <c>AutomationProperties.Name</c> values or, for buttons, from their visible content so
    /// they follow a live language change instead of being frozen at startup.
    /// </summary>
    public static void ApplyAccessibility(Visual root)
    {
        ArgumentNullException.ThrowIfNull(root);

        if (root is Control control &&
            control is Button or TextBox or ComboBox or Slider or RadioButton or CheckBox)
        {
            AutomationProperties.SetHelpText(control, T("Accessible.ControlDescription"));
        }

        foreach (var child in root.GetVisualChildren())
        {
            ApplyAccessibility(child);
        }
    }
}
