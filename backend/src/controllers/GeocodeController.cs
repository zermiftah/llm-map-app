using Microsoft.AspNetCore.Mvc;
using LlmMapsBackend.Services;

namespace LlmMapsBackend.Controllers;

[ApiController]
[Route("api")]
public class GeocodeController(
    IGeocodeService geocodeService,
    ILogger<GeocodeController> logger) : ControllerBase
{
    [HttpGet("geocode")]
    public async Task<IActionResult> Geocode([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { success = false, error = "Query is required" });

        logger.LogDebug("Geocoding query: \"{Query}\"", query);

        var result = await geocodeService.GeocodeWithNominatimAsync(query);

        if (result != null)
        {
            logger.LogInformation("Successfully geocoded: {DisplayName}", result.DisplayName);
            return Ok(new { success = true, result });
        }

        return NotFound(new { success = false, message = "No results found for the given address" });
    }

    [HttpGet("reverse-geocode")]
    public async Task<IActionResult> ReverseGeocode([FromQuery] double lat, [FromQuery] double lon)
    {
        logger.LogDebug("Reverse geocoding: {Lat}, {Lon}", lat, lon);

        var result = await geocodeService.ReverseGeocodeAsync(lat, lon);

        if (result != null)
        {
            logger.LogInformation("Reverse geocoded to: {DisplayName}", result.DisplayName);
            return Ok(new { success = true, result });
        }

        return NotFound(new { success = false, message = "No results found for the given coordinates" });
    }
}