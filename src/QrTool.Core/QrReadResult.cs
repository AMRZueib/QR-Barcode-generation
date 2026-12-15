namespace QrTool.Core;

/// <summary>A piece of text decoded from an image.</summary>
public sealed record QrReadResult(string Text, string Format);
