using SkiaSharp;

namespace QrTool.Core.Tests;

public sealed class QrExportTests
{
    private static readonly QrPngExporter Exporter = new();
    private static readonly QrReader Reader = new();

    [Theory]
    [InlineData(256)]
    [InlineData(512)]
    [InlineData(1024)]
    [InlineData(2048)]
    public void ExportPng_ProducesExactRequestedSize(int size)
    {
        // Arrange
        const string content = "Exact PNG export size";

        // Act
        var result = Exporter.Export(new QrOptions(content, PixelsPerModule: 7), size);

        // Assert
        using var bitmap = SKBitmap.Decode(result.Png);
        Assert.NotNull(bitmap);
        Assert.Equal(size, bitmap.Width);
        Assert.Equal(size, bitmap.Height);
        Assert.False(result.LogoApplied);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Fact]
    public void ExportPng_UsesOnlySelectedColorsWithoutResampling()
    {
        // Arrange
        const string content = "Crisp modules";
        var options = new QrOptions(
            content,
            DarkColorHex: "#123456",
            LightColorHex: "#FEDCBA");

        // Act
        var result = Exporter.Export(options, 512);

        // Assert
        using var bitmap = SKBitmap.Decode(result.Png);
        var colors = new HashSet<SKColor>();
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                colors.Add(bitmap.GetPixel(x, y));
            }
        }

        Assert.Equal(2, colors.Count);
        Assert.Contains(new SKColor(0x12, 0x34, 0x56), colors);
        Assert.Contains(new SKColor(0xFE, 0xDC, 0xBA), colors);
    }

    [Fact]
    public void ExportPng_WithLogo_AppliesLogoAndDecodes()
    {
        // Arrange
        const string content = "Logo export at exact size";
        var options = new QrOptions(
            content,
            Logo: new QrLogoOptions(CreateLogoPng(), 18));

        // Act
        var result = Exporter.Export(options, 512);

        // Assert
        using var bitmap = SKBitmap.Decode(result.Png);
        Assert.Equal(512, bitmap.Width);
        Assert.True(result.LogoApplied);
        Assert.Equal(18, result.FinalLogoPercent);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Fact]
    public void ExportPng_TooSmallForModuleCount_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Exporter.Export(new QrOptions("A"), 8));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(8193)]
    public void ExportPng_SizeOutOfRange_Throws(int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Exporter.Export(new QrOptions("A"), size));
    }

    [Fact]
    public void ExportPng_NullOptions_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Exporter.Export(null!, 256));
    }

    [Fact]
    public void ExportPng_EmptyContent_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => Exporter.Export(new QrOptions(string.Empty), 256));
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
