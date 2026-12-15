using QrTool.Core;

namespace QrTool.Core.Tests;

public sealed class QrRoundTripTests
{
    private static readonly QrGenerator Generator = new();
    private static readonly QrReader Reader = new();

    [Theory]
    [InlineData("Hello, QR world!")]
    [InlineData("https://example.com/path?query=1&x=2")]
    [InlineData("مرحبًا بالعالم! هذا اختبار للغة العربية.")]
    [InlineData("Hello 🌍🚀 — اختبار 😀")]
    public void GenerateThenRead_ReturnsOriginalText(string content)
    {
        // Arrange
        var options = new QrOptions(content);

        // Act
        var png = Generator.GeneratePng(options);
        var results = Reader.Read(png);

        // Assert
        var result = Assert.Single(results);
        Assert.Equal(content, result.Text);
        Assert.Equal("QR_CODE", result.Format);
    }

    [Fact]
    public void GenerateThenRead_LongText_ReturnsOriginalText()
    {
        // Arrange
        var content = new string('A', 500);
        var options = new QrOptions(content);

        // Act
        var png = Generator.GeneratePng(options);
        var results = Reader.Read(png);

        // Assert
        Assert.Equal(content, Assert.Single(results).Text);
    }

    [Theory]
    [InlineData(QrErrorCorrection.L)]
    [InlineData(QrErrorCorrection.M)]
    [InlineData(QrErrorCorrection.Q)]
    [InlineData(QrErrorCorrection.H)]
    public void GenerateThenRead_EveryErrorCorrectionLevel_ReturnsOriginalText(QrErrorCorrection level)
    {
        // Arrange
        const string content = "Error-correction level round-trip";
        var options = new QrOptions(content, ErrorCorrection: level);

        // Act
        var png = Generator.GeneratePng(options);
        var results = Reader.Read(png);

        // Assert
        Assert.Equal(content, Assert.Single(results).Text);
    }

    [Fact]
    public void GenerateThenRead_CustomColors_ReturnsOriginalText()
    {
        // Arrange
        const string content = "Dark on light custom colors";
        var options = new QrOptions(
            content,
            DarkColorHex: "#1A1A1A",
            LightColorHex: "#F5F5DC");

        // Act
        var png = Generator.GeneratePng(options);
        var results = Reader.Read(png);

        // Assert
        Assert.Equal(content, Assert.Single(results).Text);
    }

    [Fact]
    public void Read_InvertedColors_DoesNotDecode()
    {
        // Arrange: light modules on a dark background. The current ZXing configuration does
        // not attempt inversion, so the documented behavior is an empty result.
        const string content = "Inverted colors";
        var options = new QrOptions(
            content,
            DarkColorHex: "#FFFFFF",
            LightColorHex: "#000000");

        // Act
        var png = Generator.GeneratePng(options);
        var results = Reader.Read(png);

        // Assert
        Assert.Empty(results);
    }
}
