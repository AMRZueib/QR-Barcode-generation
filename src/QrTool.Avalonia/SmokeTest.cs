using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using QrTool.Avalonia.Models;
using QrTool.Avalonia.Services;
using QrTool.Core;
using QrTool.Core.Payloads;
using SkiaSharp;

namespace QrTool.Avalonia;

/// <summary>
/// Headless verification path used by the phase checks. It exercises the same payload builder,
/// Core generators, and exporters as the window without starting Avalonia.
/// </summary>
internal static class SmokeTest
{
    private const string FailMessage =
        "The logo could not be applied while keeping the QR code readable.";

    public static int Run(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);

            var generator = new QrGenerator();
            var reader = new QrReader();
            var pngExporter = new QrPngExporter();
            var svgExporter = new QrSvgExporter();

            var cases = CreatePayloadCases();
            var pngCount = 0;
            var svgCount = 0;

            for (var index = 0; index < cases.Count; index++)
            {
                var (name, input) = cases[index];
                var payload = PayloadBuilder.Build(input);
                var content = payload.ToContent();
                var options = new QrOptions(content, PixelsPerModule: 10);

                var generated = generator.Generate(options);
                AssertDecodes(reader, generated.Png, content, name);

                var exported = pngExporter.Export(options, 256);
                AssertSize(exported.Png, 256, name);
                File.WriteAllBytes(
                    Path.Combine(directory, $"case-{index + 1:00}-{name}.png"),
                    exported.Png);
                pngCount++;

                var svg = svgExporter.Export(options);
                AssertSvg(svg, name);
                File.WriteAllText(
                    Path.Combine(directory, $"case-{index + 1:00}-{name}.svg"),
                    svg,
                    new UTF8Encoding(false));
                svgCount++;
            }

            var eccContent = "ECC check: مرحبًا 12345";
            foreach (var level in new[]
                     {
                         QrErrorCorrection.L,
                         QrErrorCorrection.M,
                         QrErrorCorrection.Q,
                         QrErrorCorrection.H
                     })
            {
                var options = new QrOptions(
                    eccContent,
                    ErrorCorrection: level,
                    DarkColorHex: "#123456",
                    LightColorHex: "#FFFDF5");
                AssertDecodes(reader, generator.Generate(options).Png, eccContent, "ecc-" + level);
            }

            var colorContent = "Custom colors without a quiet zone — ألوان مخصصة";
            var colorOptions = new QrOptions(
                colorContent,
                ErrorCorrection: QrErrorCorrection.Q,
                DarkColorHex: "#0B3D91",
                LightColorHex: "#FFF8E1",
                QuietZone: false);
            AssertDecodes(reader, generator.Generate(colorOptions).Png, colorContent, "colors");
            var colorPng = pngExporter.Export(colorOptions, 512);
            AssertSize(colorPng.Png, 512, "colors");
            File.WriteAllBytes(Path.Combine(directory, "colors-512.png"), colorPng.Png);
            pngCount++;
            File.WriteAllText(
                Path.Combine(directory, "colors-no-quiet-zone.svg"),
                svgExporter.Export(colorOptions),
                new UTF8Encoding(false));
            svgCount++;

            foreach (var size in new[] { 256, 512, 1024, 2048 })
            {
                var exact = pngExporter.Export(new QrOptions("Exact size — حجم دقيق"), size);
                AssertSize(exact.Png, size, "exact-" + size);
                File.WriteAllBytes(Path.Combine(directory, $"exact-{size}.png"), exact.Png);
                pngCount++;
            }

            var logoBytes = CreateLogoPng();
            var logoContent = "Logo self-check — شعار";
            var logoOptions = new QrOptions(
                logoContent,
                ErrorCorrection: QrErrorCorrection.H,
                Logo: new QrLogoOptions(logoBytes, SizePercent: 18));
            var logoResult = generator.Generate(logoOptions);
            if (!logoResult.LogoApplied)
            {
                throw new InvalidOperationException(
                    "The logo was not applied: " + (logoResult.Warning ?? FailMessage));
            }

            AssertDecodes(reader, logoResult.Png, logoContent, "logo");
            File.WriteAllBytes(Path.Combine(directory, "logo-qr.png"), logoResult.Png);
            pngCount++;

            var logoSvg = svgExporter.Export(logoOptions);
            AssertSvg(logoSvg, "logo");
            if (!logoSvg.Contains("data:image/png;base64,", StringComparison.Ordinal))
            {
                throw new InvalidOperationException("The logo SVG does not embed the logo image.");
            }

            File.WriteAllText(
                Path.Combine(directory, "logo-qr.svg"),
                logoSvg,
                new UTF8Encoding(false));
            svgCount++;

            var readerContents = new[]
            {
                "Reader parity — first QR مرحبا",
                "Reader parity — second QR 456"
            };
            var readerPngs = readerContents
                .Select(content => generator.Generate(new QrOptions(content, PixelsPerModule: 10)).Png)
                .ToArray();
            var composed = ComposeSideBySide(readerPngs);
            File.WriteAllBytes(Path.Combine(directory, "reader-multi-qr.png"), composed);

            var readerResults = reader.Read(composed);
            foreach (var expected in readerContents)
            {
                if (!readerResults.Any(result => result.Text == expected))
                {
                    throw new InvalidOperationException(
                        "The reader smoke did not decode: " + expected);
                }
            }

