using System.Text.Json;
using LlmMapsBackend.Models;

namespace LlmMapsBackend.Services;

public interface IGeocodeService
{
    Task<GeocodeResult?> GeocodeWithStrategiesAsync(LlmPlace place, LocationInfo userLocation);
    Task<GeocodeResult?> GeocodeWithNominatimAsync(string query, LocationInfo? userLocation = null);
    Task<GeocodeResult?> ReverseGeocodeAsync(double lat, double lon);
    Place CreateFallbackCoordinates(LlmPlace place, LocationInfo location);
}

public class GeocodeService(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<GeocodeService> logger) : IGeocodeService
{
    private readonly GeocodingConfig _cfg = config.GetSection("Geocoding").Get<GeocodingConfig>()!;

    public async Task<GeocodeResult?> GeocodeWithStrategiesAsync(LlmPlace place, LocationInfo userLocation)
    {
        var strategies = new[]
        {
            $"{place.Address}, {place.Area}, {place.City}, {userLocation.Country}",
            $"{place.Name}, {place.Address}, {place.Area}, {place.City}",
            $"{place.Name}, {place.Area}, {place.City}, {userLocation.Country}",
            $"{place.Name}, {place.City ?? userLocation.City}, {userLocation.Country}",
            $"{place.Name}, {userLocation.City}, {userLocation.Country}",
        };

        for (int i = 0; i < strategies.Length; i++)
        {
            var query = strategies[i];
            if (query.Contains("null") || query.Contains("undefined")) continue;

            try
            {
                logger.LogDebug("Geocoding strategy {N}/{Total}: \"{Query}\"", i + 1, strategies.Length, query);
                var result = await GeocodeWithNominatimAsync(query, userLocation);

                if (result != null)
                {
                    logger.LogInformation("✓ Geocoded {Name} using strategy {N}", place.Name, i + 1);
                    return result;
                }
            }
            catch (Exception ex)
            {
                logger.LogDebug("Strategy {N} failed: {Message}", i + 1, ex.Message);
            }
        }

        throw new Exception($"All geocoding strategies failed for {place.Name}");
    }

    public async Task<GeocodeResult?> GeocodeWithNominatimAsync(string query, LocationInfo? userLocation = null)
    {
        try
        {
            var client = httpClientFactory.CreateClient("Nominatim");
            var url = $"/search?q={Uri.EscapeDataString(query)}&format=json&limit=1&addressdetails=1";

            if (userLocation?.Lat != 0 && userLocation?.Lon != 0)
            {
                const double offset = 0.5;
                url += $"&viewbox={userLocation!.Lon - offset},{userLocation.Lat - offset},{userLocation.Lon + offset},{userLocation.Lat + offset}&bounded=0";
            }

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var results = JsonSerializer.Deserialize<List<NominatimResult>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Respect Nominatim rate limit (1 req/sec)
            await Task.Delay(_cfg.RateLimitMs);

            if (results?.Count > 0)
            {
                var r = results[0];
                return new GeocodeResult
                {
                    Lat = double.Parse(r.Lat, System.Globalization.CultureInfo.InvariantCulture),
                    Lon = double.Parse(r.Lon, System.Globalization.CultureInfo.InvariantCulture),
                    DisplayName = r.DisplayName,
                    Address = r.Address == null ? null : new AddressDetail
                    {
                        Road = r.Address.Road,
                        Suburb = r.Address.Suburb,
                        City = r.Address.City,
                        State = r.Address.State,
                        Country = r.Address.Country
                    },
                    Geocoded = true
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Nominatim geocoding error");
            return null;
        }
    }

    public async Task<GeocodeResult?> ReverseGeocodeAsync(double lat, double lon)
    {
        try
        {
            var client = httpClientFactory.CreateClient("Nominatim");
            var response = await client.GetAsync(
                $"/reverse?lat={lat}&lon={lon}&format=json&addressdetails=1");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<NominatimResult>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            await Task.Delay(_cfg.RateLimitMs);

            if (result == null) return null;

            return new GeocodeResult
            {
                Lat = double.Parse(result.Lat, System.Globalization.CultureInfo.InvariantCulture),
                Lon = double.Parse(result.Lon, System.Globalization.CultureInfo.InvariantCulture),
                DisplayName = result.DisplayName,
                Geocoded = true
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Reverse geocoding error");
            return null;
        }
    }

    public Place CreateFallbackCoordinates(LlmPlace place, LocationInfo location)
    {
        var rng = new Random();
        return new Place
        {
            Name = place.Name,
            Type = place.Type,
            Description = place.Description,
            Address = place.Address,
            Area = place.Area,
            City = place.City,
            Lat = location.Lat + (rng.NextDouble() - 0.5) * 0.02,
            Lon = location.Lon + (rng.NextDouble() - 0.5) * 0.02,
            DisplayName = $"{place.Name}, {place.Area ?? place.City ?? location.City}",
            Geocoded = false
        };
    }
}