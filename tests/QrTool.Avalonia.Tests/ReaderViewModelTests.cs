using System;
using System.IO;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.ViewModels;
using QrTool.Core;

namespace QrTool.Avalonia.Tests;

public sealed class ReaderViewModelTests
{
    [Theory]
    [InlineData("image.png")]
    [InlineData("IMAGE.PNG")]
    [InlineData("photo.jpg")]
    [InlineData("photo.jpeg")]
    [InlineData("scan.bmp")]
    [InlineData("anim.gif")]
    [InlineData("capture.webp")]
    public void IsSupportedImageFile_AcceptsKnownFormats(string path)
    {
        Assert.True(ReaderViewModel.IsSupportedImageFile(path));
    }

    [Theory]
    [InlineData("notes.txt")]
    [InlineData("document.pdf")]
    [InlineData("image.tiff")]
    [InlineData("no-extension")]
    public void IsSupportedImageFile_RejectsOtherFormats(string path)
    {
        Assert.False(ReaderViewModel.IsSupportedImageFile(path));
    }

    [Fact]
    public void ReaderResultItem_KeepsTextAndFormat()
    {
        var item = new ReaderResultItem("hello", "QR_CODE");

        Assert.Equal("hello", item.Text);
        Assert.Equal("QR_CODE", item.Format);
    }

    [Fact]
    public void LoadImageBytes_InvalidData_ReportsWarning()
    {
        var viewModel = new ReaderViewModel();

        viewModel.LoadImageBytes([1, 2, 3], "test");

        Assert.True(viewModel.IsStatusWarning);
        Assert.Contains("not a valid image", viewModel.Status);
        Assert.False(viewModel.HasImage);
    }

    [Fact]
    public void LoadImageFile_UnsupportedExtension_ReportsWarning()
    {
        var viewModel = new ReaderViewModel();

        viewModel.LoadImageFile("notes.txt");

        Assert.True(viewModel.IsStatusWarning);
        Assert.Contains("Unsupported image format", viewModel.Status);
    }

    [Fact]
    public void LoadImageFile_RealQrPng_DecodesIt()
    {
        var generator = new QrGenerator();
        var png = generator
            .Generate(new QrOptions("reader-file-test مرحبا", PixelsPerModule: 8))
            .Png;
        var path = Path.Combine(
            Path.GetTempPath(),
            "qrtool-reader-" + Guid.NewGuid().ToString("N") + ".png");

        File.WriteAllBytes(path, png);

        try
        {
            var viewModel = new ReaderViewModel();

            viewModel.LoadImageFile(path);

            Assert.False(viewModel.IsStatusWarning);
            var result = Assert.Single(viewModel.Results);
            Assert.Equal("reader-file-test مرحبا", result.Text);
            Assert.Equal("QR_CODE", result.Format);
            Assert.Contains("Read 1 QR code", viewModel.Status);
            viewModel.Dispose();
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Clear_ResetsStatusAndResults()
    {
        var viewModel = new ReaderViewModel();
        viewModel.SetStatus("something", isWarning: true);

        viewModel.Clear();

        Assert.Equal("Ready.", viewModel.Status);
        Assert.False(viewModel.IsStatusWarning);
        Assert.False(viewModel.HasImage);
        Assert.False(viewModel.HasResults);
        Assert.Empty(viewModel.Results);
    }
}