            var summary =
                $"PASS avalonia parity smoke: payloads={cases.Count} ecc=4 " +
                $"pngExports={pngCount} svgExports={svgCount} logo=applied " +
                $"sizes=256/512/1024/2048 readerCodes={readerResults.Count}";
            File.WriteAllText(Path.Combine(directory, "spike-ok.txt"), summary + Environment.NewLine);
            return 0;
        }
        catch (Exception ex)
        {
            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(
                    Path.Combine(directory, "spike-fail.txt"),
                    ex + Environment.NewLine);
            }
            catch
            {
                // Nothing else can be reported if the directory is unusable.
            }

            return 1;
        }
    }

    private static List<(string Name, PayloadInput Input)> CreatePayloadCases() =>
    [
        (
            "text",
            new PayloadInput(
                GeneratorContentKind.Text,
                Text: "Avalonia parity — مرحبًا بالعالم 🌍")),
        (
            "url",
            new PayloadInput(
                GeneratorContentKind.Url,
                Url: "example.com/qr?lang=ar")),
        (
            "wifi",
            new PayloadInput(
                GeneratorContentKind.Wifi,
                Ssid: "Cafe-Guest",
                WifiPassword: "pass;word,1",
                WifiSecurity: WifiSecurityChoice.Wpa,
                WifiHidden: true)),
        (
            "email",
            new PayloadInput(
                GeneratorContentKind.Email,
                EmailAddress: "hello@example.com",
                EmailSubject: "مرحبا",
                EmailBody: "Line 1\nLine 2")),
        (
            "phone",
            new PayloadInput(
                GeneratorContentKind.Phone,
                Phone: "+966 55 123 4567")),
        (
            "sms",
            new PayloadInput(
                GeneratorContentKind.Sms,
                SmsNumber: "+966551234567",
                SmsMessage: "Hello from QR")),
        (
            "geo",
            new PayloadInput(
                GeneratorContentKind.Geo,
                Latitude: "24.7136",
                Longitude: "46.6753")),
        (
            "vcard",
            new PayloadInput(
                GeneratorContentKind.VCard,
                FirstName: "أحمد",
                LastName: "Zueib",
                Organization: "Example Org",
                VCardPhone: "+966551234567",
                VCardEmail: "ahmad@example.com",
                VCardUrl: "https://example.com",
                Street: "King Fahd Road",
                City: "Riyadh",
                Region: "Riyadh",
                PostalCode: "12345",
                Country: "Saudi Arabia"))
    ];

    private static void AssertDecodes(
        QrReader reader,
        byte[] png,
        string expectedContent,
        string caseName)
    {
        var results = reader.Read(png);

        if (!results.Any(result => result.Text == expectedContent))
        {
            throw new InvalidOperationException(
                $"Case '{caseName}' did not decode back to its exact payload. " +
                $"Decoded: {string.Join(" | ", results.Select(result => result.Text))}");
        }
    }

    private static void AssertSize(byte[] png, int expected, string caseName)
    {
        using var bitmap = SKBitmap.Decode(png)
            ?? throw new InvalidOperationException($"Case '{caseName}': PNG decode failed.");

        if (bitmap.Width != expected || bitmap.Height != expected)
        {
            throw new InvalidOperationException(
                $"Case '{caseName}': expected {expected}x{expected}, " +
                $"got {bitmap.Width}x{bitmap.Height}.");
        }
    }

    private static void AssertSvg(string svg, string caseName)
    {
        var document = XDocument.Parse(svg);

        if (document.Root?.Name.LocalName != "svg")
        {
            throw new InvalidOperationException(
                $"Case '{caseName}': the exported SVG root element is not <svg>.");
        }
    }

    private static byte[] ComposeSideBySide(IReadOnlyList<byte[]> pngs)
    {
        var bitmaps = pngs
            .Select(png => SKBitmap.Decode(png)
                ?? throw new InvalidOperationException("Could not decode a reader test QR."))
            .ToArray();

        try
        {
            const int gap = 24;
            var width = bitmaps.Sum(bitmap => bitmap.Width) + (gap * (bitmaps.Length + 1));
            var height = bitmaps.Max(bitmap => bitmap.Height) + (gap * 2);

            using var surface = SKSurface.Create(new SKImageInfo(width, height));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);

            var x = gap;
            foreach (var bitmap in bitmaps)
            {
                canvas.DrawBitmap(
                    bitmap,
                    x,
                    gap,
                    new SKSamplingOptions(SKFilterMode.Nearest),
                    null);
                x += bitmap.Width + gap;
            }

            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100)
                ?? throw new InvalidOperationException("Could not encode the reader test image.");
            return data.ToArray();
        }
        finally
        {
            foreach (var bitmap in bitmaps)
            {
                bitmap.Dispose();
            }
        }
    }

    private static byte[] CreateLogoPng()
    {
        using var surface = SKSurface.Create(new SKImageInfo(64, 64));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.White);
        using var paint = new SKPaint
        {
            Color = new SKColor(0x0B, 0x3D, 0x91),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };
        canvas.DrawCircle(32, 32, 24, paint);
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100)
            ?? throw new InvalidOperationException("Could not encode the test logo.");
        return data.ToArray();
    }
}
