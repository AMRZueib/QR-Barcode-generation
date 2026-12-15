using Avalonia.Media;
using QrTool.Avalonia.Services;

namespace QrTool.Avalonia.Tests;

public sealed class UiHelpersTests
{
    [Theory]
    [InlineData("WIFI:T:WPA;S:Home;P:private;;")]
    [InlineData("  wifi:T:WEP;S:Office;P:private;;")]
    public void WifiFileName_DoesNotExposeCredentials(string content)
    {
        Assert.Equal("wifi-qr", UiHelpers.CreateDefaultFileName(content));
    }

    [Fact]
    public void ToHex_RoundTrips()
    {
        var color = Color.Parse("#0B3D91");

        Assert.Equal("#0B3D91", UiHelpers.ToHex(color));
        Assert.Equal(color, UiHelpers.FromHex("#0B3D91"));
    }

    [Fact]
    public void FromHex_FallsBackToBlack()
    {
        Assert.Equal(Colors.Black, UiHelpers.FromHex("not-a-color"));
    }

    [Fact]
    public void Contrast_BlackAndWhite_IsTwentyOne()
    {
        var ratio = UiHelpers.ContrastRatio(Colors.Black, Colors.White);

        Assert.InRange(ratio, 20.99, 21.01);
        Assert.False(UiHelpers.HasLowContrast(Colors.Black, Colors.White));
    }

    [Fact]
    public void Contrast_CloseColors_IsLow()
    {
        var foreground = Color.Parse("#111111");
        var background = Color.Parse("#000000");

        Assert.True(UiHelpers.HasLowContrast(foreground, background));
    }

    [Fact]
    public void CreateDefaultFileName_ReplacesInvalidCharacters()
    {
        var name = UiHelpers.CreateDefaultFileName("a/b\\c:d*e?f\"g<h>i|j");

        Assert.Equal("a_b_c_d_e_f_g_h_i_j", name);
    }

    [Fact]
    public void CreateDefaultFileName_TruncatesAndFallsBack()
    {
        Assert.Equal(60, UiHelpers.CreateDefaultFileName(new string('x', 100)).Length);
        Assert.Equal("qrcode", UiHelpers.CreateDefaultFileName("   "));
    }

    [Fact]
    public void FriendlyMessage_MapsCommonExceptions()
    {
        Assert.Equal(
            "You do not have permission to access this file.",
            UiHelpers.FriendlyMessage(new UnauthorizedAccessException()));
        Assert.Equal(
            "The data is not valid for this operation.",
            UiHelpers.FriendlyMessage(new ArgumentException()));
    }
}
