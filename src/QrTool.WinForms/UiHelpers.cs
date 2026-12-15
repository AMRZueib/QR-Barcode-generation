using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace barcode_Form
{
    /// <summary>
    /// Small UI helpers that do not depend on the form instance.
    /// </summary>
    internal static class UiHelpers
    {
        public static string ToHex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

        public static Bitmap CreateBitmap(byte[] pngBytes)
        {
            using var stream = new MemoryStream(pngBytes);
            using var image = Image.FromStream(stream);
            return new Bitmap(image);
        }

        public static void CopyImageToClipboard(Image image)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    Clipboard.SetImage(image);
                    return;
                }
                catch (ExternalException) when (attempt < 2)
                {
                    System.Threading.Thread.Sleep(50);
                }
            }
        }

        public static void CopyTextToClipboard(string text)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    Clipboard.SetText(text);
                    return;
                }
                catch (ExternalException) when (attempt < 2)
                {
                    System.Threading.Thread.Sleep(50);
                }
            }
        }

        public static string CreateDefaultFileName(string content)
        {
            // Wi-Fi payloads include the password. Never put it in the suggested file name.
            if (content.TrimStart().StartsWith("WIFI:", StringComparison.OrdinalIgnoreCase))
            {
                return "wifi-qr";
            }

            var name = content.Replace("\r", " ").Replace("\n", " ").Trim();

            foreach (var invalid in "<>:\"/\\|?*" + new string(Path.GetInvalidFileNameChars()))
            {
                name = name.Replace(invalid, '_');
            }

            if (name.Length > 60)
            {
                name = name[..60];
            }

            return string.IsNullOrWhiteSpace(name) ? "qrcode" : name;
        }

        public static string FriendlyMessage(Exception exception) => exception switch
        {
            FileNotFoundException or DirectoryNotFoundException => Loc.T("Error.FileNotFound"),
            UnauthorizedAccessException => Loc.T("Error.NoPermission"),
            IOException => Loc.T("Error.FileAccess"),
            ArgumentException => Loc.T("Error.InvalidData"),
            _ => Loc.T("Error.Unexpected")
        };

        /// <summary>WCAG contrast ratio between two colors (1.0–21.0).</summary>
        public static double ContrastRatio(Color first, Color second)
        {
            var firstLuminance = RelativeLuminance(first);
            var secondLuminance = RelativeLuminance(second);
            var lighter = Math.Max(firstLuminance, secondLuminance);
            var darker = Math.Min(firstLuminance, secondLuminance);
            return (lighter + 0.05) / (darker + 0.05);
        }

        /// <summary>True when the color pair is too close for reliable scanning.</summary>
        public static bool HasLowContrast(Color foreground, Color background) =>
            ContrastRatio(foreground, background) < 3.0;

        private static double RelativeLuminance(Color color) =>
            (0.2126 * ToLinear(color.R)) +
            (0.7152 * ToLinear(color.G)) +
            (0.0722 * ToLinear(color.B));

        private static double ToLinear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.04045
                ? value / 12.92
                : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
