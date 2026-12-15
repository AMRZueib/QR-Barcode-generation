using System.Collections;
using System.Globalization;
using System.IO;
using System.Resources;
using Avalonia.Media;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Avalonia.ViewModels;

namespace QrTool.Avalonia.Tests;

public sealed class LocTests : IDisposable
{
    private static readonly ResourceManager Manager =
        new("QrTool.Avalonia.Resources.Strings", typeof(Loc).Assembly);

    public LocTests() => Loc.SetLanguage("en");

    public void Dispose() => Loc.SetLanguage("en");

    [Fact]
    public void EnglishAndArabicResourcesHaveTheSameKeys()
    {
        var english = ReadKeys("en");
        var arabic = ReadKeys("ar");

        Assert.Equal(english, arabic);
        Assert.True(english.Count > 80);
    }

    [Fact]
    public void EveryResourceHasANonEmptyValue()
    {
        foreach (var language in new[] { "en", "ar" })
        {
            var resourceSet = Manager.GetResourceSet(
                CultureInfo.GetCultureInfo(language),
                createIfNotExists: true,
                tryParents: true);

            Assert.NotNull(resourceSet);

            foreach (DictionaryEntry entry in resourceSet!)
            {
                Assert.False(string.IsNullOrWhiteSpace(entry.Value as string));
            }
        }
    }

    [Fact]
    public void SetLanguage_Arabic_SwitchesTextAndDirection()
    {
        Loc.SetLanguage("ar");

        Assert.True(Loc.IsRightToLeft);
        Assert.Equal(FlowDirection.RightToLeft, Loc.FlowDirection);
        Assert.Equal("إغلاق", Loc.T("Common.Close"));
        Assert.Equal("النتائج (2)", Loc.Format("Reader.ResultsCount", 2));
    }

    [Fact]
    public void SetLanguage_Unknown_FallsBackToEnglish()
    {
        Loc.SetLanguage("fr");

        Assert.Equal("en", Loc.Language);
        Assert.Equal("Close", Loc.T("Common.Close"));
        Assert.Equal(FlowDirection.LeftToRight, Loc.FlowDirection);
    }

    [Fact]
    public void PayloadMessagesFollowTheSelectedLanguage()
    {
        Loc.SetLanguage("ar");

        Assert.Equal(
            "أدخل النص المراد ترميزه.",
            PayloadBuilder.RequiredMessage(GeneratorContentKind.Text));

        Loc.SetLanguage("en");

        Assert.Equal(
            "Enter the text to encode.",
            PayloadBuilder.RequiredMessage(GeneratorContentKind.Text));
    }

    [Fact]
    public void FriendlyMessageIsLocalized()
    {
        Loc.SetLanguage("ar");

        Assert.Equal(
            "لم يتم العثور على الملف المحدد.",
            UiHelpers.FriendlyMessage(new FileNotFoundException()));
    }

    [Fact]
    public void MainViewModel_RefreshesLabelsWithoutChangingSelection()
    {
        Loc.SetLanguage("en");
        var viewModel = new MainViewModel();
        viewModel.SelectedKindIndex = 2;
        viewModel.WifiSecurityIndex = 1;

        try
        {
            Assert.Equal("Text", viewModel.ContentTypeOptions[0].Label);
            Assert.Equal("None", viewModel.WifiSecurityOptions[2].Label);

            Loc.SetLanguage("ar");
            viewModel.RefreshLocalization();

            Assert.Equal("نص", viewModel.ContentTypeOptions[0].Label);
            Assert.Equal("بدون", viewModel.WifiSecurityOptions[2].Label);
            Assert.Equal(2, viewModel.SelectedKindIndex);
            Assert.Equal(1, viewModel.WifiSecurityIndex);
            Assert.Equal("جاهز.", viewModel.Status);
        }
        finally
        {
            viewModel.DisposePreviewImages();
            Loc.SetLanguage("en");
        }
    }

    [Fact]
    public void SettingsStore_SavesAndLoadsLanguage()
    {
        var directory = CreateSettingsDirectory();
        AppSettingsStore.OverrideDirectoryPath = directory;

        try
        {
            AppSettingsStore.SaveLanguage("ar");

            Assert.Equal("ar", AppSettingsStore.LoadLanguage());
            Assert.True(File.Exists(Path.Combine(directory, "settings.json")));

            AppSettingsStore.SaveLanguage("en");

            Assert.Equal("en", AppSettingsStore.LoadLanguage());
        }
        finally
        {
            DeleteSettingsDirectory(directory);
        }
    }

    [Fact]
    public void SettingsStore_CorruptOrUnknownLanguage_FallsBackToSystemLanguage()
    {
        var directory = CreateSettingsDirectory();
        AppSettingsStore.OverrideDirectoryPath = directory;
        var expected = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar"
            ? "ar"
            : "en";

        try
        {
            File.WriteAllText(Path.Combine(directory, "settings.json"), "{ not json");

            Assert.Equal(expected, AppSettingsStore.LoadLanguage());

            File.WriteAllText(
                Path.Combine(directory, "settings.json"),
                "{\"Language\":\"fr\"}");

            Assert.Equal(expected, AppSettingsStore.LoadLanguage());
        }
        finally
        {
            DeleteSettingsDirectory(directory);
        }
    }

    private static string CreateSettingsDirectory()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            "qrtool-settings-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static void DeleteSettingsDirectory(string directory)
    {
        AppSettingsStore.OverrideDirectoryPath = null;

        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static HashSet<string> ReadKeys(string language)
    {
        var resourceSet = Manager.GetResourceSet(
            CultureInfo.GetCultureInfo(language),
            createIfNotExists: true,
            tryParents: true);

        Assert.NotNull(resourceSet);

        var keys = new HashSet<string>(StringComparer.Ordinal);

        foreach (DictionaryEntry entry in resourceSet!)
        {
            if (entry.Key is string key)
            {
                keys.Add(key);
            }
        }

        return keys;
    }
}
