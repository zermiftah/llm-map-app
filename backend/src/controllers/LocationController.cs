using Microsoft.AspNetCore.Mvc;
using LlmMapsBackend.Services;
using LlmMapsBackend.Utils;

namespace LlmMapsBackend.Controllers;

[ApiController]
[Route("api")]
public class LocationController(
    ILocationService locationService,
    ILogger<LocationController> logger) : ControllerBase
{
    [HttpGet("detect-location")]
    public async Task<IActionResult> DetectLocation()
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',').FirstOrDefault();
        var resolvedIp = forwarded ?? ip;

        logger.LogDebug("Location detection request from IP: {Ip}", resolvedIp);

        var location = await locationService.GetLocationFromIpAsync(resolvedIp);
        var isLocal = Helpers.IsLocalhost(resolvedIp);

        logger.LogInformation("Location detected: {City}, {Country}", location.City, location.Country);

        return Ok(new
        {
            success = true,
            location,
            ip = isLocal ? "localhost" : resolvedIp,
            message = location.Detected
                ? $"Location detected: {location.City}, {location.Country}"
                : "Using default location (IP detection failed or localhost)"
        });
    }
}