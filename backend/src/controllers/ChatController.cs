using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using LlmMapsBackend.Models;
using LlmMapsBackend.Services;
using LlmMapsBackend.Utils;

namespace LlmMapsBackend.Controllers;

[ApiController]
[Route("api")]
public class ChatController(
    IOllamaService ollamaService,
    IGeocodeService geocodeService,
    ILocationService locationService,
    ILogger<ChatController> logger) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { success = false, error = "Message is required" });

        if (request.Message.Length > 1000)
            return BadRequest(new { success = false, error = "Message must not exceed 1000 characters" });

        try
        {
            logger.LogInformation("Chat request: \"{Message}\"", request.Message);

            // Detect or use provided location
            var location = request.UserLocation;
            if (location == null || string.IsNullOrEmpty(location.City))
            {
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',').FirstOrDefault();
                location = await locationService.GetLocationFromIpAsync(forwarded ?? ip);
            }

            logger.LogInformation("User location: {City}, {Country}", location.City, location.Country);

            // Build messages for LLM
            var messages = new List<ChatMessage>
            {
                new() { Role = "system", Content = Prompts.GenerateSystemPrompt(location) }
            };
            messages.AddRange(request.Context.TakeLast(6));
            messages.Add(new() { Role = "user", Content = request.Message });

            // Get LLM response
            logger.LogDebug("Requesting LLM response...");
            var aiResponse = await ollamaService.ChatAsync(messages);

            // Parse LLM response
            LlmPlaceResponse? parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<LlmPlaceResponse>(aiResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                logger.LogError("Failed to parse LLM response as JSON");
                parsed = new LlmPlaceResponse { Places = [], Summary = aiResponse };
            }

            parsed ??= new LlmPlaceResponse { Places = [], Summary = aiResponse };

            // Geocode places
            var places = new List<Place>();
            if (parsed.Places.Count > 0)
            {
                logger.LogDebug("Starting geocoding for {Count} places", parsed.Places.Count);

                var geocodeTasks = parsed.Places.Select(async llmPlace =>
                {
                    try
                    {
                        var coords = await geocodeService.GeocodeWithStrategiesAsync(llmPlace, location);
                        if (coords == null) return geocodeService.CreateFallbackCoordinates(llmPlace, location);

                        return new Place
                        {
                            Name = llmPlace.Name,
                            Type = llmPlace.Type,
                            Description = llmPlace.Description,
                            Address = llmPlace.Address,
                            Area = llmPlace.Area,
                            City = llmPlace.City,
                            Lat = coords.Lat,
                            Lon = coords.Lon,
                            DisplayName = coords.DisplayName,
                            AddressInfo = coords.Address,
                            Geocoded = coords.Geocoded
                        };
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning("Geocoding failed for {Name}: {Message}", llmPlace.Name, ex.Message);
                        return geocodeService.CreateFallbackCoordinates(llmPlace, location);
                    }
                });

                var geocoded = await Task.WhenAll(geocodeTasks);
                places = geocoded.Where(p => p.Lat != 0 && p.Lon != 0).ToList();
                logger.LogInformation("Geocoded {Valid}/{Total} places", places.Count, parsed.Places.Count);
            }

            return Ok(new ChatResponse
            {
                Success = true,
                Response = parsed.Summary,
                Places = places,
                UserLocation = location
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Chat endpoint error");
            return StatusCode(503, new { success = false, error = ex.Message });
        }
    }
}