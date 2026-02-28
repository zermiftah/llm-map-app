namespace LlmMapsBackend.Utils;

public static class Helpers
{
    public static bool IsLocalhost(string? ip) =>
        ip is "::1" or "127.0.0.1" or "localhost" || (ip?.StartsWith("::ffff:127.") ?? false);

    public static bool IsValidCoordinates(double lat, double lon) =>
        lat is >= -90 and <= 90 &&
        lon is >= -180 and <= 180 &&
        !double.IsNaN(lat) && !double.IsNaN(lon);

    public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(R * c, 2);
    }

    public static T? SafeJsonDeserialize<T>(string json) where T : class
    {
        try { return System.Text.Json.JsonSerializer.Deserialize<T>(json); }
        catch { return null; }
    }
}