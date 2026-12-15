using SkiaSharp;

namespace QrTool.Core.Tests;

public sealed class QrMultiReadTests
{
    private static readonly QrGenerator Generator = new();
    private static readonly QrReader Reader = new();

    [Fact]
    public void Read_ImageWithTwoQrCodes_ReturnsBothResults()
    {
        // Arrange
        const string firstText = "multi-qr-first";
        const string secondText = "multi-qr-second";
        var first = Generator.GeneratePng(new QrOptions(firstText, PixelsPerModule: 10));
        var second = Generator.GeneratePng(new QrOptions(secondText, PixelsPerModule: 10));
        var image = ComposeSideBySide(first, second);

        // Act
        var results = Reader.Read(image);

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Contains(results, result => result.Text == firstText);
        Assert.Contains(results, result => result.Text == secondText);
        Assert.All(results, result => Assert.Equal("QR_CODE", result.Format));
    }

    private static byte[] ComposeSideBySide(byte[] leftPng, byte[] rightPng)
    {
        using var left = SKBitmap.Decode(leftPng)
            ?? throw new InvalidOperationException("The left QR image could not be decoded.");
        using var right = SKBitmap.Decode(rightPng)
            ?? throw new InvalidOperationException("The right QR image could not be decoded.");

        const int gap = 80;
        var width = left.Width + right.Width + (gap * 3);
        var height = Math.Max(left.Height, right.Height) + (gap * 2);

        using var target = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(target))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(left, gap, (height - left.Height) / 2, new SKSamplingOptions(SKFilterMode.Nearest), null);
            canvas.DrawBitmap(right, gap + left.Width + gap, (height - right.Height) / 2, new SKSamplingOptions(SKFilterMode.Nearest), null);
        }

        using var image = SKImage.FromBitmap(target);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
