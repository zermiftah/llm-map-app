using System.Text.Json;
using LlmMapsBackend.Models;
using LlmMapsBackend.Utils;

namespace LlmMapsBackend.Services;

public interface ILocationService
{
    Task<LocationInfo> GetLocationFromIpAsync(string? ip);
    LocationInfo GetDefaultLocation();
}

public class LocationService(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<LocationService> logger) : ILocationService
{
    private readonly IpGeolocationConfig _cfg = config.GetSection("IpGeolocation").Get<IpGeolocationConfig>()!;
    private readonly DefaultLocationConfig _defaultCfg = config.GetSection("DefaultLocation").Get<DefaultLocationConfig>()!;

    public async Task<LocationInfo> GetLocationFromIpAsync(string? ip)
    {
        if (Helpers.IsLocalhost(ip))
        {
            logger.LogDebug("Localhost detected, using default location");
            return GetDefaultLocation();
        }

        try
        {
            var client = httpClientFactory.CreateClient("IpApi");
            var response = await client.GetAsync($"/{ip}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<IpApiResponse>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data?.Status == "success")
            {
                var location = new LocationInfo
                {
                    City = data.City,
                    Country = data.Country,
                    Lat = data.Lat,
                    Lon = data.Lon,
                    Region = data.RegionName,
                    CountryCode = data.CountryCode,
                    Timezone = data.Timezone,
                    Detected = true
                };

                logger.LogInformation("Location detected: {City}, {Country}", location.City, location.Country);
                return location;
            }

            logger.LogWarning("IP geolocation failed: {Message}", data?.Message ?? "Unknown error");
            return GetDefaultLocation();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "IP geolocation error");
            return GetDefaultLocation();
        }
    }

    public LocationInfo GetDefaultLocation() => new()
    {
        City = _defaultCfg.City,
        Country = _defaultCfg.Country,
        Lat = _defaultCfg.Lat,
        Lon = _defaultCfg.Lon,
        Region = _defaultCfg.Region,
        Detected = false
    };
}