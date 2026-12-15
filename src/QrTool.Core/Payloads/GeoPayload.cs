namespace QrTool.Core.Payloads;

/// <summary>A geographic location in geo: format with invariant decimal separators.</summary>
public sealed record GeoPayload(double Latitude, double Longitude) : IQrPayload
{
    public string ToContent()
    {
        if (!double.IsFinite(Latitude) || Latitude is < -90 or > 90)
        {
            throw new ArgumentException("Latitude must be between -90 and 90.", nameof(Latitude));
        }

        if (!double.IsFinite(Longitude) || Longitude is < -180 or > 180)
        {
            throw new ArgumentException("Longitude must be between -180 and 180.", nameof(Longitude));
        }

        return $"geo:{PayloadFormatting.FormatCoordinate(Latitude)},{PayloadFormatting.FormatCoordinate(Longitude)}";
    }
}
