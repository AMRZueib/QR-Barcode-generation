using System;
using System.Diagnostics;
using System.IO;

namespace QrTool;

internal static class AuthorProfile
{
    internal const string Url = "https://github.com/AMRZueib";
    internal const string Caption = "AMRZueib  ·  GitHub";

    internal static string Version => typeof(AuthorProfile).Assembly.GetName().Version!.ToString(3);

    internal static Stream OpenLogo() =>
        typeof(AuthorProfile).Assembly.GetManifestResourceStream("QrTool.Author.png")
            ?? throw new InvalidOperationException("Missing AMR logo");

    internal static bool TryOpen()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(Url) { UseShellExecute = true });
            return true;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or NotSupportedException)
        {
            return false;
        }
    }
}
