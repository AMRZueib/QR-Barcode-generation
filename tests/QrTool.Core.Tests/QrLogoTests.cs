using SkiaSharp;

namespace QrTool.Core.Tests;

public sealed class QrLogoTests
{
    private static readonly QrGenerator Generator = new();
    private static readonly QrReader Reader = new();

    [Theory]
    [InlineData(10)]
    [InlineData(18)]
    [InlineData(25)]
    public void Generate_LogoAtSafeSize_AppliesLogoAndDecodes(double sizePercent)
    {
        // Arrange
        const string content = "Centered logo round-trip";
        var options = CreateOptions(content, CreateLogoPng(80, 80), sizePercent);

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.True(result.LogoApplied);
        Assert.Equal(sizePercent, result.FinalLogoPercent);
        Assert.Null(result.Warning);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Theory]
    [InlineData(4, 10)]
    [InlineData(40, 25)]
    public void Generate_LogoSizeOutsideSafeRange_IsClamped(double requested, double expected)
    {
        // Arrange
        const string content = "Clamped logo size";
        var options = CreateOptions(content, CreateLogoPng(80, 80), requested);

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.True(result.LogoApplied);
        Assert.Equal(expected, result.FinalLogoPercent);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Fact]
    public void Generate_TransparentLogo_AppliesLogoAndDecodes()
    {
        // Arrange
        const string content = "Transparent logo";
        var options = CreateOptions(content, CreateLogoPng(96, 96, transparent: true), 18);

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.True(result.LogoApplied);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Fact]
    public void Generate_NonSquareLogo_KeepsAspectRatioAndCenter()
    {
        // Arrange
        const string content = "Wide logo";
        var options = CreateOptions(
            content,
            CreateLogoPng(120, 60),
            sizePercent: 25,
            padding: false);

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.True(result.LogoApplied);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);

        using var bitmap = SKBitmap.Decode(result.Png)
            ?? throw new InvalidOperationException("Could not decode the generated PNG.");
        var logoBounds = FindColorBounds(bitmap, IsMagenta);
        Assert.True(logoBounds.HasValue);

        var box = logoBounds.Value;
        var ratio = box.Width / (double)box.Height;
        Assert.InRange(ratio, 1.9, 2.1);
        Assert.InRange(box.MidX, (bitmap.Width / 2f) - 2, (bitmap.Width / 2f) + 2);
        Assert.InRange(box.MidY, (bitmap.Height / 2f) - 2, (bitmap.Height / 2f) + 2);
    }

    [Fact]
    public void Generate_LogoWithPadding_DrawsRequestedPaddingColor()
    {
        // Arrange
        const string content = "Padded logo";
        var options = CreateOptions(
            content,
            CreateLogoPng(80, 80),
            sizePercent: 18,
            padding: true,
            paddingColorHex: "#00FF00");

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.True(result.LogoApplied);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);

        using var bitmap = SKBitmap.Decode(result.Png)
            ?? throw new InvalidOperationException("Could not decode the generated PNG.");
        var logoBounds = FindColorBounds(bitmap, IsMagenta);
        var paddingBounds = FindColorBounds(bitmap, IsGreen);
        Assert.True(logoBounds.HasValue);
        Assert.True(paddingBounds.HasValue);

        Assert.True(paddingBounds!.Value.Width > logoBounds!.Value.Width);
        Assert.True(paddingBounds.Value.Height > logoBounds.Value.Height);
    }

    [Fact]
    public void Generate_LongContentWithLogo_EitherDecodesOrWarns()
    {
        // Arrange
        var content = string.Concat(Enumerable.Repeat("0123456789", 30));
        var options = CreateOptions(content, CreateLogoPng(96, 96), 25);

        // Act
        var result = Generator.Generate(options);

        // Assert: the returned PNG must always be readable, never an unreadable code.
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);

        if (result.LogoApplied)
        {
            Assert.Null(result.Warning);
        }
        else
        {
            Assert.False(string.IsNullOrWhiteSpace(result.Warning));
            Assert.Equal(0, result.FinalLogoPercent);
        }
    }

    [Fact]
    public void Generate_LogoWithUnreadableColors_ReturnsWarningWithoutLogo()
    {
        // Arrange: light modules on a dark background are not decoded by the configured reader.
        var options = new QrOptions(
            "Inverted colors with logo",
            PixelsPerModule: 12,
            DarkColorHex: "#FFFFFF",
            LightColorHex: "#000000",
            Logo: new QrLogoOptions(CreateLogoPng(80, 80), 18));

        // Act
        var result = Generator.Generate(options);

        // Assert
        Assert.False(result.LogoApplied);
        Assert.Equal(0, result.FinalLogoPercent);
        Assert.False(string.IsNullOrWhiteSpace(result.Warning));
        Assert.Empty(Reader.Read(result.Png));
    }

    [Fact]
    public void Generate_WithoutLogo_KeepsGeneratePngBehavior()
    {
        // Arrange
        const string content = "No logo behavior";
        var options = new QrOptions(content, PixelsPerModule: 12);

        // Act
        var legacyPng = Generator.GeneratePng(options);
        var result = Generator.Generate(options);

        // Assert
        Assert.True(legacyPng.SequenceEqual(result.Png));
        Assert.False(result.LogoApplied);
        Assert.Equal(0, result.FinalLogoPercent);
        Assert.Null(result.Warning);
        Assert.Equal(content, Assert.Single(Reader.Read(result.Png)).Text);
    }

    [Fact]
    public void Generate_InvalidLogoBytes_ThrowsArgumentException()
    {
        // Arrange
        var options = CreateOptions("Invalid logo", new byte[] { 1, 2, 3 }, 18);

        // Act / Assert
        Assert.Throws<ArgumentException>(() => Generator.Generate(options));
    }

    private static QrOptions CreateOptions(
        string content,
        byte[] logo,
        double sizePercent,
        bool padding = true,
        string paddingColorHex = "#FFFFFF") =>
        new(
            content,
            PixelsPerModule: 12,
            ErrorCorrection: QrErrorCorrection.L,
            Logo: new QrLogoOptions(logo, sizePercent, padding, paddingColorHex));

    private static byte[] CreateLogoPng(int width, int height, bool transparent = false)
    {
        using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(transparent ? SKColors.Transparent : SKColors.Magenta);

        if (transparent)
        {
            using var paint = new SKPaint
            {
                Color = SKColors.Magenta,
                IsAntialias = true
            };
            var radius = Math.Min(width, height) * 0.35f;
            canvas.DrawCircle(width / 2f, height / 2f, radius, paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("Could not create the logo test image.");

        return data.ToArray();
    }

    private static SKRectI? FindColorBounds(SKBitmap bitmap, Func<SKColor, bool> matches)
    {
        var minX = int.MaxValue;
        var minY = int.MaxValue;
        var maxX = int.MinValue;
        var maxY = int.MinValue;

        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (!matches(bitmap.GetPixel(x, y)))
                {
                    continue;
                }

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        return maxX < minX
            ? null
            : SKRectI.Create(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    private static bool IsMagenta(SKColor color) =>
        color.Red > 200 && color.Green < 60 && color.Blue > 200;

    private static bool IsGreen(SKColor color) =>
        color.Red < 60 && color.Green > 200 && color.Blue < 60;
}
