using System;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace QrTool.Avalonia.Services;

/// <summary>Persisted user preferences shared with the WinForms app.</summary>
public sealed class AppSettings
{
    public string Language { get; set; } = "en";
}

/// <summary>Loads and saves <c>%AppData%/QrTool/settings.json</c>.</summary>
public static class AppSettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    internal static string? OverrideDirectoryPath { get; set; }

    public static string DirectoryPath =>
        OverrideDirectoryPath ??
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QrTool");

    public static string FilePath => Path.Combine(DirectoryPath, "settings.json");

    public static string LoadLanguage()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath));
                if (settings?.Language is "ar" or "en")
                {
                    return settings.Language;
                }
            }
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Ignore missing or corrupt settings and fall back to the system language.
        }

        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(
            "ar",
            StringComparison.OrdinalIgnoreCase)
            ? "ar"
            : "en";
    }

    public static void SaveLanguage(string language)
    {
        try
        {
            Directory.CreateDirectory(DirectoryPath);
            var json = JsonSerializer.Serialize(
                new AppSettings { Language = language },
                SerializerOptions);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The selected language still applies for this session.
        }
    }
}
