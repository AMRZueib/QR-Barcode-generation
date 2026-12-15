using SkiaSharp;
using QrTool.Core;

namespace QrTool.Core.Tests;

public sealed class QrValidationTests
{
    private static readonly QrGenerator Generator = new();
    private static readonly QrReader Reader = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GeneratePng_NullOrEmptyContent_ThrowsArgumentException(string? content)
    {
        // Arrange
        var options = new QrOptions(content!);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => Generator.GeneratePng(options));

        // Assert
        Assert.Equal("options", exception.ParamName);
    }

    [Fact]
    public void Read_ImageWithoutQr_ReturnsEmptyList()
    {
        // Arrange
        var blankPng = CreateBlankPng();

        // Act
        var results = Reader.Read(blankPng);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void Read_CorruptBytes_ThrowsArgumentException()
    {
        // Arrange
        var corruptBytes = new byte[] { 1, 2, 3, 4, 5 };

        // Act
        var exception = Assert.Throws<ArgumentException>(() => Reader.Read(corruptBytes));

        // Assert
        Assert.Equal("imageBytes", exception.ParamName);
    }

    private static byte[] CreateBlankPng()
    {
        using var bitmap = new SKBitmap(64, 64);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("Could not create the blank test image.");

        return data.ToArray();
    }
}
