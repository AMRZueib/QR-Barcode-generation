using System.Xml.Linq;

namespace QrTool.Core.Tests;

public sealed class ResourceParityTests
{
    [Fact]
    public void EnglishAndArabicResources_HaveIdenticalKeySets()
    {
        var english = LoadResource(Path.Combine("src", "QrTool.WinForms", "Resources", "Strings.resx"));
        var arabic = LoadResource(Path.Combine("src", "QrTool.WinForms", "Resources", "Strings.ar.resx"));

        Assert.Equal(english.Keys.OrderBy(key => key), arabic.Keys.OrderBy(key => key));
    }

    [Fact]
    public void Resources_HaveNoEmptyValuesOrDuplicateKeys()
    {
        foreach (var language in new[] { "Strings.resx", "Strings.ar.resx" })
        {
            var path = Path.Combine("src", "QrTool.WinForms", "Resources", language);
            var document = XDocument.Load(FindRepositoryFile(path));
            var data = document.Root!
                .Elements("data")
                .Select(element => new
                {
                    Key = element.Attribute("name")!.Value,
                    Value = element.Element("value")?.Value ?? string.Empty
                })
                .ToArray();

            Assert.NotEmpty(data);
            Assert.Equal(data.Length, data.Select(item => item.Key).Distinct().Count());
            Assert.All(data, item => Assert.False(
                string.IsNullOrWhiteSpace(item.Value),
                $"Resource '{item.Key}' in {language} is empty."));
        }
    }

    private static Dictionary<string, string> LoadResource(string relativePath)
    {
        var document = XDocument.Load(FindRepositoryFile(relativePath));
        return document.Root!
            .Elements("data")
            .ToDictionary(
                element => element.Attribute("name")!.Value,
                element => element.Element("value")?.Value ?? string.Empty);
    }

    private static string FindRepositoryFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            if (File.Exists(Path.Combine(directory.FullName, "QrTool.sln")))
            {
                throw new FileNotFoundException(
                    $"Repository file '{relativePath}' was not found next to QrTool.sln.",
                    candidate);
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not locate the repository root while looking for '{relativePath}'.");
    }
}
