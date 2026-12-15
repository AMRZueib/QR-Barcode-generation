using System.Xml.Linq;
using SkiaSharp;

namespace QrTool.Core.Tests;

public sealed class QrSvgExportTests
{
    private static readonly QrSvgExporter Exporter = new();

    [Fact]
    public void ExportSvg_ReturnsValidXmlDocument()
    {
        // Act
        var svg = Exporter.Export(new QrOptions("SVG export validity"));

        // Assert
        var document = XDocument.Parse(svg);
        Assert.Equal("svg", document.Root!.Name.LocalName);
        Assert.Equal("http://www.w3.org/2000/svg", document.Root.Name.NamespaceName);
        Assert.Contains("<path", svg, StringComparison.Ordinal);
    }

    [Fact]
    public void ExportSvg_WithLogo_EmbedsBase64ImageAndStaysValidXml()
    {
        // Arrange
        var options = new QrOptions(
            "SVG logo export",
            Logo: new QrLogoOptions(CreateLogoPng(), 18));

        // Act
        var svg = Exporter.Export(options);

        // Assert
        Assert.Contains("<image", svg, StringComparison.Ordinal);
        Assert.Contains("data:image/png;base64,", svg, StringComparison.Ordinal);
        var document = XDocument.Parse(svg);
        Assert.Equal("svg", document.Root!.Name.LocalName);
    }

    [Fact]
    public void ExportSvg_ClampsLogoSizeToSafeRange()
    {
        // Arrange: 60% is outside the 10-25% range; the exporter should still succeed.
        var options = new QrOptions(
            "SVG clamped logo",
            Logo: new QrLogoOptions(CreateLogoPng(), 60));

        // Act
        var svg = Exporter.Export(options);

        // Assert
        Assert.Contains("<image", svg, StringComparison.Ordinal);
        XDocument.Parse(svg);
    }

    [Fact]
    public void ExportSvg_NullOptions_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Exporter.Export(null!));
    }

    [Fact]
    public void ExportSvg_EmptyContent_Throws()
    {
        Assert.Throws<ArgumentException>(() => Exporter.Export(new QrOptions(string.Empty)));
    }

    [Fact]
    public void ExportSvg_EmptyLogoBytes_Throws()
    {
        var options = new QrOptions(
            "SVG empty logo",
            Logo: new QrLogoOptions(Array.Empty<byte>(), 18));

        Assert.Throws<ArgumentException>(() => Exporter.Export(options));
    }

    private static byte[] CreateLogoPng()
    {
        using var bitmap = new SKBitmap(80, 40);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            using var paint = new SKPaint { Color = SKColors.DarkRed, IsAntialias = true };
            canvas.DrawOval(new SKRect(2, 2, 78, 38), paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
