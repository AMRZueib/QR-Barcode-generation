using QrTool.Core;

namespace QrTool.Core.Tests;

public sealed class QrOptionsTests
{
    [Fact]
    public void Defaults_MatchDocumentedBehavior()
    {
        // Arrange / Act
        var options = new QrOptions("content");

        // Assert
        Assert.Equal(10, options.PixelsPerModule);
        Assert.Equal(QrErrorCorrection.M, options.ErrorCorrection);
        Assert.Equal("#000000", options.DarkColorHex);
        Assert.Equal("#FFFFFF", options.LightColorHex);
        Assert.True(options.QuietZone);
    }
}
